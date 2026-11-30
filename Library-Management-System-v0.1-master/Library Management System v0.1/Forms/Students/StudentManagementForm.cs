using System.ComponentModel;
using Library_Management_System_v0._1.ViewModels;

namespace Library_Management_System_v0._1.Forms.Students
{
    public partial class StudentManagementForm : Form, IStudentManagementView
    {
        private string _searchTerm = string.Empty;
        private readonly FormDataRefresh _updates;
        private StudentManagementPresenter? _presenter;
        private int selectedStudentID;
        private readonly int _actorID;

        public StudentManagementForm() : this(0) { }

        public StudentManagementForm(int actorID)
        {
            InitializeComponent();
            _actorID = actorID;
            ConfigureGrid();

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode)
            {
                _updates = null!;
                return;
            }

            // Designer preview rows are replaced with repository data at runtime.
            dgvStudents.Rows.Clear();
            _updates = new FormDataRefresh(this, LibraryData.Students | LibraryData.Loans, LoadStudents);
        }

        internal void AttachPresenter(StudentManagementPresenter presenter) => _presenter = presenter;

        bool IStudentManagementView.ShowArchived => chkArchived.Checked;
        string IStudentManagementView.SearchTerm => _searchTerm;

        void IStudentManagementView.BindStudents(IReadOnlyList<StudentListItemViewModel> students)
        {
            dgvStudents.DataSource = students.ToList();
            ConfigureGrid();
            StyleStudentColumns();
            // Nothing is selected until the librarian clicks a row, like the design.
            dgvStudents.CurrentCell = null;
            dgvStudents.ClearSelection();
        }

        /// <summary>Shows only avatar + name, username and borrowed count, as in the design.</summary>
        private void StyleStudentColumns()
        {
            // Hidden columns still hold their values, so row.Cells["UserID"] keeps working.
            HideColumn("UserID");
            HideColumn("Role");
            ConfigureColumn("FullName", "Student accounts", 0, 45F);
            ConfigureColumn("Username", "Username", 1, 35F);
            ConfigureColumn("Borrowed", "Borrowed", -1, 20F);
        }

        private void HideColumn(string name)
        {
            if (dgvStudents.Columns.Contains(name)) dgvStudents.Columns[name]!.Visible = false;
        }

        private void ConfigureColumn(string name, string header, int displayIndex, float fillWeight)
        {
            if (!dgvStudents.Columns.Contains(name)) return;
            DataGridViewColumn column = dgvStudents.Columns[name]!;
            column.HeaderText = header;
            column.FillWeight = fillWeight;
            if (displayIndex >= 0) column.DisplayIndex = displayIndex;
        }

        private void ConfigureGrid()
        {
            dgvStudents.ReadOnly = true;
            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.AllowUserToDeleteRows = false;
            dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.MultiSelect = false;
            dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudents.RowTemplate.Height = 54;
        }

        private async Task LoadStudents()
        {
            if (_presenter is null) return;
            await _presenter.LoadAsync(_updates.Token);
        }

        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvStudents.Rows[e.RowIndex];
            selectedStudentID = Convert.ToInt32(row.Cells["UserID"].Value);
            txtUsername.Text = row.Cells["Username"].Value?.ToString() ?? string.Empty;
            txtPassword.Clear();
            txtFullName.Text = row.Cells["FullName"].Value?.ToString() ?? string.Empty;
            txtPassword.PlaceholderText = "Leave blank to keep current";
            btnAdd.Enabled = !chkArchived.Checked;
            btnUpdate.Enabled = !chkArchived.Checked;
            btnDelete.Enabled = !chkArchived.Checked;
            btnRestore.Enabled = chkArchived.Checked;
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            await _updates.RunAsync(async () =>
            {
                if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text) ||
                    string.IsNullOrWhiteSpace(txtFullName.Text))
                {
                    MessageBox.Show(this, "Please fill in all fields.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (_presenter is null) return;

                try
                {
                    bool added = await _presenter.AddAsync(txtUsername.Text.Trim(), txtFullName.Text.Trim(), txtPassword.Text, _updates.Token);
                    if (!added)
                    {
                        MessageBox.Show(this, "That username already exists.", "Username Exists", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    MessageBox.Show(this, "Student added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                }
                catch (OperationCanceledException) { throw; }
                catch (Exception error)
                {
                    MessageBox.Show(this, ApplicationDiagnostics.FailureMessage(error, "Add student"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }, writes: true);
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            await _updates.RunAsync(async () =>
            {
                if (selectedStudentID == 0)
                {
                    MessageBox.Show(this, "Please select a student first.", "No Student Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (txtPassword.Text.Length > 0 && string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    MessageBox.Show(this, "A new password cannot contain only spaces. Leave the field empty to keep the current password.",
                        "Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtFullName.Text))
                {
                    MessageBox.Show(this, "Please fill in all fields.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (_presenter is null) return;

                try
                {
                    bool updated = await _presenter.UpdateAsync(selectedStudentID, txtUsername.Text.Trim(), txtFullName.Text.Trim(),
                        txtPassword.Text.Length == 0 ? null : txtPassword.Text, _updates.Token);
                    if (!updated)
                    {
                        MessageBox.Show(this, "That username is already being used.", "Username Exists", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    MessageBox.Show(this, "Student updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                }
                catch (OperationCanceledException) { throw; }
                catch (Exception error)
                {
                    MessageBox.Show(this, ApplicationDiagnostics.FailureMessage(error, "Update student"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }, writes: true);
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            await _updates.RunAsync(async () =>
            {
                int id = selectedStudentID;
                if (id == 0) { MessageBox.Show(this, "Select a record first."); return; }
                if (MessageBox.Show(this, "Archive this record? It will be hidden from active lists. Its history is preserved and it can be restored.",
                    "Archive", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                await SetStudentActiveAsync(id, false);
            }, writes: true);
        }

        private async void btnRestore_Click(object sender, EventArgs e)
        {
            await _updates.RunAsync(async () =>
            {
                int id = selectedStudentID;
                if (id == 0) { MessageBox.Show(this, "Select a record first."); return; }
                if (MessageBox.Show(this, "Restore this record to active use?", "Restore", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                await SetStudentActiveAsync(id, true);
            }, writes: true);
        }

        private async Task SetStudentActiveAsync(int id, bool active)
        {
            if (_presenter is null) return;
            try
            {
                await _presenter.SetActiveAsync(_actorID, id, active, _updates.Token);
                ClearFields();
                MessageBox.Show(this, active ? "Record restored successfully." : "Record archived successfully.",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArchiveOperationException exception)
            {
                MessageBox.Show(this, ApplicationDiagnostics.FailureMessage(exception, active ? "Restore student" : "Archive student"), active ? "Unable to restore" : "Unable to archive",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (OperationCanceledException) { throw; }
            catch (Exception error)
            {
                MessageBox.Show(this, ApplicationDiagnostics.FailureMessage(error, active ? "Restore student" : "Archive student"),
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void chkArchived_CheckedChanged(object sender, EventArgs e)
        {
            ClearFields();
            btnAdd.Enabled = !chkArchived.Checked;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            btnRestore.Enabled = false;
            await _updates.RefreshAsync();
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            _searchTerm = txtSearch.Text.Trim();
            await _updates.RefreshAsync();
        }

        private void ClearFields()
        {
            selectedStudentID = 0;
            txtUsername.Clear();
            txtPassword.Clear();
            txtFullName.Clear();
            txtPassword.PlaceholderText = "Required for new accounts";
            btnAdd.Enabled = !chkArchived.Checked;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            btnRestore.Enabled = false;
            dgvStudents.ClearSelection();
            txtUsername.Focus();
        }

        private void btnTogglePassword_Click(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !txtPassword.UseSystemPasswordChar;
            btnTogglePassword.Text = txtPassword.UseSystemPasswordChar ? "Show" : "Hide";
        }

    }
}
