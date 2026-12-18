
using ContactsSystemWinForms.UI;

namespace ContactsSystemWinForms;

public partial class frmManageUsers : Form
{
    private readonly UsersApiClient _users;
    private readonly CountriesApiClient _countries;
    private readonly IFormNavigator _navigator;
    private readonly SessionStore _session;

    public frmManageUsers(
        UsersApiClient users,
        CountriesApiClient countries,
        IFormNavigator navigator,
        SessionStore session)
    {
        _users = users;
        _countries = countries;
        _navigator = navigator;
        _session = session;

        InitializeComponent();

        UpdateActionButtons();
    }

    // =========================================================
    // Selection
    // =========================================================

    private UserManagementDto? Selected()
        => grid.CurrentRow?.DataBoundItem as UserManagementDto;

    private bool IsSelf(UserManagementDto user)
        => _session.CurrentUser is not null &&
           _session.CurrentUser.UserId == user.UserId;

    private void UpdateActionButtons()
    {
        var user = Selected();

        var hasSelection = user is not null;
        var isSelf = user is not null && IsSelf(user);

        btnRole.Enabled = hasSelection && !isSelf;
        btnActivate.Enabled = hasSelection && user is not null && !user.IsActive;
        btnDeactivate.Enabled = hasSelection && !isSelf && user is not null && user.IsActive;
        btnDetails.Enabled = hasSelection;
        btnAudit.Enabled = hasSelection;
    }

    // =========================================================
    // Load Users
    // =========================================================

    private async void frmManageUsers_Shown(object? sender, EventArgs e)
    {
        await RunSafeAsync(
            LoadUsersAsync,
            "Failed to load users");
    }

    private async Task LoadUsersAsync()
    {
        var selectedId = Selected()?.UserId;

        var users = await _users.GetAllAsync();

        grid.DataSource = users;

        ConfigureColumns();

        if (selectedId is int id)
        {
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.DataBoundItem is UserManagementDto user &&
                    user.UserId == id)
                {
                    row.Selected = true;
                    grid.CurrentCell = row.Cells[0];
                    break;
                }
            }
        }

        lblStatus.Text = $"{users.Count} user(s)";

        UpdateActionButtons();
    }

    private void ConfigureColumns()
    {
        SetColumn("UserId", "User ID");
        SetColumn("ContactId", "Contact ID");
        SetColumn("FirstName", "First Name");
        SetColumn("LastName", "Last Name");
        SetColumn("Email", "Email");
        SetColumn("Role", "Role");
        SetColumn("IsActive", "Active");

        if (grid.Columns["IsActive"] is { } activeColumn)
        {
            activeColumn.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
        }
    }

    private void SetColumn(string name, string header)
    {
        if (grid.Columns[name] is not { } column)
            return;

        column.HeaderText = header;
        column.Visible = true;
    }

    // =========================================================
    // Error Handling
    // =========================================================

    private async Task RunSafeAsync(
        Func<Task> action,
        string errorTitle)
    {
        try
        {
            await action();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"{errorTitle}:\n{ex.Message}",
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);

            lblStatus.Text = errorTitle;
        }
    }

    // =========================================================
    // Refresh
    // =========================================================

    private async void btnRefresh_Click(object? sender, EventArgs e)
    {
        await RunSafeAsync(
            LoadUsersAsync,
            "Failed to load users");
    }

    // =========================================================
    // Add User
    // =========================================================

    private async void btnAdd_Click(object? sender, EventArgs e)
    {
        await RunSafeAsync(async () =>
        {
            var countries = await _countries.GetAllAsync();

            if (countries.Count == 0)
            {
                MessageBox.Show(
                    "No countries are available. Add countries before creating users.",
                    "Add User",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (_navigator.ShowDialog<frmRegister>(countries) ==
                DialogResult.OK)
            {
                await LoadUsersAsync();
                lblStatus.Text = "User created successfully.";
            }

        }, "Failed to add user");
    }

    // =========================================================
    // Change Role
    // =========================================================

    private async void btnRole_Click(object? sender, EventArgs e)
    {
        if (Selected() is not { } user)
            return;

        if (IsSelf(user))
        {
            MessageBox.Show(
                "You cannot change your own role from this screen.",
                "Change Role",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            return;
        }

        var newRole = user.Role == "Admin"
            ? "User"
            : "Admin";

        if (MessageBox.Show(
                $"Change {user.Email} from {user.Role} to {newRole}?",
                "Change Role",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question) != DialogResult.OK)
            return;

        await RunSafeAsync(async () =>
        {
            await _users.ChangeRoleAsync(user.UserId, newRole);

            await LoadUsersAsync();

            lblStatus.Text =
                $"Role of {user.Email} changed to {newRole}.";

        }, "Failed to change role");
    }

    // =========================================================
    // Activate
    // =========================================================

    private async void btnActivate_Click(object? sender, EventArgs e)
    {
        if (Selected() is not { } user)
            return;

        if (user.IsActive)
            return;

        await RunSafeAsync(async () =>
        {
            await _users.ActivateAsync(user.UserId);

            await LoadUsersAsync();

            lblStatus.Text = $"{user.Email} activated.";

        }, "Failed to activate user");
    }

    // =========================================================
    // Deactivate
    // =========================================================

    private async void btnDeactivate_Click(object? sender, EventArgs e)
    {
        if (Selected() is not { } user)
            return;

        if (IsSelf(user))
        {
            MessageBox.Show(
                "You cannot deactivate your own account.",
                "Deactivate",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            return;
        }

        if (!user.IsActive)
            return;

        if (MessageBox.Show(
                $"Deactivate {user.Email}? They will not be able to sign in.",
                "Deactivate",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Warning) != DialogResult.OK)
            return;

        await RunSafeAsync(async () =>
        {
            await _users.DeactivateAsync(user.UserId);

            await LoadUsersAsync();

            lblStatus.Text = $"{user.Email} deactivated.";

        }, "Failed to deactivate user");
    }

    // =========================================================
    // Details
    // =========================================================

    private async void btnDetails_Click(object? sender, EventArgs e)
    {
        if (Selected() is not { } user)
            return;

        await RunSafeAsync(async () =>
        {
            var details = await _users.GetByIdAsync(user.UserId);

            if (details is null)
            {
                MessageBox.Show(
                    "This user no longer exists.",
                    "Details",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                await LoadUsersAsync();
                return;
            }

            MessageBox.Show(
                $"User ID: {details.UserId}\n" +
                $"Contact ID: {details.ContactId}\n" +
                $"Name: {details.FirstName} {details.LastName}\n" +
                $"Email: {details.Email}\n" +
                $"Role: {details.Role}\n" +
                $"Active: {(details.IsActive ? "Yes" : "No")}",
                "User Details",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

        }, "Failed to load details");
    }

    // =========================================================
    // Audit Log
    // =========================================================

    private void btnAudit_Click(object? sender, EventArgs e)
    {
        if (Selected() is not { } user)
            return;

        _navigator.ShowDialog<frmAuditLogs>(user.UserId);
    }

    // =========================================================
    // Grid Selection
    // =========================================================

    private void grid_SelectionChanged(object? sender, EventArgs e)
    {
        UpdateActionButtons();
    }

    // =========================================================
    // Close
    // =========================================================

    private void btnClose_Click(object? sender, EventArgs e)
    {
        Close();
    }
}
