
namespace ContactsSystemWinForms
{
    partial class frmListContacts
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            btnAddNewContact = new Button();
            button1 = new Button();
            lblSubtitle = new Label();
            lblTitle = new Label();
            pnlSearch = new Panel();
            textBox3 = new TextBox();
            lblSearchEmail = new Label();
            textBox2 = new TextBox();
            lblSearchPhone = new Label();
            textBox1 = new TextBox();
            lblSearchName = new Label();
            dgvAllContacts = new DataGridView();
            contextMenuStrip1 = new ContextMenuStrip(components);
            editToolStripMenuItem = new ToolStripMenuItem();
            deleteToolStripMenuItem = new ToolStripMenuItem();
            contextMenuStrip2 = new ContextMenuStrip(components);
            pnlHeader.SuspendLayout();
            pnlSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAllContacts).BeginInit();
            contextMenuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(41, 65, 92);
            pnlHeader.Controls.Add(btnAddNewContact);
            pnlHeader.Controls.Add(button1);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(3, 4, 3, 4);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(32, 24, 32, 24);
            pnlHeader.Size = new Size(1514, 140);
            pnlHeader.TabIndex = 0;
            // 
            // btnAddNewContact
            // 
            btnAddNewContact.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddNewContact.BackColor = Color.FromArgb(37, 99, 235);
            btnAddNewContact.Cursor = Cursors.Hand;
            btnAddNewContact.FlatAppearance.BorderSize = 0;
            btnAddNewContact.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnAddNewContact.FlatStyle = FlatStyle.Flat;
            btnAddNewContact.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAddNewContact.ForeColor = Color.White;
            btnAddNewContact.Location = new Point(1234, 39);
            btnAddNewContact.Margin = new Padding(3, 4, 3, 4);
            btnAddNewContact.Name = "btnAddNewContact";
            btnAddNewContact.Size = new Size(234, 56);
            btnAddNewContact.TabIndex = 2;
            btnAddNewContact.Text = "+  Add New Contact";
            btnAddNewContact.UseVisualStyleBackColor = false;
            btnAddNewContact.Click += btnAddNewContact_Click;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button1.BackColor = Color.FromArgb(55, 78, 105);
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderColor = Color.FromArgb(115, 135, 158);
            button1.FlatAppearance.MouseOverBackColor = Color.FromArgb(70, 95, 125);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(1109, 39);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(109, 56);
            button1.TabIndex = 3;
            button1.Text = "Refresh";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(210, 220, 232);
            lblSubtitle.Location = new Point(37, 83);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(332, 21);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "View, search and manage your contact records";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(31, 23);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(393, 47);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Contacts Management";
            // 
            // pnlSearch
            // 
            pnlSearch.BackColor = Color.FromArgb(245, 247, 250);
            pnlSearch.Controls.Add(textBox3);
            pnlSearch.Controls.Add(lblSearchEmail);
            pnlSearch.Controls.Add(textBox2);
            pnlSearch.Controls.Add(lblSearchPhone);
            pnlSearch.Controls.Add(textBox1);
            pnlSearch.Controls.Add(lblSearchName);
            pnlSearch.Dock = DockStyle.Top;
            pnlSearch.Location = new Point(0, 140);
            pnlSearch.Margin = new Padding(3, 4, 3, 4);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Padding = new Padding(29, 24, 29, 24);
            pnlSearch.Size = new Size(1514, 140);
            pnlSearch.TabIndex = 1;
            // 
            // textBox3
            // 
            textBox3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBox3.BorderStyle = BorderStyle.FixedSingle;
            textBox3.Font = new Font("Segoe UI", 10F);
            textBox3.Location = new Point(931, 53);
            textBox3.Margin = new Padding(3, 4, 3, 4);
            textBox3.Name = "textBox3";
            textBox3.PlaceholderText = "Search by email...";
            textBox3.Size = new Size(548, 30);
            textBox3.TabIndex = 5;
            // 
            // lblSearchEmail
            // 
            lblSearchEmail.AutoSize = true;
            lblSearchEmail.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSearchEmail.ForeColor = Color.FromArgb(55, 65, 81);
            lblSearchEmail.Location = new Point(928, 20);
            lblSearchEmail.Name = "lblSearchEmail";
            lblSearchEmail.Size = new Size(53, 21);
            lblSearchEmail.TabIndex = 4;
            lblSearchEmail.Text = "Email";
            // 
            // textBox2
            // 
            textBox2.BorderStyle = BorderStyle.FixedSingle;
            textBox2.Font = new Font("Segoe UI", 10F);
            textBox2.Location = new Point(483, 53);
            textBox2.Margin = new Padding(3, 4, 3, 4);
            textBox2.Name = "textBox2";
            textBox2.PlaceholderText = "Search by phone...";
            textBox2.Size = new Size(400, 30);
            textBox2.TabIndex = 3;
            // 
            // lblSearchPhone
            // 
            lblSearchPhone.AutoSize = true;
            lblSearchPhone.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSearchPhone.ForeColor = Color.FromArgb(55, 65, 81);
            lblSearchPhone.Location = new Point(480, 20);
            lblSearchPhone.Name = "lblSearchPhone";
            lblSearchPhone.Size = new Size(59, 21);
            lblSearchPhone.TabIndex = 2;
            lblSearchPhone.Text = "Phone";
            // 
            // textBox1
            // 
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Font = new Font("Segoe UI", 10F);
            textBox1.Location = new Point(35, 53);
            textBox1.Margin = new Padding(3, 4, 3, 4);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Search by name...";
            textBox1.Size = new Size(400, 30);
            textBox1.TabIndex = 1;
            // 
            // lblSearchName
            // 
            lblSearchName.AutoSize = true;
            lblSearchName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSearchName.ForeColor = Color.FromArgb(55, 65, 81);
            lblSearchName.Location = new Point(32, 20);
            lblSearchName.Name = "lblSearchName";
            lblSearchName.Size = new Size(56, 21);
            lblSearchName.TabIndex = 0;
            lblSearchName.Text = "Name";
            // 
            // dgvAllContacts
            // 
            dgvAllContacts.AllowUserToAddRows = false;
            dgvAllContacts.AllowUserToDeleteRows = false;
            dgvAllContacts.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvAllContacts.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvAllContacts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAllContacts.BackgroundColor = Color.White;
            dgvAllContacts.BorderStyle = BorderStyle.None;
            dgvAllContacts.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvAllContacts.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(239, 243, 248);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(41, 65, 92);
            dataGridViewCellStyle2.Padding = new Padding(7, 0, 7, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(239, 243, 248);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(41, 65, 92);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvAllContacts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvAllContacts.ColumnHeadersHeight = 45;
            dgvAllContacts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvAllContacts.ContextMenuStrip = contextMenuStrip1;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(45, 55, 72);
            dataGridViewCellStyle3.Padding = new Padding(7, 0, 7, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(30, 64, 110);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvAllContacts.DefaultCellStyle = dataGridViewCellStyle3;
            dgvAllContacts.Dock = DockStyle.Fill;
            dgvAllContacts.EnableHeadersVisualStyles = false;
            dgvAllContacts.GridColor = Color.FromArgb(232, 236, 241);
            dgvAllContacts.Location = new Point(0, 280);
            dgvAllContacts.Margin = new Padding(3, 4, 3, 4);
            dgvAllContacts.MultiSelect = false;
            dgvAllContacts.Name = "dgvAllContacts";
            dgvAllContacts.ReadOnly = true;
            dgvAllContacts.RowHeadersVisible = false;
            dgvAllContacts.RowHeadersWidth = 51;
            dgvAllContacts.RowTemplate.Height = 38;
            dgvAllContacts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAllContacts.Size = new Size(1514, 566);
            dgvAllContacts.TabIndex = 2;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { editToolStripMenuItem, deleteToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(123, 52);
            // 
            // editToolStripMenuItem
            // 
            editToolStripMenuItem.Name = "editToolStripMenuItem";
            editToolStripMenuItem.Size = new Size(122, 24);
            editToolStripMenuItem.Text = "Edit";
            editToolStripMenuItem.Click += editToolStripMenuItem_Click;
            // 
            // deleteToolStripMenuItem
            // 
            deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            deleteToolStripMenuItem.Size = new Size(122, 24);
            deleteToolStripMenuItem.Text = "Delete";
            deleteToolStripMenuItem.Click += deleteToolStripMenuItem_Click;
            // 
            // contextMenuStrip2
            // 
            contextMenuStrip2.ImageScalingSize = new Size(20, 20);
            contextMenuStrip2.Name = "contextMenuStrip2";
            contextMenuStrip2.Size = new Size(61, 4);
            // 
            // frmListContacts
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(1514, 846);
            Controls.Add(dgvAllContacts);
            Controls.Add(pnlSearch);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1140, 784);
            Name = "frmListContacts";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Contacts";
            Load += frmListContacts_Load;
            Shown += frmListContacts_Shown;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAllContacts).EndInit();
            contextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private Button btnAddNewContact;
        private Button button1;

        private Panel pnlSearch;
        private Label lblSearchName;
        private TextBox textBox1;
        private Label lblSearchPhone;
        private TextBox textBox2;
        private Label lblSearchEmail;
        private TextBox textBox3;

        private DataGridView dgvAllContacts;

        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem editToolStripMenuItem;
        private ToolStripMenuItem deleteToolStripMenuItem;
        private ContextMenuStrip contextMenuStrip2;
    }
}
