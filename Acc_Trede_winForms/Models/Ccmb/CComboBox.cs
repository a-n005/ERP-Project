using Acc_Trede_winForms.Models.CScrollB;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Acc_Trede_winForms.Models
{
    /// <summary>
    /// بحث أثناء الكتابة + سطرين لكل عنصر (الاسم + الهاتف/الرقم) + دعم RTL.
    /// </summary>
    [DefaultEvent("SelectedIndexChanged")]
    public class CComboBox : UserControl, IMessageFilter
    {
        #region -> Win32
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);
        private const int EM_SETCUEBANNER = 0x1501;
        private const int WM_LBUTTONDOWN = 0x0201;
        private const int WM_NCLBUTTONDOWN = 0x00A1;
        #endregion

        #region -> Helper classes

        private class NoFocusListBox : ListBox
        {
            public NoFocusListBox() { SetStyle(ControlStyles.Selectable, false); }
        }

        // رسم القائمة المنسدلة بنفس ألوان التصميم الداكن
        private class DropRenderer : ToolStripProfessionalRenderer
        {
            private readonly CComboBox _o;
            public DropRenderer(CComboBox o) { _o = o; }

            protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                int r = Math.Min(_o.borderRadius, 10);
                using (var path = RoundedPath(new Rectangle(0, 0, e.AffectedBounds.Width - 1, e.AffectedBounds.Height - 1), r))
                using (var pen = new Pen(_o.borderFocusColor))
                    e.Graphics.DrawPath(pen, path);
            }

            protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
            {
                using (var b = new SolidBrush(_o.listBackColor))
                    e.Graphics.FillRectangle(b, e.AffectedBounds);
            }
        }
        #endregion

        #region -> Fields
        private readonly TextBox _txt = new TextBox();
        private readonly ToolStripDropDown _drop = new ToolStripDropDown();
        private readonly NoFocusListBox _list = new NoFocusListBox();
        private readonly ToolStripControlHost _host;
        private readonly Panel _pane = new Panel();
        private readonly CScrollBar _scroll = new CScrollBar();
        private int _viewW;
        private bool _syncing;
        private const int scrollW = 10;

        private List<object> _all = new List<object>();
        private List<object> _shown = new List<object>();
        private object _selected;
        private object _dataSource;

        private bool _suppress;
        private bool _focused;
        private bool _filterOn;

        private string _displayMember = "";
        private string _subDisplayMember = "";
        private string _valueMember = "";
        private string _placeholder = "";

        private Color borderColor = Color.FromArgb(45, 45, 60);
        private Color borderFocusColor = Color.FromArgb(108, 92, 231);
        private Color arrowColor = Color.FromArgb(108, 92, 231);
        private Color listBackColor = Color.FromArgb(24, 24, 36);
        private Color listAltColor = Color.FromArgb(28, 28, 42);
        private Color listSelColor = Color.FromArgb(108, 92, 231);

        private int borderSize = 1;
        private int borderRadius = 8;
        private int itemHeight = 44;
        private int maxItems = 6;
        private const int arrowWidth = 28;

        public event EventHandler SelectedIndexChanged;
        #endregion

        #region -> Constructor
        public CComboBox()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;

            BackColor = Color.FromArgb(32, 32, 48);
            ForeColor = Color.Gainsboro;
            Font = new Font("Segoe UI", 10F);

            // TextBox الداخلي
            _txt.BorderStyle = BorderStyle.None;
            _txt.BackColor = BackColor;
            _txt.ForeColor = ForeColor;
            Controls.Add(_txt);

            _txt.HandleCreated += (s, e) => ApplyCue();
            _txt.TextChanged += Txt_TextChanged;
            _txt.KeyDown += Txt_KeyDown;
            _txt.Enter += (s, e) => { _focused = true; Invalidate(); };
            _txt.Leave += Txt_Leave;
            _txt.MouseDown += (s, e) => { if (!_drop.Visible) ShowList(false); };

            // القائمة
            _list.BorderStyle = BorderStyle.None;
            _list.DrawMode = DrawMode.OwnerDrawFixed;
            _list.IntegralHeight = false;
            _list.ItemHeight = itemHeight;
            _list.BackColor = listBackColor;
            _list.DrawItem += List_DrawItem;
            _list.MouseMove += (s, e) =>
            {
                int i = _list.IndexFromPoint(e.Location);
                if (i >= 0 && i != _list.SelectedIndex) _list.SelectedIndex = i;
            };
            _list.MouseDown += (s, e) =>
            {
                if (e.Button != MouseButtons.Left) return;
                int i = _list.IndexFromPoint(e.Location);
                if (i >= 0) Commit(i);
            };

            _list.RightToLeft = RightToLeft.No;   // الشريط الأصلي دائمًا يمين ويُقص خارج الـ Panel

            _pane.BackColor = listBackColor;
            _pane.Controls.Add(_list);
            _pane.Controls.Add(_scroll);
            _scroll.Width = scrollW;
            _scroll.Visible = false;

            _scroll.Scroll += (s, e) =>
            {
                if (_syncing) return;
                int maxTop = MaxTop();
                int range = Math.Max(1, _scroll.Maximum - _scroll.Minimum);
                int top = (int)Math.Round((double)(_scroll.Value - _scroll.Minimum) * maxTop / range);
                _list.TopIndex = Math.Max(0, Math.Min(maxTop, top));
            };
            _list.MouseWheel += (s, e) => BeginInvoke(new Action(SyncScroll));
            _list.SelectedIndexChanged += (s, e) => SyncScroll();

            _host = new ToolStripControlHost(_pane)
            {
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                AutoSize = false
            };

            _drop.AutoSize = false;
            _drop.AutoClose = false;
            _drop.DropShadowEnabled = false;
            _drop.RightToLeft = RightToLeft.No;   // نمنع انعكاس مكان القائمة
            _drop.Padding = new Padding(1);
            _drop.BackColor = listBackColor;
            _drop.Renderer = new DropRenderer(this);
            _drop.Items.Add(_host);
            _drop.Closed += (s, e) =>
            {
                if (_filterOn) { Application.RemoveMessageFilter(this); _filterOn = false; }
                Invalidate();
            };
        }

        protected override Size DefaultSize => new Size(220, 36);
        #endregion

        #region -> Properties
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public object DataSource
        {
            get => _dataSource;
            set
            {
                _dataSource = value;
                IEnumerable en = null;
                if (value is IListSource ls) en = ls.GetList();
                else if (value is IEnumerable e2 && !(value is string)) en = e2;

                _all = en != null ? en.Cast<object>().ToList() : new List<object>();
                _selected = null;
                SetText("");
                Invalidate();
            }
        }

        [Category("Custom Properties")]
        public string DisplayMember
        {
            get => _displayMember;
            set { _displayMember = value ?? ""; RefreshSelectedText(); }
        }

        /// <summary>السطر الثاني (مثلاً الهاتف أو الرقم)</summary>
        [Category("Custom Properties")]
        public string SubDisplayMember
        {
            get => _subDisplayMember;
            set { _subDisplayMember = value ?? ""; RefreshSelectedText(); }
        }

        [Category("Custom Properties")]
        public string ValueMember
        {
            get => _valueMember;
            set => _valueMember = value ?? "";
        }

        /// <summary>لو true يظهر في الحقل "الاسم - الهاتف" بدل الاسم فقط</summary>
        [Category("Custom Properties")]
        public bool ShowSubInText { get; set; } = false;

        [Category("Custom Properties")]
        public string PlaceholderText
        {
            get => _placeholder;
            set { _placeholder = value ?? ""; ApplyCue(); }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public object SelectedItem
        {
            get => _selected;
            set => SelectItem(value);
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public object SelectedValue
        {
            get => _selected == null ? null : ValueOf(_selected);
            set => SelectItem(_all.FirstOrDefault(i => Equals(ValueOf(i), value)));
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectedIndex
        {
            get => _selected == null ? -1 : _all.IndexOf(_selected);
            set => SelectItem(value >= 0 && value < _all.Count ? _all[value] : null);
        }

        [Category("Custom Properties")]
        public int MaxDropDownItems
        {
            get => maxItems;
            set { if (value >= 1) maxItems = value; }
        }

        [Category("Custom Properties")]
        public Color BorderColor
        {
            get => borderColor;
            set { borderColor = value; Invalidate(); }
        }

        [Category("Custom Properties")]
        public Color BorderFocusColor
        {
            get => borderFocusColor;
            set { borderFocusColor = value; Invalidate(); }
        }

        [Category("Custom Properties")]
        public Color ArrowColor
        {
            get => arrowColor;
            set { arrowColor = value; Invalidate(); }
        }

        [Category("Custom Properties")]
        public Color ListBackColor
        {
            get => listBackColor;
            set { listBackColor = value; _list.BackColor = value; _drop.BackColor = value; }
        }

        [Category("Custom Properties")]
        public Color ListAlternateColor
        {
            get => listAltColor;
            set => listAltColor = value;
        }

        [Category("Custom Properties")]
        public Color ListSelectionColor
        {
            get => listSelColor;
            set => listSelColor = value;
        }

        [Category("Custom Properties")]
        public int BorderSize
        {
            get => borderSize;
            set { if (value >= 1) { borderSize = value; LayoutInner(); Invalidate(); } }
        }

        [Category("Custom Properties")]
        public int BorderRadius
        {
            get => borderRadius;
            set { if (value >= 0) { borderRadius = value; Invalidate(); } }
        }

        [Category("Custom Properties")]
        public int ItemHeight
        {
            get => itemHeight;
            set { if (value >= 20) { itemHeight = value; _list.ItemHeight = value; } }
        }

        public override Color BackColor
        {
            get => base.BackColor;
            set { base.BackColor = value; _txt.BackColor = value; Invalidate(); }
        }

        public override Color ForeColor
        {
            get => base.ForeColor;
            set { base.ForeColor = value; _txt.ForeColor = value; Invalidate(); }
        }
        #endregion

        #region -> Public methods
        public void Clear() => SelectItem(null);

        public void OpenDropDown() { _txt.Focus(); ShowList(false); }
        public void CloseDropDown() => CloseList();
        #endregion

        #region -> Member helpers
        private static object Prop(object item, string member)
        {
            if (item == null || string.IsNullOrEmpty(member)) return null;
            return TypeDescriptor.GetProperties(item)[member]?.GetValue(item);
        }

        private string TitleOf(object item)
        {
            if (item == null) return "";
            if (string.IsNullOrEmpty(_displayMember)) return item.ToString();
            return Prop(item, _displayMember)?.ToString() ?? "";
        }

        private string SubOf(object item) => Prop(item, _subDisplayMember)?.ToString() ?? "";

        private object ValueOf(object item) =>
            string.IsNullOrEmpty(_valueMember) ? item : Prop(item, _valueMember);

        private string TextOf(object item)
        {
            string t = TitleOf(item);
            string s = SubOf(item);
            return ShowSubInText && s != "" ? t + " - " + s : t;
        }

        private void SetText(string t)
        {
            _suppress = true;
            _txt.Text = t;
            _suppress = false;
        }

        private void RefreshSelectedText()
        {
            if (_selected != null) SetText(TextOf(_selected));
        }

        private void ApplyCue()
        {
            if (_txt.IsHandleCreated)
                SendMessage(_txt.Handle, EM_SETCUEBANNER, (IntPtr)1, _placeholder);
        }

        private void SelectItem(object item)
        {
            bool changed = !Equals(item, _selected);
            _selected = item;
            SetText(item == null ? "" : TextOf(item));
            if (changed) SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
            Invalidate();
        }
        #endregion

        #region -> Dropdown logic
        private void ShowList(bool filter)
        {
            if (DesignMode || _all.Count == 0) return;

            string q = filter ? _txt.Text.Trim() : "";

            _shown = string.IsNullOrEmpty(q)
                ? _all.ToList()
                : _all.Where(i =>
                    TitleOf(i).IndexOf(q, StringComparison.CurrentCultureIgnoreCase) >= 0 ||
                    SubOf(i).IndexOf(q, StringComparison.CurrentCultureIgnoreCase) >= 0).ToList();

            if (_shown.Count == 0) { CloseList(); return; }

            _list.BeginUpdate();
            _list.Items.Clear();
            _list.Items.AddRange(_shown.ToArray());
            _list.EndUpdate();

            if (filter) _list.SelectedIndex = 0;
            else _list.SelectedIndex = _selected != null ? _shown.IndexOf(_selected) : -1;

            int rows = Math.Min(_shown.Count, maxItems);
            bool rtl = RightToLeft == RightToLeft.Yes;
            bool needScroll = _shown.Count > maxItems;

            _pane.Size = new Size(Width - 2, rows * itemHeight);
            _host.Size = _pane.Size;
            _drop.Size = new Size(Width, _pane.Height + 2);
            ApplyDropRegions();

            int sw = needScroll ? scrollW : 0;
            _viewW = _pane.Width - sw;
            _list.Location = new Point(rtl ? sw : 0, 0);
            // نوسّع الـ ListBox بعرض الشريط الأصلي ليُقص خارج الـ Panel ولا يظهر
            _list.Size = new Size(_viewW + SystemInformation.VerticalScrollBarWidth, _pane.Height);

            _scroll.Visible = needScroll;
            if (needScroll)
            {
                _scroll.Dock = rtl ? DockStyle.Left : DockStyle.Right;
                _scroll.Width = scrollW;
                _scroll.BringToFront();
                _scroll.Minimum = 0;
                _scroll.Maximum = _shown.Count - 1;
                _scroll.LargeChange = maxItems;
            }

            int sel = _list.SelectedIndex;
            _list.TopIndex = sel > 0 ? Math.Max(0, Math.Min(sel, _shown.Count - rows)) : 0;
            SyncScroll();

            if (!_drop.Visible)
            {
                // نحسب المكان بإحداثيات الشاشة ونثبّته يدويًا (يتجاوز أي انعكاس بسبب RTL)
                Point screen = PointToScreen(new Point(0, Height + 2));
                _drop.Show(screen, ToolStripDropDownDirection.BelowRight);
                _drop.Location = screen;
                if (!_filterOn) { Application.AddMessageFilter(this); _filterOn = true; }
            }
            Invalidate();
        }

        private void ApplyDropRegions()
        {
            int r = Math.Min(borderRadius, 10);
            Region oldD = _drop.Region, oldP = _pane.Region;

            using (var pd = RoundedPath(new Rectangle(0, 0, _drop.Width, _drop.Height), r))
                _drop.Region = new Region(pd);
            using (var pp = RoundedPath(new Rectangle(0, 0, _pane.Width, _pane.Height), Math.Max(0, r - 1)))
                _pane.Region = new Region(pp);

            oldD?.Dispose();
            oldP?.Dispose();
        }

        private int MaxTop() =>
            Math.Max(0, _list.Items.Count - Math.Max(1, _list.Height / itemHeight));

        private void SyncScroll()
        {
            if (!_scroll.Visible) return;
            _syncing = true;
            try
            {
                int maxTop = MaxTop();
                int range = _scroll.Maximum - _scroll.Minimum;
                int v = maxTop <= 0
                    ? _scroll.Minimum
                    : _scroll.Minimum + (int)Math.Round((double)_list.TopIndex * range / maxTop);
                _scroll.Value = Math.Max(_scroll.Minimum, Math.Min(_scroll.Maximum, v));
            }
            finally { _syncing = false; }
        }

        private void CloseList()
        {
            if (_drop.Visible) _drop.Close();
        }

        private void Commit(int index)
        {
            if (index < 0 || index >= _shown.Count) return;
            SelectItem(_shown[index]);
            CloseList();
            _txt.Focus();
            _txt.SelectAll();
        }

        public bool PreFilterMessage(ref Message m)
        {
            if ((m.Msg == WM_LBUTTONDOWN || m.Msg == WM_NCLBUTTONDOWN) && _drop.Visible)
            {
                Control c = Control.FromHandle(m.HWnd);
                if (c == null || (c != this && !Contains(c) && c != _list && c != _drop))
                    BeginInvoke(new Action(CloseList));
            }
            return false;
        }
        #endregion

        #region -> TextBox events
        private void Txt_TextChanged(object sender, EventArgs e)
        {
            if (_suppress) return;
            ShowList(true);
        }

        private void Txt_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Down:
                    if (!_drop.Visible) ShowList(false);
                    else if (_list.SelectedIndex < _list.Items.Count - 1) _list.SelectedIndex++;
                    e.Handled = e.SuppressKeyPress = true;
                    break;

                case Keys.Up:
                    if (_drop.Visible && _list.SelectedIndex > 0) _list.SelectedIndex--;
                    e.Handled = e.SuppressKeyPress = true;
                    break;

                case Keys.Enter:
                    if (_drop.Visible && _list.SelectedIndex >= 0)
                    {
                        Commit(_list.SelectedIndex);
                        e.Handled = e.SuppressKeyPress = true;
                    }
                    break;

                case Keys.Escape:
                    if (_drop.Visible)
                    {
                        CloseList();
                        e.Handled = e.SuppressKeyPress = true;
                    }
                    break;
            }
        }

        private void Txt_Leave(object sender, EventArgs e)
        {
            _focused = false;
            CloseList();

            if (string.IsNullOrWhiteSpace(_txt.Text))
            {
                if (_selected != null) SelectItem(null);
                else SetText("");
            }
            else if (_selected != null) SetText(TextOf(_selected));   // رجّع النص المختار
            else SetText("");                                          // كتب بدون اختيار => امسح

            Invalidate();
        }
        #endregion

        #region -> Drawing
        private void List_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= _shown.Count) return;

            object item = _shown[e.Index];
            bool sel = (e.State & DrawItemState.Selected) != 0;
            bool rtl = RightToLeft == RightToLeft.Yes;

            Color bg = sel ? listSelColor : (e.Index % 2 == 0 ? listBackColor : listAltColor);
            using (var b = new SolidBrush(bg))
                e.Graphics.FillRectangle(b, e.Bounds);

            var flags = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix |
                        (rtl ? TextFormatFlags.Right | TextFormatFlags.RightToLeft : TextFormatFlags.Left);

            var r = new Rectangle(e.Bounds.X + 10, e.Bounds.Y, _viewW - 20, e.Bounds.Height);
            string title = TitleOf(item);
            string sub = SubOf(item);
            Color titleColor = sel ? Color.White : ForeColor;

            if (sub == "")
            {
                TextRenderer.DrawText(e.Graphics, title, Font, r, titleColor, flags);
            }
            else
            {
                var top = new Rectangle(r.X, r.Y + 2, r.Width, r.Height / 2);
                var bottom = new Rectangle(r.X, r.Y + r.Height / 2 - 2, r.Width, r.Height / 2);

                TextRenderer.DrawText(e.Graphics, title, Font, top, titleColor, flags);

                using (var small = new Font(Font.FontFamily, Math.Max(7f, Font.Size - 1.5f)))
                    TextRenderer.DrawText(e.Graphics, sub, small, bottom,
                        sel ? Color.FromArgb(225, 225, 245) : Color.FromArgb(130, 130, 150), flags);
            }

            using (var pen = new Pen(Color.FromArgb(45, 45, 60)))
                e.Graphics.DrawLine(pen, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);
        }

        private static GraphicsPath RoundedPath(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            if (radius < 1) { path.AddRectangle(rect); return path; }

            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Width <= 2 || Height <= 2) return;

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color outer = Parent != null ? Parent.BackColor : BackColor;
            using (var b = new SolidBrush(outer))
                g.FillRectangle(b, ClientRectangle);

            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            int r = Math.Max(0, Math.Min(borderRadius, Math.Min(Width, Height) / 2));
            bool open = _drop.Visible;

            using (var path = RoundedPath(rect, r))
            using (var fill = new SolidBrush(BackColor))
            using (var pen = new Pen((_focused || open) ? borderFocusColor : borderColor, borderSize))
            {
                g.FillPath(fill, path);
                g.DrawPath(pen, path);
            }

            // السهم
            bool rtl = RightToLeft == RightToLeft.Yes;
            int cx = rtl ? arrowWidth / 2 : Width - arrowWidth / 2;
            int cy = Height / 2;
            const int w = 8, h = 5;

            Point[] pts = open
                ? new[] { new Point(cx - w / 2, cy + h / 2), new Point(cx + w / 2, cy + h / 2), new Point(cx, cy - h / 2) }
                : new[] { new Point(cx - w / 2, cy - h / 2), new Point(cx + w / 2, cy - h / 2), new Point(cx, cy + h / 2) };

            using (var br = new SolidBrush(arrowColor))
                g.FillPolygon(br, pts);
        }
        #endregion

        #region -> Layout & overrides
        private void LayoutInner()
        {
            bool rtl = RightToLeft == RightToLeft.Yes;
            int pad = 10 + borderSize;
            int left = rtl ? arrowWidth : pad;
            int right = rtl ? pad : arrowWidth;

            _txt.RightToLeft = RightToLeft;
            _txt.Width = Math.Max(10, Width - left - right);
            _txt.Location = new Point(left, Math.Max(0, (Height - _txt.Height) / 2));
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            LayoutInner();
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            _txt.Font = Font;
            LayoutInner();
        }

        protected override void OnRightToLeftChanged(EventArgs e)
        {
            base.OnRightToLeftChanged(e);
            LayoutInner();
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            _txt.Focus();
            if (_drop.Visible) CloseList();
            else ShowList(false);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            _txt.Enabled = Enabled;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_filterOn) { Application.RemoveMessageFilter(this); _filterOn = false; }
                _drop.Dispose();
                _list.Dispose();
                _pane.Dispose();
            }
            base.Dispose(disposing);
        }
        #endregion
    }
}