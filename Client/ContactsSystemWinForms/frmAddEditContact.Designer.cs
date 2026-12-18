
using System.Drawing;
using System.Windows.Forms;

namespace ContactsSystemWinForms
{
    partial class frmAddEditContact
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            pnlHeader = new Panel();
            lblSubtitle = new Label();
            lblMode = new Label();
            label8 = new Label();
            lblContactID = new Label();

            pnlContent = new Panel();

            pnlPhoto = new Panel();
            lblPhotoTitle = new Label();
            pictureBox1 = new PictureBox();
            llOpenFileDialog = new LinkLabel();
            llRemoveImage = new LinkLabel();

            lblPersonalInfo = new Label();

            label1 = new Label();
            txtFirstName = new TextBox();

            label2 = new Label();
            txtLastName = new TextBox();

            label4 = new Label();
            txtEmail = new TextBox();

            label3 = new Label();
            txtPhone = new TextBox();

            label6 = new Label();
            dtpDateOfBirth = new DateTimePicker();

            label7 = new Label();
            cbCountry = new ComboBox();

            label5 = new Label();
            txtAddress = new TextBox();

            pnlActions = new Panel();
            btnSave = new Button();
            btnClose = new Button();

            openFileDialog1 = new OpenFileDialog();

            pnlHeader.SuspendLayout();
            pnlContent.SuspendLayout();
            pnlPhoto.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnlActions.SuspendLayout();
            SuspendLayout();

            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(41, 65, 92);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblMode);
            pnlHeader.Controls.Add(label8);
            pnlHeader.Controls.Add(lblContactID);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(760, 100);
            pnlHeader.TabIndex = 0;

            // 
            // lblMode
            // 
            lblMode.AutoSize = true;
            lblMode.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblMode.ForeColor = Color.White;
            lblMode.Location = new Point(28, 17);
            lblMode.Name = "lblMode";
            lblMode.Size = new Size(271, 36);
            lblMode.TabIndex = 0;
            lblMode.Text = "Add New Contact";

            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(210, 220, 232);
            lblSubtitle.Location = new Point(33, 62);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(307, 17);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Enter the contact information in the fields below";

            // 
            // label8
            // 
            label8.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F);
            label8.ForeColor = Color.FromArgb(190, 204, 219);
            label8.Location = new Point(610, 27);
            label8.Name = "label8";
            label8.Size = new Size(68, 15);
            label8.TabIndex = 2;
            label8.Text = "Contact ID";

            // 
            // lblContactID
            // 
            lblContactID.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblContactID.AutoSize = true;
            lblContactID.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblContactID.ForeColor = Color.White;
            lblContactID.Location = new Point(684, 23);
            lblContactID.Name = "lblContactID";
            lblContactID.Size = new Size(31, 21);
            lblContactID.TabIndex = 3;
            lblContactID.Text = "???";

            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(248, 250, 252);
            pnlContent.Controls.Add(lblPersonalInfo);
            pnlContent.Controls.Add(label1);
            pnlContent.Controls.Add(txtFirstName);
            pnlContent.Controls.Add(label2);
            pnlContent.Controls.Add(txtLastName);
            pnlContent.Controls.Add(label4);
            pnlContent.Controls.Add(txtEmail);
            pnlContent.Controls.Add(label3);
            pnlContent.Controls.Add(txtPhone);
            pnlContent.Controls.Add(label6);
            pnlContent.Controls.Add(dtpDateOfBirth);
            pnlContent.Controls.Add(label7);
            pnlContent.Controls.Add(cbCountry);
            pnlContent.Controls.Add(label5);
            pnlContent.Controls.Add(txtAddress);
            pnlContent.Controls.Add(pnlPhoto);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 100);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(28);
            pnlContent.Size = new Size(760, 490);
            pnlContent.TabIndex = 1;

            // 
            // lblPersonalInfo
            // 
            lblPersonalInfo.AutoSize = true;
            lblPersonalInfo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblPersonalInfo.ForeColor = Color.FromArgb(41, 65, 92);
            lblPersonalInfo.Location = new Point(31, 18);
            lblPersonalInfo.Name = "lblPersonalInfo";
            lblPersonalInfo.Size = new Size(136, 20);
            lblPersonalInfo.TabIndex = 0;
            lblPersonalInfo.Text = "Personal Information";

            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(55, 65, 81);
            label1.Location = new Point(32, 65);
            label1.Name = "label1";
            label1.Size = new Size(78, 17);
            label1.TabIndex = 1;
            label1.Text = "First Name";

            // 
            // txtFirstName
            // 
            txtFirstName.BorderStyle = BorderStyle.FixedSingle;
            txtFirstName.Font = new Font("Segoe UI", 10F);
            txtFirstName.Location = new Point(32, 89);
            txtFirstName.MaxLength = 50;
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(330, 25);
            txtFirstName.TabIndex = 2;

            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(55, 65, 81);
            label2.Location = new Point(32, 133);
            label2.Name = "label2";
            label2.Size = new Size(77, 17);
            label2.TabIndex = 3;
            label2.Text = "Last Name";

            // 
            // txtLastName
            // 
            txtLastName.BorderStyle = BorderStyle.FixedSingle;
            txtLastName.Font = new Font("Segoe UI", 10F);
            txtLastName.Location = new Point(32, 157);
            txtLastName.MaxLength = 50;
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(330, 25);
            txtLastName.TabIndex = 4;

            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(55, 65, 81);
            label4.Location = new Point(32, 201);
            label4.Name = "label4";
            label4.Size = new Size(40, 17);
            label4.TabIndex = 5;
            label4.Text = "Email";

            // 
            // txtEmail
            // 
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 10F);
            txtEmail.Location = new Point(32, 225);
            txtEmail.MaxLength = 50;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(330, 25);
            txtEmail.TabIndex = 6;

            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(55, 65, 81);
            label3.Location = new Point(32, 269);
            label3.Name = "label3";
            label3.Size = new Size(45, 17);
            label3.TabIndex = 7;
            label3.Text = "Phone";

            // 
            // txtPhone
            // 
            txtPhone.BorderStyle = BorderStyle.FixedSingle;
            txtPhone.Font = new Font("Segoe UI", 10F);
            txtPhone.Location = new Point(32, 293);
            txtPhone.MaxLength = 20;
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(330, 25);
            txtPhone.TabIndex = 8;

            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(55, 65, 81);
            label6.Location = new Point(32, 337);
            label6.Name = "label6";
            label6.Size = new Size(91, 17);
            label6.TabIndex = 9;
            label6.Text = "Date Of Birth";

            // 
            // dtpDateOfBirth
            // 
            dtpDateOfBirth.CalendarMonthBackground = Color.White;
            dtpDateOfBirth.Font = new Font("Segoe UI", 10F);
            dtpDateOfBirth.Format = DateTimePickerFormat.Short;
            dtpDateOfBirth.Location = new Point(32, 361);
            dtpDateOfBirth.Name = "dtpDateOfBirth";
            dtpDateOfBirth.Size = new Size(330, 25);
            dtpDateOfBirth.TabIndex = 10;

            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label7.ForeColor = Color.FromArgb(55, 65, 81);
            label7.Location = new Point(32, 405);
            label7.Name = "label7";
            label7.Size = new Size(57, 17);
            label7.TabIndex = 11;
            label7.Text = "Country";

            // 
            // cbCountry
            // 
            cbCountry.DropDownStyle = ComboBoxStyle.DropDownList;
            cbCountry.Font = new Font("Segoe UI", 10F);
            cbCountry.FormattingEnabled = true;
            cbCountry.Location = new Point(32, 429);
            cbCountry.Name = "cbCountry";
            cbCountry.Size = new Size(330, 25);
            cbCountry.TabIndex = 12;

            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(55, 65, 81);
            label5.Location = new Point(400, 337);
            label5.Name = "label5";
            label5.Size = new Size(60, 17);
            label5.TabIndex = 13;
            label5.Text = "Address";

            // 
            // txtAddress
            // 
            txtAddress.BorderStyle = BorderStyle.FixedSingle;
            txtAddress.Font = new Font("Segoe UI", 10F);
            txtAddress.Location = new Point(400, 361);
            txtAddress.MaxLength = 200;
            txtAddress.Multiline = true;
            txtAddress.Name = "txtAddress";
            txtAddress.ScrollBars = ScrollBars.Vertical;
            txtAddress.Size = new Size(310, 93);
            txtAddress.TabIndex = 14;

            // 
            // pnlPhoto
            // 
            pnlPhoto.BackColor = Color.White;
            pnlPhoto.BorderStyle = BorderStyle.FixedSingle;
            pnlPhoto.Controls.Add(lblPhotoTitle);
            pnlPhoto.Controls.Add(pictureBox1);
            pnlPhoto.Controls.Add(llOpenFileDialog);
            pnlPhoto.Controls.Add(llRemoveImage);
            pnlPhoto.Location = new Point(400, 45);
            pnlPhoto.Name = "pnlPhoto";
            pnlPhoto.Size = new Size(310, 265);
            pnlPhoto.TabIndex = 15;

            // 
            // lblPhotoTitle
            // 
            lblPhotoTitle.AutoSize = true;
            lblPhotoTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPhotoTitle.ForeColor = Color.FromArgb(41, 65, 92);
            lblPhotoTitle.Location = new Point(15, 13);
            lblPhotoTitle.Name = "lblPhotoTitle";
            lblPhotoTitle.Size = new Size(111, 19);
            lblPhotoTitle.TabIndex = 0;
            lblPhotoTitle.Text = "Contact Photo";

            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.FromArgb(248, 250, 252);
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Location = new Point(55, 45);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(200, 165);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;

            // 
            // llOpenFileDialog
            // 
            llOpenFileDialog.ActiveLinkColor = Color.FromArgb(29, 78, 216);
            llOpenFileDialog.AutoSize = true;
            llOpenFileDialog.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            llOpenFileDialog.LinkColor = Color.FromArgb(37, 99, 235);
            llOpenFileDialog.Location = new Point(65, 229);
            llOpenFileDialog.Name = "llOpenFileDialog";
            llOpenFileDialog.Size = new Size(73, 17);
            llOpenFileDialog.TabIndex = 2;
            llOpenFileDialog.TabStop = true;
            llOpenFileDialog.Text = "Set Image";
            llOpenFileDialog.LinkClicked += llOpenFileDialog_LinkClicked;

            // 
            // llRemoveImage
            // 
            llRemoveImage.ActiveLinkColor = Color.FromArgb(185, 28, 28);
            llRemoveImage.AutoSize = true;
            llRemoveImage.Font = new Font("Segoe UI", 9.5F);
            llRemoveImage.LinkColor = Color.FromArgb(220, 53, 69);
            llRemoveImage.Location = new Point(170, 229);
            llRemoveImage.Name = "llRemoveImage";
            llRemoveImage.Size = new Size(54, 17);
            llRemoveImage.TabIndex = 3;
            llRemoveImage.TabStop = true;
            llRemoveImage.Text = "Remove";
            llRemoveImage.Visible = false;
            llRemoveImage.LinkClicked += llRemoveImage_LinkClicked;

            // 
            // pnlActions
            // 
            pnlActions.BackColor = Color.White;
            pnlActions.BorderStyle = BorderStyle.FixedSingle;
            pnlActions.Controls.Add(btnSave);
            pnlActions.Controls.Add(btnClose);
            pnlActions.Dock = DockStyle.Bottom;
            pnlActions.Location = new Point(0, 590);
            pnlActions.Name = "pnlActions";
            pnlActions.Padding = new Padding(25, 12, 25, 12);
            pnlActions.Size = new Size(760, 75);
            pnlActions.TabIndex = 2;

            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSave.BackColor = Color.FromArgb(37, 99, 235);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(602, 14);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(125, 42);
            btnSave.TabIndex = 16;
            btnSave.Text = "Save Contact";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;

            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.BackColor = Color.FromArgb(241, 245, 249);
            btnClose.Cursor = Cursors.Hand;
            btnClose.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(226, 232, 240);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnClose.ForeColor = Color.FromArgb(55, 65, 81);
            btnClose.Location = new Point(465, 14);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(125, 42);
            btnClose.TabIndex = 17;
            btnClose.Text = "Cancel";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;

            // 
            // openFileDialog1
            // 
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
            openFileDialog1.Title = "Select Contact Image";

            // 
            // frmAddEditContact
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(760, 665);
            Controls.Add(pnlContent);
            Controls.Add(pnlActions);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmAddEditContact";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Add/Edit Contact";
            Load += frmAddEditContact_Load;

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlContent.ResumeLayout(false);
            pnlContent.PerformLayout();
            pnlPhoto.ResumeLayout(false);
            pnlPhoto.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            pnlActions.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtLastName;
        private TextBox txtPhone;
        private TextBox txtEmail;
        private Label label3;
        private Label label4;
        private TextBox txtAddress;
        private Label label5;
        private DateTimePicker dtpDateOfBirth;
        private Label label6;
        private TextBox txtFirstName;
        private Label label7;
        private ComboBox cbCountry;
        private PictureBox pictureBox1;
        private Button btnSave;
        private Button btnClose;
        private Label lblMode;
        private Label label8;
        private Label lblContactID;
        private LinkLabel llOpenFileDialog;
        private OpenFileDialog openFileDialog1;
        private LinkLabel llRemoveImage;
        private Panel pnlHeader;
        private Panel pnlPhoto;
        private Panel pnlActions;
        private Panel pnlContent;
        private Label lblSubtitle;
        private Label lblPersonalInfo;
        private Label lblPhotoTitle;
    }
}
