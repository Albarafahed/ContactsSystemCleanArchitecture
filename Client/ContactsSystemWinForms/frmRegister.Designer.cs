
using System.Drawing;

namespace ContactsSystemWinForms;

partial class frmRegister
{
    private System.ComponentModel.IContainer components = null;

    private Panel pnlHeader;
    private Label lblTitle;
    private Label lblSubtitle;

    private Panel pnlContent;

    private Label lblFirst;
    private Label lblLast;
    private Label lblEmail;
    private Label lblPhone;
    private Label lblAddress;
    private Label lblDob;
    private Label lblCountry;
    private Label lblPassword;
    private Label lblConfirm;

    private TextBox _txtFirst;
    private TextBox _txtLast;
    private TextBox _txtEmail;
    private TextBox _txtPhone;
    private TextBox _txtAddress;

    private DateTimePicker _dtpDob;
    private ComboBox _cbCountry;

    private TextBox _txtPassword;
    private TextBox _txtConfirm;

    private Panel pnlFooter;
    private Button _btnSave;
    private Button _btnCancel;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlHeader = new Panel();
        lblTitle = new Label();
        lblSubtitle = new Label();
        pnlContent = new Panel();
        lblFirst = new Label();
        _txtFirst = new TextBox();
        lblLast = new Label();
        _txtLast = new TextBox();
        lblEmail = new Label();
        _txtEmail = new TextBox();
        lblPhone = new Label();
        _txtPhone = new TextBox();
        lblAddress = new Label();
        _txtAddress = new TextBox();
        lblDob = new Label();
        _dtpDob = new DateTimePicker();
        lblCountry = new Label();
        _cbCountry = new ComboBox();
        lblPassword = new Label();
        _txtPassword = new TextBox();
        lblConfirm = new Label();
        _txtConfirm = new TextBox();
        pnlFooter = new Panel();
        _btnSave = new Button();
        _btnCancel = new Button();
        _lblError = new Label();
        pnlHeader.SuspendLayout();
        pnlContent.SuspendLayout();
        pnlFooter.SuspendLayout();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.White;
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(lblSubtitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Padding = new Padding(28, 16, 20, 10);
        pnlHeader.Size = new Size(522, 94);
        pnlHeader.TabIndex = 2;
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI Semibold", 19F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblTitle.Location = new Point(28, 13);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(265, 45);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Create New User";
        // 
        // lblSubtitle
        // 
        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = new Font("Segoe UI", 9F);
        lblSubtitle.ForeColor = Color.FromArgb(120, 130, 145);
        lblSubtitle.Location = new Point(31, 57);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(360, 20);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "Enter the information below to create a new account.";
        // 
        // pnlContent
        // 
        pnlContent.BackColor = Color.White;
        pnlContent.Controls.Add(lblFirst);
        pnlContent.Controls.Add(_txtFirst);
        pnlContent.Controls.Add(lblLast);
        pnlContent.Controls.Add(_txtLast);
        pnlContent.Controls.Add(lblEmail);
        pnlContent.Controls.Add(_txtEmail);
        pnlContent.Controls.Add(lblPhone);
        pnlContent.Controls.Add(_txtPhone);
        pnlContent.Controls.Add(lblAddress);
        pnlContent.Controls.Add(_txtAddress);
        pnlContent.Controls.Add(lblDob);
        pnlContent.Controls.Add(_dtpDob);
        pnlContent.Controls.Add(lblCountry);
        pnlContent.Controls.Add(_cbCountry);
        pnlContent.Controls.Add(lblPassword);
        pnlContent.Controls.Add(_txtPassword);
        pnlContent.Controls.Add(lblConfirm);
        pnlContent.Controls.Add(_txtConfirm);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(0, 94);
        pnlContent.Name = "pnlContent";
        pnlContent.Padding = new Padding(28, 12, 28, 8);
        pnlContent.Size = new Size(522, 595);
        pnlContent.TabIndex = 0;
        // 
        // lblFirst
        // 
        lblFirst.AutoSize = true;
        lblFirst.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblFirst.ForeColor = Color.FromArgb(51, 65, 85);
        lblFirst.Location = new Point(28, 10);
        lblFirst.Name = "lblFirst";
        lblFirst.Size = new Size(83, 20);
        lblFirst.TabIndex = 0;
        lblFirst.Text = "First Name";
        // 
        // _txtFirst
        // 
        _txtFirst.BorderStyle = BorderStyle.FixedSingle;
        _txtFirst.Font = new Font("Segoe UI", 10F);
        _txtFirst.Location = new Point(28, 31);
        _txtFirst.MaxLength = 100;
        _txtFirst.Name = "_txtFirst";
        _txtFirst.Size = new Size(456, 30);
        _txtFirst.TabIndex = 1;
        // 
        // lblLast
        // 
        lblLast.AutoSize = true;
        lblLast.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblLast.ForeColor = Color.FromArgb(51, 65, 85);
        lblLast.Location = new Point(28, 75);
        lblLast.Name = "lblLast";
        lblLast.Size = new Size(80, 20);
        lblLast.TabIndex = 2;
        lblLast.Text = "Last Name";
        // 
        // _txtLast
        // 
        _txtLast.BorderStyle = BorderStyle.FixedSingle;
        _txtLast.Font = new Font("Segoe UI", 10F);
        _txtLast.Location = new Point(28, 96);
        _txtLast.MaxLength = 100;
        _txtLast.Name = "_txtLast";
        _txtLast.Size = new Size(456, 30);
        _txtLast.TabIndex = 3;
        // 
        // lblEmail
        // 
        lblEmail.AutoSize = true;
        lblEmail.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblEmail.ForeColor = Color.FromArgb(51, 65, 85);
        lblEmail.Location = new Point(28, 140);
        lblEmail.Name = "lblEmail";
        lblEmail.Size = new Size(104, 20);
        lblEmail.TabIndex = 4;
        lblEmail.Text = "Email Address";
        // 
        // _txtEmail
        // 
        _txtEmail.BorderStyle = BorderStyle.FixedSingle;
        _txtEmail.Font = new Font("Segoe UI", 10F);
        _txtEmail.Location = new Point(28, 161);
        _txtEmail.MaxLength = 256;
        _txtEmail.Name = "_txtEmail";
        _txtEmail.Size = new Size(456, 30);
        _txtEmail.TabIndex = 5;
        // 
        // lblPhone
        // 
        lblPhone.AutoSize = true;
        lblPhone.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblPhone.ForeColor = Color.FromArgb(51, 65, 85);
        lblPhone.Location = new Point(28, 205);
        lblPhone.Name = "lblPhone";
        lblPhone.Size = new Size(53, 20);
        lblPhone.TabIndex = 6;
        lblPhone.Text = "Phone";
        // 
        // _txtPhone
        // 
        _txtPhone.BorderStyle = BorderStyle.FixedSingle;
        _txtPhone.Font = new Font("Segoe UI", 10F);
        _txtPhone.Location = new Point(28, 226);
        _txtPhone.MaxLength = 30;
        _txtPhone.Name = "_txtPhone";
        _txtPhone.Size = new Size(456, 30);
        _txtPhone.TabIndex = 7;
        // 
        // lblAddress
        // 
        lblAddress.AutoSize = true;
        lblAddress.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblAddress.ForeColor = Color.FromArgb(51, 65, 85);
        lblAddress.Location = new Point(28, 270);
        lblAddress.Name = "lblAddress";
        lblAddress.Size = new Size(63, 20);
        lblAddress.TabIndex = 8;
        lblAddress.Text = "Address";
        // 
        // _txtAddress
        // 
        _txtAddress.BorderStyle = BorderStyle.FixedSingle;
        _txtAddress.Font = new Font("Segoe UI", 10F);
        _txtAddress.Location = new Point(28, 291);
        _txtAddress.MaxLength = 250;
        _txtAddress.Name = "_txtAddress";
        _txtAddress.Size = new Size(456, 30);
        _txtAddress.TabIndex = 9;
        // 
        // lblDob
        // 
        lblDob.AutoSize = true;
        lblDob.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblDob.ForeColor = Color.FromArgb(51, 65, 85);
        lblDob.Location = new Point(28, 335);
        lblDob.Name = "lblDob";
        lblDob.Size = new Size(96, 20);
        lblDob.TabIndex = 10;
        lblDob.Text = "Date of Birth";
        // 
        // _dtpDob
        // 
        _dtpDob.Font = new Font("Segoe UI", 10F);
        _dtpDob.Format = DateTimePickerFormat.Short;
        _dtpDob.Location = new Point(28, 356);
        _dtpDob.Name = "_dtpDob";
        _dtpDob.Size = new Size(456, 30);
        _dtpDob.TabIndex = 11;
        // 
        // lblCountry
        // 
        lblCountry.AutoSize = true;
        lblCountry.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblCountry.ForeColor = Color.FromArgb(51, 65, 85);
        lblCountry.Location = new Point(28, 400);
        lblCountry.Name = "lblCountry";
        lblCountry.Size = new Size(65, 20);
        lblCountry.TabIndex = 12;
        lblCountry.Text = "Country";
        // 
        // _cbCountry
        // 
        _cbCountry.DropDownStyle = ComboBoxStyle.DropDownList;
        _cbCountry.FlatStyle = FlatStyle.Flat;
        _cbCountry.Font = new Font("Segoe UI", 10F);
        _cbCountry.Location = new Point(28, 421);
        _cbCountry.Name = "_cbCountry";
        _cbCountry.Size = new Size(456, 31);
        _cbCountry.TabIndex = 13;
        // 
        // lblPassword
        // 
        lblPassword.AutoSize = true;
        lblPassword.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblPassword.ForeColor = Color.FromArgb(51, 65, 85);
        lblPassword.Location = new Point(28, 455);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(73, 20);
        lblPassword.TabIndex = 14;
        lblPassword.Text = "Password";
        // 
        // _txtPassword
        // 
        _txtPassword.BorderStyle = BorderStyle.FixedSingle;
        _txtPassword.Font = new Font("Segoe UI", 10F);
        _txtPassword.Location = new Point(28, 478);
        _txtPassword.MaxLength = 128;
        _txtPassword.Name = "_txtPassword";
        _txtPassword.Size = new Size(456, 30);
        _txtPassword.TabIndex = 15;
        _txtPassword.UseSystemPasswordChar = true;
        // 
        // lblConfirm
        // 
        lblConfirm.AutoSize = true;
        lblConfirm.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblConfirm.ForeColor = Color.FromArgb(51, 65, 85);
        lblConfirm.Location = new Point(28, 530);
        lblConfirm.Name = "lblConfirm";
        lblConfirm.Size = new Size(132, 20);
        lblConfirm.TabIndex = 16;
        lblConfirm.Text = "Confirm Password";
        // 
        // _txtConfirm
        // 
        _txtConfirm.BorderStyle = BorderStyle.FixedSingle;
        _txtConfirm.Font = new Font("Segoe UI", 10F);
        _txtConfirm.Location = new Point(28, 551);
        _txtConfirm.MaxLength = 128;
        _txtConfirm.Name = "_txtConfirm";
        _txtConfirm.Size = new Size(456, 30);
        _txtConfirm.TabIndex = 17;
        _txtConfirm.UseSystemPasswordChar = true;
        // 
        // pnlFooter
        // 
        pnlFooter.BackColor = Color.White;
        pnlFooter.Controls.Add(_lblError);
        pnlFooter.Controls.Add(_btnSave);
        pnlFooter.Controls.Add(_btnCancel);
        pnlFooter.Dock = DockStyle.Bottom;
        pnlFooter.Location = new Point(0, 689);
        pnlFooter.Name = "pnlFooter";
        pnlFooter.Padding = new Padding(28, 8, 28, 12);
        pnlFooter.Size = new Size(522, 104);
        pnlFooter.TabIndex = 1;
        // 
        // _btnSave
        // 
        _btnSave.BackColor = Color.FromArgb(37, 99, 235);
        _btnSave.Cursor = Cursors.Hand;
        _btnSave.FlatAppearance.BorderSize = 0;
        _btnSave.FlatStyle = FlatStyle.Flat;
        _btnSave.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        _btnSave.ForeColor = Color.White;
        _btnSave.Location = new Point(278, 51);
        _btnSave.Name = "_btnSave";
        _btnSave.Size = new Size(120, 36);
        _btnSave.TabIndex = 1;
        _btnSave.Text = "Create User";
        _btnSave.UseVisualStyleBackColor = false;
        _btnSave.Click += btnSave_Click;
        // 
        // _btnCancel
        // 
        _btnCancel.BackColor = Color.FromArgb(241, 245, 249);
        _btnCancel.Cursor = Cursors.Hand;
        _btnCancel.FlatAppearance.BorderSize = 0;
        _btnCancel.FlatStyle = FlatStyle.Flat;
        _btnCancel.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        _btnCancel.ForeColor = Color.FromArgb(51, 65, 85);
        _btnCancel.Location = new Point(406, 51);
        _btnCancel.Name = "_btnCancel";
        _btnCancel.Size = new Size(78, 36);
        _btnCancel.TabIndex = 2;
        _btnCancel.Text = "Cancel";
        _btnCancel.UseVisualStyleBackColor = false;
        _btnCancel.Click += btnCancel_Click;
        // 
        // _lblError
        // 
        _lblError.Font = new Font("Segoe UI", 8.5F);
        _lblError.ForeColor = Color.FromArgb(185, 28, 28);
        _lblError.Location = new Point(28, 5);
        _lblError.Name = "_lblError";
        _lblError.Size = new Size(456, 35);
        _lblError.TabIndex = 0;
        _lblError.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // frmRegister
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 246, 250);
        ClientSize = new Size(522, 793);
        Controls.Add(pnlContent);
        Controls.Add(pnlFooter);
        Controls.Add(pnlHeader);
        Font = new Font("Segoe UI", 9F);
        ForeColor = Color.FromArgb(51, 65, 85);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        MinimumSize = new Size(540, 760);
        Name = "frmRegister";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Create New User";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlContent.ResumeLayout(false);
        pnlContent.PerformLayout();
        pnlFooter.ResumeLayout(false);
        ResumeLayout(false);
    }

    private Label _lblError;
}
