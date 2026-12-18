
using static System.Net.Mime.MediaTypeNames;
using System;

namespace ContactsSystemWinForms;

partial class frmAuditLogs:Form
{
    private System.ComponentModel.IContainer components = null;

    private Panel pnlHeader;
    private Label lblTitle;
    private Label lblSubtitle;

    private Panel pnlFilters;
    private Label lblFiltersTitle;
    private Label lblUserId;
    private Label lblAction;
    private Label lblEntity;
    private TextBox txtUserId;
    private TextBox txtAction;
    private TextBox txtEntity;
    private CheckBox chkFrom;
    private DateTimePicker dtpFrom;
    private CheckBox chkTo;
    private DateTimePicker dtpTo;

    private Button btnSearch;
    private Button btnReset;

    private Panel pnlGrid;
    private Label lblGridTitle;
    private DataGridView grid;

    private Panel pnlFooter;
    private Label lblPage;
    private Button btnPrev;
    private Button btnNext;
    private Button btnClose;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();

        pnlHeader = new Panel();
        lblTitle = new Label();
        lblSubtitle = new Label();

        pnlFilters = new Panel();
        lblFiltersTitle = new Label();
        lblUserId = new Label();
        lblAction = new Label();
        lblEntity = new Label();
        txtUserId = new TextBox();
        txtAction = new TextBox();
        txtEntity = new TextBox();
        chkFrom = new CheckBox();
        dtpFrom = new DateTimePicker();
        chkTo = new CheckBox();
        dtpTo = new DateTimePicker();

        btnSearch = new Button();
        btnReset = new Button();

        pnlGrid = new Panel();
        lblGridTitle = new Label();
        grid = new DataGridView();

        pnlFooter = new Panel();
        lblPage = new Label();
        btnPrev = new Button();
        btnNext = new Button();
        btnClose = new Button();

        pnlHeader.SuspendLayout();
        pnlFilters.SuspendLayout();
        pnlGrid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        pnlFooter.SuspendLayout();
        SuspendLayout();

        // Form
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 246, 250);
        Font = new System.Drawing.Font("Segoe UI", 9F);
        MinimumSize = new Size(1000, 650);
        Size = new Size(1120, 720);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Audit Logs";

        // Header
        pnlHeader.BackColor = Color.White;
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Height = 100;
        pnlHeader.Padding = new Padding(28, 18, 28, 12);

        lblTitle.AutoSize = true;
        lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 19F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblTitle.Location = new Point(28, 15);
        lblTitle.Text = "Audit Logs";

        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
        lblSubtitle.ForeColor = Color.FromArgb(120, 130, 145);
        lblSubtitle.Location = new Point(31, 58);
        lblSubtitle.Text = "Review and monitor system activities.";

        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(lblSubtitle);

        // Filters
        pnlFilters.BackColor = Color.White;
        pnlFilters.Dock = DockStyle.Top;
        pnlFilters.Height = 178;
        pnlFilters.Padding = new Padding(24, 16, 24, 12);

        lblFiltersTitle.AutoSize = true;
        lblFiltersTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, FontStyle.Bold);
        lblFiltersTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblFiltersTitle.Location = new Point(24, 14);
        lblFiltersTitle.Text = "Filter Activities";

        lblUserId.AutoSize = true;
        lblUserId.ForeColor = Color.FromArgb(71, 85, 105);
        lblUserId.Location = new Point(26, 52);
        lblUserId.Text = "User ID";

        txtUserId.Location = new Point(26, 76);
        txtUserId.Size = new Size(130, 27);
        txtUserId.BorderStyle = BorderStyle.FixedSingle;
        txtUserId.Font = new System.Drawing.Font("Segoe UI", 9F);

        lblAction.AutoSize = true;
        lblAction.ForeColor = Color.FromArgb(71, 85, 105);
        lblAction.Location = new Point(180, 52);
        lblAction.Text = "Action";

        txtAction.Location = new Point(180, 76);
        txtAction.Size = new Size(180, 27);
        txtAction.BorderStyle = BorderStyle.FixedSingle;

        lblEntity.AutoSize = true;
        lblEntity.ForeColor = Color.FromArgb(71, 85, 105);
        lblEntity.Location = new Point(384, 52);
        lblEntity.Text = "Entity";

        txtEntity.Location = new Point(384, 76);
        txtEntity.Size = new Size(180, 27);
        txtEntity.BorderStyle = BorderStyle.FixedSingle;

        chkFrom.AutoSize = true;
        chkFrom.Location = new Point(590, 52);
        chkFrom.Text = "From";
        chkFrom.ForeColor = Color.FromArgb(71, 85, 105);

        dtpFrom.Location = new Point(590, 76);
        dtpFrom.Size = new Size(135, 27);
        dtpFrom.Format = DateTimePickerFormat.Short;
        dtpFrom.Enabled = false;

        chkTo.AutoSize = true;
        chkTo.Location = new Point(750, 52);
        chkTo.Text = "To";
        chkTo.ForeColor = Color.FromArgb(71, 85, 105);

        dtpTo.Location = new Point(750, 76);
        dtpTo.Size = new Size(135, 27);
        dtpTo.Format = DateTimePickerFormat.Short;
        dtpTo.Enabled = false;

        btnSearch.Location = new Point(590, 124);
        btnSearch.Size = new Size(120, 36);
        btnSearch.Text = "Search";
        btnSearch.BackColor = Color.FromArgb(37, 99, 235);
        btnSearch.ForeColor = Color.White;
        btnSearch.FlatStyle = FlatStyle.Flat;
        btnSearch.FlatAppearance.BorderSize = 0;
        btnSearch.Cursor = Cursors.Hand;
        btnSearch.Click += btnSearch_Click;

        btnReset.Location = new Point(720, 124);
        btnReset.Size = new Size(100, 36);
        btnReset.Text = "Reset";
        btnReset.BackColor = Color.FromArgb(241, 245, 249);
        btnReset.ForeColor = Color.FromArgb(51, 65, 85);
        btnReset.FlatStyle = FlatStyle.Flat;
        btnReset.FlatAppearance.BorderSize = 0;
        btnReset.Cursor = Cursors.Hand;
        btnReset.Click += btnReset_Click;

        pnlFilters.Controls.Add(lblFiltersTitle);
        pnlFilters.Controls.Add(lblUserId);
        pnlFilters.Controls.Add(txtUserId);
        pnlFilters.Controls.Add(lblAction);
        pnlFilters.Controls.Add(txtAction);
        pnlFilters.Controls.Add(lblEntity);
        pnlFilters.Controls.Add(txtEntity);
        pnlFilters.Controls.Add(chkFrom);
        pnlFilters.Controls.Add(dtpFrom);
        pnlFilters.Controls.Add(chkTo);
        pnlFilters.Controls.Add(dtpTo);
        pnlFilters.Controls.Add(btnSearch);
        pnlFilters.Controls.Add(btnReset);

        // Grid container
        pnlGrid.BackColor = Color.White;
        pnlGrid.Dock = DockStyle.Fill;
        pnlGrid.Padding = new Padding(20, 14, 20, 10);

        lblGridTitle.Dock = DockStyle.Top;
        lblGridTitle.Height = 38;
        lblGridTitle.Text = "Activity Records";
        lblGridTitle.TextAlign = ContentAlignment.MiddleLeft;
        lblGridTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, FontStyle.Bold);
        lblGridTitle.ForeColor = Color.FromArgb(30, 41, 59);

        grid.Dock = DockStyle.Fill;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.GridColor = Color.FromArgb(229, 234, 241);
        grid.RowHeadersVisible = false;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
        grid.ColumnHeadersHeight = 44;
        grid.RowTemplate.Height = 38;
        grid.EnableHeadersVisualStyles = false;

        grid.ColumnHeadersDefaultCellStyle.BackColor =
            Color.FromArgb(241, 245, 249);
        grid.ColumnHeadersDefaultCellStyle.ForeColor =
            Color.FromArgb(51, 65, 85);
        grid.ColumnHeadersDefaultCellStyle.Font =
            new System.Drawing.Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor =
            Color.FromArgb(241, 245, 249);

        grid.DefaultCellStyle.BackColor = Color.White;
        grid.DefaultCellStyle.ForeColor = Color.FromArgb(51, 65, 85);
        grid.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
        grid.DefaultCellStyle.SelectionBackColor =
            Color.FromArgb(219, 234, 254);
        grid.DefaultCellStyle.SelectionForeColor =
            Color.FromArgb(30, 64, 175);
        grid.DefaultCellStyle.Padding = new Padding(7, 3, 7, 3);

        grid.AlternatingRowsDefaultCellStyle.BackColor =
            Color.FromArgb(248, 250, 252);

        pnlGrid.Controls.Add(grid);
        pnlGrid.Controls.Add(lblGridTitle);

        // Footer
        pnlFooter.Dock = DockStyle.Bottom;
        pnlFooter.Height = 66;
        pnlFooter.BackColor = Color.White;
        pnlFooter.Padding = new Padding(20, 12, 20, 10);

        lblPage.AutoSize = true;
        lblPage.Location = new Point(24, 23);
        lblPage.ForeColor = Color.FromArgb(100, 116, 139);
        lblPage.Text = "Page 1 of 1";

        btnPrev.Location = new Point(620, 13);
        btnPrev.Size = new Size(90, 36);
        btnPrev.Text = "Previous";
        btnPrev.FlatStyle = FlatStyle.Flat;
        btnPrev.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
        btnPrev.BackColor = Color.White;
        btnPrev.ForeColor = Color.FromArgb(51, 65, 85);
        btnPrev.Click += btnPrev_Click;

        btnNext.Location = new Point(720, 13);
        btnNext.Size = new Size(90, 36);
        btnNext.Text = "Next";
        btnNext.FlatStyle = FlatStyle.Flat;
        btnNext.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
        btnNext.BackColor = Color.White;
        btnNext.ForeColor = Color.FromArgb(51, 65, 85);
        btnNext.Click += btnNext_Click;

        btnClose.Location = new Point(920, 13);
        btnClose.Size = new Size(100, 36);
        btnClose.Text = "Close";
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.FlatAppearance.BorderSize = 0;
        btnClose.BackColor = Color.FromArgb(241, 245, 249);
        btnClose.ForeColor = Color.FromArgb(51, 65, 85);
        btnClose.Click += btnClose_Click;

        Shown += frmAuditLogs_Shown;

        btnSearch.Click += btnSearch_Click;
        btnReset.Click += btnReset_Click;

        chkFrom.CheckedChanged += chkFrom_CheckedChanged;
        chkTo.CheckedChanged += chkTo_CheckedChanged;

        btnPrev.Click += btnPrev_Click;
        btnNext.Click += btnNext_Click;
        btnClose.Click += btnClose_Click;

        pnlFooter.Controls.Add(lblPage);
        pnlFooter.Controls.Add(btnPrev);
        pnlFooter.Controls.Add(btnNext);
        pnlFooter.Controls.Add(btnClose);

        // Root layout
        Controls.Add(pnlGrid);
        Controls.Add(pnlFooter);
        Controls.Add(pnlFilters);
        Controls.Add(pnlHeader);

        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlFilters.ResumeLayout(false);
        pnlFilters.PerformLayout();
        pnlGrid.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        pnlFooter.ResumeLayout(false);
        pnlFooter.PerformLayout();
        ResumeLayout(false);
    }
}
