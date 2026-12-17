namespace Acc_Trede_winForms.Cashier
{
    partial class ucCashier
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucCashier));
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.pCarts = new Acc_Trede_winForms.Models.cPanel.cPanel();
            this.btnAddHangingCart = new Acc_Trede_winForms.Models.CButton.CBtn();
            this.txtCartName = new Acc_Trede_winForms.Models.CTextBox();
            this.dgvCarts = new Acc_Trede_winForms.Models.CDGV.CDGV();
            this.btnX = new Acc_Trede_winForms.Models.CButton.CBtn();
            this.lblTitel = new System.Windows.Forms.Label();
            this.btnReturnCart = new Acc_Trede_winForms.Models.CButton.CBtn();
            this.dgvCart = new Acc_Trede_winForms.Models.CDGV.CDGV();
            this.pDetails = new Acc_Trede_winForms.Models.cPanel.cPanel();
            this.btnAddCustomer = new Acc_Trede_winForms.Models.CButton.CBtn();
            this.cmbClient = new Acc_Trede_winForms.Models.CComboBox();
            this.btnAddInvoice = new Acc_Trede_winForms.Models.CButton.CBtn();
            this.txtDiscount = new Acc_Trede_winForms.Models.CTextBox();
            this.lblNetTotassl = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblTax = new System.Windows.Forms.Label();
            this.lblNetTotal = new System.Windows.Forms.Label();
            this.pTop = new Acc_Trede_winForms.Models.cPanel.cPanel();
            this.txtSearch = new Acc_Trede_winForms.Models.cSuggestTextBox.CTxtSuggest();
            this.btnReturn = new Acc_Trede_winForms.Models.CButton.CBtn();
            this.btnAdd = new Acc_Trede_winForms.Models.CButton.CBtn();
            this.toolTip1 = new Acc_Trede_winForms.Models.CToolTip.CToolTip();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.pCarts.SuspendLayout();
            this.pDetails.SuspendLayout();
            this.pTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            this.errorProvider1.Icon = ((System.Drawing.Icon)(resources.GetObject("errorProvider1.Icon")));
            this.errorProvider1.RightToLeft = true;
            // 
            // pCarts
            // 
            this.pCarts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(46)))));
            this.pCarts.Controls.Add(this.btnAddHangingCart);
            this.pCarts.Controls.Add(this.txtCartName);
            this.pCarts.Controls.Add(this.dgvCarts);
            this.pCarts.Controls.Add(this.btnX);
            this.pCarts.Controls.Add(this.lblTitel);
            this.pCarts.Controls.Add(this.btnReturnCart);
            this.pCarts.IstBackgroundDisabled = false;
            this.pCarts.Location = new System.Drawing.Point(342, 30);
            this.pCarts.Margin = new System.Windows.Forms.Padding(4);
            this.pCarts.MaximumSize = new System.Drawing.Size(429, 473);
            this.pCarts.MinimumSize = new System.Drawing.Size(429, 203);
            this.pCarts.Name = "pCarts";
            this.pCarts.Size = new System.Drawing.Size(429, 203);
            this.pCarts.TabIndex = 6;
            this.pCarts.Visible = false;
            // 
            // btnAddHangingCart
            // 
            this.btnAddHangingCart.BackColor = System.Drawing.Color.Transparent;
            this.btnAddHangingCart.BackgroundColor = System.Drawing.Color.Transparent;
            this.btnAddHangingCart.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.btnAddHangingCart.BorderRadius = 10;
            this.btnAddHangingCart.BorderSize = 2;
            this.btnAddHangingCart.FlatAppearance.BorderSize = 0;
            this.btnAddHangingCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddHangingCart.FocusBorderSize = 1;
            this.btnAddHangingCart.FocusColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.btnAddHangingCart.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnAddHangingCart.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.btnAddHangingCart.Icon = global::Acc_Trede_winForms.Properties.Resources.add_cart;
            this.btnAddHangingCart.IconAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAddHangingCart.IconSize = new System.Drawing.Size(30, 30);
            this.btnAddHangingCart.Location = new System.Drawing.Point(114, 141);
            this.btnAddHangingCart.Margin = new System.Windows.Forms.Padding(4);
            this.btnAddHangingCart.Name = "btnAddHangingCart";
            this.btnAddHangingCart.OnHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(129)))), ((int)(((byte)(240)))));
            this.btnAddHangingCart.SelectedBorderSide = Acc_Trede_winForms.Models.CButton.CBtn.BorderSide.All;
            this.btnAddHangingCart.ShowFocusBorder = true;
            this.btnAddHangingCart.Size = new System.Drawing.Size(200, 49);
            this.btnAddHangingCart.TabIndex = 8;
            this.btnAddHangingCart.Text = "    تعليق السلة";
            this.btnAddHangingCart.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.btnAddHangingCart.UseVisualStyleBackColor = false;
            // 
            // txtCartName
            // 
            this.txtCartName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(46)))));
            this.txtCartName.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.txtCartName.BorderFocusColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.txtCartName.BorderRadius = 10;
            this.txtCartName.BorderSize = 2;
            this.txtCartName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtCartName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.txtCartName.IconSize = new System.Drawing.Size(20, 20);
            this.txtCartName.LeftIcon = null;
            this.txtCartName.Location = new System.Drawing.Point(48, 83);
            this.txtCartName.Margin = new System.Windows.Forms.Padding(5);
            this.txtCartName.MaxLength = 32767;
            this.txtCartName.Multiline = false;
            this.txtCartName.Name = "txtCartName";
            this.txtCartName.Padding = new System.Windows.Forms.Padding(13, 9, 48, 9);
            this.txtCartName.PasswordChar = false;
            this.txtCartName.PlaceholderColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtCartName.PlaceholderText = "  اسم السلة";
            this.txtCartName.ReadOnly = false;
            this.txtCartName.RightIcon = null;
            this.txtCartName.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtCartName.SelectAllOnFocus = false;
            this.txtCartName.SelectedText = "";
            this.txtCartName.SelectionLength = 0;
            this.txtCartName.SelectionStart = 0;
            this.txtCartName.Size = new System.Drawing.Size(333, 38);
            this.txtCartName.TabIndex = 7;
            this.txtCartName.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtCartName.UnderlinedStyle = true;
            // 
            // dgvCarts
            // 
            this.dgvCarts.AllowHeaderSort = true;
            this.dgvCarts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(24)))), ((int)(((byte)(36)))));
            this.dgvCarts.Location = new System.Drawing.Point(44, 83);
            this.dgvCarts.Name = "dgvCarts";
            this.dgvCarts.Size = new System.Drawing.Size(344, 271);
            this.dgvCarts.TabIndex = 6;
            // 
            // btnX
            // 
            this.btnX.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnX.BackColor = System.Drawing.Color.Transparent;
            this.btnX.BackgroundColor = System.Drawing.Color.Transparent;
            this.btnX.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.btnX.BorderRadius = 3;
            this.btnX.BorderSize = 0;
            this.btnX.FlatAppearance.BorderSize = 0;
            this.btnX.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnX.FocusBorderSize = 1;
            this.btnX.FocusColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.btnX.ForeColor = System.Drawing.Color.White;
            this.btnX.Icon = global::Acc_Trede_winForms.Properties.Resources.Close;
            this.btnX.IconAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnX.IconSize = new System.Drawing.Size(15, 15);
            this.btnX.Location = new System.Drawing.Point(389, 7);
            this.btnX.Margin = new System.Windows.Forms.Padding(4);
            this.btnX.Name = "btnX";
            this.btnX.OnHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(129)))), ((int)(((byte)(240)))));
            this.btnX.SelectedBorderSide = Acc_Trede_winForms.Models.CButton.CBtn.BorderSide.All;
            this.btnX.ShowFocusBorder = true;
            this.btnX.Size = new System.Drawing.Size(32, 23);
            this.btnX.TabIndex = 5;
            this.btnX.TextColor = System.Drawing.Color.White;
            this.btnX.UseVisualStyleBackColor = false;
            // 
            // lblTitel
            // 
            this.lblTitel.AutoSize = true;
            this.lblTitel.BackColor = System.Drawing.Color.Transparent;
            this.lblTitel.Font = new System.Drawing.Font("Simplified Arabic", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.lblTitel.Location = new System.Drawing.Point(135, 30);
            this.lblTitel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitel.Name = "lblTitel";
            this.lblTitel.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblTitel.Size = new System.Drawing.Size(158, 45);
            this.lblTitel.TabIndex = 0;
            this.lblTitel.Text = "السلات المعلقة ";
            // 
            // btnReturnCart
            // 
            this.btnReturnCart.BackColor = System.Drawing.Color.Transparent;
            this.btnReturnCart.BackgroundColor = System.Drawing.Color.Transparent;
            this.btnReturnCart.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.btnReturnCart.BorderRadius = 10;
            this.btnReturnCart.BorderSize = 2;
            this.btnReturnCart.FlatAppearance.BorderSize = 0;
            this.btnReturnCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReturnCart.FocusBorderSize = 1;
            this.btnReturnCart.FocusColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.btnReturnCart.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnReturnCart.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.btnReturnCart.Icon = global::Acc_Trede_winForms.Properties.Resources.return_cart;
            this.btnReturnCart.IconAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReturnCart.IconSize = new System.Drawing.Size(30, 30);
            this.btnReturnCart.Location = new System.Drawing.Point(114, 377);
            this.btnReturnCart.Margin = new System.Windows.Forms.Padding(4);
            this.btnReturnCart.Name = "btnReturnCart";
            this.btnReturnCart.OnHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(129)))), ((int)(((byte)(240)))));
            this.btnReturnCart.SelectedBorderSide = Acc_Trede_winForms.Models.CButton.CBtn.BorderSide.All;
            this.btnReturnCart.ShowFocusBorder = true;
            this.btnReturnCart.Size = new System.Drawing.Size(200, 49);
            this.btnReturnCart.TabIndex = 4;
            this.btnReturnCart.Text = "     إرجاع  سلة";
            this.btnReturnCart.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.btnReturnCart.UseVisualStyleBackColor = false;
            // 
            // dgvCart
            // 
            this.dgvCart.AllowHeaderSort = true;
            this.dgvCart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(24)))), ((int)(((byte)(36)))));
            this.dgvCart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCart.Location = new System.Drawing.Point(267, 62);
            this.dgvCart.Margin = new System.Windows.Forms.Padding(4);
            this.dgvCart.Name = "dgvCart";
            this.dgvCart.Size = new System.Drawing.Size(800, 464);
            this.dgvCart.TabIndex = 2;
            // 
            // pDetails
            // 
            this.pDetails.Controls.Add(this.btnAddCustomer);
            this.pDetails.Controls.Add(this.cmbClient);
            this.pDetails.Controls.Add(this.btnAddInvoice);
            this.pDetails.Controls.Add(this.txtDiscount);
            this.pDetails.Controls.Add(this.lblNetTotassl);
            this.pDetails.Controls.Add(this.label5);
            this.pDetails.Controls.Add(this.label2);
            this.pDetails.Controls.Add(this.lblTotal);
            this.pDetails.Controls.Add(this.label1);
            this.pDetails.Controls.Add(this.lblTax);
            this.pDetails.Controls.Add(this.lblNetTotal);
            this.pDetails.Dock = System.Windows.Forms.DockStyle.Left;
            this.pDetails.IstBackgroundDisabled = false;
            this.pDetails.Location = new System.Drawing.Point(0, 62);
            this.pDetails.Margin = new System.Windows.Forms.Padding(4);
            this.pDetails.Name = "pDetails";
            this.pDetails.Size = new System.Drawing.Size(267, 464);
            this.pDetails.TabIndex = 3;
            // 
            // btnAddCustomer
            // 
            this.btnAddCustomer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddCustomer.BackColor = System.Drawing.Color.Transparent;
            this.btnAddCustomer.BackgroundColor = System.Drawing.Color.Transparent;
            this.btnAddCustomer.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.btnAddCustomer.BorderRadius = 3;
            this.btnAddCustomer.BorderSize = 0;
            this.btnAddCustomer.FlatAppearance.BorderSize = 0;
            this.btnAddCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddCustomer.FocusBorderSize = 1;
            this.btnAddCustomer.FocusColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.btnAddCustomer.ForeColor = System.Drawing.Color.White;
            this.btnAddCustomer.Icon = global::Acc_Trede_winForms.Properties.Resources.Add;
            this.btnAddCustomer.IconAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnAddCustomer.IconSize = new System.Drawing.Size(30, 30);
            this.btnAddCustomer.Location = new System.Drawing.Point(217, 26);
            this.btnAddCustomer.Margin = new System.Windows.Forms.Padding(4);
            this.btnAddCustomer.Name = "btnAddCustomer";
            this.btnAddCustomer.OnHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(129)))), ((int)(((byte)(240)))));
            this.btnAddCustomer.SelectedBorderSide = Acc_Trede_winForms.Models.CButton.CBtn.BorderSide.All;
            this.btnAddCustomer.ShowFocusBorder = true;
            this.btnAddCustomer.Size = new System.Drawing.Size(46, 49);
            this.btnAddCustomer.TabIndex = 8;
            this.btnAddCustomer.TextColor = System.Drawing.Color.White;
            this.btnAddCustomer.UseVisualStyleBackColor = false;
            // 
            // cmbClient
            // 
            this.cmbClient.ArrowColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.cmbClient.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(48)))));
            this.cmbClient.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.cmbClient.BorderFocusColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.cmbClient.BorderRadius = 8;
            this.cmbClient.BorderSize = 1;
            this.cmbClient.DisplayMember = "";
            this.cmbClient.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbClient.ForeColor = System.Drawing.Color.Gainsboro;
            this.cmbClient.ItemHeight = 44;
            this.cmbClient.ListAlternateColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(42)))));
            this.cmbClient.ListBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(24)))), ((int)(((byte)(36)))));
            this.cmbClient.ListSelectionColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.cmbClient.Location = new System.Drawing.Point(3, 34);
            this.cmbClient.MaxDropDownItems = 6;
            this.cmbClient.Name = "cmbClient";
            this.cmbClient.PlaceholderText = "أختيار عميل";
            this.cmbClient.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbClient.ShowSubInText = true;
            this.cmbClient.Size = new System.Drawing.Size(215, 36);
            this.cmbClient.SubDisplayMember = "";
            this.cmbClient.TabIndex = 7;
            this.cmbClient.ValueMember = "";
            // 
            // btnAddInvoice
            // 
            this.btnAddInvoice.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnAddInvoice.BackColor = System.Drawing.Color.Transparent;
            this.btnAddInvoice.BackgroundColor = System.Drawing.Color.Transparent;
            this.btnAddInvoice.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.btnAddInvoice.BorderRadius = 10;
            this.btnAddInvoice.BorderSize = 2;
            this.btnAddInvoice.FlatAppearance.BorderSize = 0;
            this.btnAddInvoice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddInvoice.FocusBorderSize = 1;
            this.btnAddInvoice.FocusColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.btnAddInvoice.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnAddInvoice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.btnAddInvoice.Icon = null;
            this.btnAddInvoice.IconAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAddInvoice.IconSize = new System.Drawing.Size(20, 20);
            this.btnAddInvoice.Location = new System.Drawing.Point(27, 380);
            this.btnAddInvoice.Margin = new System.Windows.Forms.Padding(4);
            this.btnAddInvoice.Name = "btnAddInvoice";
            this.btnAddInvoice.OnHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(129)))), ((int)(((byte)(240)))));
            this.btnAddInvoice.SelectedBorderSide = Acc_Trede_winForms.Models.CButton.CBtn.BorderSide.All;
            this.btnAddInvoice.ShowFocusBorder = true;
            this.btnAddInvoice.Size = new System.Drawing.Size(221, 49);
            this.btnAddInvoice.TabIndex = 5;
            this.btnAddInvoice.Text = "طباعة";
            this.btnAddInvoice.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.btnAddInvoice.UseVisualStyleBackColor = false;
            // 
            // txtDiscount
            // 
            this.txtDiscount.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.txtDiscount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(46)))));
            this.txtDiscount.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.txtDiscount.BorderFocusColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.txtDiscount.BorderRadius = 10;
            this.txtDiscount.BorderSize = 2;
            this.txtDiscount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtDiscount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.txtDiscount.IconSize = new System.Drawing.Size(25, 25);
            this.txtDiscount.LeftIcon = null;
            this.txtDiscount.Location = new System.Drawing.Point(49, 254);
            this.txtDiscount.Margin = new System.Windows.Forms.Padding(5);
            this.txtDiscount.MaxLength = 32767;
            this.txtDiscount.Multiline = false;
            this.txtDiscount.Name = "txtDiscount";
            this.txtDiscount.Padding = new System.Windows.Forms.Padding(13, 9, 55, 9);
            this.txtDiscount.PasswordChar = false;
            this.txtDiscount.PlaceholderColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtDiscount.PlaceholderText = "0.00";
            this.txtDiscount.ReadOnly = false;
            this.txtDiscount.RightIcon = null;
            this.txtDiscount.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtDiscount.SelectAllOnFocus = false;
            this.txtDiscount.SelectedText = "";
            this.txtDiscount.SelectionLength = 0;
            this.txtDiscount.SelectionStart = 0;
            this.txtDiscount.Size = new System.Drawing.Size(112, 38);
            this.txtDiscount.TabIndex = 1;
            this.txtDiscount.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtDiscount.UnderlinedStyle = true;
            // 
            // lblNetTotassl
            // 
            this.lblNetTotassl.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.lblNetTotassl.AutoSize = true;
            this.lblNetTotassl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNetTotassl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.lblNetTotassl.Location = new System.Drawing.Point(176, 323);
            this.lblNetTotassl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNetTotassl.Name = "lblNetTotassl";
            this.lblNetTotassl.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblNetTotassl.Size = new System.Drawing.Size(70, 25);
            this.lblNetTotassl.TabIndex = 0;
            this.lblNetTotassl.Text = "الصافي :";
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.label5.Location = new System.Drawing.Point(177, 220);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label5.Size = new System.Drawing.Size(78, 25);
            this.label5.TabIndex = 0;
            this.label5.Text = "الإجمالي :";
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.label2.Location = new System.Drawing.Point(176, 297);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label2.Size = new System.Drawing.Size(76, 25);
            this.label2.TabIndex = 0;
            this.label2.Text = "الضريبة :";
            // 
            // lblTotal
            // 
            this.lblTotal.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.lblTotal.Location = new System.Drawing.Point(71, 220);
            this.lblTotal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(50, 25);
            this.lblTotal.TabIndex = 0;
            this.lblTotal.Text = "0.00";
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.label1.Location = new System.Drawing.Point(177, 267);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label1.Size = new System.Drawing.Size(66, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "الخصم :";
            // 
            // lblTax
            // 
            this.lblTax.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.lblTax.AutoSize = true;
            this.lblTax.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTax.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.lblTax.Location = new System.Drawing.Point(71, 299);
            this.lblTax.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTax.Name = "lblTax";
            this.lblTax.Size = new System.Drawing.Size(50, 25);
            this.lblTax.TabIndex = 0;
            this.lblTax.Text = "0.00";
            // 
            // lblNetTotal
            // 
            this.lblNetTotal.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.lblNetTotal.AutoSize = true;
            this.lblNetTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNetTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.lblNetTotal.Location = new System.Drawing.Point(71, 323);
            this.lblNetTotal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNetTotal.Name = "lblNetTotal";
            this.lblNetTotal.Size = new System.Drawing.Size(50, 25);
            this.lblNetTotal.TabIndex = 0;
            this.lblNetTotal.Text = "0.00";
            // 
            // pTop
            // 
            this.pTop.Controls.Add(this.txtSearch);
            this.pTop.Controls.Add(this.btnReturn);
            this.pTop.Controls.Add(this.btnAdd);
            this.pTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pTop.IstBackgroundDisabled = false;
            this.pTop.Location = new System.Drawing.Point(0, 0);
            this.pTop.Margin = new System.Windows.Forms.Padding(4);
            this.pTop.Name = "pTop";
            this.pTop.Size = new System.Drawing.Size(1067, 62);
            this.pTop.TabIndex = 0;
            // 
            // txtSearch
            // 
            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearch.BackColor = System.Drawing.Color.Transparent;
            this.txtSearch.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.txtSearch.BorderFocusColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.txtSearch.BorderRadius = 10;
            this.txtSearch.BorderSize = 2;
            this.txtSearch.DropDownWidth = 0;
            this.txtSearch.FilterFunc = null;
            this.txtSearch.IconSize = new System.Drawing.Size(20, 20);
            this.txtSearch.ItemBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(46)))));
            this.txtSearch.ItemColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(46)))));
            this.txtSearch.ItemHeight = 42;
            this.txtSearch.ItemHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(129)))), ((int)(((byte)(240)))));
            this.txtSearch.ItemRadius = 0;
            this.txtSearch.ItemSubTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(101)))), ((int)(((byte)(255)))));
            this.txtSearch.ItemTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.txtSearch.LeftIcon = null;
            this.txtSearch.Location = new System.Drawing.Point(536, 15);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(4);
            this.txtSearch.MaxVisibleItems = 6;
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PanelBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(46)))));
            this.txtSearch.PanelBorderColor = System.Drawing.Color.MediumSlateBlue;
            this.txtSearch.PlaceholderColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtSearch.PlaceholderText = "بحث...";
            this.txtSearch.RightIcon = null;
            this.txtSearch.Size = new System.Drawing.Size(333, 38);
            this.txtSearch.TabIndex = 3;
            this.txtSearch.TxtBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(46)))));
            this.txtSearch.UnderlinedStyle = true;
            // 
            // btnReturn
            // 
            this.btnReturn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnReturn.BackColor = System.Drawing.Color.Transparent;
            this.btnReturn.BackgroundColor = System.Drawing.Color.Transparent;
            this.btnReturn.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.btnReturn.BorderRadius = 3;
            this.btnReturn.BorderSize = 0;
            this.btnReturn.FlatAppearance.BorderSize = 0;
            this.btnReturn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReturn.FocusBorderSize = 1;
            this.btnReturn.FocusColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.btnReturn.ForeColor = System.Drawing.Color.White;
            this.btnReturn.Icon = global::Acc_Trede_winForms.Properties.Resources.return_cart;
            this.btnReturn.IconAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnReturn.IconSize = new System.Drawing.Size(30, 30);
            this.btnReturn.Location = new System.Drawing.Point(907, 4);
            this.btnReturn.Margin = new System.Windows.Forms.Padding(4);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.OnHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(129)))), ((int)(((byte)(240)))));
            this.btnReturn.SelectedBorderSide = Acc_Trede_winForms.Models.CButton.CBtn.BorderSide.All;
            this.btnReturn.ShowFocusBorder = true;
            this.btnReturn.Size = new System.Drawing.Size(71, 49);
            this.btnReturn.TabIndex = 4;
            this.btnReturn.TextColor = System.Drawing.Color.White;
            this.btnReturn.UseVisualStyleBackColor = false;
            // 
            // btnAdd
            // 
            this.btnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAdd.BackColor = System.Drawing.Color.Transparent;
            this.btnAdd.BackgroundColor = System.Drawing.Color.Transparent;
            this.btnAdd.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.btnAdd.BorderRadius = 3;
            this.btnAdd.BorderSize = 0;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.FocusBorderSize = 1;
            this.btnAdd.FocusColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Icon = global::Acc_Trede_winForms.Properties.Resources.add_cart;
            this.btnAdd.IconAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnAdd.IconSize = new System.Drawing.Size(30, 30);
            this.btnAdd.Location = new System.Drawing.Point(985, 5);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(4);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.OnHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(129)))), ((int)(((byte)(240)))));
            this.btnAdd.SelectedBorderSide = Acc_Trede_winForms.Models.CButton.CBtn.BorderSide.All;
            this.btnAdd.ShowFocusBorder = true;
            this.btnAdd.Size = new System.Drawing.Size(71, 49);
            this.btnAdd.TabIndex = 4;
            this.btnAdd.TextColor = System.Drawing.Color.White;
            this.btnAdd.UseVisualStyleBackColor = false;
            // 
            // toolTip1
            // 
            this.toolTip1.AutoRightToLeft = true;
            this.toolTip1.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(46)))));
            this.toolTip1.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.toolTip1.BorderRadius = 2;
            this.toolTip1.BorderSize = 1;
            this.toolTip1.ContentPadding = new System.Windows.Forms.Padding(10, 6, 10, 6);
            this.toolTip1.DefaultIcon = global::Acc_Trede_winForms.Properties.Resources.cercle_wrning;
            this.toolTip1.IconAlignment = Acc_Trede_winForms.Models.CToolTip.ToolTipIconAlign.Right;
            this.toolTip1.IconSize = new System.Drawing.Size(16, 16);
            this.toolTip1.IconTextSpacing = 6;
            this.toolTip1.OwnerDraw = true;
            this.toolTip1.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.toolTip1.TooltipFont = new System.Drawing.Font("Segoe UI", 9F);
            // 
            // ucCashier
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(46)))));
            this.Controls.Add(this.pCarts);
            this.Controls.Add(this.dgvCart);
            this.Controls.Add(this.pDetails);
            this.Controls.Add(this.pTop);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "ucCashier";
            this.Size = new System.Drawing.Size(1067, 526);
            this.Load += new System.EventHandler(this.ucCashier_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.pCarts.ResumeLayout(false);
            this.pCarts.PerformLayout();
            this.pDetails.ResumeLayout(false);
            this.pDetails.PerformLayout();
            this.pTop.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Models.cPanel.cPanel pTop;
        private Models.CDGV.CDGV dgvCart;
        private Models.CButton.CBtn btnReturn;
        private Models.CButton.CBtn btnAdd;
        private Models.cSuggestTextBox.CTxtSuggest txtSearch;
        private Models.cPanel.cPanel pDetails;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private Models.CToolTip.CToolTip toolTip1;
        private System.Windows.Forms.Label lblNetTotal;
        private System.Windows.Forms.Label lblTax;
        private Models.CTextBox txtDiscount;
        private System.Windows.Forms.Label lblNetTotassl;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblTotal;
        private Models.CButton.CBtn btnAddInvoice;
        private Models.cPanel.cPanel pCarts;
        private Models.CButton.CBtn btnX;
        private System.Windows.Forms.Label lblTitel;
        private Models.CButton.CBtn btnReturnCart;
        private Models.CDGV.CDGV dgvCarts;
        private Models.CTextBox txtCartName;
        private Models.CButton.CBtn btnAddHangingCart;
        private Models.CComboBox cmbClient;
        private Models.CButton.CBtn btnAddCustomer;
    }
}
