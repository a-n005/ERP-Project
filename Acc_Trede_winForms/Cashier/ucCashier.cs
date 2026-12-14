using Acc_Trede_winForms.Entities;
using Acc_Trede_winForms.Models.CMessageBox;
using Acc_Trede_winForms.Models.cPanel;
using Acc_Trede_winForms.Models.cSuggestTextBox;
using Acc_Trede_winForms.Properties;
using Acc_Trede_winForms_Buisness.Entities;
using Acc_Trede_winForms_Buisness.Global;
using Acc_Trede_winForms_Buisness.Global.PDF;
using Acc_Trede_winForms_Buisness.Inventory;
using Acc_Trede_winForms_Buisness.Sales;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Menu;

namespace Acc_Trede_winForms.Cashier
{
    public partial class ucCashier : UserControl
    {
        private List<clsProducts_BLL> products = new List<clsProducts_BLL>();
        private List<SuggestionItem> suggestion = new List<SuggestionItem>();
        private BindingList<clsSalesInvoiceDetails_BLL> cart = new BindingList<clsSalesInvoiceDetails_BLL>();
        private BindingList<PendingCart> carts = new BindingList<PendingCart>();
        public class PendingCart
        {
            public int CartId { get; set; }
            public string NameCart { get; set; }
            public string HoldTime { get; set; }
            public List<clsSalesInvoiceDetails_BLL> Items { get; set; } = new List<clsSalesInvoiceDetails_BLL>();
        }

        public event EventHandler AddCustomerRequested;

        private decimal _discount = 0m;
        //private bool _isUpdatingDiscountText = false;

        public ucCashier()
        {
            InitializeComponent();
        }

        private void ucCashier_Load(object sender, EventArgs e)
        {
            dgvOnLoad();
            leftOnLoad();
            TopOnLoad();
            pCartsOnLoad();



        }

        #region DGV 

        private void dgvOnLoad()
        {
            refresh();

            dgvCart.Grid.ReadOnly = false;
            dgvCart.AllowHeaderSort = false;

            SetDGVLayout(dgvCart.Grid);

            dgvCart.Grid.CellValueChanged += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var row = dgvCart.Grid.Rows[e.RowIndex];
                string barcode = row.Cells["Barcode"].Value?.ToString();
                var newQuantityCell = dgvCart.Grid.CurrentRow.Cells["Quantity"].Value;

                if (!string.IsNullOrEmpty(barcode) && int.TryParse(newQuantityCell?.ToString(), out int requestedQty))
                {
                    var matchedProduct = products.FirstOrDefault(p => p.Barcode == barcode);

                    if (matchedProduct != null && requestedQty > matchedProduct.Quantity)
                    {
                        CMsgB.Show(this, "", $"الكمية المتاحة في المخزون: {matchedProduct.Quantity}", 0);
                        dgvCart.Grid.CurrentRow.Cells["Quantity"].Value = matchedProduct.Quantity;
                    }
                }
            };

            dgvCart.Grid.CellParsing += (s, e) =>
            {
                string colName = dgvCart.Grid.Columns[e.ColumnIndex].Name;

                if ((colName == "Quantity" || colName == "SalePrice")
                    && string.IsNullOrWhiteSpace(e.Value?.ToString()))
                {
                    e.Value = dgvCart.Grid.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
                    e.ParsingApplied = true;
                }
            };

            dgvCart.Grid.EditingControlShowing += (s, e) =>
            {
                string colName = dgvCart.Grid.Columns[dgvCart.Grid.CurrentCell.ColumnIndex].Name;

                if (e.Control is TextBox txt)
                {
                    txt.KeyPress -= Cell_KeyPress;

                    if (colName == "Quantity" || colName == "SalePrice")
                    {
                        txt.KeyPress += Cell_KeyPress;
                    }
                }
            };

            dgvCart.ActionButtonClick += (s, e) =>
            {
                string barcode = dgvCart.Grid.CurrentRow.Cells["Barcode"].Value?.ToString();
                var itemRemove = cart.FirstOrDefault(c => c.Barcode == barcode);
                if (itemRemove != null)
                    cart.Remove(itemRemove);

                UpdateDetails();
            };
        }

        #endregion

        #region Left Panel

        private void leftOnLoad()
        {
            pDetails.ApplyBorder(r: true);

            cmbCustomerSet();

            dgvCart.Grid.CellValueChanged += (s, e) => UpdateDetails();

            txtDiscount.KeyPress += (s, e) =>
            {
                if (char.IsControl(e.KeyChar))
                {
                    errorProvider1.SetError(txtDiscount, string.Empty);
                    return;
                }

                if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.')
                {
                    e.Handled = true;
                    errorProvider1.SetError(txtDiscount, "يجب اضافة ارقام فقط.");
                    return;
                }

                if (e.KeyChar == '.' && txtDiscount.Text.Contains("."))
                {
                    e.Handled = true;
                    return;
                }

                string prospectiveText = txtDiscount.Text.Insert(txtDiscount.SelectionStart, e.KeyChar.ToString());

                if (decimal.TryParse(prospectiveText, out decimal prospectiveValue))
                {
                    decimal total = cart.Sum(sx => sx.LineTotal);

                    if (prospectiveValue > total)
                    {
                        e.Handled = true;
                        errorProvider1.SetError(txtDiscount, "لا يمكن اضافة خصم اكبر من الإجمالي.");
                        //txtDiscount.SelectAll();
                        //txtDiscount.Text = string.Empty;
                        return;
                    }
                }

                errorProvider1.SetError(txtDiscount, string.Empty);
            };

            txtDiscount._TextChanged += TxtDiscount_TextChanged;

            txtDiscount.SelectAllOnFocus = true;

            txtDiscount.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtDiscount.Text))
                    txtDiscount.PlaceholderText = "0.00";
            };

            btnAddInvoice.Click += (s, e) =>
            {
                // ToDo print the invoice.
                if (cart == null || cart.Count() <= 0)
                { CMsgB.Show("خطاء", "لا يمكن طباعه فاتورة فارغة."); return; }
                var invoice = new clsSalesInvoices_BLL();
                invoice.SalesCart.AddRange(cart);
                invoice.TotalAmount = Convert.ToDecimal(lblNetTotal.Text);
                invoice.Discount = decimal.TryParse(txtDiscount.Text, out decimal parsedDiscount) ? parsedDiscount : 0m;
                invoice.TaxAmount = Convert.ToDecimal(lblTax.Text);
                invoice.Date = DateTime.Now;
                invoice.InvoiceNumber = Helper.Generate(12, DateTime.Now, "SIV");

                invoice.CashAmount = invoice.TotalAmount; // check later how to make with this 
                var customer = cmbClient.SelectedItem as clsCustomers_BLL;
                invoice.CustomerID = customer?.CustomerID ?? null;
                var res = invoice.Create();
                if (res.IsFailure) CMsgB.Show("", res.Error);
                else
                {
                    CMsgB.Show(this, "", $"تم اضافه الفاتورة رقم {invoice.InvoiceID} بنجاح", 0);
                    var ip = new InvoicesToPdf();
                    string pdfPath = ip.GenerateInvoicePdf(invoice, Path.Combine(Application.StartupPath, "SalesInvoices"),"anas store", "158879465284");

                    // 1. فتح الفاتورة للمعاينة أو الطباعة
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = pdfPath,
                        UseShellExecute = true
                    });
                    cart.Clear();
                    cmbClient.Clear();
                }
            };

            btnAddCustomer.Click += (s, e) =>
            {
                AddCustomerRequested?.Invoke(this, EventArgs.Empty);
            };
        }

        private void TxtDiscount_TextChanged(object s, EventArgs e)
        {
            //if (_isUpdatingDiscountText) return;

            var total = cart.Sum(sx => sx.LineTotal);

            if (!string.IsNullOrWhiteSpace(txtDiscount.Text))
            {
                if (decimal.TryParse(txtDiscount.Text, out var parsed))
                {
                    _discount = parsed;
                    errorProvider1.SetError(txtDiscount,
                        _discount > total ? "لا يمكن اضافة خصم اكبر من الإجمالي." : "");
                }
            }
            else
            {
                _discount = 0m;
                errorProvider1.SetError(txtDiscount, "");
            }

            CalculateInvoiceTotals(_discount);
        }

        #endregion

        #region Carts Panel
        private void pCartsOnLoad()
        {
            pCarts.ApplyBorder(borderRadius: 10, b: true, t: true);
            pCarts.IstBackgroundDisabled = true;

            pCarts.EscapePressed += (s, ev) => btnX.PerformClick();

            btnX.Click += (s, ev) =>
            {
                pCarts.Visible = false;
            };
        }
        #endregion

        #region Top Panel

        private void TopOnLoad()
        {
            pTop.ApplyBorder(b: true);


            txtSearch.SetDataSource(suggestion);

            txtSearch.ItemSelected += (s, ev) =>
            {
                txtSearch.Clear();
                var p = ev.Tag as clsProducts_BLL;
                var c = cart.FirstOrDefault(x => x.Barcode == p.Barcode);
                if (p.Quantity > 0 && c == null)
                    cart.Add(new clsSalesInvoiceDetails_BLL(1, p.SalePrice, p));
                else if (c != null)
                    if (c.Quantity < p.Quantity) cart.FirstOrDefault(x => x.Barcode == p.Barcode).Quantity++;
                    else CMsgB.Show(this, "", $"الكمية المتاحة في المخزون: {c.Quantity}", 0);
                else CMsgB.Show("", $"المخزون فارغ من المنتج [{p.ProductName}] , يرجى التواصل مع مسؤول المخزون.");
                UpdateDetails();
                dgvCart.Focus();
                txtSearch.Focus();
            };
            btnAdd.Click += (s, ev) =>
            {
                if (cart == null || cart.Count <= 0)
                {
                    CMsgB.Show(this, "خطاء", "لا يمكن تعليق سلة فارغه", 0);
                    return;
                }
                lblTitel.Text = "تعليق سلة";
                pCarts.Size = MinimumSize;
                dgvCarts.Visible = false;
                txtCartName.Visible = true;
                btnAddHangingCart.Visible = true;
                pCarts.Visible = true;
                txtCartName.BeginInvoke((Action)(() =>
                {
                    txtCartName.Focus();
                }));

            };
            btnAddHangingCart.Click += (s, ev) =>
            {
                var newP = new PendingCart
                {
                    NameCart = txtCartName.Text,
                    HoldTime = DateTime.Now.ToString("hh:mm:ss"),
                    Items = cart.ToList()
                };
                carts.Add(newP);
                txtCartName.Clear();
                cart.Clear();
                UpdateDetails();
                pCarts.Visible = false;
            };
            dgvCarts.AddActionButton("Remove", "", icon: Resources.Delete);
            dgvCarts.ActionButtonClick += (s, e) =>
            {
                string Name = dgvCarts.Grid.CurrentRow.Cells["NameCart"].Value?.ToString();
                var itemRemove = carts.FirstOrDefault(c => c.NameCart == Name);
                if (itemRemove != null)
                    carts.Remove(itemRemove);
            };

            btnReturn.Click += (s, ev) =>
        {
            if (carts == null || carts.Count <= 0)
            {
                CMsgB.Show(this, "خطاء", "لا يوجد سلات معلقة", 0);
                return;
            }
            dgvCarts.Visible = true;
            txtCartName.Visible = false;
            btnAddHangingCart.Visible = false;
            lblTitel.Text = "السلات المعلقة ";
            pCarts.Size = pCarts.MaximumSize;
            pCarts.Visible = true;
            dgvCarts.Grid.DataSource = carts;
            dgvCarts.Grid.Columns["CartId"].Visible = false;
            dgvCarts.Grid.Columns["NameCart"].HeaderText = "الأسم";
            dgvCarts.Grid.Columns["HoldTime"].HeaderText = "الوقت";
        };
            btnReturnCart.Click += (s, ev) =>
            {
                if (carts == null || carts.Count <= 0) return;
                string Name = dgvCarts.Grid.CurrentRow.Cells["NameCart"].Value?.ToString();
                var item = carts.FirstOrDefault(c => c.NameCart == Name);
                if (item != null)
                    foreach (var i in item.Items)
                        cart.Add(i);
                carts.Remove(item);
                pCarts.Visible = false;
                UpdateDetails();
            };

        }

        #endregion

        #region Helpers
        private void cmbCustomerSet()
        {
            var c = clsCustomers_BLL.GetAllCustomers();
            if (c.IsFailure)
                CMsgB.Show(this, "", c.Error, 0);
            else
                cmbClient.DataSource = c.Value;
            cmbClient.DisplayMember = "CustomerName";
            cmbClient.SubDisplayMember = "Phone";
            cmbClient.ValueMember = "CustomerID";
            cmbClient.PlaceholderText = "اختر العميل...";

        }
        public void refreshCustomer(int? CustomerId = null)
        {
            var c = clsCustomers_BLL.GetAllCustomers();
            if (c.IsFailure)
                CMsgB.Show(this, "", c.Error, 0);
            else
                cmbClient.DataSource = c.Value;
            if (CustomerId != null) cmbClient.SelectedValue = CustomerId;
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
            ToHideColumns(g, clsSalesInvoiceDetails_BLL.HideColumns);

            if (g.Columns.Contains("Barcode"))
            {
                g.Columns["Barcode"].HeaderText = "الباركود";
                g.Columns["Barcode"].ReadOnly = true;
            }

            if (g.Columns.Contains("ProductName"))
            {
                g.Columns["ProductName"].HeaderText = "اسم المنتج";
                g.Columns["ProductName"].ReadOnly = true;
            }

            if (g.Columns.Contains("UnitPrice"))
            {
                g.Columns["UnitPrice"].HeaderText = "السعر";
                g.Columns["UnitPrice"].DefaultCellStyle.Format = "N2";
                g.Columns["UnitPrice"].ReadOnly = false;
            }

            if (g.Columns.Contains("Tax"))
            {
                g.Columns["Tax"].HeaderText = "الضريبة";
                g.Columns["Tax"].ReadOnly = true;
                g.Columns["Tax"].DefaultCellStyle.Format = "N2";
            }

            g.Columns.Remove("Quantity");

            if (g.Columns.Contains("LineTotal"))
            {
                g.Columns["LineTotal"].HeaderText = "الإجمالي";
                g.Columns["LineTotal"].ReadOnly = true;
                g.Columns["LineTotal"].DefaultCellStyle.Format = "N2";
            }

            dgvCart.AddActionButton("Remove", "", icon: Resources.Delete);
            dgvCart.FixActionButtonsPosition();

            ApplyColumnOrder(g, "Remove", "Barcode", "ProductName", "UnitPrice", "Tax", "Quantity", "LineTotal");
            dgvCart.AddSpinnerColumn("Quantity", "الكمية", 4, 1);

            g.AllowUserToOrderColumns = false;
        }

        private void UpdateDetails()
        {
            CalculateInvoiceTotals(_discount);
        }

        private void CalculateInvoiceTotals(decimal globalDiscount)
        {
            decimal subtotal = cart.Sum(item => item.LineTotal);

            if (subtotal <= 0)
            {
                lblTotal.Text = "0.00";
                lblTax.Text = "0.00";
                lblNetTotal.Text = "0.00";
                return;
            }

            decimal totalTax = 0;
            decimal totalNetAfterDiscount = 0;

            foreach (var item in cart)
            {
                decimal lineTotal = item.Quantity * item.UnitPrice;
                decimal lineShareOfDiscount = (lineTotal / subtotal) * globalDiscount;
                decimal lineNet = lineTotal - lineShareOfDiscount;
                totalNetAfterDiscount += lineNet;

                decimal lineTax = lineNet * 0.15m;
                totalTax += lineTax;
            }

            decimal grandTotal = totalNetAfterDiscount + totalTax;

            lblTotal.Text = subtotal.ToString("N2");
            lblTax.Text = totalTax.ToString("N2");
            lblNetTotal.Text = grandTotal.ToString("N2");
        }

        private void refresh()
        {
            var l = clsProducts_BLL.GetAllProducts();
            if (l.IsFailure)
                CMsgB.Show("", l.Error, false);

            products = l.Value;
            suggestion = products.Select(p => new SuggestionItem { Title = p.ProductName, SubTitle = p.Barcode, Tag = p }).ToList();
            dgvCart.Grid.DataSource = cart;
        }

        private void Cell_KeyPress(object sender, KeyPressEventArgs e)
        {
            string colName = dgvCart.Grid.Columns[dgvCart.Grid.CurrentCell.ColumnIndex].Name;

            if (char.IsControl(e.KeyChar)) return;

            bool isInvalid = false;
            string txtEror = "يجب ادخال ارقام فقط.";
            if (colName == "Quantity" && !char.IsDigit(e.KeyChar))
            {
                isInvalid = true;
            }
            else if (colName == "UnitPrice")
            {
                TextBox txt = sender as TextBox;
                if ((e.KeyChar == '.' && txt.Text.Contains(".")))
                {
                    isInvalid = true;
                    txtEror = "لا يمكن وضع اكثر من فاصله.";
                }
                if ((!char.IsDigit(e.KeyChar) && e.KeyChar != '.'))
                {
                    isInvalid = true;
                }
            }

            if (isInvalid)
            {
                e.Handled = true;

                if (sender is Control ctrl)
                {
                    toolTip1.Show(txtEror, ctrl, 0, -30, 1500);
                }
            }
        }

        private void ApplyColumnOrder(DataGridView g, params string[] orderedNames)
        {
            int index = 0;
            foreach (string name in orderedNames)
            {
                if (g.Columns.Contains(name) && g.Columns[name].Visible)
                    g.Columns[name].DisplayIndex = index++;
            }
        }
        #endregion


    }
}
