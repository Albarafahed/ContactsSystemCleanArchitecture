
using System.Drawing;

namespace ContactsSystemWinForms;

partial class frmLogin
{
    private System.ComponentModel.IContainer? components = null;

    private Panel pnlMain;
    private Panel pnlHeader;
    private Panel pnlContent;
    private Panel pnlFooter;

    private Label lblTitle;
    private Label lblSubtitle;
    private Label lblEmail;
    private Label lblPassword;
    private Label lblError;
    private Label lblCountdown;
    private Label lblCopyright;

    private TextBox txtEmail;
    private TextBox txtPassword;

    private Button btnLogin;
    private Button btnCancel;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlMain = new Panel();
        pnlContent = new Panel();
        lblEmail = new Label();
        txtEmail = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        lblError = new Label();
        lblCountdown = new Label();
        pnlFooter = new Panel();
        btnLogin = new Button();
        btnCancel = new Button();
        pnlHeader = new Panel();
        lblTitle = new Label();
        lblSubtitle = new Label();
        lblCopyright = new Label();

        pnlMain.SuspendLayout();
        pnlContent.SuspendLayout();
        pnlFooter.SuspendLayout();
        pnlHeader.SuspendLayout();
        SuspendLayout();

        // pnlMain
        pnlMain.BackColor = Color.White;
        pnlMain.BorderStyle = BorderStyle.FixedSingle;
        pnlMain.Controls.Add(pnlContent);
        pnlMain.Controls.Add(pnlFooter);
        pnlMain.Controls.Add(pnlHeader);
        pnlMain.Location = new Point(31, 25);
        pnlMain.Name = "pnlMain";
        pnlMain.Size = new Size(400, 416);
        pnlMain.TabIndex = 0;

        // pnlContent
        pnlContent.BackColor = Color.White;
        pnlContent.Controls.Add(lblEmail);
        pnlContent.Controls.Add(txtEmail);
        pnlContent.Controls.Add(lblPassword);
        pnlContent.Controls.Add(txtPassword);
        pnlContent.Controls.Add(lblError);
        pnlContent.Controls.Add(lblCountdown);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(0, 112);
        pnlContent.Name = "pnlContent";
        pnlContent.Padding = new Padding(28, 8, 28, 8);
        pnlContent.Size = new Size(398, 210);
        pnlContent.TabIndex = 0;

        // lblEmail
        lblEmail.AutoSize = true;
        lblEmail.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblEmail.ForeColor = Color.FromArgb(51, 65, 85);
        lblEmail.Location = new Point(28, 14);
        lblEmail.Name = "lblEmail";
        lblEmail.Size = new Size(104, 20);
        lblEmail.TabIndex = 0;
        lblEmail.Text = "Email Address";

        // txtEmail
        txtEmail.BorderStyle = BorderStyle.FixedSingle;
        txtEmail.Font = new Font("Segoe UI", 10F);
        txtEmail.Location = new Point(28, 38);
        txtEmail.MaxLength = 256;
        txtEmail.Name = "txtEmail";
        txtEmail.Size = new Size(342, 30);
        txtEmail.TabIndex = 0;

        // lblPassword
        lblPassword.AutoSize = true;
        lblPassword.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblPassword.ForeColor = Color.FromArgb(51, 65, 85);
        lblPassword.Location = new Point(28, 91);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(73, 20);
        lblPassword.TabIndex = 1;
        lblPassword.Text = "Password";

        // txtPassword
        txtPassword.BorderStyle = BorderStyle.FixedSingle;
        txtPassword.Font = new Font("Segoe UI", 10F);
        txtPassword.Location = new Point(28, 115);
        txtPassword.MaxLength = 128;
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new Size(342, 30);
        txtPassword.TabIndex = 1;
        txtPassword.UseSystemPasswordChar = true;

        // lblError
        lblError.Font = new Font("Segoe UI", 8.5F);
        lblError.ForeColor = Color.FromArgb(185, 28, 28);
        lblError.Location = new Point(28, 151);
        lblError.Name = "lblError";
        lblError.Size = new Size(342, 32);
        lblError.TabIndex = 2;
        lblError.TextAlign = ContentAlignment.MiddleLeft;

        // lblCountdown
        lblCountdown.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblCountdown.ForeColor = Color.FromArgb(37, 99, 235);
        lblCountdown.Location = new Point(28, 181);
        lblCountdown.Name = "lblCountdown";
        lblCountdown.Size = new Size(342, 24);
        lblCountdown.TabIndex = 3;
        lblCountdown.TextAlign = ContentAlignment.MiddleLeft;

        // pnlFooter
        pnlFooter.BackColor = Color.White;
        pnlFooter.Controls.Add(btnLogin);
        pnlFooter.Controls.Add(btnCancel);
        pnlFooter.Dock = DockStyle.Bottom;
        pnlFooter.Location = new Point(0, 322);
        pnlFooter.Name = "pnlFooter";
        pnlFooter.Padding = new Padding(28, 8, 28, 12);
        pnlFooter.Size = new Size(398, 92);
        pnlFooter.TabIndex = 1;

        // btnLogin
        btnLogin.BackColor = Color.FromArgb(37, 99, 235);
        btnLogin.Cursor = Cursors.Hand;
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        btnLogin.ForeColor = Color.White;
        btnLogin.Location = new Point(28, 12);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(342, 38);
        btnLogin.TabIndex = 2;
        btnLogin.Text = "Sign In";
        btnLogin.UseVisualStyleBackColor = false;
        btnLogin.Click += btnLogin_Click;

        // btnCancel
        btnCancel.BackColor = Color.White;
        btnCancel.Cursor = Cursors.Hand;
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.FlatAppearance.BorderSize = 0;
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.Font = new Font("Segoe UI", 8.5F);
        btnCancel.ForeColor = Color.FromArgb(100, 116, 139);
        btnCancel.Location = new Point(28, 54);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(342, 28);
        btnCancel.TabIndex = 3;
        btnCancel.Text = "Cancel";
        btnCancel.UseVisualStyleBackColor = false;

        // pnlHeader
        pnlHeader.BackColor = Color.White;
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(lblSubtitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Padding = new Padding(28, 18, 20, 10);
        pnlHeader.Size = new Size(398, 112);
        pnlHeader.TabIndex = 2;

        // lblTitle
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI Semibold", 21F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblTitle.Location = new Point(28, 19);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(282, 47);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Contacts System";

        // lblSubtitle
        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = new Font("Segoe UI", 9.5F);
        lblSubtitle.ForeColor = Color.FromArgb(120, 130, 145);
        lblSubtitle.Location = new Point(31, 65);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(218, 21);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "Sign in to access your account";

        // lblCopyright
        lblCopyright.AutoSize = true;
        lblCopyright.Font = new Font("Segoe UI", 8F);
        lblCopyright.ForeColor = Color.FromArgb(148, 163, 184);
        lblCopyright.Location = new Point(133, 455);
        lblCopyright.Name = "lblCopyright";
        lblCopyright.Size = new Size(197, 19);
        lblCopyright.TabIndex = 1;
        lblCopyright.Text = "Contacts Management System";

        // frmLogin
        AcceptButton = btnLogin;
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 246, 250);
        CancelButton = btnCancel;
        ClientSize = new Size(462, 492);
        Controls.Add(pnlMain);
        Controls.Add(lblCopyright);
        Font = new Font("Segoe UI", 9F);
        ForeColor = Color.FromArgb(51, 65, 85);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MaximumSize = new Size(480, 531);
        MinimizeBox = false;
        MinimumSize = new Size(480, 531);
        Name = "frmLogin";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Sign In - Contacts System";

        pnlMain.ResumeLayout(false);
        pnlContent.ResumeLayout(false);
        pnlContent.PerformLayout();
        pnlFooter.ResumeLayout(false);
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
