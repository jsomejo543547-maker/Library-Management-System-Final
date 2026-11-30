using System.ComponentModel;

namespace Library_Management_System_v0._1.Forms.Authentication
{
    public partial class SignUpForm : Form, IStudentRegistrationView
    {
        private readonly FormDataRefresh _updates;
        private StudentRegistrationPresenter? _presenter;


        public SignUpForm()
        {

            InitializeComponent();
            // Avoid subscribing design-time forms to application refresh events.
            _updates = LicenseManager.UsageMode == LicenseUsageMode.Designtime
                ? null!
                : new FormDataRefresh(this, LibraryData.None, () => Task.CompletedTask);

        }

        internal void AttachPresenter(StudentRegistrationPresenter presenter) => _presenter = presenter;

        private void txtPassword_IconRightClick(object? sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !txtPassword.UseSystemPasswordChar;
        }

        private void txtConfirmPassword_IconRightClick(object? sender, EventArgs e)
        {
            txtConfirmPassword.UseSystemPasswordChar = !txtConfirmPassword.UseSystemPasswordChar;
        }

        private void lblSignIn_Click(object? sender, EventArgs e) => Close();

        private void PasswordFields_TextChanged(object? sender, EventArgs e)
        {
            UpdatePasswordStrength();
            if (txtConfirmPassword.Text.Length > 0 && txtConfirmPassword.Text != txtPassword.Text)
            {
                txtConfirmPassword.BorderColor = Color.FromArgb(212, 80, 96);
                lblSignupError.Text = "Passwords do not match.";
            }
            else
            {
                txtConfirmPassword.BorderColor = Color.FromArgb(204, 184, 173);
                lblSignupError.Text = string.Empty;
            }
        }

        private void UpdatePasswordStrength()
        {
            string password = txtPassword.Text;
            int score = 0;
            if (password.Length >= 8) score++;
            if (password.Any(char.IsDigit)) score++;
            if (password.Any(char.IsUpper)) score++;
            if (password.Any(ch => !char.IsLetterOrDigit(ch))) score++;

            Color inactive = Color.FromArgb(243, 230, 213);
            Color active = score >= 3 ? Color.FromArgb(128, 0, 32) : Color.FromArgb(212, 80, 96);
            foreach (var segment in new[] { strengthBar1, strengthBar2, strengthBar3, strengthBar4 })
                segment.FillColor = score > 0 ? active : inactive;
            for (int i = score; i < 4; i++)
                new[] { strengthBar1, strengthBar2, strengthBar3, strengthBar4 }[i].FillColor = inactive;

            lblStrengthHint.Text = password.Length == 0
                ? "Tip: longer passwords with mixed characters are stronger."
                : "Strength (advisory): " + new[] { "Low", "Low", "Fair", "Good", "Strong" }[score];
        }

        void IStudentRegistrationView.ShowUsernameExists()
        {
            MessageBox.Show(this, "Username already exists.", "Sign Up", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        void IStudentRegistrationView.ShowRegistrationSuccess()
        {
            MessageBox.Show(this, "Student account created successfully!", "Sign Up Complete",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        void IStudentRegistrationView.ShowRegistrationError(Exception exception)
        {
            using var diagnostics = new AccountOperationDiagnostics("Sign up");
            diagnostics.Mark("Create student account");
            MessageBox.Show(this, diagnostics.FailureMessage(exception), "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        void IStudentRegistrationView.CloseAfterRegistration() => _updates.CloseWhenFinished();

        private async void button1_Click(object sender, EventArgs e)
        {
            await _updates.RunAsync(async () =>
            {
                string fullName = txtFullName.Text.Trim();
                string username = txtUsername.Text.Trim();
                string password = txtPassword.Text;
                string confirmPassword = txtConfirmPassword.Text;

                if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(username) ||
                    string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(confirmPassword))
                {
                    lblSignupError.Text = "Fill in every field to continue.";
                    MessageBox.Show(this, "Please complete all fields.", "Sign Up",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (password != confirmPassword)
                {
                    lblSignupError.Text = "Passwords do not match.";
                    txtConfirmPassword.BorderColor = Color.FromArgb(212, 80, 96);
                    MessageBox.Show(this, "Passwords do not match.", "Sign Up",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                txtConfirmPassword.BorderColor = Color.FromArgb(204, 184, 173);
                lblSignupError.Text = string.Empty;
                if (_presenter is null) return;
                await _presenter.RegisterAsync(new StudentRegistration(fullName, username, password), _updates.Token);
            }, writes: true);
        }

    }
}

