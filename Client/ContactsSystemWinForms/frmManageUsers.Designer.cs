
using System.Drawing;

namespace ContactsSystemWinForms;

partial class frmManageUsers
{
    private System.ComponentModel.IContainer components = null;

    private Panel pnlHeader;
    private Label lblTitle;
    private Label lblSubtitle;

    private Panel pnlToolbar;
    private FlowLayoutPanel flowToolbar;

    private Button btnRefresh;
    private Button btnAdd;
    private Button btnRole;
    private Button btnActivate;
    private Button btnDeactivate;
    private Button btnDetails;
    private Button btnAudit;
    private Button btnClose;

    private Panel pnlGrid;
    private DataGridView grid;

    private Panel pnlStatus;
    private Label lblStatus;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();

        pnlHeader = new Panel();
        lblTitle = new Label();
        lblSubtitle = new Label();

        pnlToolbar = new Panel();
        flowToolbar = new FlowLayoutPanel();

        btnRefresh = new Button();
        btnAdd = new Button();
        btnRole = new Button();
        btnActivate = new Button();
        btnDeactivate = new Button();
        btnDetails = new Button();
        btnAudit = new Button();
        btnClose = new Button();

        pnlGrid = new Panel();
        grid = new DataGridView();

        pnlStatus = new Panel();
        lblStatus = new Label();

        pnlHeader.SuspendLayout();
        pnlToolbar.SuspendLayout();
        flowToolbar.SuspendLayout();
        pnlGrid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        pnlStatus.SuspendLayout();
        SuspendLayout();

        // Form
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 246, 250);
        Font = new Font("Segoe UI", 9F);
        MinimumSize = new Size(1000, 620);
        Size = new Size(1150, 720);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Manage Users";

        // Header
        pnlHeader.BackColor = Color.White;
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Height = 100;
        pnlHeader.Padding = new Padding(28, 16, 20, 12);

        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI Semibold", 19F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblTitle.Location = new Point(28, 15);
        lblTitle.Text = "Manage Users";

        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = new Font("Segoe UI", 9F);
        lblSubtitle.ForeColor = Color.FromArgb(120, 130, 145);
        lblSubtitle.Location = new Point(31, 58);
        lblSubtitle.Text =
            "Manage accounts, roles and user access permissions.";

        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(lblSubtitle);

        // Toolbar
        pnlToolbar.BackColor = Color.White;
        pnlToolbar.Dock = DockStyle.Top;
        pnlToolbar.Height = 64;
        pnlToolbar.Padding = new Padding(20, 12, 20, 8);

        flowToolbar.Dock = DockStyle.Fill;
        flowToolbar.FlowDirection = FlowDirection.LeftToRight;
        flowToolbar.WrapContents = false;
        flowToolbar.AutoScroll = true;
        flowToolbar.BackColor = Color.White;
        flowToolbar.Margin = Padding.Empty;
        flowToolbar.Padding = Padding.Empty;

        // Refresh Button
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Text = "Refresh";
        btnRefresh.AutoSize = true;
        btnRefresh.MinimumSize = new Size(85, 36);
        btnRefresh.Height = 36;
        btnRefresh.Padding = new Padding(10, 0, 10, 0);
        btnRefresh.Margin = new Padding(4, 0, 4, 0);
        btnRefresh.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        btnRefresh.BackColor = Color.FromArgb(241, 245, 249);
        btnRefresh.ForeColor = Color.FromArgb(51, 65, 85);
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.FlatAppearance.BorderSize = 0;
        btnRefresh.Cursor = Cursors.Hand;
        btnRefresh.UseVisualStyleBackColor = false;

        // Add Button
        btnAdd.Name = "btnAdd";
        btnAdd.Text = "+ Add User";
        btnAdd.AutoSize = true;
        btnAdd.MinimumSize = new Size(85, 36);
        btnAdd.Height = 36;
        btnAdd.Padding = new Padding(10, 0, 10, 0);
        btnAdd.Margin = new Padding(4, 0, 4, 0);
        btnAdd.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        btnAdd.BackColor = Color.FromArgb(37, 99, 235);
        btnAdd.ForeColor = Color.White;
        btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.FlatAppearance.BorderSize = 0;
        btnAdd.Cursor = Cursors.Hand;
        btnAdd.UseVisualStyleBackColor = false;

        // Change Role Button
        btnRole.Name = "btnRole";
        btnRole.Text = "Change Role";
        btnRole.AutoSize = true;
        btnRole.MinimumSize = new Size(85, 36);
        btnRole.Height = 36;
        btnRole.Padding = new Padding(10, 0, 10, 0);
        btnRole.Margin = new Padding(4, 0, 4, 0);
        btnRole.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        btnRole.BackColor = Color.FromArgb(241, 245, 249);
        btnRole.ForeColor = Color.FromArgb(51, 65, 85);
        btnRole.FlatStyle = FlatStyle.Flat;
        btnRole.FlatAppearance.BorderSize = 0;
        btnRole.Cursor = Cursors.Hand;
        btnRole.UseVisualStyleBackColor = false;

        // Activate Button
        btnActivate.Name = "btnActivate";
        btnActivate.Text = "Activate";
        btnActivate.AutoSize = true;
        btnActivate.MinimumSize = new Size(85, 36);
        btnActivate.Height = 36;
        btnActivate.Padding = new Padding(10, 0, 10, 0);
        btnActivate.Margin = new Padding(4, 0, 4, 0);
        btnActivate.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        btnActivate.BackColor = Color.FromArgb(220, 252, 231);
        btnActivate.ForeColor = Color.FromArgb(22, 101, 52);
        btnActivate.FlatStyle = FlatStyle.Flat;
        btnActivate.FlatAppearance.BorderSize = 0;
        btnActivate.Cursor = Cursors.Hand;
        btnActivate.UseVisualStyleBackColor = false;

        // Deactivate Button
        btnDeactivate.Name = "btnDeactivate";
        btnDeactivate.Text = "Deactivate";
        btnDeactivate.AutoSize = true;
        btnDeactivate.MinimumSize = new Size(85, 36);
        btnDeactivate.Height = 36;
        btnDeactivate.Padding = new Padding(10, 0, 10, 0);
        btnDeactivate.Margin = new Padding(4, 0, 4, 0);
        btnDeactivate.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        btnDeactivate.BackColor = Color.FromArgb(254, 226, 226);
        btnDeactivate.ForeColor = Color.FromArgb(185, 28, 28);
        btnDeactivate.FlatStyle = FlatStyle.Flat;
        btnDeactivate.FlatAppearance.BorderSize = 0;
        btnDeactivate.Cursor = Cursors.Hand;
        btnDeactivate.UseVisualStyleBackColor = false;

        // Details Button
        btnDetails.Name = "btnDetails";
        btnDetails.Text = "Details";
        btnDetails.AutoSize = true;
        btnDetails.MinimumSize = new Size(85, 36);
        btnDetails.Height = 36;
        btnDetails.Padding = new Padding(10, 0, 10, 0);
        btnDetails.Margin = new Padding(4, 0, 4, 0);
        btnDetails.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        btnDetails.BackColor = Color.FromArgb(241, 245, 249);
        btnDetails.ForeColor = Color.FromArgb(51, 65, 85);
        btnDetails.FlatStyle = FlatStyle.Flat;
        btnDetails.FlatAppearance.BorderSize = 0;
        btnDetails.Cursor = Cursors.Hand;
        btnDetails.UseVisualStyleBackColor = false;

        // Audit Button
        btnAudit.Name = "btnAudit";
        btnAudit.Text = "Audit Log";
        btnAudit.AutoSize = true;
        btnAudit.MinimumSize = new Size(85, 36);
        btnAudit.Height = 36;
        btnAudit.Padding = new Padding(10, 0, 10, 0);
        btnAudit.Margin = new Padding(4, 0, 4, 0);
        btnAudit.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        btnAudit.BackColor = Color.FromArgb(239, 246, 255);
        btnAudit.ForeColor = Color.FromArgb(29, 78, 216);
        btnAudit.FlatStyle = FlatStyle.Flat;
        btnAudit.FlatAppearance.BorderSize = 0;
        btnAudit.Cursor = Cursors.Hand;
        btnAudit.UseVisualStyleBackColor = false;

        // Close Button
        btnClose.Name = "btnClose";
        btnClose.Text = "Close";
        btnClose.AutoSize = true;
        btnClose.MinimumSize = new Size(85, 36);
        btnClose.Height = 36;
        btnClose.Padding = new Padding(10, 0, 10, 0);
        btnClose.Margin = new Padding(4, 0, 4, 0);
        btnClose.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        btnClose.BackColor = Color.FromArgb(241, 245, 249);
        btnClose.ForeColor = Color.FromArgb(51, 65, 85);
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.FlatAppearance.BorderSize = 0;
        btnClose.Cursor = Cursors.Hand;
        btnClose.UseVisualStyleBackColor = false;

        flowToolbar.Controls.AddRange(new Control[]
        {
            btnRefresh,
            btnAdd,
            btnRole,
            btnActivate,
            btnDeactivate,
            btnDetails,
            btnAudit,
            btnClose
        });

        pnlToolbar.Controls.Add(flowToolbar);

        // Grid
        pnlGrid.BackColor = Color.White;
        pnlGrid.Dock = DockStyle.Fill;
        pnlGrid.Padding = new Padding(20, 12, 20, 12);

        grid.Dock = DockStyle.Fill;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.GridColor = Color.FromArgb(229, 234, 241);

        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;

        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoGenerateColumns = true;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        grid.RowHeadersVisible = false;
        grid.EnableHeadersVisualStyles = false;

        grid.ColumnHeadersHeight = 44;
        grid.RowTemplate.Height = 40;

        grid.ColumnHeadersDefaultCellStyle.BackColor =
            Color.FromArgb(241, 245, 249);

        grid.ColumnHeadersDefaultCellStyle.ForeColor =
            Color.FromArgb(51, 65, 85);

        grid.ColumnHeadersDefaultCellStyle.Font =
            new Font("Segoe UI Semibold", 9F, FontStyle.Bold);

        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor =
            Color.FromArgb(241, 245, 249);

        grid.DefaultCellStyle.BackColor = Color.White;
        grid.DefaultCellStyle.ForeColor = Color.FromArgb(51, 65, 85);
        grid.DefaultCellStyle.Font = new Font("Segoe UI", 9F);

        grid.DefaultCellStyle.SelectionBackColor =
            Color.FromArgb(219, 234, 254);

        grid.DefaultCellStyle.SelectionForeColor =
            Color.FromArgb(30, 64, 175);

        grid.DefaultCellStyle.Padding = new Padding(7, 3, 7, 3);

        grid.AlternatingRowsDefaultCellStyle.BackColor =
            Color.FromArgb(248, 250, 252);

        grid.SelectionChanged += grid_SelectionChanged;

        pnlGrid.Controls.Add(grid);

        // Status
        pnlStatus.BackColor = Color.White;
        pnlStatus.Dock = DockStyle.Bottom;
        pnlStatus.Height = 48;
        pnlStatus.Padding = new Padding(24, 8, 20, 6);

        lblStatus.Dock = DockStyle.Fill;
        lblStatus.ForeColor = Color.FromArgb(100, 116, 139);
        lblStatus.Font = new Font("Segoe UI", 9F);
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        lblStatus.Text = "Ready";

        pnlStatus.Controls.Add(lblStatus);

        // Form Controls
        Controls.Add(pnlGrid);
        Controls.Add(pnlStatus);
        Controls.Add(pnlToolbar);
        Controls.Add(pnlHeader);

        // Events
        btnRefresh.Click += btnRefresh_Click;
        btnAdd.Click += btnAdd_Click;
        btnRole.Click += btnRole_Click;
        btnActivate.Click += btnActivate_Click;
        btnDeactivate.Click += btnDeactivate_Click;
        btnDetails.Click += btnDetails_Click;
        btnAudit.Click += btnAudit_Click;
        btnClose.Click += btnClose_Click;

        Shown += frmManageUsers_Shown;

        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        flowToolbar.ResumeLayout(false);
        pnlToolbar.ResumeLayout(false);
        pnlGrid.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        pnlStatus.ResumeLayout(false);
        ResumeLayout(false);
    }
}
