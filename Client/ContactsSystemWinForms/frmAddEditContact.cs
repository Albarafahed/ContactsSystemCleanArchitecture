using ContactsSystemWinForms.UI;

namespace ContactsSystemWinForms
{
    public partial class frmAddEditContact :Form
    {
        private readonly ContactsApiClient _contacts;
        private readonly CountriesApiClient _countries;

        public enum enMode
        {
            AddNew = 0,
            Update = 1
        }

        private enMode _mode;
        private int _contactId;
        private ContactDto? _contact;
        private string? _imagePath;

        public frmAddEditContact(
            ContactsApiClient contacts,
            CountriesApiClient countries,
            int contactId = -1)
        {
            InitializeComponent();

            _contacts = contacts;
            _countries = countries;
            _contactId = contactId;
            _mode = contactId == -1 ? enMode.AddNew : enMode.Update;

            //pnlHeader.BackColor = UiTheme.Navy;
            //pnlActions.BackColor = UiTheme.Tint;
            //pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;

            dtpDateOfBirth.MinDate = new DateTime(1900, 1, 1);
            dtpDateOfBirth.MaxDate = DateTime.Today;
        }

        /// <summary>Keeps a stored date inside the picker's range, so an odd value cannot throw.</summary>
        private DateTime ClampDate(DateTime value)
        {
            if (value < dtpDateOfBirth.MinDate) return dtpDateOfBirth.MinDate;
            if (value > dtpDateOfBirth.MaxDate) return dtpDateOfBirth.MaxDate;
            return value;
        }

        private async Task LoadDataAsync()
        {
            var countries = await _countries.GetAllAsync();
            cbCountry.DataSource = countries;
            cbCountry.DisplayMember = "CountryName";
            cbCountry.ValueMember = "CountryId";

            if (_mode == enMode.AddNew)
            {
                lblMode.Text = "Add New Contact";
                _contact = new ContactDto();
                return;
            }

            _contact = await _contacts.GetAsync(_contactId);
            if (_contact is null)
            {
                MessageBox.Show($"Contact with ID {_contactId} was not found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }

            lblMode.Text = $"Edit Contact ID = {_contactId}";
            lblContactID.Text = _contact.ContactId.ToString();
            txtFirstName.Text = _contact.FirstName;
            txtLastName.Text = _contact.LastName;
            txtEmail.Text = _contact.Email;
            txtPhone.Text = _contact.Phone;
            txtAddress.Text = _contact.Address;
            dtpDateOfBirth.Value = ClampDate(_contact.DateOfBirth);
            cbCountry.SelectedValue = _contact.CountryId;

            _imagePath = string.IsNullOrWhiteSpace(_contact.ImagePath) ? null : _contact.ImagePath;
            ShowImage(_imagePath);
        }

        /// <summary>Shows a local image. A missing or unreadable file clears the preview instead of failing.</summary>
        private void ShowImage(string? path)
        {
            pictureBox1.Image?.Dispose();
            pictureBox1.Image = null;

            var hasImage = !string.IsNullOrWhiteSpace(path) && File.Exists(path);
            llRemoveImage.Visible = hasImage;
            if (!hasImage) return;

            try
            {
                using var stream = File.OpenRead(path!);
                using var source = Image.FromStream(stream);
                pictureBox1.Image = new Bitmap(source);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not load the image:\n{ex.Message}", "Image Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                llRemoveImage.Visible = false;
            }
        }

        private async void frmAddEditContact_Load(object sender, EventArgs e)
        {
            try
            {
                await LoadDataAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load contact data:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (_contact is null)
            {
                MessageBox.Show("Contact is not loaded.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("First name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFirstName.Focus();
                return;
            }

            if (cbCountry.SelectedValue is not int countryId)
            {
                MessageBox.Show("Please select a country.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _contact.FirstName = txtFirstName.Text.Trim();
            _contact.LastName = txtLastName.Text.Trim();
            _contact.Email = txtEmail.Text.Trim();
            _contact.Phone = txtPhone.Text.Trim();
            _contact.Address = txtAddress.Text.Trim();
            _contact.DateOfBirth = dtpDateOfBirth.Value.Date;
            _contact.CountryId = countryId;
            _contact.ImagePath = _imagePath ?? string.Empty;

            btnSave.Enabled = false;
            try
            {
                var saved = await _contacts.SaveAsync(_contact);
                if (saved is null)
                {
                    MessageBox.Show("Data was not saved.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _contact = saved;
                _contactId = saved.ContactId;
                _mode = enMode.Update;
                lblMode.Text = $"Edit Contact ID = {saved.ContactId}";
                lblContactID.Text = saved.ContactId.ToString();
                MessageBox.Show("Data saved successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Save failed:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSave.Enabled = true;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void llOpenFileDialog_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                _imagePath = openFileDialog1.FileName;
                ShowImage(_imagePath);
            }
        }

        private void llRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            _imagePath = null;
            ShowImage(null);
        }
    }
}
