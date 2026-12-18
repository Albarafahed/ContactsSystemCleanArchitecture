using System.Drawing;
using ContactsSystemWinForms.UI;

namespace ContactsSystemWinForms
{
    public partial class frmListContacts : Form
    {
        private readonly ContactsApiClient _contacts;
        private readonly IFormNavigator _navigator;
        private readonly SessionStore _session;
        private readonly MenuStrip _menu = new();
        private List<ContactDto> _allContacts = new();

        public frmListContacts(ContactsApiClient contacts, IFormNavigator navigator, SessionStore session)
        {
            InitializeComponent();

            _contacts = contacts;
            _navigator = navigator;
            _session = session;
            BuildAdminMenu();

            //pnlHeader.BackColor = UiTheme.Navy;
            //lblTitle.ForeColor = Color.White;
            //pnlSearch.BackColor = UiTheme.Tint;
            //button1.Text = "Refresh";

            // Search boxes: textBox1 = Name, textBox2 = Phone, textBox3 = Email.
            textBox1.TextChanged += (_, _) => ApplyFilter();
            textBox2.TextChanged += (_, _) => ApplyFilter();
            textBox3.TextChanged += (_, _) => ApplyFilter();

            dgvAllContacts.CellDoubleClick += (_, e) =>
            {
                if (e.RowIndex >= 0) OpenEditor(SelectedContactId());
            };
            dgvAllContacts.CellMouseDown += (_, e) =>
            {
                // Right-click should act on the row under the pointer, so the context menu targets it.
                if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
                {
                    dgvAllContacts.ClearSelection();
                    dgvAllContacts.Rows[e.RowIndex].Selected = true;
                    dgvAllContacts.CurrentCell = dgvAllContacts.Rows[e.RowIndex].Cells[0];
                }
            };
        }

        /// <summary>Shows the signed-in user in the title. Admins also get an Administration menu.</summary>
        private void BuildAdminMenu()
        {
            var user = _session.CurrentUser;
            Text = user is null ? "Contacts" : $"Contacts - {user.Email} ({user.Role})";

            if (user?.Role != "Admin") return;

            var manageUsers = new ToolStripMenuItem("Manage Users", null, (_, _) => _navigator.ShowDialog<frmManageUsers>());
            var auditLog = new ToolStripMenuItem("Audit Log", null, (_, _) => _navigator.ShowDialog<frmAuditLogs>(0));
            var administration = new ToolStripMenuItem("Administration");
            administration.DropDownItems.AddRange(new ToolStripItem[] { manageUsers, auditLog });

            _menu.Items.Add(administration);
            _menu.Dock = DockStyle.Top;
            Controls.Add(_menu);
            MainMenuStrip = _menu;
        }

        private async Task RefreshContactsListAsync()
        {
            _allContacts = await _contacts.GetAllAsync();
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            var name = textBox1.Text.Trim();
            var phone = textBox2.Text.Trim();
            var email = textBox3.Text.Trim();

            var filtered = _allContacts.Where(c =>
                (name.Length == 0 || $"{c.FirstName} {c.LastName}".Contains(name, StringComparison.OrdinalIgnoreCase)) &&
                (phone.Length == 0 || c.Phone.Contains(phone, StringComparison.OrdinalIgnoreCase)) &&
                (email.Length == 0 || c.Email.Contains(email, StringComparison.OrdinalIgnoreCase)))
                .ToList();

            BindContacts(filtered);
        }

        private void BindContacts(List<ContactDto> items)
        {
            var selectedId = SelectedContactId();

            dgvAllContacts.DataSource = items;
            ConfigureColumns();

            if (selectedId is int id)
            {
                foreach (DataGridViewRow row in dgvAllContacts.Rows)
                {
                    if (row.DataBoundItem is ContactDto c && c.ContactId == id)
                    {
                        row.Selected = true;
                        dgvAllContacts.CurrentCell = row.Cells[0];
                        break;
                    }
                }
            }
        }

        private void ConfigureColumns()
        {
            SetColumn("ContactId", "ID", visible: true);
            SetColumn("FirstName", "First Name", visible: true);
            SetColumn("LastName", "Last Name", visible: true);
            SetColumn("Email", "Email", visible: true);
            SetColumn("Phone", "Phone", visible: true);
            SetColumn("Address", "Address", visible: true);
            SetColumn("DateOfBirth", "Date of Birth", visible: true);
            SetColumn("CountryId", "Country", visible: false);
            SetColumn("ImagePath", "Image", visible: false);

            if (dgvAllContacts.Columns["DateOfBirth"] is { } dob)
                dob.DefaultCellStyle.Format = "yyyy-MM-dd";
        }

        private void SetColumn(string name, string header, bool visible)
        {
            if (dgvAllContacts.Columns[name] is not { } column) return;
            column.HeaderText = header;
            column.Visible = visible;
        }

        private int? SelectedContactId()
            => dgvAllContacts.CurrentRow?.DataBoundItem is ContactDto c ? c.ContactId : null;

        private async Task RunSafeAsync(Func<Task> action, string errorTitle)
        {
            try
            {
                await action();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{errorTitle}:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenEditor(int? contactId)
        {
            if (contactId is null) return;
            _navigator.ShowDialog<frmAddEditContact>(contactId.Value);
        }

        private async void btnAddNewContact_Click(object sender, EventArgs e)
        {
            OpenEditor(-1);
            await RunSafeAsync(RefreshContactsListAsync, "Failed to refresh contacts");
        }

        private async void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (SelectedContactId() is null) return;
            OpenEditor(SelectedContactId());
            await RunSafeAsync(RefreshContactsListAsync, "Failed to refresh contacts");
        }

        private async void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (SelectedContactId() is not int contactId) return;

            if (MessageBox.Show(
                $"Are you sure you want to delete contact [{contactId}]?",
                "Confirm Delete",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question) != DialogResult.OK)
            {
                return;
            }

            await RunSafeAsync(async () =>
            {
                var deleted = await _contacts.DeleteAsync(contactId);
                MessageBox.Show(
                    deleted ? "Contact deleted successfully." : "Contact was not found (it may already be deleted).",
                    "Delete",
                    MessageBoxButtons.OK,
                    deleted ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                await RefreshContactsListAsync();
            }, "Delete failed");
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            await RunSafeAsync(RefreshContactsListAsync, "Failed to refresh contacts");
        }

        private async void frmListContacts_Shown(object sender, EventArgs e)
        {
            await RunSafeAsync(RefreshContactsListAsync, "Failed to load contacts");
        }

        private void frmListContacts_Load(object sender, EventArgs e)
        {
        }
    }
}
