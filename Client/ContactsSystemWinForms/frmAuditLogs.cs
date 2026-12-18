
using ContactsSystemWinForms.UI;

namespace ContactsSystemWinForms;

public partial class frmAuditLogs : Form
{
    private const int PageSize = 20;

    private readonly AuditApiClient _audit;
    private readonly int _initialUserId;

    private int _page = 1;
    private int _totalPages = 1;

    public frmAuditLogs() : this(null!, 0)
    {
    }

    public frmAuditLogs(AuditApiClient audit, int initialUserId)
    {
        _audit = audit;
        _initialUserId = initialUserId;

        InitializeComponent();

        txtUserId.Text = _initialUserId > 0
            ? _initialUserId.ToString()
            : string.Empty;

        dtpFrom.Value = DateTime.Today.AddDays(-7);
        dtpTo.Value = DateTime.Today;

        dtpFrom.Enabled = false;
        dtpTo.Enabled = false;

        UpdatePager(1, 1, 0);
    }

    private async void frmAuditLogs_Shown(object? sender, EventArgs e)
    {
        if (_audit is null)
            return;

        _page = 1;
        await RunSafeAsync(LoadAsync);
    }

    private async void btnSearch_Click(object? sender, EventArgs e)
    {
        _page = 1;
        await RunSafeAsync(LoadAsync);
    }

    private async void btnReset_Click(object? sender, EventArgs e)
    {
        txtUserId.Text = _initialUserId > 0
            ? _initialUserId.ToString()
            : string.Empty;

        txtAction.Clear();
        txtEntity.Clear();

        chkFrom.Checked = false;
        chkTo.Checked = false;

        dtpFrom.Value = DateTime.Today.AddDays(-7);
        dtpTo.Value = DateTime.Today;

        _page = 1;

        if (_audit is not null)
            await RunSafeAsync(LoadAsync);
    }

    private void chkFrom_CheckedChanged(object? sender, EventArgs e)
    {
        dtpFrom.Enabled = chkFrom.Checked;
    }

    private void chkTo_CheckedChanged(object? sender, EventArgs e)
    {
        dtpTo.Enabled = chkTo.Checked;
    }

    private async void btnPrev_Click(object? sender, EventArgs e)
    {
        if (_page <= 1)
            return;

        _page--;
        await RunSafeAsync(LoadAsync);
    }

    private async void btnNext_Click(object? sender, EventArgs e)
    {
        if (_page >= _totalPages)
            return;

        _page++;
        await RunSafeAsync(LoadAsync);
    }

    private void btnClose_Click(object? sender, EventArgs e)
    {
        Close();
    }

    private async Task LoadAsync()
    {
        int? userId = null;

        var userIdText = txtUserId.Text.Trim();

        if (userIdText.Length > 0)
        {
            if (!int.TryParse(userIdText, out var parsed) || parsed <= 0)
            {
                MessageBox.Show(
                    "User ID must be a positive number.",
                    "Audit Log",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            userId = parsed;
        }

        var filter = new AuditLogFilter(
            UserId: userId,
            Action: Optional(txtAction.Text),
            EntityName: Optional(txtEntity.Text),
            FromUtc: chkFrom.Checked
                ? dtpFrom.Value.Date
                : null,
            ToUtc: chkTo.Checked
                ? dtpTo.Value.Date.AddDays(1).AddTicks(-1)
                : null,
            PageNumber: Math.Max(1, _page),
            PageSize: PageSize);

        var result = await _audit.GetPagedAsync(filter);

        grid.DataSource = result.Items;

        ConfigureColumns();

        _page = result.PageNumber;

        UpdatePager(
            result.PageNumber,
            result.TotalPages,
            result.TotalCount);
    }

    private void UpdatePager(int page, int totalPages, int totalCount)
    {
        _totalPages = Math.Max(1, totalPages);

        lblPage.Text =
            $"Page {page} of {_totalPages} ({totalCount} record(s))";

        btnPrev.Enabled = page > 1;
        btnNext.Enabled = page < _totalPages;
    }

    private void ConfigureColumns()
    {
        SetColumn("AuditLogId", "ID");
        SetColumn("UserId", "User ID");
        SetColumn("Action", "Action");
        SetColumn("EntityName", "Entity");
        SetColumn("EntityId", "Entity ID");
        SetColumn("Outcome", "Outcome");
        SetColumn("TimestampUtc", "Time (UTC)");
        SetColumn("TraceId", "Trace ID");

        if (grid.Columns["TimestampUtc"] is { } ts)
        {
            ts.DefaultCellStyle.Format = "yyyy-MM-dd HH:mm:ss";
        }
    }

    private void SetColumn(string name, string header)
    {
        if (grid.Columns[name] is not { } column)
            return;

        column.HeaderText = header;
        column.Visible = true;
    }

    private static string? Optional(string text)
        => string.IsNullOrWhiteSpace(text)
            ? null
            : text.Trim();

    private async Task RunSafeAsync(Func<Task> action)
    {
        try
        {
            await action();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Failed to load audit log:\n{ex.Message}",
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
