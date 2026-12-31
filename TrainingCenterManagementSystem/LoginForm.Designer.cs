using System.Drawing;
using System.Windows.Forms;

namespace TrainingCenterManagementSystem
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel loginCardPanel;
        private Label applicationTitleLabel;
        private Label loginSubtitleLabel;
        private Label usernameLabel;
        private TextBox usernameTextBox;
        private Label passwordLabel;
        private TextBox passwordTextBox;
        private Button loginButton;
        private Button exitButton;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            loginCardPanel = new Panel();
            applicationTitleLabel = new Label();
            loginSubtitleLabel = new Label();
            usernameLabel = new Label();
            usernameTextBox = new TextBox();
            passwordLabel = new Label();
            passwordTextBox = new TextBox();
            loginButton = new Button();
            exitButton = new Button();
            loginCardPanel.SuspendLayout();
            SuspendLayout();
            // 
            // loginCardPanel
            // 
            loginCardPanel.Anchor = AnchorStyles.None;
            loginCardPanel.BackColor = Color.White;
            loginCardPanel.Controls.Add(applicationTitleLabel);
            loginCardPanel.Controls.Add(loginSubtitleLabel);
            loginCardPanel.Controls.Add(usernameLabel);
            loginCardPanel.Controls.Add(usernameTextBox);
            loginCardPanel.Controls.Add(passwordLabel);
            loginCardPanel.Controls.Add(passwordTextBox);
            loginCardPanel.Controls.Add(loginButton);
            loginCardPanel.Controls.Add(exitButton);
            loginCardPanel.Location = new Point(170, 90);
            loginCardPanel.Name = "loginCardPanel";
            loginCardPanel.Padding = new Padding(36);
            loginCardPanel.Size = new Size(560, 440);
            loginCardPanel.TabIndex = 0;
            // 
            // applicationTitleLabel
            // 
            applicationTitleLabel.Location = new Point(38, 34);
            applicationTitleLabel.Name = "applicationTitleLabel";
            applicationTitleLabel.Size = new Size(480, 48);
            applicationTitleLabel.TabIndex = 0;
            applicationTitleLabel.Text = "Training Center Management System";
            applicationTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // loginSubtitleLabel
            // 
            loginSubtitleLabel.Location = new Point(40, 88);
            loginSubtitleLabel.Name = "loginSubtitleLabel";
            loginSubtitleLabel.Size = new Size(475, 32);
            loginSubtitleLabel.TabIndex = 1;
            loginSubtitleLabel.Text = "Enter your credentials to continue.";
            // 
            // usernameLabel
            // 
            usernameLabel.Location = new Point(40, 146);
            usernameLabel.Name = "usernameLabel";
            usernameLabel.Size = new Size(450, 24);
            usernameLabel.TabIndex = 2;
            usernameLabel.Text = "Username";
            // 
            // usernameTextBox
            // 
            usernameTextBox.Location = new Point(40, 172);
            usernameTextBox.Name = "usernameTextBox";
            usernameTextBox.PlaceholderText = "Username";
            usernameTextBox.Size = new Size(470, 27);
            usernameTextBox.TabIndex = 3;
            // 
            // passwordLabel
            // 
            passwordLabel.Location = new Point(40, 220);
            passwordLabel.Name = "passwordLabel";
            passwordLabel.Size = new Size(450, 24);
            passwordLabel.TabIndex = 4;
            passwordLabel.Text = "Password";
            // 
            // passwordTextBox
            // 
            passwordTextBox.Location = new Point(40, 246);
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.PlaceholderText = "Password";
            passwordTextBox.Size = new Size(470, 27);
            passwordTextBox.TabIndex = 5;
            passwordTextBox.UseSystemPasswordChar = true;
            // 
            // loginButton
            // 
            loginButton.Location = new Point(40, 312);
            loginButton.Name = "loginButton";
            loginButton.Size = new Size(160, 38);
            loginButton.TabIndex = 6;
            loginButton.Text = "Login";
            // 
            // exitButton
            // 
            exitButton.Location = new Point(40, 366);
            exitButton.Name = "exitButton";
            exitButton.Size = new Size(100, 36);
            exitButton.TabIndex = 7;
            exitButton.Text = "Exit";
            // 
            // LoginForm
            // 
            ClientSize = new Size(900, 620);
            Controls.Add(loginCardPanel);
            MinimumSize = new Size(760, 540);
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Training Center Management System";
            loginCardPanel.ResumeLayout(false);
            loginCardPanel.PerformLayout();
            ResumeLayout(false);
        }
    }
}
