namespace Acc_Trede_winForms.Entities
{
    partial class ucSuppliers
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
            this.cPanel1 = new Acc_Trede_winForms.Models.cPanel.cPanel();
            this.pAdd = new Acc_Trede_winForms.Models.cPanel.cPanel();
            this.btnX = new Acc_Trede_winForms.Models.CButton.CBtn();
            this.lblTitel = new System.Windows.Forms.Label();
            this.cbActive = new Acc_Trede_winForms.Models.CCB();
            this.btnAddSuppliers = new Acc_Trede_winForms.Models.CButton.CBtn();
            this.dgvSuppliers = new Acc_Trede_winForms.Models.CDGV.CDGV();
            this.pBottom = new System.Windows.Forms.Panel();
            this.lblRecords = new System.Windows.Forms.Label();
            this.pTop = new System.Windows.Forms.Panel();
            this.cToggleSwitch1 = new Acc_Trede_winForms.Models.cToggleSwitch.cToggleSwitch();
            this.btnRefresh = new Acc_Trede_winForms.Models.CButton.CBtn();
            this.btnAdd = new Acc_Trede_winForms.Models.CButton.CBtn();
            this.txtSearch = new Acc_Trede_winForms.Models.CTextBox();
            this.txtSupplierName = new Acc_Trede_winForms.Models.CTextBox();
            this.txtPhone = new Acc_Trede_winForms.Models.CTextBox();
            this.txtTaxNo = new Acc_Trede_winForms.Models.CTextBox();
            this.txtCompanyName = new Acc_Trede_winForms.Models.CTextBox();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.cPanel1.SuspendLayout();
            this.pAdd.SuspendLayout();
            this.pBottom.SuspendLayout();
            this.pTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // cPanel1
            // 
            this.cPanel1.BackColor = System.Drawing.Color.Transparent;
            this.cPanel1.Controls.Add(this.pAdd);
            this.cPanel1.Controls.Add(this.dgvSuppliers);
            this.cPanel1.Controls.Add(this.pBottom);
            this.cPanel1.Controls.Add(this.pTop);
            this.cPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cPanel1.IstBackgroundDisabled = false;
            this.cPanel1.Location = new System.Drawing.Point(0, 0);
            this.cPanel1.Margin = new System.Windows.Forms.Padding(4);
            this.cPanel1.Name = "cPanel1";
            this.cPanel1.Size = new System.Drawing.Size(1052, 629);
            this.cPanel1.TabIndex = 7;
            // 
            // pAdd
            // 
            this.pAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(46)))));
            this.pAdd.Controls.Add(this.btnX);
            this.pAdd.Controls.Add(this.lblTitel);
            this.pAdd.Controls.Add(this.cbActive);
            this.pAdd.Controls.Add(this.txtPhone);
            this.pAdd.Controls.Add(this.btnAddSuppliers);
            this.pAdd.Controls.Add(this.txtTaxNo);
            this.pAdd.Controls.Add(this.txtCompanyName);
            this.pAdd.Controls.Add(this.txtSupplierName);
            this.pAdd.IstBackgroundDisabled = false;
            this.pAdd.Location = new System.Drawing.Point(299, 90);
            this.pAdd.Margin = new System.Windows.Forms.Padding(4);
            this.pAdd.Name = "pAdd";
            this.pAdd.Size = new System.Drawing.Size(429, 473);
            this.pAdd.TabIndex = 5;
            this.pAdd.Visible = false;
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
            this.btnX.TabIndex = 6;
            this.btnX.TextColor = System.Drawing.Color.White;
            this.btnX.UseVisualStyleBackColor = false;
            // 
            // lblTitel
            // 
            this.lblTitel.AutoSize = true;
            this.lblTitel.BackColor = System.Drawing.Color.Transparent;
            this.lblTitel.Font = new System.Drawing.Font("Simplified Arabic", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.lblTitel.Location = new System.Drawing.Point(149, 48);
            this.lblTitel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitel.Name = "lblTitel";
            this.lblTitel.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblTitel.Size = new System.Drawing.Size(121, 45);
            this.lblTitel.TabIndex = 0;
            this.lblTitel.Text = "أضافة مورد";
            // 
            // cbActive
            // 
            this.cbActive.BoxBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(46)))));
            this.cbActive.BoxSize = 18;
            this.cbActive.CheckedColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.cbActive.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbActive.FocusBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.cbActive.FocusBorderRadius = 6;
            this.cbActive.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.cbActive.ForeColor = System.Drawing.Color.White;
            this.cbActive.Location = new System.Drawing.Point(233, 340);
            this.cbActive.Margin = new System.Windows.Forms.Padding(4);
            this.cbActive.MinimumSize = new System.Drawing.Size(37, 30);
            this.cbActive.Name = "cbActive";
            this.cbActive.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cbActive.Size = new System.Drawing.Size(148, 30);
            this.cbActive.TabIndex = 4;
            this.cbActive.Text = "تنشيط المورد ";
            this.cbActive.UncheckedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.cbActive.UseVisualStyleBackColor = true;
            this.cbActive.Visible = false;
            // 
            // btnAddSuppliers
            // 
            this.btnAddSuppliers.BackColor = System.Drawing.Color.Transparent;
            this.btnAddSuppliers.BackgroundColor = System.Drawing.Color.Transparent;
            this.btnAddSuppliers.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.btnAddSuppliers.BorderRadius = 10;
            this.btnAddSuppliers.BorderSize = 2;
            this.btnAddSuppliers.FlatAppearance.BorderSize = 0;
            this.btnAddSuppliers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddSuppliers.FocusBorderSize = 1;
            this.btnAddSuppliers.FocusColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.btnAddSuppliers.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnAddSuppliers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.btnAddSuppliers.Icon = global::Acc_Trede_winForms.Properties.Resources.Add;
            this.btnAddSuppliers.IconAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAddSuppliers.IconSize = new System.Drawing.Size(20, 20);
            this.btnAddSuppliers.Location = new System.Drawing.Point(115, 377);
            this.btnAddSuppliers.Margin = new System.Windows.Forms.Padding(4);
            this.btnAddSuppliers.Name = "btnAddSuppliers";
            this.btnAddSuppliers.OnHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(129)))), ((int)(((byte)(240)))));
            this.btnAddSuppliers.SelectedBorderSide = Acc_Trede_winForms.Models.CButton.CBtn.BorderSide.All;
            this.btnAddSuppliers.ShowFocusBorder = true;
            this.btnAddSuppliers.Size = new System.Drawing.Size(200, 49);
            this.btnAddSuppliers.TabIndex = 5;
            this.btnAddSuppliers.Text = "     أضافة المورد";
            this.btnAddSuppliers.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.btnAddSuppliers.UseVisualStyleBackColor = false;
            // 
            // dgvSuppliers
            // 
            this.dgvSuppliers.AllowHeaderSort = true;
            this.dgvSuppliers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(24)))), ((int)(((byte)(36)))));
            this.dgvSuppliers.Location = new System.Drawing.Point(185, 158);
            this.dgvSuppliers.Margin = new System.Windows.Forms.Padding(4);
            this.dgvSuppliers.Name = "dgvSuppliers";
            this.dgvSuppliers.Size = new System.Drawing.Size(200, 337);
            this.dgvSuppliers.TabIndex = 4;
            this.dgvSuppliers.TabStop = false;
            // 
            // pBottom
            // 
            this.pBottom.BackColor = System.Drawing.Color.Transparent;
            this.pBottom.Controls.Add(this.lblRecords);
            this.pBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pBottom.Location = new System.Drawing.Point(0, 595);
            this.pBottom.Margin = new System.Windows.Forms.Padding(4);
            this.pBottom.Name = "pBottom";
            this.pBottom.Size = new System.Drawing.Size(1052, 34);
            this.pBottom.TabIndex = 1;
            // 
            // lblRecords
            // 
            this.lblRecords.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblRecords.AutoSize = true;
            this.lblRecords.BackColor = System.Drawing.Color.Transparent;
            this.lblRecords.Font = new System.Drawing.Font("Simplified Arabic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecords.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.lblRecords.Location = new System.Drawing.Point(959, 0);
            this.lblRecords.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRecords.Name = "lblRecords";
            this.lblRecords.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblRecords.Size = new System.Drawing.Size(81, 34);
            this.lblRecords.TabIndex = 0;
            this.lblRecords.Text = "records";
            // 
            // pTop
            // 
            this.pTop.BackColor = System.Drawing.Color.Transparent;
            this.pTop.Controls.Add(this.cToggleSwitch1);
            this.pTop.Controls.Add(this.btnRefresh);
            this.pTop.Controls.Add(this.btnAdd);
            this.pTop.Controls.Add(this.txtSearch);
            this.pTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pTop.Location = new System.Drawing.Point(0, 0);
            this.pTop.Margin = new System.Windows.Forms.Padding(4);
            this.pTop.Name = "pTop";
            this.pTop.Size = new System.Drawing.Size(1052, 82);
            this.pTop.TabIndex = 2;
            // 
            // cToggleSwitch1
            // 
            this.cToggleSwitch1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cToggleSwitch1.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.cToggleSwitch1.BorderSize = 1;
            this.cToggleSwitch1.Checked = true;
            this.cToggleSwitch1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cToggleSwitch1.IconSize = new System.Drawing.Size(20, 20);
            this.cToggleSwitch1.InsideTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.cToggleSwitch1.InsideTextFont = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.cToggleSwitch1.InsideTextOff = "إظهار";
            this.cToggleSwitch1.InsideTextOn = "إخفاء";
            this.cToggleSwitch1.KnobColor = System.Drawing.Color.Transparent;
            this.cToggleSwitch1.LabelFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cToggleSwitch1.LabelForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.cToggleSwitch1.LabelPosition = Acc_Trede_winForms.Models.cToggleSwitch.TextPosition.Left;
            this.cToggleSwitch1.Location = new System.Drawing.Point(299, 16);
            this.cToggleSwitch1.Margin = new System.Windows.Forms.Padding(4);
            this.cToggleSwitch1.Name = "cToggleSwitch1";
            this.cToggleSwitch1.OffColor = System.Drawing.Color.Transparent;
            this.cToggleSwitch1.OffImage = global::Acc_Trede_winForms.Properties.Resources.eye_Show;
            this.cToggleSwitch1.OnColor = System.Drawing.Color.Transparent;
            this.cToggleSwitch1.OnImage = global::Acc_Trede_winForms.Properties.Resources.Hide;
            this.cToggleSwitch1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cToggleSwitch1.Size = new System.Drawing.Size(87, 50);
            this.cToggleSwitch1.Spacing = 0;
            this.cToggleSwitch1.TabIndex = 2;
            this.cToggleSwitch1.TitleTextOff = "";
            this.cToggleSwitch1.TitleTextOn = "";
            this.cToggleSwitch1.ToggleSwitchSize = new System.Drawing.Size(80, 32);
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.Transparent;
            this.btnRefresh.BackgroundColor = System.Drawing.Color.Transparent;
            this.btnRefresh.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.btnRefresh.BorderRadius = 3;
            this.btnRefresh.BorderSize = 0;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.FocusBorderSize = 1;
            this.btnRefresh.FocusColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Icon = global::Acc_Trede_winForms.Properties.Resources.Refresh;
            this.btnRefresh.IconAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnRefresh.IconSize = new System.Drawing.Size(30, 30);
            this.btnRefresh.Location = new System.Drawing.Point(16, 16);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(4);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.OnHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(129)))), ((int)(((byte)(240)))));
            this.btnRefresh.SelectedBorderSide = Acc_Trede_winForms.Models.CButton.CBtn.BorderSide.All;
            this.btnRefresh.ShowFocusBorder = true;
            this.btnRefresh.Size = new System.Drawing.Size(71, 49);
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.TextColor = System.Drawing.Color.White;
            this.btnRefresh.UseVisualStyleBackColor = false;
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
            this.btnAdd.Icon = global::Acc_Trede_winForms.Properties.Resources.Add;
            this.btnAdd.IconAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnAdd.IconSize = new System.Drawing.Size(30, 30);
            this.btnAdd.Location = new System.Drawing.Point(961, 15);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(4);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.OnHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(129)))), ((int)(((byte)(240)))));
            this.btnAdd.SelectedBorderSide = Acc_Trede_winForms.Models.CButton.CBtn.BorderSide.All;
            this.btnAdd.ShowFocusBorder = true;
            this.btnAdd.Size = new System.Drawing.Size(71, 49);
            this.btnAdd.TabIndex = 1;
            this.btnAdd.TextColor = System.Drawing.Color.White;
            this.btnAdd.UseVisualStyleBackColor = false;
            // 
            // txtSearch
            // 
            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(46)))));
            this.txtSearch.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.txtSearch.BorderFocusColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.txtSearch.BorderRadius = 10;
            this.txtSearch.BorderSize = 2;
            this.txtSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.txtSearch.IconSize = new System.Drawing.Size(25, 25);
            this.txtSearch.LeftIcon = null;
            this.txtSearch.Location = new System.Drawing.Point(395, 26);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(5);
            this.txtSearch.MaxLength = 32767;
            this.txtSearch.Multiline = false;
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Padding = new System.Windows.Forms.Padding(13, 9, 55, 9);
            this.txtSearch.PasswordChar = false;
            this.txtSearch.PlaceholderColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtSearch.PlaceholderText = "   بحث";
            this.txtSearch.ReadOnly = false;
            this.txtSearch.RightIcon = null;
            this.txtSearch.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtSearch.SelectAllOnFocus = false;
            this.txtSearch.SelectedText = "";
            this.txtSearch.SelectionLength = 0;
            this.txtSearch.SelectionStart = 0;
            this.txtSearch.Size = new System.Drawing.Size(333, 38);
            this.txtSearch.TabIndex = 0;
            this.txtSearch.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtSearch.UnderlinedStyle = true;
            // 
            // txtSupplierName
            // 
            this.txtSupplierName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(46)))));
            this.txtSupplierName.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.txtSupplierName.BorderFocusColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.txtSupplierName.BorderRadius = 10;
            this.txtSupplierName.BorderSize = 2;
            this.txtSupplierName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtSupplierName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.txtSupplierName.IconSize = new System.Drawing.Size(20, 20);
            this.txtSupplierName.LeftIcon = null;
            this.txtSupplierName.Location = new System.Drawing.Point(48, 131);
            this.txtSupplierName.Margin = new System.Windows.Forms.Padding(5);
            this.txtSupplierName.MaxLength = 32767;
            this.txtSupplierName.Multiline = false;
            this.txtSupplierName.Name = "txtSupplierName";
            this.txtSupplierName.Padding = new System.Windows.Forms.Padding(13, 9, 48, 9);
            this.txtSupplierName.PasswordChar = false;
            this.txtSupplierName.PlaceholderColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtSupplierName.PlaceholderText = "   اسم االمورد";
            this.txtSupplierName.ReadOnly = false;
            this.txtSupplierName.RightIcon = null;
            this.txtSupplierName.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtSupplierName.SelectAllOnFocus = false;
            this.txtSupplierName.SelectedText = "";
            this.txtSupplierName.SelectionLength = 0;
            this.txtSupplierName.SelectionStart = 0;
            this.txtSupplierName.Size = new System.Drawing.Size(333, 38);
            this.txtSupplierName.TabIndex = 0;
            this.txtSupplierName.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtSupplierName.UnderlinedStyle = true;
            // 
            // txtPhone
            // 
            this.txtPhone.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(46)))));
            this.txtPhone.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.txtPhone.BorderFocusColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.txtPhone.BorderRadius = 10;
            this.txtPhone.BorderSize = 2;
            this.txtPhone.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.txtPhone.IconSize = new System.Drawing.Size(20, 20);
            this.txtPhone.LeftIcon = null;
            this.txtPhone.Location = new System.Drawing.Point(48, 239);
            this.txtPhone.Margin = new System.Windows.Forms.Padding(5);
            this.txtPhone.MaxLength = 32767;
            this.txtPhone.Multiline = false;
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Padding = new System.Windows.Forms.Padding(13, 9, 48, 9);
            this.txtPhone.PasswordChar = false;
            this.txtPhone.PlaceholderColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtPhone.PlaceholderText = "   الهاتف";
            this.txtPhone.ReadOnly = false;
            this.txtPhone.RightIcon = null;
            this.txtPhone.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtPhone.SelectAllOnFocus = false;
            this.txtPhone.SelectedText = "";
            this.txtPhone.SelectionLength = 0;
            this.txtPhone.SelectionStart = 0;
            this.txtPhone.Size = new System.Drawing.Size(333, 38);
            this.txtPhone.TabIndex = 2;
            this.txtPhone.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtPhone.UnderlinedStyle = true;
            // 
            // txtTaxNo
            // 
            this.txtTaxNo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(46)))));
            this.txtTaxNo.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.txtTaxNo.BorderFocusColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.txtTaxNo.BorderRadius = 10;
            this.txtTaxNo.BorderSize = 2;
            this.txtTaxNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtTaxNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.txtTaxNo.IconSize = new System.Drawing.Size(22, 22);
            this.txtTaxNo.LeftIcon = null;
            this.txtTaxNo.Location = new System.Drawing.Point(48, 293);
            this.txtTaxNo.Margin = new System.Windows.Forms.Padding(5);
            this.txtTaxNo.MaxLength = 32767;
            this.txtTaxNo.Multiline = false;
            this.txtTaxNo.Name = "txtTaxNo";
            this.txtTaxNo.Padding = new System.Windows.Forms.Padding(13, 9, 51, 9);
            this.txtTaxNo.PasswordChar = false;
            this.txtTaxNo.PlaceholderColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtTaxNo.PlaceholderText = "   الرقم الضريبي";
            this.txtTaxNo.ReadOnly = false;
            this.txtTaxNo.RightIcon = null;
            this.txtTaxNo.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtTaxNo.SelectAllOnFocus = false;
            this.txtTaxNo.SelectedText = "";
            this.txtTaxNo.SelectionLength = 0;
            this.txtTaxNo.SelectionStart = 0;
            this.txtTaxNo.Size = new System.Drawing.Size(333, 38);
            this.txtTaxNo.TabIndex = 3;
            this.txtTaxNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtTaxNo.UnderlinedStyle = true;
            // 
            // txtCompanyName
            // 
            this.txtCompanyName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(46)))));
            this.txtCompanyName.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.txtCompanyName.BorderFocusColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.txtCompanyName.BorderRadius = 10;
            this.txtCompanyName.BorderSize = 2;
            this.txtCompanyName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtCompanyName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
            this.txtCompanyName.IconSize = new System.Drawing.Size(20, 20);
            this.txtCompanyName.LeftIcon = null;
            this.txtCompanyName.Location = new System.Drawing.Point(48, 185);
            this.txtCompanyName.Margin = new System.Windows.Forms.Padding(5);
            this.txtCompanyName.MaxLength = 32767;
            this.txtCompanyName.Multiline = false;
            this.txtCompanyName.Name = "txtCompanyName";
            this.txtCompanyName.Padding = new System.Windows.Forms.Padding(13, 9, 48, 9);
            this.txtCompanyName.PasswordChar = false;
            this.txtCompanyName.PlaceholderColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtCompanyName.PlaceholderText = "   اسم الشركة";
            this.txtCompanyName.ReadOnly = false;
            this.txtCompanyName.RightIcon = null;
            this.txtCompanyName.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtCompanyName.SelectAllOnFocus = false;
            this.txtCompanyName.SelectedText = "";
            this.txtCompanyName.SelectionLength = 0;
            this.txtCompanyName.SelectionStart = 0;
            this.txtCompanyName.Size = new System.Drawing.Size(333, 38);
            this.txtCompanyName.TabIndex = 1;
            this.txtCompanyName.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtCompanyName.UnderlinedStyle = true;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // ucSuppliers
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.cPanel1);
            this.Name = "ucSuppliers";
            this.Size = new System.Drawing.Size(1052, 629);
            this.Load += new System.EventHandler(this.ucSuppliers_Load);
            this.cPanel1.ResumeLayout(false);
            this.pAdd.ResumeLayout(false);
            this.pAdd.PerformLayout();
            this.pBottom.ResumeLayout(false);
            this.pBottom.PerformLayout();
            this.pTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Models.cPanel.cPanel cPanel1;
        private Models.cPanel.cPanel pAdd;
        private Models.CButton.CBtn btnX;
        private System.Windows.Forms.Label lblTitel;
        private Models.CCB cbActive;
        private Models.CButton.CBtn btnAddSuppliers;
        private Models.CDGV.CDGV dgvSuppliers;
        private System.Windows.Forms.Panel pBottom;
        private System.Windows.Forms.Label lblRecords;
        private System.Windows.Forms.Panel pTop;
        private Models.cToggleSwitch.cToggleSwitch cToggleSwitch1;
        private Models.CButton.CBtn btnRefresh;
        private Models.CButton.CBtn btnAdd;
        private Models.CTextBox txtSearch;
        private Models.CTextBox txtSupplierName;
        private Models.CTextBox txtPhone;
        private Models.CTextBox txtTaxNo;
        private Models.CTextBox txtCompanyName;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}
