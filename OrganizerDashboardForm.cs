using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using PICKLEZONE.Data;
using PICKLEZONE.Models;
using Timer = System.Windows.Forms.Timer;

namespace PICKLEZONE
{
    public partial class OrganizerDashboardForm : Form
    {
        private User _currentUser;
        private ApplicationDbContext _context;
        private Timer? timer;
        private Panel sidebarPanel;
        private Panel mainContentPanel;
        private Button activeButton;

        // Sidebar buttons
        private Button btnDashboard;
        private Button btnTournaments;
        private Button btnCreateTournament;
        private Button btnOpenPlay;
        private Button btnParticipants;
        private Button btnMatches;
        private Button btnBracket;
        private Button btnReports;
        private Button btnLogout;

        public OrganizerDashboardForm(User user)
        {
            _currentUser = user;
            _context = new ApplicationDbContext();

            this.Text = "PICKLEZONE - Organizer Dashboard";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(240, 242, 245);

            BuildDashboard();
            LoadDashboardData();
        }

        private void BuildDashboard()
        {
            this.SuspendLayout();
            this.Controls.Clear();

            // ========== SIDEBAR ==========
            sidebarPanel = new Panel();
            sidebarPanel.BackColor = Color.FromArgb(44, 62, 80);
            sidebarPanel.Size = new Size(280, this.ClientSize.Height);
            sidebarPanel.Location = new Point(0, 0);
            sidebarPanel.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Bottom;
            this.Controls.Add(sidebarPanel);

            // Logo
            Label lblLogo = new Label();
            lblLogo.Text = "🏓 PICKLEZONE";
            lblLogo.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(30, 30);
            lblLogo.AutoSize = true;
            sidebarPanel.Controls.Add(lblLogo);

            // Organizer Info
            Panel infoPanel = new Panel();
            infoPanel.BackColor = Color.FromArgb(52, 73, 94);
            infoPanel.Size = new Size(280, 100);
            infoPanel.Location = new Point(0, 80);
            sidebarPanel.Controls.Add(infoPanel);

            Label lblName = new Label();
            lblName.Text = _currentUser.FullName;
            lblName.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblName.ForeColor = Color.White;
            lblName.Location = new Point(20, 25);
            lblName.AutoSize = true;
            infoPanel.Controls.Add(lblName);

            Label lblRole = new Label();
            lblRole.Text = "Tournament Organizer";
            lblRole.Font = new Font("Segoe UI", 10);
            lblRole.ForeColor = Color.FromArgb(189, 195, 199);
            lblRole.Location = new Point(20, 55);
            lblRole.AutoSize = true;
            infoPanel.Controls.Add(lblRole);

            // Sidebar buttons
            int buttonY = 200;
            int buttonHeight = 50;

            btnDashboard = CreateSidebarButton("📊  Dashboard", buttonY);
            btnDashboard.Click += (s, e) => { ShowDashboard(); SetActiveButton(btnDashboard); };
            sidebarPanel.Controls.Add(btnDashboard);
            buttonY += buttonHeight;

            btnTournaments = CreateSidebarButton("🏆  My Tournaments", buttonY);
            btnTournaments.Click += (s, e) => { ShowMyTournaments(); SetActiveButton(btnTournaments); };
            sidebarPanel.Controls.Add(btnTournaments);
            buttonY += buttonHeight;

            btnCreateTournament = CreateSidebarButton("➕  Create Tournament", buttonY);
            btnCreateTournament.Click += (s, e) => { ShowCreateTournament(); SetActiveButton(btnCreateTournament); };
            sidebarPanel.Controls.Add(btnCreateTournament);
            buttonY += buttonHeight;

            btnOpenPlay = CreateSidebarButton("🎯  Open Play Sessions", buttonY);
            btnOpenPlay.Click += (s, e) => { ShowOpenPlay(); SetActiveButton(btnOpenPlay); };
            sidebarPanel.Controls.Add(btnOpenPlay);
            buttonY += buttonHeight;

            btnParticipants = CreateSidebarButton("👥  Participants", buttonY);
            btnParticipants.Click += (s, e) => { ShowParticipants(); SetActiveButton(btnParticipants); };
            sidebarPanel.Controls.Add(btnParticipants);
            buttonY += buttonHeight;

            btnMatches = CreateSidebarButton("⚔️  Matches", buttonY);
            btnMatches.Click += (s, e) => { ShowMatches(); SetActiveButton(btnMatches); };
            sidebarPanel.Controls.Add(btnMatches);
            buttonY += buttonHeight;

            btnBracket = CreateSidebarButton("📊  Tournament Bracket", buttonY);
            btnBracket.Click += (s, e) => { ShowBracket(); SetActiveButton(btnBracket); };
            sidebarPanel.Controls.Add(btnBracket);
            buttonY += buttonHeight;

            btnReports = CreateSidebarButton("📈  Reports", buttonY);
            btnReports.Click += (s, e) => { ShowReports(); SetActiveButton(btnReports); };
            sidebarPanel.Controls.Add(btnReports);
            buttonY += buttonHeight;

            // Logout
            btnLogout = new Button();
            btnLogout.Text = "🚪  Logout";
            btnLogout.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.BackColor = Color.FromArgb(192, 57, 43);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Size = new Size(240, buttonHeight);
            btnLogout.Location = new Point(20, this.ClientSize.Height - 80);
            btnLogout.TextAlign = ContentAlignment.MiddleLeft;
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLogout.Click += (s, e) => Logout();
            sidebarPanel.Controls.Add(btnLogout);

            // Main content panel
            mainContentPanel = new Panel();
            mainContentPanel.BackColor = Color.FromArgb(240, 242, 245);
            mainContentPanel.Size = new Size(this.ClientSize.Width - 280, this.ClientSize.Height);
            mainContentPanel.Location = new Point(280, 0);
            mainContentPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            mainContentPanel.AutoScroll = true;
            this.Controls.Add(mainContentPanel);

            ShowDashboard();
            SetActiveButton(btnDashboard);

            this.ResumeLayout();
        }

        private Button CreateSidebarButton(string text, int y)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Font = new Font("Segoe UI", 11);
            btn.ForeColor = Color.FromArgb(236, 240, 241);
            btn.BackColor = Color.FromArgb(44, 62, 80);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Size = new Size(280, 50);
            btn.Location = new Point(0, y);
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(20, 0, 0, 0);
            btn.Cursor = Cursors.Hand;
            return btn;
        }

        private void SetActiveButton(Button btn)
        {
            if (activeButton != null)
            {
                activeButton.BackColor = Color.FromArgb(44, 62, 80);
                activeButton.ForeColor = Color.FromArgb(236, 240, 241);
            }
            activeButton = btn;
            activeButton.BackColor = Color.FromArgb(52, 152, 219);
            activeButton.ForeColor = Color.White;
        }

        private void LoadDashboardData()
        {
            // Refresh data if needed
        }

        // ========== DASHBOARD PAGE ==========
        private void ShowDashboard()
        {
            mainContentPanel.Controls.Clear();

            int margin = 30;
            int currentY = margin;

            // Welcome header
            Label welcomeLabel = new Label();
            welcomeLabel.Text = $"Welcome, {_currentUser.FullName}! 🏆";
            welcomeLabel.Location = new Point(margin, currentY);
            welcomeLabel.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            welcomeLabel.ForeColor = Color.FromArgb(44, 62, 80);
            welcomeLabel.AutoSize = true;
            mainContentPanel.Controls.Add(welcomeLabel);

            currentY += 60;

            // Stats cards
            var myTournaments = _context.Tournaments.Count(t => t.OrganizerId == _currentUser.UserId);
            var activeTournaments = _context.Tournaments.Count(t => t.OrganizerId == _currentUser.UserId &&
                (t.Status == TournamentStatus.RegistrationOpen || t.Status == TournamentStatus.InProgress));
            var totalParticipants = _context.TournamentRegistrations
                .Count(r => r.Tournament.OrganizerId == _currentUser.UserId);
            var openPlaySessions = _context.OpenPlays.Count(o => o.OrganizerId == _currentUser.UserId &&
                o.Status == OpenPlayStatus.Scheduled);

            // First row of stats
            CreateStatCard("My Tournaments", myTournaments.ToString(), "🏆", margin, currentY, 200, 100, Color.FromArgb(52, 152, 219));
            CreateStatCard("Active Tournaments", activeTournaments.ToString(), "⚔️", margin + 220, currentY, 200, 100, Color.FromArgb(46, 204, 113));
            CreateStatCard("Total Players", totalParticipants.ToString(), "👥", margin + 440, currentY, 200, 100, Color.FromArgb(155, 89, 182));
            CreateStatCard("Open Play", openPlaySessions.ToString(), "🎯", margin + 660, currentY, 200, 100, Color.FromArgb(241, 196, 15));

            currentY += 140;

            // Quick actions
            Label quickActions = new Label();
            quickActions.Text = "Quick Actions";
            quickActions.Location = new Point(margin, currentY);
            quickActions.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            quickActions.ForeColor = Color.FromArgb(44, 62, 80);
            quickActions.AutoSize = true;
            mainContentPanel.Controls.Add(quickActions);

            currentY += 50;

            CreateActionButton("➕ New Tournament", margin, currentY, 180, 50, Color.FromArgb(52, 152, 219), () => ShowCreateTournament());
            CreateActionButton("🎯 Schedule Open Play", margin + 200, currentY, 180, 50, Color.FromArgb(46, 204, 113), () => ShowOpenPlay());
            CreateActionButton("👥 Manage Teams", margin + 400, currentY, 180, 50, Color.FromArgb(155, 89, 182), () => ShowParticipants());
            CreateActionButton("⚔️ Update Matches", margin + 600, currentY, 180, 50, Color.FromArgb(241, 196, 15), () => ShowMatches());

            currentY += 90;

            // Recent tournaments
            Label recentLabel = new Label();
            recentLabel.Text = "Your Recent Tournaments";
            recentLabel.Location = new Point(margin, currentY);
            recentLabel.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            recentLabel.ForeColor = Color.FromArgb(44, 62, 80);
            recentLabel.AutoSize = true;
            mainContentPanel.Controls.Add(recentLabel);

            currentY += 40;

            var recentTournaments = _context.Tournaments
                .Where(t => t.OrganizerId == _currentUser.UserId)
                .OrderByDescending(t => t.CreatedAt)
                .Take(5)
                .ToList();

            if (!recentTournaments.Any())
            {
                Label emptyLabel = new Label();
                emptyLabel.Text = "No tournaments created yet. Click 'New Tournament' to get started!";
                emptyLabel.Location = new Point(margin, currentY);
                emptyLabel.Font = new Font("Segoe UI", 12);
                emptyLabel.ForeColor = Color.FromArgb(127, 140, 141);
                emptyLabel.AutoSize = true;
                mainContentPanel.Controls.Add(emptyLabel);
            }
            else
            {
                int yPos = currentY;
                foreach (var t in recentTournaments)
                {
                    Panel tourneyPanel = new Panel();
                    tourneyPanel.Location = new Point(margin, yPos);
                    tourneyPanel.Size = new Size(mainContentPanel.Width - 2 * margin, 70);
                    tourneyPanel.BackColor = Color.White;
                    mainContentPanel.Controls.Add(tourneyPanel);

                    Label nameLabel = new Label();
                    nameLabel.Text = t.TournamentName;
                    nameLabel.Location = new Point(20, 12);
                    nameLabel.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                    nameLabel.ForeColor = Color.FromArgb(44, 62, 80);
                    nameLabel.AutoSize = true;
                    tourneyPanel.Controls.Add(nameLabel);

                    Label dateLabel = new Label();
                    dateLabel.Text = $"{t.StartDate:MMM dd} - {t.EndDate:MMM dd} | {t.CurrentParticipants}/{t.MaxParticipants} players | Status: {t.Status}";
                    dateLabel.Location = new Point(20, 38);
                    dateLabel.Font = new Font("Segoe UI", 10);
                    dateLabel.ForeColor = Color.FromArgb(127, 140, 141);
                    dateLabel.AutoSize = true;
                    tourneyPanel.Controls.Add(dateLabel);

                    Button viewBtn = new Button();
                    viewBtn.Text = "View";
                    viewBtn.Location = new Point(tourneyPanel.Width - 100, 18);
                    viewBtn.Size = new Size(80, 35);
                    viewBtn.BackColor = Color.FromArgb(52, 152, 219);
                    viewBtn.ForeColor = Color.White;
                    viewBtn.FlatStyle = FlatStyle.Flat;
                    int tournamentId = t.TournamentId;
                    viewBtn.Click += (s, e) => ViewTournamentDetails(tournamentId);
                    tourneyPanel.Controls.Add(viewBtn);

                    yPos += 80;
                }
            }
        }

        // ========== MY TOURNAMENTS PAGE ==========
        private void ShowMyTournaments()
        {
            mainContentPanel.Controls.Clear();

            int margin = 30;
            int currentY = margin;

            // Header
            Label headerLabel = new Label();
            headerLabel.Text = "🏆 My Tournaments";
            headerLabel.Location = new Point(margin, currentY);
            headerLabel.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            headerLabel.ForeColor = Color.FromArgb(44, 62, 80);
            headerLabel.AutoSize = true;
            mainContentPanel.Controls.Add(headerLabel);

            currentY += 60;

            // Filter buttons
            Button btnAll = new Button();
            btnAll.Text = "All";
            btnAll.Location = new Point(margin, currentY);
            btnAll.Size = new Size(80, 35);
            btnAll.BackColor = Color.FromArgb(52, 152, 219);
            btnAll.ForeColor = Color.White;
            btnAll.FlatStyle = FlatStyle.Flat;
            btnAll.Click += (s, e) => LoadTournaments("All");
            mainContentPanel.Controls.Add(btnAll);

            Button btnActive = new Button();
            btnActive.Text = "Active";
            btnActive.Location = new Point(margin + 90, currentY);
            btnActive.Size = new Size(80, 35);
            btnActive.BackColor = Color.FromArgb(46, 204, 113);
            btnActive.ForeColor = Color.White;
            btnActive.FlatStyle = FlatStyle.Flat;
            btnActive.Click += (s, e) => LoadTournaments("Active");
            mainContentPanel.Controls.Add(btnActive);

            Button btnCompleted = new Button();
            btnCompleted.Text = "Completed";
            btnCompleted.Location = new Point(margin + 180, currentY);
            btnCompleted.Size = new Size(90, 35);
            btnCompleted.BackColor = Color.FromArgb(155, 89, 182);
            btnCompleted.ForeColor = Color.White;
            btnCompleted.FlatStyle = FlatStyle.Flat;
            btnCompleted.Click += (s, e) => LoadTournaments("Completed");
            mainContentPanel.Controls.Add(btnCompleted);

            Button btnDraft = new Button();
            btnDraft.Text = "Draft";
            btnDraft.Location = new Point(margin + 280, currentY);
            btnDraft.Size = new Size(80, 35);
            btnDraft.BackColor = Color.FromArgb(241, 196, 15);
            btnDraft.ForeColor = Color.White;
            btnDraft.FlatStyle = FlatStyle.Flat;
            btnDraft.Click += (s, e) => LoadTournaments("Draft");
            mainContentPanel.Controls.Add(btnDraft);

            currentY += 60;

            // Tournaments Grid
            DataGridView dgvTournaments = new DataGridView();
            dgvTournaments.Location = new Point(margin, currentY);
            dgvTournaments.Size = new Size(mainContentPanel.Width - 2 * margin, 400);
            dgvTournaments.BackgroundColor = Color.White;
            dgvTournaments.BorderStyle = BorderStyle.None;
            dgvTournaments.RowHeadersVisible = false;
            dgvTournaments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTournaments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTournaments.ReadOnly = true;
            dgvTournaments.AllowUserToAddRows = false;
            mainContentPanel.Controls.Add(dgvTournaments);

            LoadTournaments("All");

            // Action buttons
            currentY += 420;
            Panel actionPanel = new Panel();
            actionPanel.Location = new Point(margin, currentY);
            actionPanel.Size = new Size(mainContentPanel.Width - 2 * margin, 50);
            mainContentPanel.Controls.Add(actionPanel);

            Button btnEdit = new Button();
            btnEdit.Text = "Edit Selected";
            btnEdit.Location = new Point(0, 10);
            btnEdit.Size = new Size(120, 35);
            btnEdit.BackColor = Color.FromArgb(52, 152, 219);
            btnEdit.ForeColor = Color.White;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Click += (s, e) => EditTournament(dgvTournaments);
            actionPanel.Controls.Add(btnEdit);

            Button btnManage = new Button();
            btnManage.Text = "Manage";
            btnManage.Location = new Point(130, 10);
            btnManage.Size = new Size(120, 35);
            btnManage.BackColor = Color.FromArgb(46, 204, 113);
            btnManage.ForeColor = Color.White;
            btnManage.FlatStyle = FlatStyle.Flat;
            btnManage.Click += (s, e) => ManageTournament(dgvTournaments);
            actionPanel.Controls.Add(btnManage);

            Button btnDelete = new Button();
            btnDelete.Text = "Delete";
            btnDelete.Location = new Point(260, 10);
            btnDelete.Size = new Size(120, 35);
            btnDelete.BackColor = Color.FromArgb(231, 76, 60);
            btnDelete.ForeColor = Color.White;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Click += (s, e) => DeleteTournament(dgvTournaments);
            actionPanel.Controls.Add(btnDelete);
        }

        private void LoadTournaments(string filter)
        {
            // Find the DataGridView in the mainContentPanel
            DataGridView? dgv = null;
            foreach (Control c in mainContentPanel.Controls)
            {
                if (c is DataGridView grid)
                {
                    dgv = grid;
                    break;
                }
            }
            if (dgv == null) return;

            var query = _context.Tournaments
                .Where(t => t.OrganizerId == _currentUser.UserId);

            switch (filter)
            {
                case "Active":
                    query = query.Where(t => t.Status == TournamentStatus.RegistrationOpen || t.Status == TournamentStatus.InProgress);
                    break;
                case "Completed":
                    query = query.Where(t => t.Status == TournamentStatus.Completed);
                    break;
                case "Draft":
                    query = query.Where(t => t.Status == TournamentStatus.Draft);
                    break;
            }

            var tournaments = query
                .OrderByDescending(t => t.CreatedAt)
                .ToList()
                .Select(t => new
                {
                    t.TournamentId,
                    t.TournamentName,
                    Format = t.Format.ToString(),
                    Status = t.Status.ToString(),
                    Dates = $"{t.StartDate:MM/dd} - {t.EndDate:MM/dd}",
                    Participants = $"{t.CurrentParticipants}/{t.MaxParticipants}",
                    EntryFee = $"₱{t.EntryFee}",
                    t.CreatedAt
                })
                .ToList();

            dgv.DataSource = tournaments;
            if (dgv.Columns["TournamentId"] != null)
                dgv.Columns["TournamentId"].Visible = false;
            if (dgv.Columns["CreatedAt"] != null)
                dgv.Columns["CreatedAt"].Visible = false;
        }

        private void EditTournament(DataGridView dgv)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a tournament to edit.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int tournamentId = (int)dgv.SelectedRows[0].Cells["TournamentId"].Value;
            ShowEditTournamentForm(tournamentId);
        }

        private void ManageTournament(DataGridView dgv)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a tournament to manage.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int tournamentId = (int)dgv.SelectedRows[0].Cells["TournamentId"].Value;
            MessageBox.Show($"Tournament management for ID {tournamentId} - Coming Soon", "Manage Tournament",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void DeleteTournament(DataGridView dgv)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a tournament to delete.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Are you sure you want to delete this tournament? This cannot be undone.",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                int tournamentId = (int)dgv.SelectedRows[0].Cells["TournamentId"].Value;
                var tournament = _context.Tournaments.Find(tournamentId);
                if (tournament != null)
                {
                    _context.Tournaments.Remove(tournament);
                    _context.SaveChanges();
                    MessageBox.Show("Tournament deleted successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadTournaments("All");
                }
            }
        }

        // ========== CREATE TOURNAMENT PAGE ==========
        private void ShowCreateTournament()
        {
            mainContentPanel.Controls.Clear();

            int margin = 30;
            int currentY = margin;

            // Header
            Label headerLabel = new Label();
            headerLabel.Text = "➕ Create New Tournament";
            headerLabel.Location = new Point(margin, currentY);
            headerLabel.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            headerLabel.ForeColor = Color.FromArgb(44, 62, 80);
            headerLabel.AutoSize = true;
            mainContentPanel.Controls.Add(headerLabel);

            currentY += 60;

            // Create form panel
            Panel formPanel = new Panel();
            formPanel.Location = new Point(margin, currentY);
            formPanel.Size = new Size(600, 500);
            formPanel.BackColor = Color.White;
            mainContentPanel.Controls.Add(formPanel);

            int yPos = 25;
            int fieldWidth = 300;

            // Tournament Name
            Label lblName = new Label();
            lblName.Text = "Tournament Name:";
            lblName.Location = new Point(25, yPos);
            lblName.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblName.ForeColor = Color.FromArgb(44, 62, 80);
            lblName.AutoSize = true;
            formPanel.Controls.Add(lblName);
            yPos += 25;

            TextBox txtName = new TextBox();
            txtName.Location = new Point(25, yPos);
            txtName.Size = new Size(500, 30);
            txtName.Font = new Font("Segoe UI", 10);
            formPanel.Controls.Add(txtName);
            yPos += 45;

            // Description
            Label lblDesc = new Label();
            lblDesc.Text = "Description:";
            lblDesc.Location = new Point(25, yPos);
            lblDesc.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblDesc.ForeColor = Color.FromArgb(44, 62, 80);
            lblDesc.AutoSize = true;
            formPanel.Controls.Add(lblDesc);
            yPos += 25;

            TextBox txtDesc = new TextBox();
            txtDesc.Location = new Point(25, yPos);
            txtDesc.Size = new Size(500, 80);
            txtDesc.Multiline = true;
            txtDesc.Font = new Font("Segoe UI", 10);
            formPanel.Controls.Add(txtDesc);
            yPos += 95;

            // Dates
            Label lblStart = new Label();
            lblStart.Text = "Start Date:";
            lblStart.Location = new Point(25, yPos);
            lblStart.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblStart.ForeColor = Color.FromArgb(44, 62, 80);
            lblStart.AutoSize = true;
            formPanel.Controls.Add(lblStart);

            DateTimePicker dtpStart = new DateTimePicker();
            dtpStart.Location = new Point(120, yPos - 3);
            dtpStart.Size = new Size(150, 30);
            dtpStart.MinDate = DateTime.Today;
            formPanel.Controls.Add(dtpStart);

            Label lblEnd = new Label();
            lblEnd.Text = "End Date:";
            lblEnd.Location = new Point(300, yPos);
            lblEnd.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblEnd.ForeColor = Color.FromArgb(44, 62, 80);
            lblEnd.AutoSize = true;
            formPanel.Controls.Add(lblEnd);

            DateTimePicker dtpEnd = new DateTimePicker();
            dtpEnd.Location = new Point(390, yPos - 3);
            dtpEnd.Size = new Size(150, 30);
            dtpEnd.MinDate = DateTime.Today.AddDays(1);
            formPanel.Controls.Add(dtpEnd);
            yPos += 45;

            // Format and Status row
            Label lblFormat = new Label();
            lblFormat.Text = "Format:";
            lblFormat.Location = new Point(25, yPos);
            lblFormat.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblFormat.ForeColor = Color.FromArgb(44, 62, 80);
            lblFormat.AutoSize = true;
            formPanel.Controls.Add(lblFormat);

            ComboBox cmbFormat = new ComboBox();
            cmbFormat.Location = new Point(90, yPos - 3);
            cmbFormat.Size = new Size(150, 30);
            cmbFormat.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFormat.Items.AddRange(new[] { "Singles", "Doubles", "TeamDoubles", "RoundRobin", "Knockout" });
            cmbFormat.SelectedIndex = 0;
            formPanel.Controls.Add(cmbFormat);

            Label lblStatus = new Label();
            lblStatus.Text = "Status:";
            lblStatus.Location = new Point(270, yPos);
            lblStatus.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblStatus.ForeColor = Color.FromArgb(44, 62, 80);
            lblStatus.AutoSize = true;
            formPanel.Controls.Add(lblStatus);

            ComboBox cmbStatus = new ComboBox();
            cmbStatus.Location = new Point(330, yPos - 3);
            cmbStatus.Size = new Size(150, 30);
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Items.AddRange(new[] { "Draft", "RegistrationOpen", "RegistrationClosed", "InProgress", "Completed", "Cancelled" });
            cmbStatus.SelectedIndex = 1; // Default to RegistrationOpen
            formPanel.Controls.Add(cmbStatus);
            yPos += 45;

            // Participants and Fee
            Label lblMax = new Label();
            lblMax.Text = "Max Participants:";
            lblMax.Location = new Point(25, yPos);
            lblMax.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblMax.ForeColor = Color.FromArgb(44, 62, 80);
            lblMax.AutoSize = true;
            formPanel.Controls.Add(lblMax);

            NumericUpDown nudMax = new NumericUpDown();
            nudMax.Location = new Point(150, yPos - 3);
            nudMax.Size = new Size(80, 30);
            nudMax.Minimum = 2;
            nudMax.Maximum = 128;
            nudMax.Value = 16;
            formPanel.Controls.Add(nudMax);

            Label lblFee = new Label();
            lblFee.Text = "Entry Fee (₱):";
            lblFee.Location = new Point(260, yPos);
            lblFee.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblFee.ForeColor = Color.FromArgb(44, 62, 80);
            lblFee.AutoSize = true;
            formPanel.Controls.Add(lblFee);

            NumericUpDown nudFee = new NumericUpDown();
            nudFee.Location = new Point(360, yPos - 3);
            nudFee.Size = new Size(100, 30);
            nudFee.Minimum = 0;
            nudFee.Maximum = 10000;
            nudFee.Value = 500;
            formPanel.Controls.Add(nudFee);
            yPos += 45;

            // Team Size
            Label lblTeamMin = new Label();
            lblTeamMin.Text = "Min Team Size:";
            lblTeamMin.Location = new Point(25, yPos);
            lblTeamMin.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblTeamMin.ForeColor = Color.FromArgb(44, 62, 80);
            lblTeamMin.AutoSize = true;
            formPanel.Controls.Add(lblTeamMin);

            NumericUpDown nudMinTeam = new NumericUpDown();
            nudMinTeam.Location = new Point(130, yPos - 3);
            nudMinTeam.Size = new Size(60, 30);
            nudMinTeam.Minimum = 1;
            nudMinTeam.Maximum = 4;
            nudMinTeam.Value = 1;
            formPanel.Controls.Add(nudMinTeam);

            Label lblTeamMax = new Label();
            lblTeamMax.Text = "Max Team Size:";
            lblTeamMax.Location = new Point(220, yPos);
            lblTeamMax.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblTeamMax.ForeColor = Color.FromArgb(44, 62, 80);
            lblTeamMax.AutoSize = true;
            formPanel.Controls.Add(lblTeamMax);

            NumericUpDown nudMaxTeam = new NumericUpDown();
            nudMaxTeam.Location = new Point(340, yPos - 3);
            nudMaxTeam.Size = new Size(60, 30);
            nudMaxTeam.Minimum = 1;
            nudMaxTeam.Maximum = 4;
            nudMaxTeam.Value = 2;
            formPanel.Controls.Add(nudMaxTeam);
            yPos += 45;

            // Prizes
            Label lblPrizes = new Label();
            lblPrizes.Text = "Prizes (optional):";
            lblPrizes.Location = new Point(25, yPos);
            lblPrizes.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblPrizes.ForeColor = Color.FromArgb(44, 62, 80);
            lblPrizes.AutoSize = true;
            formPanel.Controls.Add(lblPrizes);
            yPos += 25;

            TextBox txtPrizes = new TextBox();
            txtPrizes.Location = new Point(25, yPos);
            txtPrizes.Size = new Size(500, 30);
            txtPrizes.Font = new Font("Segoe UI", 10);
            txtPrizes.Text = "Trophy + Cash Prize";
            formPanel.Controls.Add(txtPrizes);
            yPos += 45;

            // Rules
            Label lblRules = new Label();
            lblRules.Text = "Rules (optional):";
            lblRules.Location = new Point(25, yPos);
            lblRules.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblRules.ForeColor = Color.FromArgb(44, 62, 80);
            lblRules.AutoSize = true;
            formPanel.Controls.Add(lblRules);
            yPos += 25;

            TextBox txtRules = new TextBox();
            txtRules.Location = new Point(25, yPos);
            txtRules.Size = new Size(500, 60);
            txtRules.Multiline = true;
            txtRules.Font = new Font("Segoe UI", 10);
            txtRules.Text = "Standard pickleball rules apply.";
            formPanel.Controls.Add(txtRules);
            yPos += 75;

            // Buttons
            Button btnCreate = new Button();
            btnCreate.Text = "Create Tournament";
            btnCreate.Location = new Point(25, yPos);
            btnCreate.Size = new Size(150, 40);
            btnCreate.BackColor = Color.FromArgb(46, 204, 113);
            btnCreate.ForeColor = Color.White;
            btnCreate.FlatStyle = FlatStyle.Flat;
            btnCreate.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnCreate.Click += (s, e) => CreateNewTournament(
                txtName.Text, txtDesc.Text, dtpStart.Value, dtpEnd.Value,
                (TournamentFormat)cmbFormat.SelectedIndex + 1,
                (TournamentStatus)cmbStatus.SelectedIndex + 1,
                (int)nudMax.Value, (int)nudMinTeam.Value, (int)nudMaxTeam.Value,
                nudFee.Value, txtPrizes.Text, txtRules.Text
            );
            formPanel.Controls.Add(btnCreate);

            Button btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Location = new Point(190, yPos);
            btnCancel.Size = new Size(100, 40);
            btnCancel.BackColor = Color.FromArgb(149, 165, 166);
            btnCancel.ForeColor = Color.White;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Click += (s, e) => ShowDashboard();
            formPanel.Controls.Add(btnCancel);
        }

        private void CreateNewTournament(string name, string desc, DateTime start, DateTime end,
            TournamentFormat format, TournamentStatus status, int maxParticipants,
            int minTeam, int maxTeam, decimal fee, string prizes, string rules)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Tournament name is required.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (start > end)
            {
                MessageBox.Show("End date must be after start date.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var tournament = new Tournament
            {
                TournamentName = name,
                OrganizerId = _currentUser.UserId,
                StartDate = start,
                EndDate = end,
                Status = status,
                Description = desc,
                MaxParticipants = maxParticipants,
                CurrentParticipants = 0,
                EntryFee = fee,
                MinTeamSize = minTeam,
                MaxTeamSize = maxTeam,
                Format = format,
                Prizes = prizes,
                Rules = rules,
                CreatedAt = DateTime.Now
            };

            _context.Tournaments.Add(tournament);
            _context.SaveChanges();

            MessageBox.Show($"Tournament '{name}' created successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            ShowDashboard();
        }

        private void ShowEditTournamentForm(int tournamentId)
        {
            var tournament = _context.Tournaments.Find(tournamentId);
            if (tournament == null) return;

            // Similar to create form but with existing values
            MessageBox.Show($"Edit Tournament ID {tournamentId} - Coming Soon", "Edit Tournament",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ViewTournamentDetails(int tournamentId)
        {
            MessageBox.Show($"View Tournament ID {tournamentId} - Coming Soon", "Tournament Details",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ========== OPEN PLAY PAGE ==========
        private void ShowOpenPlay()
        {
            mainContentPanel.Controls.Clear();

            int margin = 30;
            int currentY = margin;

            // Header
            Label headerLabel = new Label();
            headerLabel.Text = "🎯 Open Play Sessions";
            headerLabel.Location = new Point(margin, currentY);
            headerLabel.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            headerLabel.ForeColor = Color.FromArgb(44, 62, 80);
            headerLabel.AutoSize = true;
            mainContentPanel.Controls.Add(headerLabel);

            currentY += 60;

            // Create New Session Button
            Button btnNewSession = new Button();
            btnNewSession.Text = "➕ Schedule New Session";
            btnNewSession.Location = new Point(margin, currentY);
            btnNewSession.Size = new Size(200, 40);
            btnNewSession.BackColor = Color.FromArgb(46, 204, 113);
            btnNewSession.ForeColor = Color.White;
            btnNewSession.FlatStyle = FlatStyle.Flat;
            btnNewSession.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnNewSession.Click += (s, e) => ShowCreateOpenPlayForm();
            mainContentPanel.Controls.Add(btnNewSession);

            currentY += 60;

            // Open Play Sessions Grid
            DataGridView dgvOpenPlay = new DataGridView();
            dgvOpenPlay.Location = new Point(margin, currentY);
            dgvOpenPlay.Size = new Size(mainContentPanel.Width - 2 * margin, 300);
            dgvOpenPlay.BackgroundColor = Color.White;
            dgvOpenPlay.BorderStyle = BorderStyle.None;
            dgvOpenPlay.RowHeadersVisible = false;
            dgvOpenPlay.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOpenPlay.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOpenPlay.ReadOnly = true;
            dgvOpenPlay.AllowUserToAddRows = false;
            mainContentPanel.Controls.Add(dgvOpenPlay);

            LoadOpenPlaySessions(dgvOpenPlay);

            currentY += 320;

            // Action buttons
            Panel actionPanel = new Panel();
            actionPanel.Location = new Point(margin, currentY);
            actionPanel.Size = new Size(mainContentPanel.Width - 2 * margin, 50);
            mainContentPanel.Controls.Add(actionPanel);

            Button btnEdit = new Button();
            btnEdit.Text = "Edit Selected";
            btnEdit.Location = new Point(0, 10);
            btnEdit.Size = new Size(120, 35);
            btnEdit.BackColor = Color.FromArgb(52, 152, 219);
            btnEdit.ForeColor = Color.White;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Click += (s, e) => EditOpenPlaySession(dgvOpenPlay);
            actionPanel.Controls.Add(btnEdit);

            Button btnManage = new Button();
            btnManage.Text = "Manage Players";
            btnManage.Location = new Point(130, 10);
            btnManage.Size = new Size(120, 35);
            btnManage.BackColor = Color.FromArgb(46, 204, 113);
            btnManage.ForeColor = Color.White;
            btnManage.FlatStyle = FlatStyle.Flat;
            btnManage.Click += (s, e) => ManageOpenPlayPlayers(dgvOpenPlay);
            actionPanel.Controls.Add(btnManage);

            Button btnDelete = new Button();
            btnDelete.Text = "Cancel Session";
            btnDelete.Location = new Point(260, 10);
            btnDelete.Size = new Size(120, 35);
            btnDelete.BackColor = Color.FromArgb(231, 76, 60);
            btnDelete.ForeColor = Color.White;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Click += (s, e) => DeleteOpenPlaySession(dgvOpenPlay);
            actionPanel.Controls.Add(btnDelete);
        }

        private void LoadOpenPlaySessions(DataGridView dgv)
        {
            var sessions = _context.OpenPlays
                .Where(o => o.OrganizerId == _currentUser.UserId)
                .OrderBy(o => o.StartTime)
                .ToList()
                .Select(o => new
                {
                    o.OpenPlayId,
                    Date = o.StartTime.ToString("MM/dd/yyyy"),
                    Time = $"{o.StartTime:hh:mm tt} - {o.EndTime:hh:mm tt}",
                    Players = $"{o.CurrentPlayers}/{o.MaxPlayers}",
                    Status = o.Status.ToString(),
                    Price = $"₱{o.PricePerPlayer}"
                })
                .ToList();

            dgv.DataSource = sessions;
            if (dgv.Columns["OpenPlayId"] != null)
                dgv.Columns["OpenPlayId"].Visible = false;
        }

        private void ShowCreateOpenPlayForm()
        {
            Form form = new Form();
            form.Text = "Schedule Open Play Session";
            form.Size = new Size(450, 400);
            form.StartPosition = FormStartPosition.CenterParent;
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            form.MaximizeBox = false;
            form.BackColor = Color.White;

            int m = 25, y = 20;

            // Date/Time
            form.Controls.Add(new Label { Text = "Start Date & Time:", Location = new Point(m, y), Font = new Font("Segoe UI", 10, FontStyle.Bold), AutoSize = true }); y += 22;
            DateTimePicker dtpStart = new DateTimePicker { Location = new Point(m, y), Size = new Size(200, 30), Format = DateTimePickerFormat.Custom, CustomFormat = "MM/dd/yyyy hh:mm tt", ShowUpDown = true };
            dtpStart.Value = DateTime.Today.AddHours(18); // 6 PM today
            form.Controls.Add(dtpStart); y += 40;

            form.Controls.Add(new Label { Text = "End Date & Time:", Location = new Point(m, y), Font = new Font("Segoe UI", 10, FontStyle.Bold), AutoSize = true }); y += 22;
            DateTimePicker dtpEnd = new DateTimePicker { Location = new Point(m, y), Size = new Size(200, 30), Format = DateTimePickerFormat.Custom, CustomFormat = "MM/dd/yyyy hh:mm tt", ShowUpDown = true };
            dtpEnd.Value = DateTime.Today.AddHours(21); // 9 PM today
            form.Controls.Add(dtpEnd); y += 40;

            // Max Players
            form.Controls.Add(new Label { Text = "Max Players:", Location = new Point(m, y), Font = new Font("Segoe UI", 10, FontStyle.Bold), AutoSize = true }); y += 22;
            NumericUpDown nudMax = new NumericUpDown { Location = new Point(m, y), Size = new Size(100, 30), Minimum = 2, Maximum = 20, Value = 8 };
            form.Controls.Add(nudMax); y += 40;

            // Price
            form.Controls.Add(new Label { Text = "Price per Player (₱):", Location = new Point(m, y), Font = new Font("Segoe UI", 10, FontStyle.Bold), AutoSize = true }); y += 22;
            NumericUpDown nudPrice = new NumericUpDown { Location = new Point(m, y), Size = new Size(100, 30), Minimum = 0, Maximum = 1000, Value = 200 };
            form.Controls.Add(nudPrice); y += 40;

            // Description
            form.Controls.Add(new Label { Text = "Description (optional):", Location = new Point(m, y), Font = new Font("Segoe UI", 10, FontStyle.Bold), AutoSize = true }); y += 22;
            TextBox txtDesc = new TextBox { Location = new Point(m, y), Size = new Size(350, 60), Multiline = true };
            txtDesc.Text = "Open play session for all skill levels.";
            form.Controls.Add(txtDesc); y += 70;

            // Buttons
            Button btnSave = new Button { Text = "Schedule", Location = new Point(m, y), Size = new Size(100, 35), BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            btnSave.Click += (s, e) =>
            {
                if (dtpStart.Value >= dtpEnd.Value)
                {
                    MessageBox.Show("End time must be after start time.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var openPlay = new OpenPlay
                {
                    OrganizerId = _currentUser.UserId,
                    StartTime = dtpStart.Value,
                    EndTime = dtpEnd.Value,
                    MaxPlayers = (int)nudMax.Value,
                    CurrentPlayers = 0,
                    Status = OpenPlayStatus.Scheduled,
                    Description = txtDesc.Text,
                    PricePerPlayer = nudPrice.Value,
                    CreatedAt = DateTime.Now
                };

                _context.OpenPlays.Add(openPlay);
                _context.SaveChanges();

                MessageBox.Show("Open play session scheduled successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                form.Close();
                ShowOpenPlay(); // Refresh
            };
            form.Controls.Add(btnSave);

            Button btnCancel = new Button { Text = "Cancel", Location = new Point(m + 120, y), Size = new Size(100, 35), BackColor = Color.FromArgb(149, 165, 166), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnCancel.Click += (s, e) => form.Close();
            form.Controls.Add(btnCancel);

            form.ShowDialog();
        }

        private void EditOpenPlaySession(DataGridView dgv)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a session to edit.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int sessionId = (int)dgv.SelectedRows[0].Cells["OpenPlayId"].Value;
            MessageBox.Show($"Edit Session ID {sessionId} - Coming Soon", "Edit Session",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ManageOpenPlayPlayers(DataGridView dgv)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a session to manage players.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int sessionId = (int)dgv.SelectedRows[0].Cells["OpenPlayId"].Value;
            MessageBox.Show($"Manage players for Session ID {sessionId} - Coming Soon", "Manage Players",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void DeleteOpenPlaySession(DataGridView dgv)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a session to cancel.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Are you sure you want to cancel this session?",
                "Confirm Cancel", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                int sessionId = (int)dgv.SelectedRows[0].Cells["OpenPlayId"].Value;
                var session = _context.OpenPlays.Find(sessionId);
                if (session != null)
                {
                    session.Status = OpenPlayStatus.Cancelled;
                    _context.SaveChanges();
                    MessageBox.Show("Session cancelled successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadOpenPlaySessions(dgv);
                }
            }
        }

        // ========== PARTICIPANTS PAGE ==========
        private void ShowParticipants()
        {
            mainContentPanel.Controls.Clear();

            int margin = 30;
            int currentY = margin;

            // Header
            Label headerLabel = new Label();
            headerLabel.Text = "👥 Tournament Participants";
            headerLabel.Location = new Point(margin, currentY);
            headerLabel.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            headerLabel.ForeColor = Color.FromArgb(44, 62, 80);
            headerLabel.AutoSize = true;
            mainContentPanel.Controls.Add(headerLabel);

            currentY += 60;

            // Tournament selection
            Panel selectPanel = new Panel();
            selectPanel.Location = new Point(margin, currentY);
            selectPanel.Size = new Size(mainContentPanel.Width - 2 * margin, 60);
            selectPanel.BackColor = Color.White;
            mainContentPanel.Controls.Add(selectPanel);

            Label selectLabel = new Label();
            selectLabel.Text = "Select Tournament:";
            selectLabel.Location = new Point(15, 20);
            selectLabel.Font = new Font("Segoe UI", 10);
            selectLabel.AutoSize = true;
            selectPanel.Controls.Add(selectLabel);

            ComboBox cmbTournaments = new ComboBox();
            cmbTournaments.Location = new Point(150, 17);
            cmbTournaments.Size = new Size(300, 30);
            cmbTournaments.DropDownStyle = ComboBoxStyle.DropDownList;

            var tournaments = _context.Tournaments
                .Where(t => t.OrganizerId == _currentUser.UserId)
                .OrderByDescending(t => t.CreatedAt)
                .ToList();
            cmbTournaments.DataSource = tournaments;
            cmbTournaments.DisplayMember = "TournamentName";
            cmbTournaments.ValueMember = "TournamentId";
            selectPanel.Controls.Add(cmbTournaments);

            currentY += 80;

            // Participants Grid
            DataGridView dgvParticipants = new DataGridView();
            dgvParticipants.Location = new Point(margin, currentY);
            dgvParticipants.Size = new Size(mainContentPanel.Width - 2 * margin, 300);
            dgvParticipants.BackgroundColor = Color.White;
            dgvParticipants.BorderStyle = BorderStyle.None;
            dgvParticipants.RowHeadersVisible = false;
            dgvParticipants.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvParticipants.ReadOnly = true;
            mainContentPanel.Controls.Add(dgvParticipants);

            cmbTournaments.SelectedIndexChanged += (s, e) =>
            {
                if (cmbTournaments.SelectedValue is int tournamentId)
                {
                    LoadParticipants(dgvParticipants, tournamentId);
                }
            };

            if (tournaments.Any())
                LoadParticipants(dgvParticipants, tournaments[0].TournamentId);
        }

        private void LoadParticipants(DataGridView dgv, int tournamentId)
        {
            var registrations = _context.TournamentRegistrations
                .Where(r => r.TournamentId == tournamentId)
                .ToList()
                .Select(r => new
                {
                    TeamName = r.Team?.TeamName ?? "N/A",
                    Captain = r.Team?.Captain?.FullName ?? "N/A",
                    RegistrationDate = r.RegistrationDate.ToString("MM/dd/yyyy"),
                    Status = r.Status.ToString(),
                    Paid = r.AmountPaid.HasValue ? $"₱{r.AmountPaid}" : "Unpaid"
                })
                .ToList();

            dgv.DataSource = registrations;
        }

        // ========== MATCHES PAGE ==========
        private void ShowMatches()
        {
            mainContentPanel.Controls.Clear();

            int margin = 30;
            int currentY = margin;

            // Header
            Label headerLabel = new Label();
            headerLabel.Text = "⚔️ Tournament Matches";
            headerLabel.Location = new Point(margin, currentY);
            headerLabel.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            headerLabel.ForeColor = Color.FromArgb(44, 62, 80);
            headerLabel.AutoSize = true;
            mainContentPanel.Controls.Add(headerLabel);

            currentY += 60;

            Label comingSoon = new Label();
            comingSoon.Text = "Match scheduling and management coming soon!";
            comingSoon.Location = new Point(margin, currentY);
            comingSoon.Font = new Font("Segoe UI", 14);
            comingSoon.ForeColor = Color.FromArgb(127, 140, 141);
            comingSoon.AutoSize = true;
            mainContentPanel.Controls.Add(comingSoon);
        }

        // ========== BRACKET PAGE ==========
        private void ShowBracket()
        {
            mainContentPanel.Controls.Clear();

            int margin = 30;
            int currentY = margin;

            // Header
            Label headerLabel = new Label();
            headerLabel.Text = "📊 Tournament Bracket";
            headerLabel.Location = new Point(margin, currentY);
            headerLabel.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            headerLabel.ForeColor = Color.FromArgb(44, 62, 80);
            headerLabel.AutoSize = true;
            mainContentPanel.Controls.Add(headerLabel);

            currentY += 60;

            Label comingSoon = new Label();
            comingSoon.Text = "Tournament bracket visualization coming soon!";
            comingSoon.Location = new Point(margin, currentY);
            comingSoon.Font = new Font("Segoe UI", 14);
            comingSoon.ForeColor = Color.FromArgb(127, 140, 141);
            comingSoon.AutoSize = true;
            mainContentPanel.Controls.Add(comingSoon);
        }

        // ========== REPORTS PAGE ==========
        private void ShowReports()
        {
            mainContentPanel.Controls.Clear();

            int margin = 30;
            int currentY = margin;

            // Header
            Label headerLabel = new Label();
            headerLabel.Text = "📈 Tournament Reports";
            headerLabel.Location = new Point(margin, currentY);
            headerLabel.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            headerLabel.ForeColor = Color.FromArgb(44, 62, 80);
            headerLabel.AutoSize = true;
            mainContentPanel.Controls.Add(headerLabel);

            currentY += 60;

            // Stats cards
            var totalTournaments = _context.Tournaments.Count(t => t.OrganizerId == _currentUser.UserId);
            var totalParticipants = _context.TournamentRegistrations
                .Count(r => r.Tournament.OrganizerId == _currentUser.UserId);
            var totalRevenue = _context.TournamentRegistrations
                .Where(r => r.Tournament.OrganizerId == _currentUser.UserId && r.AmountPaid.HasValue)
                .Sum(r => r.AmountPaid) ?? 0;
            var totalMatches = _context.TournamentMatches
                .Count(m => m.Tournament.OrganizerId == _currentUser.UserId);

            CreateStatCard("Total Tournaments", totalTournaments.ToString(), "🏆", margin, currentY, 200, 100, Color.FromArgb(52, 152, 219));
            CreateStatCard("Total Participants", totalParticipants.ToString(), "👥", margin + 220, currentY, 200, 100, Color.FromArgb(46, 204, 113));
            CreateStatCard("Total Revenue", $"₱{totalRevenue:N0}", "💰", margin + 440, currentY, 200, 100, Color.FromArgb(155, 89, 182));
            CreateStatCard("Total Matches", totalMatches.ToString(), "⚔️", margin + 660, currentY, 200, 100, Color.FromArgb(241, 196, 15));
        }

        // ========== HELPER METHODS ==========
        private void CreateStatCard(string title, string value, string icon, int x, int y, int width, int height, Color color)
        {
            Panel card = new Panel();
            card.Location = new Point(x, y);
            card.Size = new Size(width, height);
            card.BackColor = Color.White;
            mainContentPanel.Controls.Add(card);

            Label iconLabel = new Label();
            iconLabel.Text = icon;
            iconLabel.Location = new Point(15, 20);
            iconLabel.Font = new Font("Segoe UI", 20);
            iconLabel.AutoSize = true;
            card.Controls.Add(iconLabel);

            Label valueLabel = new Label();
            valueLabel.Text = value;
            valueLabel.Location = new Point(width - 80, 20);
            valueLabel.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            valueLabel.ForeColor = color;
            valueLabel.AutoSize = true;
            card.Controls.Add(valueLabel);

            Label titleLabel = new Label();
            titleLabel.Text = title;
            titleLabel.Location = new Point(15, 55);
            titleLabel.Font = new Font("Segoe UI", 9);
            titleLabel.ForeColor = Color.FromArgb(127, 140, 141);
            titleLabel.AutoSize = true;
            card.Controls.Add(titleLabel);
        }

        private void CreateActionButton(string text, int x, int y, int width, int height, Color color, Action clickAction)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Location = new Point(x, y);
            btn.Size = new Size(width, height);
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.Click += (s, e) => clickAction();
            mainContentPanel.Controls.Add(btn);
        }

        private void Logout()
        {
            var result = MessageBox.Show("Are you sure you want to logout?", "Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _context?.Dispose();
                LoginForm login = new LoginForm();
                login.Show();
                this.Close();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _context?.Dispose();
            base.OnFormClosing(e);
        }
    }
}