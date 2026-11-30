using System.ComponentModel;

namespace Library_Management_System_v0._1.Forms.Authentication
{
    public partial class Form1 : Form, ILoginView
    {
        private readonly FormDataRefresh _updates;
        private LoginPresenter? _presenter;
        private Func<AuthenticatedAccount, StudentDashboard>? _studentDashboardFactory;
        private Func<AuthenticatedAccount, LibrarianDashboard>? _librarianDashboardFactory;
        private Func<SignUpForm>? _signUpFormFactory;
        private Action? _sessionEnded;

        public Form1()
        {
            InitializeComponent();
            // The Designer constructs the form without an application presenter.
            _updates = LicenseManager.UsageMode == LicenseUsageMode.Designtime
                ? null!
                : new FormDataRefresh(this, LibraryData.None, () => Task.CompletedTask);
        }

        internal void AttachPresenter(LoginPresenter presenter) => _presenter = presenter;
        internal void AttachSessionEnded(Action callback) => _sessionEnded = callback;
        internal void AttachStudentDashboardFactory(Func<AuthenticatedAccount, StudentDashboard> factory) =>
            _studentDashboardFactory = factory;
        internal void AttachSignUpFormFactory(Func<SignUpForm> factory) => _signUpFormFactory = factory;
        internal void AttachLibrarianDashboardFactory(Func<AuthenticatedAccount, LibrarianDashboard> factory) =>
            _librarianDashboardFactory = factory;

        string ILoginView.Username => txtUsername.Text;
        string ILoginView.Password => txtPassword.Text;

        private void txtPassword_IconRightClick(object? sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !txtPassword.UseSystemPasswordChar;
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            if (_presenter is null)
                return;

            await _updates.RunAsync(
                () => _presenter.LoginAsync(_updates.Token),
                writes: true);
        }

        void ILoginView.SetValidationMessage(string message) => lblLoginError.Text = message;

        void ILoginView.ShowMissingCredentials()
        {
            MessageBox.Show(
                "Please enter your username and password.",
                "Login",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        void ILoginView.ShowInvalidCredentials()
        {
            MessageBox.Show(
                "Invalid username or password.",
                "Login Failed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        void ILoginView.ShowAuthenticationError(Exception exception)
        {
            using var diagnostics = new AccountOperationDiagnostics("Login");
            diagnostics.Mark("Authenticate account");
            MessageBox.Show(
                diagnostics.FailureMessage(exception),
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        void ILoginView.ClearPassword() => txtPassword.Clear();

        void ILoginView.OpenDashboard(AuthenticatedAccount account)
        {
            Form? dashboard = account.Role switch
            {
                "Student" => _studentDashboardFactory?.Invoke(account) ?? new StudentDashboard(account.UserID, account.FullName),
                "Librarian" => _librarianDashboardFactory?.Invoke(account) ?? new LibrarianDashboard(account.UserID, account.FullName),
                "Admin" => _librarianDashboardFactory?.Invoke(account) ?? new LibrarianDashboard(account.UserID, account.FullName),
                _ => null
            };

            if (dashboard != null)
            {
                dashboard.FormClosed += (s, args) =>
                {
                    _sessionEnded?.Invoke();
                    if (!IsDisposed)
                    {
                        txtPassword.Clear();
                        txtPassword.UseSystemPasswordChar = true;
                        Show();
                    }
                };
                dashboard.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show(
                    $"No dashboard is configured for the role: {account.Role}",
                    "Unsupported User Role",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            using SignUpForm signUpForm = _signUpFormFactory?.Invoke() ?? new SignUpForm();
            signUpForm.ShowDialog(this);
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }
    }
}
