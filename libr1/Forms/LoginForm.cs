using System;
using System.Drawing;
using System.Windows.Forms;
using libr1.Services;

namespace libr1.Forms
{
    public partial class LoginForm : Form
    {
        private AuthService _authService;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnCancel;
        private Label lblError;

        public bool IsAuthenticated { get; private set; } = false;

        public LoginForm(AuthService authService)
        {
            _authService = authService;
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Text = "Авторизация - Библиотечная система";
            this.Size = new Size(400, 250);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Panel mainPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };

            Label lblTitle = new Label
            {
                Text = "Вход в систему",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 50
            };

            Label lblUsername = new Label { Text = "Логин:", Location = new Point(20, 80), Size = new Size(80, 25) };
            txtUsername = new TextBox { Location = new Point(110, 80), Size = new Size(230, 25) };

            Label lblPassword = new Label { Text = "Пароль:", Location = new Point(20, 115), Size = new Size(80, 25) };
            txtPassword = new TextBox { Location = new Point(110, 115), Size = new Size(230, 25), PasswordChar = '*' };

            lblError = new Label
            {
                ForeColor = Color.Red,
                Location = new Point(20, 150),
                Size = new Size(320, 25),
                TextAlign = ContentAlignment.MiddleCenter
            };

            btnLogin = new Button { Text = "Войти", Location = new Point(110, 180), Size = new Size(100, 30) };
            btnLogin.Click += BtnLogin_Click;

            btnCancel = new Button { Text = "Отмена", Location = new Point(240, 180), Size = new Size(100, 30) };
            btnCancel.Click += (s, e) => Close();

            mainPanel.Controls.Add(lblTitle);
            mainPanel.Controls.Add(lblUsername);
            mainPanel.Controls.Add(txtUsername);
            mainPanel.Controls.Add(lblPassword);
            mainPanel.Controls.Add(txtPassword);
            mainPanel.Controls.Add(lblError);
            mainPanel.Controls.Add(btnLogin);
            mainPanel.Controls.Add(btnCancel);

            this.Controls.Add(mainPanel);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "Введите логин и пароль";
                return;
            }

            if (_authService.Login(username, password))
            {
                IsAuthenticated = true;
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                lblError.Text = "Неверный логин или пароль";
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }
    }
}