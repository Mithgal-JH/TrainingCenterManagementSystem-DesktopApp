using System.Windows.Forms;
using TrainingCenterManagementSystem.Database;
using TrainingCenterManagementSystem.Services;

namespace TrainingCenterManagementSystem
{
    public partial class LoginForm : Form
    {
        private readonly TrainingCenterDbContext _context;
        private readonly AuthService _authService;

        internal LoginForm(TrainingCenterDbContext context, string? adminUsername, string? adminPassword)
        {
            InitializeComponent();
            PremiumUi.ApplyLoginStyle(this);

            _context = context;
            _authService = new AuthService(context, adminUsername, adminPassword);
            loginButton.Click += LoginButton_Click;
            exitButton.Click += ExitButton_Click;
        }

        private void ExitButton_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void LoginButton_Click(object? sender, EventArgs e)
        {
            UserRole role = _authService.Login(
                usernameTextBox.Text.Trim(),
                passwordTextBox.Text);

            switch (role)
            {
                case UserRole.Admin:
                    OpenDashboard(new AdminDashboard(_context));
                    break;

                case UserRole.Secretary:
                    OpenDashboard(new SecretaryDashboard(_context));
                    break;

                default:
                    MessageBox.Show(
                        "Incorrect username or password.",
                        "Login failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    break;
            }
        }

        private void OpenDashboard(Form dashboard)
        {
            using (dashboard)
            {
                Hide();
                dashboard.ShowDialog();
                passwordTextBox.Clear();
                Show();
            }
        }
    }
}