using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using PICKLEZONE.Data;
using PICKLEZONE.Models;

namespace PICKLEZONE
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            this.Controls.Clear();
            BuildLoginForm();
        }

        private void BuildLoginForm()
        {
            this.Text = "PICKLEZONE - Login";
            this.Size = new Size(450, 650); // Made slightly taller for test button
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(240, 242, 245);

            // Main Panel (centered)
            Panel mainPanel = new Panel();
            mainPanel.Size = new Size(400, 550); // Made taller for test button
            mainPanel.Location = new Point((this.ClientSize.Width - 400) / 2, (this.ClientSize.Height - 550) / 2);
            mainPanel.BackColor = Color.White;
            mainPanel.BorderStyle = BorderStyle.None;
            this.Controls.Add(mainPanel);

            int currentY = 30;

            // Logo / App Name
            Label lblLogo = new Label();
            lblLogo.Text = "🏓 PICKLEZONE";
            lblLogo.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            lblLogo.ForeColor = Color.FromArgb(44, 62, 80);
            lblLogo.Size = new Size(350, 50);
            lblLogo.Location = new Point(25, currentY);
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            mainPanel.Controls.Add(lblLogo);

            currentY += 60;

            // Subtitle
            Label lblSubtitle = new Label();
            lblSubtitle.Text = "Pickleball Court Rental CRM";
            lblSubtitle.Font = new Font("Segoe UI", 10);
            lblSubtitle.ForeColor = Color.FromArgb(127, 140, 141);
            lblSubtitle.Size = new Size(350, 20);
            lblSubtitle.Location = new Point(25, currentY);
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            mainPanel.Controls.Add(lblSubtitle);

            currentY += 50;

            // Username/Email Label
            Label lblUser = new Label();
            lblUser.Text = "Email";
            lblUser.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblUser.ForeColor = Color.FromArgb(44, 62, 80);
            lblUser.Location = new Point(25, currentY);
            lblUser.Size = new Size(350, 20);
            mainPanel.Controls.Add(lblUser);

            currentY += 25;

            // Username TextBox
            TextBox txtUser = new TextBox();
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(350, 40);
            txtUser.Location = new Point(25, currentY);
            txtUser.Font = new Font("Segoe UI", 12);
            txtUser.BorderStyle = BorderStyle.FixedSingle;
            txtUser.BackColor = Color.FromArgb(250, 250, 250);
            mainPanel.Controls.Add(txtUser);

            currentY += 50;

            // Password Label
            Label lblPassword = new Label();
            lblPassword.Text = "Password";
            lblPassword.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblPassword.ForeColor = Color.FromArgb(44, 62, 80);
            lblPassword.Location = new Point(25, currentY);
            lblPassword.Size = new Size(350, 20);
            mainPanel.Controls.Add(lblPassword);

            currentY += 25;

            // Password TextBox
            TextBox txtPassword = new TextBox();
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(350, 40);
            txtPassword.Location = new Point(25, currentY);
            txtPassword.Font = new Font("Segoe UI", 12);
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.BackColor = Color.FromArgb(250, 250, 250);
            txtPassword.PasswordChar = '*';
            mainPanel.Controls.Add(txtPassword);

            currentY += 40;

            // Show Password Checkbox
            CheckBox chkShowPassword = new CheckBox();
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Text = "Show Password";
            chkShowPassword.Font = new Font("Segoe UI", 9);
            chkShowPassword.ForeColor = Color.FromArgb(127, 140, 141);
            chkShowPassword.Location = new Point(25, currentY);
            chkShowPassword.Size = new Size(120, 25);
            chkShowPassword.CheckedChanged += (s, e) => {
                txtPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '*';
            };
            mainPanel.Controls.Add(chkShowPassword);

            currentY += 50;

            // Login Button
            Button btnLogin = new Button();
            btnLogin.Name = "btnLogin";
            btnLogin.Text = "LOGIN";
            btnLogin.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnLogin.Size = new Size(350, 45);
            btnLogin.Location = new Point(25, currentY);
            btnLogin.BackColor = Color.FromArgb(52, 152, 219);
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.Click += (sender, e) => Login(txtUser, txtPassword);

            // Hover effect
            btnLogin.MouseEnter += (s, e) => btnLogin.BackColor = Color.FromArgb(41, 128, 185);
            btnLogin.MouseLeave += (s, e) => btnLogin.BackColor = Color.FromArgb(52, 152, 219);

            mainPanel.Controls.Add(btnLogin);

            currentY += 60;

            // Footer
            Label lblFooter = new Label();
            lblFooter.Text = "© 2026 PICKLEZONE CRM System";
            lblFooter.Font = new Font("Segoe UI", 8);
            lblFooter.ForeColor = Color.FromArgb(189, 195, 199);
            lblFooter.Size = new Size(350, 20);
            lblFooter.Location = new Point(25, currentY);
            lblFooter.TextAlign = ContentAlignment.MiddleCenter;
            mainPanel.Controls.Add(lblFooter);
        }

        private void TestMonsterConnection()
        {
            try
            {
                using (var context = new ApplicationDbContext())
                {
                    context.Database.Connection.Open();
                    MessageBox.Show("✅ Successfully connected to MonsterASP database!\n\n" +
                                  $"Server: db44333.databaseasp.net\n" +
                                  $"Database: db44333\n" +
                                  $"Status: Connected",
                                  "Connection Success",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Information);
                    context.Database.Connection.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Connection failed:\n{ex.Message}\n\n" +
                               "Please check:\n" +
                               "1. Remote Access is ENABLED in MonsterASP control panel\n" +
                               "2. Password is correct in App.config\n" +
                               "3. Internet connection is working",
                               "Connection Error",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Error);
            }
        }

        private void Login(TextBox txtUser, TextBox txtPassword)
        {
            if (string.IsNullOrWhiteSpace(txtUser.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                ShowMessage("Please enter email and password.", "Validation Error", MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var context = new ApplicationDbContext())
                {
                    var user = context.Users
                        .FirstOrDefault(u => u.Email == txtUser.Text &&
                                            u.PasswordHash == txtPassword.Text &&
                                            u.IsActive);

                    if (user != null)
                    {
                        ShowMessage($"Welcome, {user.FullName}!", "Login Successful", MessageBoxIcon.Information);

                        if (user.Role == UserRole.Admin)
                        {
                            DashboardForm dashboard = new DashboardForm(user);
                            dashboard.Show();
                        }
                        else if (user.Role == UserRole.Organizer)
                        {
                            OrganizerDashboardForm organizerDashboard = new OrganizerDashboardForm(user);
                            organizerDashboard.Show();
                        }
                        else if (user.Role == UserRole.Staff)
                        {
                            StaffDashboardForm staffDashboard = new StaffDashboardForm(user);
                            staffDashboard.Show();
                        }

                        this.Hide();
                    }
                    else
                    {
                        ShowMessage("Invalid email or password.", "Login Failed", MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Database error: {ex.Message}", "Error", MessageBoxIcon.Error);
            }
        }

        private void ShowMessage(string text, string caption, MessageBoxIcon icon)
        {
            MessageBox.Show(text, caption, MessageBoxButtons.OK, icon);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}