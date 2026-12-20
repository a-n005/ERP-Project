using Acc_Trade_Core;
using Acc_Trede_winForms.Models.CMessageBox;
using Acc_Trede_winForms.Models.cPanel;
using Acc_Trede_winForms.Properties;
using Acc_Trede_winForms_Buisness.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Acc_Trede_winForms.Entities
{
    public partial class ucSuppliers : UserControl
    {
        #region Constructor & Fields

        List<clsSuppliers_BLL> _originalSuppliersList = new List<clsSuppliers_BLL>();

        clsSuppliers_BLL _Supplier;

        private bool isActive = false;
        public ucSuppliers()
        {
            InitializeComponent();
            this.Resize += (s, e) => CenterAddPanel();
        }

        #endregion

        private void ucSuppliers_Load(object sender, EventArgs e)
        {
            pAddInLoad();
            pTopInLoad();
            pBottomInLoad();

            dgvLoad();
        }

        #region Panel Add
        private void pAddInLoad()
        {
            pAdd.ApplyBorder(borderRadius: 10, b: true, t: true);
            pAdd.IstBackgroundDisabled = true;

            btnX.Click += btnX_Click;
            btnAddSuppliers.Click += btnAddSuppliersClick;

            txtSupplierName.Validating += (s, ev) =>
            {
                if (string.IsNullOrWhiteSpace(txtSupplierName.Text.Trim()))
                    errorProvider1.SetError(txtSupplierName, $"خطأ: يجب ادخال اسم المورد.");
                else
                    errorProvider1.SetError(txtSupplierName, "");
            };
            txtPhone.KeyPress += (s, ev) =>
            {
                if (!char.IsDigit(ev.KeyChar) && !char.IsControl(ev.KeyChar))
                {
                    errorProvider1.SetError(txtPhone, "خطأ: يجب إدخال أرقام فقط.");
                    ev.Handled = true;
                }
                else
                    errorProvider1.SetError(txtPhone, "");
            };
            cbActive.KeyPress += (s, ev) =>
            {
                if (ev.KeyChar == (char)Keys.Enter)
                    cbActive.Checked = !cbActive.Checked;
            };
            pAdd.EscapePressed += (s, ev) => btnX.PerformClick();
        }
        private void btnAddSuppliersClick(object s, EventArgs e)
        {
            if (!this.ValidateChildren()) return;

            if (pAdd.Tag.ToString() == "add")
            {
                _Supplier.SupplierName = txtSupplierName.Text.Trim();
                _Supplier.CompanyName = txtCompanyName.Text.Trim();
                _Supplier.Phone = txtPhone.Text.Trim() == "" ? null : txtPhone.Text.Trim();
                _Supplier.TaxNumber = txtTaxNo.Text.Trim() == "" ? null : txtTaxNo.Text.Trim();
                var r = _Supplier.Save();

                if (r.IsFailure)
                { CMsgB.Show("خطأ", r.Error, showCancelButton: false); return; }
                CMsgB.Show(this, "ناجح", "تم إضافة العميل بنجاح.", 0);
                // ToDo event to add from other place
                // onAddRequest?.Invoke(_customer.CustomerID);
            }
            else // for update 
            {
                _Supplier.IsActive = cbActive.Checked;
                _Supplier.SupplierName = txtSupplierName.Text.Trim();
                _Supplier.CompanyName = txtCompanyName.Text.Trim();
                _Supplier.Phone = txtPhone.Text.Trim();
                _Supplier.TaxNumber = txtTaxNo.Text.Trim();
                var r = _Supplier.Save();

                if (r.IsFailure)
                { CMsgB.Show("خطأ", r.Error, showCancelButton: false); return; }

                _Supplier.Reactivation();
                CMsgB.Show(this, "ناجح", "تم تحديث العميل بنجاح.", 0);
            }
            refresh();
            ResetAndCloseAddPanel();
        }
        private void btnX_Click(object sender, EventArgs e)
        {
            ResetAndCloseAddPanel();
        }
        #endregion

        #region Panel Bottom

        private void pBottomInLoad()
        {
            pBottom.Paint += (s, e) => pAdd.p_Paint(pBottom, e, t: true);
        }

        private void refreshRecords() => lblRecords.Text = dgvSuppliers.Count > 0 ? $"الموردين: {dgvSuppliers.Count}" : "الموردين: 0";

        #endregion

        #region Panel Top
        private void pTopInLoad()
        {
            pTop.Paint += (s, e) => pAdd.p_Paint(pTop, e, null, 2, false, true);
            // ToDo fix ctxt, The problem  can't see anything until you write 4-5 characters.
            cToggleSwitch1.CheckedChanged += (s, e) => { isActive = !isActive; ApplyFilter(); };

            btnAdd.Click += btnAddClick;
            btnRefresh.Click += btnRefresh_Click;
            txtSearch._TextChanged += txtSearch_TextChanged;
        }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }
        private void btnAddClick(object s, EventArgs e)
        {
            if (pAdd.Visible)
                return;

            _Supplier = new clsSuppliers_BLL();
            lblTitel.Text = "إضافة مورد";
            btnAddSuppliers.Text = "إضافة المورد";
            pAdd.Tag = "add";

            ResetAndCloseAddPanel();

            pAdd.Visible = true;
            pAdd.BringToFront();

            this.BeginInvoke((Action)(() => txtSupplierName.Focus()));
        }
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            refresh();
        }
        #endregion

        #region Data Grid View 

        private void dgvLoad()
        {

            dgvSuppliers.AddActionButton("Edit", "", icon: Resources.Edit_Pencil, isLeftmost: true);
            dgvSuppliers.AddActionButton("Delete", "", icon: Resources.Delete, isLeftmost: true);
            dgvSuppliers.Dock = DockStyle.Fill;
            dgvSuppliers.UpdateScrollBar();

            dgvSuppliers.ActionButtonClick += (s, e) =>
            {
                switch (s)
                {
                    case "Edit":
                        _Update(Find());
                        //dgvCustomers.Grid.ClearSelection();
                        //dgvCustomers.Grid.CurrentCell = null;
                        break;
                    case "Delete": _Delete(Find()); break;
                    default:
                        break;
                }
            };

            refresh();
        }

        private void refresh()
        {
            Result<List<clsSuppliers_BLL>> r = clsSuppliers_BLL.GetAllSupplier();
            if (r.IsFailure)
            {
                CMsgB.Show(this, "", r.Error, 0);
                return;
            }
            _originalSuppliersList = r.Value.OrderBy(c => c.SupplierID).ToList();
            ApplyFilter();
        }

        private void ToHideColumns(DataGridView g, params string[] colsToHide)
        {
            foreach (string colName in colsToHide)
            {
                if (g.Columns.Contains(colName))
                    g.Columns[colName].Visible = false;
            }
        }

        private void SetDGVLayout(DataGridView g)
        {
            ToHideColumns(g, "CreatedAt", "CreatedBy", "UpdatedBy", "LastUpdated");

            if (g.Columns.Contains("SupplierID"))
            {
                g.Columns["SupplierID"].HeaderText = "م";
                g.Columns["SupplierID"].FillWeight = 30;
            }

            if (g.Columns.Contains("SupplierName"))
            {
                g.Columns["SupplierName"].HeaderText = "اسم المورد";
                g.Columns["SupplierName"].FillWeight = 120;
            }

            if (g.Columns.Contains("CompanyName"))
            {
                g.Columns["CompanyName"].HeaderText = "اسم الشركة";
                g.Columns["CompanyName"].FillWeight = 120;
            }

            if (g.Columns.Contains("Phone"))
            {
                g.Columns["Phone"].HeaderText = "الهاتف";
                g.Columns["Phone"].FillWeight = 80;
            }

            if (g.Columns.Contains("TaxNumber"))
            {
                g.Columns["TaxNumber"].HeaderText = "الرقم الضريبي";
                g.Columns["TaxNumber"].FillWeight = 80;
            }

            if (g.Columns.Contains("IsActive"))
            {
                g.Columns["IsActive"].HeaderText = "نشط";
                g.Columns["IsActive"].FillWeight = 40;
            }

            dgvSuppliers.FixActionButtonsPosition();
        }

        #endregion

        #region Helper

        private void ResetAndCloseAddPanel()
        {
            ClearErrorState();

            txtSupplierName.Clear();
            txtCompanyName.Clear();
            txtPhone.Clear();
            txtTaxNo.Clear();

            pAdd.Visible = false;
            cbActive.Visible = false;
        }

        private void _Update(Result<clsSuppliers_BLL> r)
        {
            if (pAdd.Visible)
                return;

            ClearErrorState();
            if (r.IsFailure)
            { CMsgB.Show("", r.Error); return; }
            _Supplier = r.Value;

            txtPhone.Text = _Supplier.Phone;
            txtTaxNo.Text = _Supplier.TaxNumber;
            txtSupplierName.Text = _Supplier.SupplierName;
            txtCompanyName.Text = _Supplier.CompanyName;
            cbActive.Checked = _Supplier.IsActive;

            lblTitel.Text = "تحديث مورد";
            btnAddSuppliers.Text = "تحديث المورد";
            pAdd.Tag = "update";

            cbActive.Visible = true;
            pAdd.Visible = true;
            pAdd.BringToFront();
            txtSupplierName.Focus();
        }

        private Result<clsSuppliers_BLL> Find()
        {
            return clsSuppliers_BLL.Find(Convert.ToInt32(dgvSuppliers.Grid.CurrentRow.Cells["SupplierID"].Value));
        }

        private void _Delete(Result<clsSuppliers_BLL> r)
        {
            string s = dgvSuppliers.Grid.CurrentRow.Cells["SupplierName"].Value.ToString();
            if (CMsgB.Show("تنبية!!!", $"هل انت متأكد من حذف العميل \u200F{{ {s} }}\u200F ؟", isYN: true) == DialogResult.OK)
            {
                if (dgvSuppliers.Grid.CurrentRow == null) return;

                if (r.IsFailure)
                {
                    CMsgB.Show("خطأ", r.Error);
                    return;
                }

                var deleteResult = r.Value.Delete();

                if (deleteResult.IsFailure)
                {
                    CMsgB.Show("خطأ", deleteResult.Error);
                    return;
                }

                CMsgB.Show(this, "ناجح", $"تم حذف العميل \u200F{{ {s} }}\u200F بنجاح", 0);
                btnRefresh.PerformClick();
            }
        }

        private void ClearErrorState()
        {
            errorProvider1.SetError(txtSupplierName, "");
            errorProvider1.SetError(txtCompanyName, "");
            errorProvider1.SetError(txtPhone, "");
        }
        private void ApplyFilter()
        {
            string searchText = txtSearch.Text.Trim().ToLower();

            var filteredList = _originalSuppliersList.AsEnumerable();

            filteredList = this.isActive ? filteredList.Where(x => x.IsActive) : filteredList;

            if (!string.IsNullOrEmpty(searchText))
            {
                filteredList = filteredList.Where(c =>
                  (!string.IsNullOrEmpty(c.SupplierName) && c.SupplierName.ToLower().Contains(searchText)) ||
                  (!string.IsNullOrEmpty(c.CompanyName) && c.CompanyName.ToLower().Contains(searchText)) ||
                  (!string.IsNullOrEmpty(c.Phone) && c.Phone.Contains(searchText)) ||
                  (!string.IsNullOrEmpty(c.TaxNumber) && c.TaxNumber.Contains(searchText))
                );
            }

            var resultList = filteredList.OrderBy(c => c.SupplierID).ToList();

            dgvSuppliers.Grid.DataSource = resultList;
            SetDGVLayout(dgvSuppliers.Grid);
            refreshRecords();
            dgvSuppliers.UpdateScrollBar();
        }
        private void CenterAddPanel()
        {
            if (pAdd != null && pAdd.Parent != null)
            {
                int x = (pAdd.Parent.ClientSize.Width - pAdd.Width) / 2;
                int y = (pAdd.Parent.ClientSize.Height - pAdd.Height) / 2;

                pAdd.Location = new Point(Math.Max(0, x), Math.Max(0, y));
            }
        }
        #endregion

    }
}
