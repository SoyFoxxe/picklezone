using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using PICKLEZONE.Data;
using PICKLEZONE.Models;
using Timer = System.Windows.Forms.Timer;

namespace PICKLEZONE
{
    public partial class DashboardForm : Form
    {
        private User _currentUser;
        private ApplicationDbContext _context;
        private Timer? timer;
        private Panel sidebarPanel;
        private Panel mainContentPanel;
        private Button activeButton;

        // Declare sidebar buttons as class fields
        private Button btnOverview;
        private Button btnTodayBookings;
        private Button btnActivePlayers;
        private Button btnCourts;
        private Button btnRevenue;
        private Button btnLoyalty;
        private Button btnHistory;
        private Button btnUsers;
        private Button btnLogout;

        public DashboardForm(User user)
        {
            InitializeComponent();
            _currentUser = user;
            _context = new ApplicationDbContext();

            this.Text = "PICKLEZONE - CRM System";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(240, 242, 245);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = true;
            this.MinimizeBox = true;

            // Clear any existing controls
            this.Controls.Clear();

            // Build the complete dashboard with sidebar
            BuildDashboard();

            LoadDashboardData();
            StartTimer();
        }

        private void BuildDashboard()
        {
            this.SuspendLayout();

            // ========== SIDEBAR ==========
            sidebarPanel = new Panel();
            sidebarPanel.BackColor = Color.FromArgb(44, 62, 80);
            sidebarPanel.Size = new Size(280, this.ClientSize.Height);
            sidebarPanel.Location = new Point(0, 0);
            sidebarPanel.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Bottom;
            this.Controls.Add(sidebarPanel);

            // Logo/App Name
            Label lblLogo = new Label();
            lblLogo.Text = "🏓 PICKLEZONE";
            lblLogo.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(30, 30);
            lblLogo.AutoSize = true;
            sidebarPanel.Controls.Add(lblLogo);

            // User Info in Sidebar
            Panel userInfoPanel = new Panel();
            userInfoPanel.BackColor = Color.FromArgb(52, 73, 94);
            userInfoPanel.Size = new Size(280, 100);
            userInfoPanel.Location = new Point(0, 80);
            sidebarPanel.Controls.Add(userInfoPanel);

            Label lblUserName = new Label();
            lblUserName.Text = _currentUser.FullName;
            lblUserName.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblUserName.ForeColor = Color.White;
            lblUserName.Location = new Point(20, 25);
            lblUserName.AutoSize = true;
            userInfoPanel.Controls.Add(lblUserName);

            Label lblUserRole = new Label();
            lblUserRole.Text = _currentUser.Role == UserRole.Admin ? "Administrator" : "Staff";
            lblUserRole.Font = new Font("Segoe UI", 10);
            lblUserRole.ForeColor = Color.FromArgb(189, 195, 199);
            lblUserRole.Location = new Point(20, 55);
            lblUserRole.AutoSize = true;
            userInfoPanel.Controls.Add(lblUserRole);

            // ========== SIDEBAR MENU BUTTONS ==========
            int buttonY = 200;
            int buttonWidth = 280;
            int buttonHeight = 50;

            // Overview Button
            btnOverview = CreateSidebarButton("📊  Overview", buttonY);
            btnOverview.Click += (s, e) => { ShowOverview(); SetActiveButton(btnOverview); };
            sidebarPanel.Controls.Add(btnOverview);
            buttonY += buttonHeight;

            // Today's Bookings Button
            btnTodayBookings = CreateSidebarButton("📅  Today's Bookings", buttonY);
            btnTodayBookings.Click += (s, e) => { ShowTodayBookings(); SetActiveButton(btnTodayBookings); };
            sidebarPanel.Controls.Add(btnTodayBookings);
            buttonY += buttonHeight;

            // Active Players Button
            btnActivePlayers = CreateSidebarButton("👥  Active Players", buttonY);
            btnActivePlayers.Click += (s, e) => { ShowActivePlayers(); SetActiveButton(btnActivePlayers); };
            sidebarPanel.Controls.Add(btnActivePlayers);
            buttonY += buttonHeight;

            // Courts & Pricing Button
            btnCourts = CreateSidebarButton("🏟️  Courts & Pricing", buttonY);
            btnCourts.Click += (s, e) => { ShowCourts(); SetActiveButton(btnCourts); };
            sidebarPanel.Controls.Add(btnCourts);
            buttonY += buttonHeight;

            // Revenue Button
            btnRevenue = CreateSidebarButton("💰  Revenue Overview", buttonY);
            btnRevenue.Click += (s, e) => { ShowRevenue(); SetActiveButton(btnRevenue); };
            sidebarPanel.Controls.Add(btnRevenue);
            buttonY += buttonHeight;

            // Loyalty Points Button
            btnLoyalty = CreateSidebarButton("⭐  Loyalty Points", buttonY);
            btnLoyalty.Click += (s, e) => { ShowLoyalty(); SetActiveButton(btnLoyalty); };
            sidebarPanel.Controls.Add(btnLoyalty);
            buttonY += buttonHeight;

            // Schedule History Button
            btnHistory = CreateSidebarButton("📋  Schedule History", buttonY);
            btnHistory.Click += (s, e) => { ShowHistory(); SetActiveButton(btnHistory); };
            sidebarPanel.Controls.Add(btnHistory);
            buttonY += buttonHeight;

            // Manage Users Button (Admin only)
            if (_currentUser.Role == UserRole.Admin)
            {
                btnUsers = CreateSidebarButton("👤  Manage Users", buttonY);
                btnUsers.Click += (s, e) => { ShowUsers(); SetActiveButton(btnUsers); };
                sidebarPanel.Controls.Add(btnUsers);
                buttonY += buttonHeight;
            }

            // Logout Button at bottom
            btnLogout = new Button();
            btnLogout.Text = "🚪  Logout";
            btnLogout.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.BackColor = Color.FromArgb(192, 57, 43);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Size = new Size(buttonWidth - 40, buttonHeight);
            btnLogout.Location = new Point(20, this.ClientSize.Height - 80);
            btnLogout.TextAlign = ContentAlignment.MiddleLeft;
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLogout.Click += btnLogout_Click;
            sidebarPanel.Controls.Add(btnLogout);

            // ========== MAIN CONTENT PANEL ==========
            mainContentPanel = new Panel();
            mainContentPanel.BackColor = Color.FromArgb(240, 242, 245);
            mainContentPanel.Size = new Size(this.ClientSize.Width - 280, this.ClientSize.Height);
            mainContentPanel.Location = new Point(280, 0);
            mainContentPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            mainContentPanel.AutoScroll = true;
            this.Controls.Add(mainContentPanel);

            // Show Overview by default
            ShowOverview();

            // Set default active button
            SetActiveButton(btnOverview);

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

            btn.MouseEnter += (s, e) => { if (btn != activeButton) btn.BackColor = Color.FromArgb(52, 73, 94); };
            btn.MouseLeave += (s, e) => { if (btn != activeButton) btn.BackColor = Color.FromArgb(44, 62, 80); };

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

        // ========== MAIN CONTENT PAGES ==========

        private void ShowOverview()
        {
            mainContentPanel.Controls.Clear();

            int margin = 30;
            int currentY = margin;

            // Welcome Header
            Panel headerPanel = new Panel();
            headerPanel.Size = new Size(mainContentPanel.Width - 2 * margin, 100);
            headerPanel.Location = new Point(margin, currentY);
            headerPanel.BackColor = Color.White;
            mainContentPanel.Controls.Add(headerPanel);

            Label lblWelcomeBig = new Label();
            lblWelcomeBig.Text = $"Welcome back, {_currentUser.FullName} 🏅";
            lblWelcomeBig.Location = new Point(30, 25);
            lblWelcomeBig.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblWelcomeBig.ForeColor = Color.FromArgb(44, 62, 80);
            lblWelcomeBig.AutoSize = true;
            headerPanel.Controls.Add(lblWelcomeBig);

            Label lblDate = new Label();
            lblDate.Name = "lblDate";
            lblDate.Text = DateTime.Now.ToString("dd MMMM yyyy");
            lblDate.Location = new Point(30, 60);
            lblDate.Font = new Font("Segoe UI", 12);
            lblDate.ForeColor = Color.FromArgb(52, 152, 219);
            lblDate.AutoSize = true;
            headerPanel.Controls.Add(lblDate);

            Label lblRole = new Label();
            lblRole.Text = _currentUser.Role == UserRole.Admin ? "Administrator" : "Staff";
            lblRole.Location = new Point(headerPanel.Width - 150, 40);
            lblRole.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblRole.ForeColor = Color.FromArgb(127, 140, 141);
            lblRole.AutoSize = true;
            headerPanel.Controls.Add(lblRole);

            currentY += 120;

            // Stats Cards Row
            int cardWidth = (mainContentPanel.Width - 4 * margin) / 3;
            int cardHeight = 120;

            // Today's Bookings Card
            Panel bookingsCard = CreateStatCard("Today's Bookings", "lblTodayBookings", "📅", margin, currentY, cardWidth, cardHeight, Color.FromArgb(52, 152, 219));
            mainContentPanel.Controls.Add(bookingsCard);

            // Active Players Card
            Panel playersCard = CreateStatCard("Active Players", "lblActivePlayers", "👥", margin + cardWidth + margin, currentY, cardWidth, cardHeight, Color.FromArgb(46, 204, 113));
            mainContentPanel.Controls.Add(playersCard);

            // Total Courts Card
            Panel courtsCard = CreateStatCard("Total Courts", "lblTotalCourts", "🏟️", margin + 2 * (cardWidth + margin), currentY, cardWidth, cardHeight, Color.FromArgb(155, 89, 182));
            mainContentPanel.Controls.Add(courtsCard);

            currentY += cardHeight + 30;

            // Revenue Card (Full width)
            Panel revenueCard = new Panel();
            revenueCard.Location = new Point(margin, currentY);
            revenueCard.Size = new Size(mainContentPanel.Width - 2 * margin, 100);
            revenueCard.BackColor = Color.FromArgb(44, 62, 80);
            mainContentPanel.Controls.Add(revenueCard);

            Label revenueTitle = new Label();
            revenueTitle.Text = "TODAY'S REVENUE";
            revenueTitle.Location = new Point(30, 25);
            revenueTitle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            revenueTitle.ForeColor = Color.FromArgb(189, 195, 199);
            revenueTitle.AutoSize = true;
            revenueCard.Controls.Add(revenueTitle);

            Label lblTodayRevenue = new Label();
            lblTodayRevenue.Name = "lblTodayRevenue";
            lblTodayRevenue.Text = "₱0";
            lblTodayRevenue.Location = new Point(30, 50);
            lblTodayRevenue.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            lblTodayRevenue.ForeColor = Color.White;
            lblTodayRevenue.AutoSize = true;
            revenueCard.Controls.Add(lblTodayRevenue);

            currentY += 130;

            // Mini Stats Grid
            int miniWidth = (mainContentPanel.Width - 3 * margin) / 2;
            int miniHeight = 80;

            // Total Bookings
            Panel totalBookingsCard = CreateMiniStat("Total Bookings", "lblTotalBookings", "📊", margin, currentY, miniWidth, miniHeight, Color.FromArgb(52, 152, 219));
            mainContentPanel.Controls.Add(totalBookingsCard);

            // Check-ins Today
            Panel checkInsCard = CreateMiniStat("Check-ins Today", "lblCheckIns", "✅", margin + miniWidth + margin, currentY, miniWidth, miniHeight, Color.FromArgb(46, 204, 113));
            mainContentPanel.Controls.Add(checkInsCard);

            currentY += miniHeight + margin;

            // Available Courts
            Panel availableCard = CreateMiniStat("Available Courts", "lblAvailableCourts", "🟢", margin, currentY, miniWidth, miniHeight, Color.FromArgb(155, 89, 182));
            mainContentPanel.Controls.Add(availableCard);

            // Avg Points
            Panel avgPointsCard = CreateMiniStat("Avg. Points", "lblAvgPoints", "⭐", margin + miniWidth + margin, currentY, miniWidth, miniHeight, Color.FromArgb(241, 196, 15));
            mainContentPanel.Controls.Add(avgPointsCard);

            currentY += miniHeight + 30;

            // Schedule Section
            Label scheduleTitle = new Label();
            scheduleTitle.Text = "Today's Schedule";
            scheduleTitle.Location = new Point(margin, currentY);
            scheduleTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            scheduleTitle.ForeColor = Color.FromArgb(44, 62, 80);
            scheduleTitle.AutoSize = true;
            mainContentPanel.Controls.Add(scheduleTitle);

            currentY += 30;

            // DataGridView
            DataGridView dgvSchedule = new DataGridView();
            dgvSchedule.Name = "dgvSchedule";
            dgvSchedule.Location = new Point(margin, currentY);
            dgvSchedule.Size = new Size(mainContentPanel.Width - 2 * margin, 200);
            dgvSchedule.BackgroundColor = Color.White;
            dgvSchedule.BorderStyle = BorderStyle.None;
            dgvSchedule.RowHeadersVisible = false;
            dgvSchedule.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSchedule.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
            dgvSchedule.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvSchedule.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(44, 62, 80);
            dgvSchedule.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvSchedule.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvSchedule.ColumnHeadersHeight = 40;
            dgvSchedule.ReadOnly = true;
            dgvSchedule.AllowUserToAddRows = false;
            mainContentPanel.Controls.Add(dgvSchedule);

            // Load data into the grid
            LoadScheduleData(dgvSchedule);

            // Update all stat labels
            UpdateAllStats();
        }

        private void ShowTodayBookings()
        {
            mainContentPanel.Controls.Clear();

            int margin = 30;
            int currentY = margin;

            // Header
            Label headerLabel = new Label();
            headerLabel.Text = "📅 Today's Bookings";
            headerLabel.Location = new Point(margin, currentY);
            headerLabel.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            headerLabel.ForeColor = Color.FromArgb(44, 62, 80);
            headerLabel.AutoSize = true;
            mainContentPanel.Controls.Add(headerLabel);

            currentY += 50;

            // Date display
            Label dateLabel = new Label();
            dateLabel.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy");
            dateLabel.Location = new Point(margin, currentY);
            dateLabel.Font = new Font("Segoe UI", 12);
            dateLabel.ForeColor = Color.FromArgb(52, 152, 219);
            dateLabel.AutoSize = true;
            mainContentPanel.Controls.Add(dateLabel);

            currentY += 50;

            // Stats Summary Cards
            int cardWidth = 200;
            int cardHeight = 100;

            // Total Bookings Card
            Panel totalCard = new Panel();
            totalCard.Location = new Point(margin, currentY);
            totalCard.Size = new Size(cardWidth, cardHeight);
            totalCard.BackColor = Color.White;
            mainContentPanel.Controls.Add(totalCard);

            Label totalTitle = new Label();
            totalTitle.Text = "Total Bookings";
            totalTitle.Location = new Point(15, 15);
            totalTitle.Font = new Font("Segoe UI", 10);
            totalTitle.ForeColor = Color.FromArgb(127, 140, 141);
            totalTitle.AutoSize = true;
            totalCard.Controls.Add(totalTitle);

            Label totalValue = new Label();
            totalValue.Name = "lblTotalBookingsCount";
            totalValue.Text = "0";
            totalValue.Location = new Point(15, 45);
            totalValue.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            totalValue.ForeColor = Color.FromArgb(52, 152, 219);
            totalValue.AutoSize = true;
            totalCard.Controls.Add(totalValue);

            // Checked-in Card
            Panel checkedCard = new Panel();
            checkedCard.Location = new Point(margin + cardWidth + 20, currentY);
            checkedCard.Size = new Size(cardWidth, cardHeight);
            checkedCard.BackColor = Color.White;
            mainContentPanel.Controls.Add(checkedCard);

            Label checkedTitle = new Label();
            checkedTitle.Text = "Checked In";
            checkedTitle.Location = new Point(15, 15);
            checkedTitle.Font = new Font("Segoe UI", 10);
            checkedTitle.ForeColor = Color.FromArgb(127, 140, 141);
            checkedTitle.AutoSize = true;
            checkedCard.Controls.Add(checkedTitle);

            Label checkedValue = new Label();
            checkedValue.Name = "lblCheckedInCount";
            checkedValue.Text = "0";
            checkedValue.Location = new Point(15, 45);
            checkedValue.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            checkedValue.ForeColor = Color.FromArgb(46, 204, 113);
            checkedValue.AutoSize = true;
            checkedCard.Controls.Add(checkedValue);

            // Pending Card
            Panel pendingCard = new Panel();
            pendingCard.Location = new Point(margin + 2 * (cardWidth + 20), currentY);
            pendingCard.Size = new Size(cardWidth, cardHeight);
            pendingCard.BackColor = Color.White;
            mainContentPanel.Controls.Add(pendingCard);

            Label pendingTitle = new Label();
            pendingTitle.Text = "Pending";
            pendingTitle.Location = new Point(15, 15);
            pendingTitle.Font = new Font("Segoe UI", 10);
            pendingTitle.ForeColor = Color.FromArgb(127, 140, 141);
            pendingTitle.AutoSize = true;
            pendingCard.Controls.Add(pendingTitle);

            Label pendingValue = new Label();
            pendingValue.Name = "lblPendingCount";
            pendingValue.Text = "0";
            pendingValue.Location = new Point(15, 45);
            pendingValue.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            pendingValue.ForeColor = Color.FromArgb(241, 196, 15);
            pendingValue.AutoSize = true;
            pendingCard.Controls.Add(pendingValue);

            currentY += cardHeight + 40;

            // Bookings List Title
            Label listTitle = new Label();
            listTitle.Text = "Booking List";
            listTitle.Location = new Point(margin, currentY);
            listTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            listTitle.ForeColor = Color.FromArgb(44, 62, 80);
            listTitle.AutoSize = true;
            mainContentPanel.Controls.Add(listTitle);

            currentY += 40;

            // DataGridView for bookings
            DataGridView dgvBookings = new DataGridView();
            dgvBookings.Name = "dgvTodayBookings";
            dgvBookings.Location = new Point(margin, currentY);
            dgvBookings.Size = new Size(mainContentPanel.Width - 2 * margin, 300);
            dgvBookings.BackgroundColor = Color.White;
            dgvBookings.BorderStyle = BorderStyle.None;
            dgvBookings.RowHeadersVisible = false;
            dgvBookings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBookings.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
            dgvBookings.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvBookings.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(44, 62, 80);
            dgvBookings.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvBookings.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvBookings.ColumnHeadersHeight = 40;
            dgvBookings.ReadOnly = true;
            dgvBookings.AllowUserToAddRows = false;
            dgvBookings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            mainContentPanel.Controls.Add(dgvBookings);

            // Load today's bookings data
            LoadTodayBookingsData(dgvBookings, totalValue, checkedValue, pendingValue);
        }

        private void LoadTodayBookingsData(DataGridView dgv, Label totalLabel, Label checkedLabel, Label pendingLabel)
        {
            try
            {
                var today = DateTime.Today;
                var tomorrow = today.AddDays(1);

                // Get data from database first
                var bookings = _context.Bookings
                    .Where(b => b.ScheduledDate >= today && b.ScheduledDate < tomorrow)
                    .OrderBy(b => b.TimeSlot.StartTime)
                    .ToList();  // Execute query here

                // Then format in memory
                var formattedBookings = bookings
                    .Select(b => new
                    {
                        Time = b.TimeSlot != null ? b.TimeSlot.StartTime + " - " + b.TimeSlot.EndTime : "N/A",
                        Court = b.Court != null ? b.Court.CourtNumber : "N/A",
                        Customer = b.Customer != null ? b.Customer.FullName : "N/A",
                        Players = b.NumberOfPlayers,
                        Status = b.Status.ToString(),
                        Amount = b.Payments != null && b.Payments.Any() ? $"₱{b.Payments.First().FinalAmount}" : "Unpaid"
                    })
                    .ToList();

                dgv.DataSource = formattedBookings;

                // Update stats
                int total = bookings.Count;
                int checkedIn = bookings.Count(b => b.Status == BookingStatus.CheckedIn);
                int pending = bookings.Count(b => b.Status == BookingStatus.Confirmed ||
                                                  b.Status == BookingStatus.Pending);

                totalLabel.Text = total.ToString();
                checkedLabel.Text = checkedIn.ToString();
                pendingLabel.Text = pending.ToString();

                // Format columns
                if (dgv.Columns.Count > 0)
                {
                    if (dgv.Columns["Time"] != null) dgv.Columns["Time"].Width = 120;
                    if (dgv.Columns["Court"] != null) dgv.Columns["Court"].Width = 80;
                    if (dgv.Columns["Customer"] != null) dgv.Columns["Customer"].Width = 150;
                    if (dgv.Columns["Players"] != null) dgv.Columns["Players"].Width = 60;
                    if (dgv.Columns["Status"] != null) dgv.Columns["Status"].Width = 100;
                    if (dgv.Columns["Amount"] != null) dgv.Columns["Amount"].Width = 100;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading bookings: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowActivePlayers()
        {
            mainContentPanel.Controls.Clear();

            int margin = 30;
            int currentY = margin;

            // Header
            Label headerLabel = new Label();
            headerLabel.Text = "👥 Active Players";
            headerLabel.Location = new Point(margin, currentY);
            headerLabel.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            headerLabel.ForeColor = Color.FromArgb(44, 62, 80);
            headerLabel.AutoSize = true;
            mainContentPanel.Controls.Add(headerLabel);

            currentY += 50;

            // Stats Cards
            int cardWidth = 250;
            int cardHeight = 100;

            // Currently Playing Card
            Panel playingCard = CreateStatCard("Currently Playing", "lblCurrentlyPlaying", "🎾", margin, currentY, cardWidth, cardHeight, Color.FromArgb(52, 152, 219));
            mainContentPanel.Controls.Add(playingCard);

            // Checked In Today Card
            Panel checkedTodayCard = CreateStatCard("Checked In Today", "lblCheckedToday", "✅", margin + cardWidth + 20, currentY, cardWidth, cardHeight, Color.FromArgb(46, 204, 113));
            mainContentPanel.Controls.Add(checkedTodayCard);

            // Total Players Card
            Panel totalPlayersCard = CreateStatCard("Total Players", "lblTotalPlayers", "👥", margin + 2 * (cardWidth + 20), currentY, cardWidth, cardHeight, Color.FromArgb(155, 89, 182));
            mainContentPanel.Controls.Add(totalPlayersCard);

            currentY += cardHeight + 40;

            // Active Players List Title
            Label listTitle = new Label();
            listTitle.Text = "Currently Active Players";
            listTitle.Location = new Point(margin, currentY);
            listTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            listTitle.ForeColor = Color.FromArgb(44, 62, 80);
            listTitle.AutoSize = true;
            mainContentPanel.Controls.Add(listTitle);

            currentY += 40;

            // DataGridView for active players
            DataGridView dgvActive = new DataGridView();
            dgvActive.Location = new Point(margin, currentY);
            dgvActive.Size = new Size(mainContentPanel.Width - 2 * margin, 300);
            dgvActive.BackgroundColor = Color.White;
            dgvActive.BorderStyle = BorderStyle.None;
            dgvActive.RowHeadersVisible = false;
            dgvActive.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvActive.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
            dgvActive.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(44, 62, 80);
            dgvActive.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvActive.ReadOnly = true;
            mainContentPanel.Controls.Add(dgvActive);

            LoadActivePlayersData(dgvActive);
        }

        private void LoadActivePlayersData(DataGridView dgv)
        {
            try
            {
                var today = DateTime.Today;
                var activePlayers = _context.CheckIns
                    .Where(c => c.CheckOutTime == null)
                    .OrderBy(c => c.CheckInTime)
                    .ToList()
                    .Select(c => new
                    {
                        Player = c.Customer != null ? c.Customer.FullName : "N/A",
                        Court = c.Booking != null && c.Booking.Court != null ? c.Booking.Court.CourtNumber : "N/A",
                        CheckInTime = c.CheckInTime.ToString("hh:mm tt"),
                        Duration = DateTime.Now - c.CheckInTime,
                        Players = c.NumberOfPlayers
                    })
                    .ToList()
                    .Select(c => new
                    {
                        c.Player,
                        c.Court,
                        c.CheckInTime,
                        Duration = $"{(int)c.Duration.TotalHours}h {c.Duration.Minutes}m",
                        c.Players
                    })
                    .ToList();

                dgv.DataSource = activePlayers;
            }
            catch (Exception ex)
            {
                // Silently fail
            }
        }

        private void ShowCourts()
        {
            mainContentPanel.Controls.Clear();

            int margin = 30;
            int currentY = margin;

            // Header
            Label headerLabel = new Label();
            headerLabel.Text = "🏟️ Courts & Pricing";
            headerLabel.Location = new Point(margin, currentY);
            headerLabel.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            headerLabel.ForeColor = Color.FromArgb(44, 62, 80);
            headerLabel.AutoSize = true;
            mainContentPanel.Controls.Add(headerLabel);

            // Add Court Button
            Button btnAddCourt = new Button();
            btnAddCourt.Text = "➕ Add New Court";
            btnAddCourt.Location = new Point(mainContentPanel.Width - 200, currentY);
            btnAddCourt.Size = new Size(160, 40);
            btnAddCourt.BackColor = Color.FromArgb(46, 204, 113);
            btnAddCourt.ForeColor = Color.White;
            btnAddCourt.FlatStyle = FlatStyle.Flat;
            btnAddCourt.FlatAppearance.BorderSize = 0;
            btnAddCourt.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnAddCourt.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddCourt.Click += (s, e) => { ShowAddCourtModal(); ShowCourts(); };
            mainContentPanel.Controls.Add(btnAddCourt);

            currentY += 60;

            // Courts Grid
            var courts = _context.Courts.ToList();

            // Auto-generate missing time slots for any courts that have none
            bool addedSlots = false;
            foreach (var court in courts)
            {
                if (!_context.TimeSlots.Any(t => t.CourtId == court.CourtId))
                {
                    // Create default 6 AM to 10 PM slots
                    for (int hour = 6; hour < 22; hour++)
                    {
                        bool isPeak = hour >= 16 && hour <= 21; // 4PM to 9PM
                        _context.TimeSlots.Add(new TimeSlot
                        {
                            CourtId = court.CourtId,
                            StartTime = TimeSpan.FromHours(hour),
                            EndTime = TimeSpan.FromHours(hour + 1),
                            Price = isPeak ? 250 : 150,
                            IsPeakHour = isPeak
                        });
                    }
                    addedSlots = true;
                }
            }
            if (addedSlots)
            {
                _context.SaveChanges();
            }

            if (!courts.Any())
            {
                Label emptyLabel = new Label();
                emptyLabel.Text = "No courts found. Click '➕ Add New Court' to get started.";
                emptyLabel.Location = new Point(margin, currentY + 40);
                emptyLabel.Font = new Font("Segoe UI", 13);
                emptyLabel.ForeColor = Color.FromArgb(127, 140, 141);
                emptyLabel.AutoSize = true;
                mainContentPanel.Controls.Add(emptyLabel);
                return;
            }

            int cardSize = 210;
            int cardsPerRow = 4;
            int startX = margin;

            // Pre-fetch today's booking counts per court
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);
            var todayBookingCounts = _context.Bookings
                .Where(b => b.ScheduledDate >= today && b.ScheduledDate < tomorrow
                         && b.Status != BookingStatus.Cancelled)
                .GroupBy(b => b.CourtId)
                .Select(g => new { CourtId = g.Key, Count = g.Count() })
                .ToList();

            for (int i = 0; i < courts.Count; i++)
            {
                var court = courts[i];
                int row = i / cardsPerRow;
                int col = i % cardsPerRow;

                int x = startX + col * (cardSize + 20);
                int y = currentY + row * (cardSize + 20);

                Panel courtCard = new Panel();
                courtCard.Location = new Point(x, y);
                courtCard.Size = new Size(cardSize, cardSize);
                courtCard.BackColor = Color.White;
                courtCard.BorderStyle = BorderStyle.FixedSingle;
                mainContentPanel.Controls.Add(courtCard);

                // Status colour stripe at top
                Panel stripe = new Panel();
                stripe.Location = new Point(0, 0);
                stripe.Size = new Size(cardSize, 6);
                stripe.BackColor = GetStatusColor(court.Status);
                courtCard.Controls.Add(stripe);

                // Court Number
                Label courtNum = new Label();
                courtNum.Text = court.CourtNumber;
                courtNum.Location = new Point(12, 16);
                courtNum.Font = new Font("Segoe UI", 14, FontStyle.Bold);
                courtNum.ForeColor = Color.FromArgb(44, 62, 80);
                courtNum.AutoSize = true;
                courtCard.Controls.Add(courtNum);

                // Active badge
                Label activeBadge = new Label();
                activeBadge.Text = court.IsActive ? "Active" : "Inactive";
                activeBadge.Location = new Point(cardSize - 65, 18);
                activeBadge.Font = new Font("Segoe UI", 8, FontStyle.Bold);
                activeBadge.ForeColor = court.IsActive ? Color.FromArgb(46, 204, 113) : Color.FromArgb(231, 76, 60);
                activeBadge.AutoSize = true;
                courtCard.Controls.Add(activeBadge);

                // Status
                Label statusLabel = new Label();
                statusLabel.Text = court.Status.ToString();
                statusLabel.Location = new Point(12, 45);
                statusLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                statusLabel.ForeColor = GetStatusColor(court.Status);
                statusLabel.AutoSize = true;
                courtCard.Controls.Add(statusLabel);

                // Today's booking count
                int bookingCount = todayBookingCounts.FirstOrDefault(b => b.CourtId == court.CourtId)?.Count ?? 0;
                Label bookingCountLabel = new Label();
                bookingCountLabel.Text = $"📅 {bookingCount} booking{(bookingCount != 1 ? "s" : "")} today";
                bookingCountLabel.Location = new Point(12, 70);
                bookingCountLabel.Font = new Font("Segoe UI", 9);
                bookingCountLabel.ForeColor = Color.FromArgb(127, 140, 141);
                bookingCountLabel.AutoSize = true;
                courtCard.Controls.Add(bookingCountLabel);

                // Price Info
                var timeSlots = _context.TimeSlots.Where(t => t.CourtId == court.CourtId).ToList();
                Label priceLabel = new Label();
                if (timeSlots.Any())
                {
                    var peak = timeSlots.FirstOrDefault(t => t.IsPeakHour);
                    var offPeak = timeSlots.FirstOrDefault(t => !t.IsPeakHour);
                    priceLabel.Text = $"Peak: ₱{peak?.Price ?? 0}\nOff-Peak: ₱{offPeak?.Price ?? 0}";
                }
                else
                {
                    priceLabel.Text = "No time slots set";
                }
                priceLabel.Location = new Point(12, 96);
                priceLabel.Font = new Font("Segoe UI", 9);
                priceLabel.ForeColor = Color.FromArgb(127, 140, 141);
                priceLabel.AutoSize = true;
                courtCard.Controls.Add(priceLabel);

                // Description
                if (!string.IsNullOrEmpty(court.Description))
                {
                    Label descLabel = new Label();
                    descLabel.Text = court.Description;
                    descLabel.Location = new Point(12, 130);
                    descLabel.Size = new Size(cardSize - 24, 30);
                    descLabel.Font = new Font("Segoe UI", 8);
                    descLabel.ForeColor = Color.FromArgb(149, 165, 166);
                    courtCard.Controls.Add(descLabel);
                }

                // Edit Button
                Button editBtn = new Button();
                editBtn.Text = "✏️ Edit";
                editBtn.Location = new Point(12, cardSize - 45);
                editBtn.Size = new Size(80, 32);
                editBtn.BackColor = Color.FromArgb(52, 152, 219);
                editBtn.ForeColor = Color.White;
                editBtn.FlatStyle = FlatStyle.Flat;
                editBtn.FlatAppearance.BorderSize = 0;
                editBtn.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                var capturedCourt = court;
                editBtn.Click += (s, e) => { EditCourt(capturedCourt.CourtId); ShowCourts(); };
                courtCard.Controls.Add(editBtn);

                // Remove Button
                Button removeBtn = new Button();
                removeBtn.Text = "🗑️";
                removeBtn.Location = new Point(100, cardSize - 45);
                removeBtn.Size = new Size(40, 32);
                removeBtn.BackColor = Color.FromArgb(231, 76, 60);
                removeBtn.ForeColor = Color.White;
                removeBtn.FlatStyle = FlatStyle.Flat;
                removeBtn.FlatAppearance.BorderSize = 0;
                removeBtn.Font = new Font("Segoe UI", 9);
                removeBtn.Click += (s, e) => { RemoveCourt(capturedCourt.CourtId); ShowCourts(); };
                courtCard.Controls.Add(removeBtn);
            }
        }

        private Color GetStatusColor(CourtStatus status)
        {
            return status switch
            {
                CourtStatus.Available => Color.FromArgb(46, 204, 113),
                CourtStatus.Occupied => Color.FromArgb(52, 152, 219),
                CourtStatus.UnderMaintenance => Color.FromArgb(241, 196, 15),
                CourtStatus.Reserved => Color.FromArgb(155, 89, 182),
                _ => Color.FromArgb(127, 140, 141)
            };
        }

        private void ShowAddCourtModal()
        {
            Form addForm = new Form();
            addForm.Text = "Add New Court";
            addForm.Size = new Size(420, 360);
            addForm.StartPosition = FormStartPosition.CenterParent;
            addForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            addForm.MaximizeBox = false;
            addForm.BackColor = Color.White;

            int m = 25, y = 20;

            Label titleLbl = new Label { Text = "🏟️ Add New Court", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.FromArgb(44, 62, 80), AutoSize = true, Location = new Point(m, y) };
            addForm.Controls.Add(titleLbl); y += 45;

            addForm.Controls.Add(new Label { Text = "Court Number / Name:", Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.FromArgb(44, 62, 80), AutoSize = true, Location = new Point(m, y) }); y += 22;
            TextBox txtNumber = new TextBox { Location = new Point(m, y), Size = new Size(350, 28), Font = new Font("Segoe UI", 10) };
            addForm.Controls.Add(txtNumber); y += 40;

            addForm.Controls.Add(new Label { Text = "Description (optional):", Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.FromArgb(44, 62, 80), AutoSize = true, Location = new Point(m, y) }); y += 22;
            TextBox txtDesc = new TextBox { Location = new Point(m, y), Size = new Size(350, 28), Font = new Font("Segoe UI", 10) };
            addForm.Controls.Add(txtDesc); y += 40;

            addForm.Controls.Add(new Label { Text = "Status:", Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.FromArgb(44, 62, 80), AutoSize = true, Location = new Point(m, y) }); y += 22;
            ComboBox cmbStatus = new ComboBox { Location = new Point(m, y), Size = new Size(200, 28), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10) };
            cmbStatus.Items.AddRange(new[] { "Available", "Occupied", "UnderMaintenance", "Reserved" });
            cmbStatus.SelectedIndex = 0;
            addForm.Controls.Add(cmbStatus); y += 40;

            CheckBox chkActive = new CheckBox { Text = "Set as Active", Checked = true, Location = new Point(m, y), Font = new Font("Segoe UI", 10), Size = new Size(150, 25) };
            addForm.Controls.Add(chkActive); y += 40;

            Button btnSave = new Button { Text = "Add Court", Location = new Point(m, y), Size = new Size(130, 38), BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtNumber.Text))
                {
                    MessageBox.Show("Court Number is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                CourtStatus status = (CourtStatus)Enum.Parse(typeof(CourtStatus), cmbStatus.SelectedItem.ToString());
                var newCourt = new Court { CourtNumber = txtNumber.Text.Trim(), Description = txtDesc.Text.Trim(), Status = status, IsActive = chkActive.Checked };
                _context.Courts.Add(newCourt);
                _context.SaveChanges();
                MessageBox.Show($"Court '{newCourt.CourtNumber}' added!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                addForm.Close();
            };
            addForm.Controls.Add(btnSave);

            Button btnCancel = new Button { Text = "Cancel", Location = new Point(m + 145, y), Size = new Size(90, 38), BackColor = Color.FromArgb(149, 165, 166), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10) };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => addForm.Close();
            addForm.Controls.Add(btnCancel);

            addForm.ShowDialog();
        }

        private void EditCourt(int courtId)
        {
            var court = _context.Courts.Find(courtId);
            if (court == null) return;

            // Get the time slots for this court
            var timeSlots = _context.TimeSlots
                .Where(t => t.CourtId == courtId)
                .OrderBy(t => t.StartTime)
                .ToList();

            Form editForm = new Form();
            editForm.Text = $"Edit Court — {court.CourtNumber}";
            editForm.Size = new Size(500, 550); // Made taller to accommodate price fields
            editForm.StartPosition = FormStartPosition.CenterParent;
            editForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            editForm.MaximizeBox = false;
            editForm.BackColor = Color.White;

            int m = 25, y = 20;

            // Title
            Label titleLbl = new Label
            {
                Text = $"✏️ Edit Court: {court.CourtNumber}",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                AutoSize = true,
                Location = new Point(m, y)
            };
            editForm.Controls.Add(titleLbl);
            y += 45;

            // Court Number
            editForm.Controls.Add(new Label
            {
                Text = "Court Number / Name:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                AutoSize = true,
                Location = new Point(m, y)
            });
            y += 22;

            TextBox txtNumber = new TextBox
            {
                Location = new Point(m, y),
                Size = new Size(400, 28),
                Font = new Font("Segoe UI", 10),
                Text = court.CourtNumber
            };
            editForm.Controls.Add(txtNumber);
            y += 40;

            // Description
            editForm.Controls.Add(new Label
            {
                Text = "Description:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                AutoSize = true,
                Location = new Point(m, y)
            });
            y += 22;

            TextBox txtDesc = new TextBox
            {
                Location = new Point(m, y),
                Size = new Size(400, 28),
                Font = new Font("Segoe UI", 10),
                Text = court.Description ?? ""
            };
            editForm.Controls.Add(txtDesc);
            y += 40;

            // Status
            editForm.Controls.Add(new Label
            {
                Text = "Status:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                AutoSize = true,
                Location = new Point(m, y)
            });
            y += 22;

            ComboBox cmbStatus = new ComboBox
            {
                Location = new Point(m, y),
                Size = new Size(220, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };
            cmbStatus.Items.AddRange(new[] { "Available", "Occupied", "UnderMaintenance", "Reserved" });
            cmbStatus.SelectedItem = court.Status.ToString();
            editForm.Controls.Add(cmbStatus);
            y += 40;

            // Active checkbox
            CheckBox chkActive = new CheckBox
            {
                Text = "Active",
                Checked = court.IsActive,
                Location = new Point(m, y),
                Font = new Font("Segoe UI", 10),
                Size = new Size(100, 25)
            };
            editForm.Controls.Add(chkActive);
            y += 40;

            // ===== PRICING SECTION =====
            Label pricingTitle = new Label
            {
                Text = "💰 Pricing Settings",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                AutoSize = true,
                Location = new Point(m, y)
            };
            editForm.Controls.Add(pricingTitle);
            y += 30;

            // Peak Hour Price
            editForm.Controls.Add(new Label
            {
                Text = "Peak Hour Price (₱):",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                AutoSize = true,
                Location = new Point(m, y)
            });
            y += 22;

            var peakSlot = timeSlots.FirstOrDefault(t => t.IsPeakHour);
            NumericUpDown nudPeakPrice = new NumericUpDown
            {
                Location = new Point(m, y),
                Size = new Size(150, 28),
                Minimum = 0,
                Maximum = 10000,
                Value = peakSlot?.Price ?? 250,
                DecimalPlaces = 2,
                Font = new Font("Segoe UI", 10)
            };
            editForm.Controls.Add(nudPeakPrice);
            y += 40;

            // Off-Peak Hour Price
            editForm.Controls.Add(new Label
            {
                Text = "Off-Peak Price (₱):",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                AutoSize = true,
                Location = new Point(m, y)
            });
            y += 22;

            var offPeakSlot = timeSlots.FirstOrDefault(t => !t.IsPeakHour);
            NumericUpDown nudOffPeakPrice = new NumericUpDown
            {
                Location = new Point(m, y),
                Size = new Size(150, 28),
                Minimum = 0,
                Maximum = 10000,
                Value = offPeakSlot?.Price ?? 150,
                DecimalPlaces = 2,
                Font = new Font("Segoe UI", 10)
            };
            editForm.Controls.Add(nudOffPeakPrice);
            y += 50;

            // Info label about peak hours
            Label infoLabel = new Label
            {
                Text = "Note: Peak hours are typically 4PM-9PM on weekdays and all day weekends.",
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.FromArgb(127, 140, 141),
                AutoSize = true,
                Location = new Point(m, y)
            };
            editForm.Controls.Add(infoLabel);
            y += 30;

            // Buttons
            Button btnSave = new Button
            {
                Text = "Save Changes",
                Location = new Point(m, y),
                Size = new Size(140, 38),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtNumber.Text))
                {
                    MessageBox.Show("Court Number is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Update court basic info
                court.CourtNumber = txtNumber.Text.Trim();
                court.Description = txtDesc.Text.Trim();
                court.Status = (CourtStatus)Enum.Parse(typeof(CourtStatus), cmbStatus.SelectedItem.ToString());
                court.IsActive = chkActive.Checked;

                // Update prices for all time slots
                foreach (var slot in timeSlots)
                {
                    if (slot.IsPeakHour)
                        slot.Price = nudPeakPrice.Value;
                    else
                        slot.Price = nudOffPeakPrice.Value;
                }

                _context.SaveChanges();
                MessageBox.Show("Court updated successfully!\nPeak and Off-Peak prices have been updated.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                editForm.Close();
            };
            editForm.Controls.Add(btnSave);

            Button btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(m + 155, y),
                Size = new Size(90, 38),
                BackColor = Color.FromArgb(149, 165, 166),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10)
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => editForm.Close();
            editForm.Controls.Add(btnCancel);

            editForm.ShowDialog();
        }

        private void RemoveCourt(int courtId)
        {
            var court = _context.Courts.Find(courtId);
            if (court == null) return;

            // Check for active bookings
            bool hasBookings = _context.Bookings.Any(b => b.CourtId == courtId &&
                b.Status != BookingStatus.Cancelled && b.Status != BookingStatus.Completed);
            if (hasBookings)
            {
                MessageBox.Show($"Cannot remove Court '{court.CourtNumber}' — it has active bookings.\nCancel all bookings first.", "Cannot Remove", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show($"Remove court '{court.CourtNumber}'? This cannot be undone.", "Confirm Remove", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                _context.Courts.Remove(court);
                _context.SaveChanges();
                MessageBox.Show("Court removed successfully.", "Removed", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ShowRevenue()
        {
            mainContentPanel.Controls.Clear();

            int margin = 30;
            int currentY = margin;

            // Header
            Label headerLabel = new Label();
            headerLabel.Text = "💰 Revenue Overview";
            headerLabel.Location = new Point(margin, currentY);
            headerLabel.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            headerLabel.ForeColor = Color.FromArgb(44, 62, 80);
            headerLabel.AutoSize = true;
            mainContentPanel.Controls.Add(headerLabel);

            currentY += 60;

            // Date Filter
            Panel filterPanel = new Panel();
            filterPanel.Location = new Point(margin, currentY);
            filterPanel.Size = new Size(mainContentPanel.Width - 2 * margin, 60);
            filterPanel.BackColor = Color.White;
            mainContentPanel.Controls.Add(filterPanel);

            Label dateLabel = new Label();
            dateLabel.Text = "Select Date Range:";
            dateLabel.Location = new Point(15, 20);
            dateLabel.Font = new Font("Segoe UI", 10);
            dateLabel.AutoSize = true;
            filterPanel.Controls.Add(dateLabel);

            DateTimePicker startDate = new DateTimePicker();
            startDate.Location = new Point(150, 15);
            startDate.Value = DateTime.Today.AddDays(-30);
            filterPanel.Controls.Add(startDate);

            DateTimePicker endDate = new DateTimePicker();
            endDate.Location = new Point(350, 15);
            endDate.Value = DateTime.Today;
            filterPanel.Controls.Add(endDate);

            Button applyBtn = new Button();
            applyBtn.Text = "Apply";
            applyBtn.Location = new Point(550, 10);
            applyBtn.Size = new Size(80, 35);
            applyBtn.BackColor = Color.FromArgb(52, 152, 219);
            applyBtn.ForeColor = Color.White;
            applyBtn.FlatStyle = FlatStyle.Flat;
            applyBtn.FlatAppearance.BorderSize = 0;
            filterPanel.Controls.Add(applyBtn);

            currentY += 80;

            // Revenue Stats Cards
            int cardWidth = 250;
            int cardHeight = 100;

            var revenue = CalculateRevenue(startDate.Value, endDate.Value);

            // Total Revenue Card
            Panel totalRevCard = CreateStatCard("Total Revenue", "lblTotalRevenue", "💰", margin, currentY, cardWidth, cardHeight, Color.FromArgb(46, 204, 113));
            UpdateLabelInControl(totalRevCard, "lblTotalRevenue", $"₱{revenue.total:N0}");
            mainContentPanel.Controls.Add(totalRevCard);

            // Cash Revenue Card
            Panel cashCard = CreateStatCard("Cash", "lblCashRevenue", "💵", margin + cardWidth + 20, currentY, cardWidth, cardHeight, Color.FromArgb(52, 152, 219));
            UpdateLabelInControl(cashCard, "lblCashRevenue", $"₱{revenue.cash:N0}");
            mainContentPanel.Controls.Add(cashCard);

            // GCash Revenue Card
            Panel gcashCard = CreateStatCard("GCash", "lblGCashRevenue", "📱", margin + 2 * (cardWidth + 20), currentY, cardWidth, cardHeight, Color.FromArgb(155, 89, 182));
            UpdateLabelInControl(gcashCard, "lblGCashRevenue", $"₱{revenue.gcash:N0}");
            mainContentPanel.Controls.Add(gcashCard);

            currentY += cardHeight + 40;

            // Transactions List
            Label transactionsTitle = new Label();
            transactionsTitle.Text = "Recent Transactions";
            transactionsTitle.Location = new Point(margin, currentY);
            transactionsTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            transactionsTitle.ForeColor = Color.FromArgb(44, 62, 80);
            transactionsTitle.AutoSize = true;
            mainContentPanel.Controls.Add(transactionsTitle);

            currentY += 40;

            DataGridView dgvRevenue = new DataGridView();
            dgvRevenue.Location = new Point(margin, currentY);
            dgvRevenue.Size = new Size(mainContentPanel.Width - 2 * margin, 300);
            dgvRevenue.BackgroundColor = Color.White;
            dgvRevenue.BorderStyle = BorderStyle.None;
            dgvRevenue.RowHeadersVisible = false;
            dgvRevenue.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRevenue.ReadOnly = true;
            mainContentPanel.Controls.Add(dgvRevenue);

            LoadRevenueData(dgvRevenue, startDate.Value, endDate.Value);

            applyBtn.Click += (s, e) => {
                var newRevenue = CalculateRevenue(startDate.Value, endDate.Value);
                UpdateLabelInControl(totalRevCard, "lblTotalRevenue", $"₱{newRevenue.total:N0}");
                UpdateLabelInControl(cashCard, "lblCashRevenue", $"₱{newRevenue.cash:N0}");
                UpdateLabelInControl(gcashCard, "lblGCashRevenue", $"₱{newRevenue.gcash:N0}");
                LoadRevenueData(dgvRevenue, startDate.Value, endDate.Value);
            };
        }

        private (decimal total, decimal cash, decimal gcash) CalculateRevenue(DateTime start, DateTime end)
        {
            var payments = _context.Payments
                .Where(p => p.PaymentDate >= start && p.PaymentDate <= end)
                .ToList();

            decimal total = payments.Sum(p => p.FinalAmount);
            decimal cash = payments.Where(p => p.PaymentMethod == PaymentMethod.Cash).Sum(p => p.FinalAmount);
            decimal gcash = payments.Where(p => p.PaymentMethod == PaymentMethod.GCash || p.PaymentMethod == PaymentMethod.Maya).Sum(p => p.FinalAmount);

            return (total, cash, gcash);
        }

        private void LoadRevenueData(DataGridView dgv, DateTime start, DateTime end)
        {
            // Get data from database first
            var payments = _context.Payments
                .Where(p => p.PaymentDate >= start && p.PaymentDate <= end)
                .OrderByDescending(p => p.PaymentDate)
                .ToList();  // Execute query here

            // Then format in memory
            var transactions = payments
                .Select(p => new
                {
                    Date = p.PaymentDate.ToString("MM/dd/yyyy hh:mm tt"),
                    Customer = p.Customer != null ? p.Customer.FullName : "N/A",
                    Amount = $"₱{p.FinalAmount:N0}",
                    Method = p.PaymentMethod.ToString(),
                    Status = p.Status.ToString()
                })
                .ToList();

            dgv.DataSource = transactions;
        }

        private void ShowLoyalty()
        {
            mainContentPanel.Controls.Clear();

            int margin = 30;
            int currentY = margin;

            // Header
            Label headerLabel = new Label();
            headerLabel.Text = "⭐ Loyalty Points";
            headerLabel.Location = new Point(margin, currentY);
            headerLabel.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            headerLabel.ForeColor = Color.FromArgb(44, 62, 80);
            headerLabel.AutoSize = true;
            mainContentPanel.Controls.Add(headerLabel);

            currentY += 60;

            // Search Box
            Panel searchPanel = new Panel();
            searchPanel.Location = new Point(margin, currentY);
            searchPanel.Size = new Size(mainContentPanel.Width - 2 * margin, 60);
            searchPanel.BackColor = Color.White;
            mainContentPanel.Controls.Add(searchPanel);

            Label searchLabel = new Label();
            searchLabel.Text = "Search Customer:";
            searchLabel.Location = new Point(15, 20);
            searchLabel.Font = new Font("Segoe UI", 10);
            searchLabel.AutoSize = true;
            searchPanel.Controls.Add(searchLabel);

            TextBox searchBox = new TextBox();
            searchBox.Location = new Point(150, 17);
            searchBox.Size = new Size(300, 30);
            searchPanel.Controls.Add(searchBox);

            Button searchBtn = new Button();
            searchBtn.Text = "Search";
            searchBtn.Location = new Point(460, 15);
            searchBtn.Size = new Size(80, 30);
            searchBtn.BackColor = Color.FromArgb(52, 152, 219);
            searchBtn.ForeColor = Color.White;
            searchBtn.FlatStyle = FlatStyle.Flat;
            searchBtn.FlatAppearance.BorderSize = 0;
            searchPanel.Controls.Add(searchBtn);

            currentY += 80;

            // Loyalty Leaderboard
            Label leaderboardTitle = new Label();
            leaderboardTitle.Text = "Top Customers";
            leaderboardTitle.Location = new Point(margin, currentY);
            leaderboardTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            leaderboardTitle.ForeColor = Color.FromArgb(44, 62, 80);
            leaderboardTitle.AutoSize = true;
            mainContentPanel.Controls.Add(leaderboardTitle);

            currentY += 40;

            DataGridView dgvLoyalty = new DataGridView();
            dgvLoyalty.Location = new Point(margin, currentY);
            dgvLoyalty.Size = new Size(mainContentPanel.Width - 2 * margin, 300);
            dgvLoyalty.BackgroundColor = Color.White;
            dgvLoyalty.BorderStyle = BorderStyle.None;
            dgvLoyalty.RowHeadersVisible = false;
            dgvLoyalty.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLoyalty.ReadOnly = true;
            mainContentPanel.Controls.Add(dgvLoyalty);

            LoadLoyaltyData(dgvLoyalty);

            searchBtn.Click += (s, e) => {
                if (string.IsNullOrWhiteSpace(searchBox.Text))
                    LoadLoyaltyData(dgvLoyalty);
                else
                    SearchLoyaltyData(dgvLoyalty, searchBox.Text);
            };
        }

        private void LoadLoyaltyData(DataGridView dgv)
        {
            try
            {
                // Get data from database first
                var users = _context.Users
                    .Where(u => u.Role == UserRole.Customer)
                    .OrderByDescending(u => u.LoyaltyPoints)
                    .Take(20)
                    .ToList();

                // Then add tier in memory with null checking
                var topCustomers = users
                    .Select(u => new
                    {
                        Customer = u.FullName ?? "Unknown",
                        Email = u.Email ?? "No Email",
                        Points = u.LoyaltyPoints,
                        Tier = GetLoyaltyTier(u.LoyaltyPoints),
                        Bookings = u.Bookings?.Count ?? 0  // Safe navigation with null coalescing
                    })
                    .ToList();

                dgv.DataSource = topCustomers;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading loyalty data: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SearchLoyaltyData(DataGridView dgv, string searchTerm)
        {
            try
            {
                // Execute DB query first
                var users = _context.Users
                    .Where(u => u.Role == UserRole.Customer &&
                               (u.FullName.Contains(searchTerm) || u.Email.Contains(searchTerm)))
                    .ToList();

                var results = users
                    .Select(u => new
                    {
                        Customer = u.FullName ?? "Unknown",
                        Email = u.Email ?? "No Email",
                        Points = u.LoyaltyPoints,
                        Tier = GetLoyaltyTier(u.LoyaltyPoints),
                        Bookings = u.Bookings?.Count ?? 0
                    })
                    .ToList();

                dgv.DataSource = results;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching loyalty data: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetLoyaltyTier(int points)
        {
            if (points >= 1000) return "Platinum";
            if (points >= 500) return "Gold";
            if (points >= 200) return "Silver";
            return "Bronze";
        }

        private void ShowHistory()
        {
            mainContentPanel.Controls.Clear();

            int margin = 30;
            int currentY = margin;

            // Header
            Label headerLabel = new Label();
            headerLabel.Text = "📋 Schedule History";
            headerLabel.Location = new Point(margin, currentY);
            headerLabel.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            headerLabel.ForeColor = Color.FromArgb(44, 62, 80);
            headerLabel.AutoSize = true;
            mainContentPanel.Controls.Add(headerLabel);

            currentY += 60;

            // Filter Panel
            Panel filterPanel = new Panel();
            filterPanel.Location = new Point(margin, currentY);
            filterPanel.Size = new Size(mainContentPanel.Width - 2 * margin, 60);
            filterPanel.BackColor = Color.White;
            mainContentPanel.Controls.Add(filterPanel);

            Label filterLabel = new Label();
            filterLabel.Text = "Show:";
            filterLabel.Location = new Point(15, 20);
            filterLabel.Font = new Font("Segoe UI", 10);
            filterLabel.AutoSize = true;
            filterPanel.Controls.Add(filterLabel);

            ComboBox filterCombo = new ComboBox();
            filterCombo.Location = new Point(70, 17);
            filterCombo.Size = new Size(150, 30);
            filterCombo.Items.AddRange(new[] { "All", "Today", "This Week", "This Month", "Last Month" });
            filterCombo.SelectedIndex = 0;
            filterPanel.Controls.Add(filterCombo);

            Button applyBtn = new Button();
            applyBtn.Text = "Apply";
            applyBtn.Location = new Point(240, 15);
            applyBtn.Size = new Size(80, 30);
            applyBtn.BackColor = Color.FromArgb(52, 152, 219);
            applyBtn.ForeColor = Color.White;
            applyBtn.FlatStyle = FlatStyle.Flat;
            filterPanel.Controls.Add(applyBtn);

            currentY += 80;

            // History Grid
            DataGridView dgvHistory = new DataGridView();
            dgvHistory.Location = new Point(margin, currentY);
            dgvHistory.Size = new Size(mainContentPanel.Width - 2 * margin, 400);
            dgvHistory.BackgroundColor = Color.White;
            dgvHistory.BorderStyle = BorderStyle.None;
            dgvHistory.RowHeadersVisible = false;
            dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistory.ReadOnly = true;
            mainContentPanel.Controls.Add(dgvHistory);

            LoadHistoryData(dgvHistory, "All");

            applyBtn.Click += (s, e) => LoadHistoryData(dgvHistory, filterCombo.SelectedItem.ToString());
        }

        private void LoadHistoryData(DataGridView dgv, string filter)
        {
            DateTime startDate = DateTime.MinValue;
            DateTime endDate = DateTime.MaxValue;

            switch (filter)
            {
                case "Today":
                    startDate = DateTime.Today;
                    endDate = DateTime.Today.AddDays(1);
                    break;
                case "This Week":
                    startDate = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);
                    endDate = startDate.AddDays(7);
                    break;
                case "This Month":
                    startDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                    endDate = startDate.AddMonths(1);
                    break;
                case "Last Month":
                    startDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-1);
                    endDate = startDate.AddMonths(1);
                    break;
            }

            // Get data from database first
            var bookings = _context.Bookings
                .Where(b => b.ScheduledDate >= startDate && b.ScheduledDate <= endDate)
                .OrderByDescending(b => b.ScheduledDate)
                .ToList();  // Execute query here

            // Then format in memory
            var history = bookings
                .Select(b => new
                {
                    Date = b.ScheduledDate.ToString("MM/dd/yyyy"),
                    Time = b.TimeSlot != null ? b.TimeSlot.StartTime + " - " + b.TimeSlot.EndTime : "N/A",
                    Court = b.Court != null ? b.Court.CourtNumber : "N/A",
                    Customer = b.Customer != null ? b.Customer.FullName : "N/A",
                    Status = b.Status.ToString(),
                    Amount = b.Payments != null && b.Payments.Any() ? $"₱{b.Payments.First().FinalAmount}" : "Unpaid"
                })
                .ToList();

            dgv.DataSource = history;
        }

        private void ShowUsers()
        {
            if (_currentUser.Role != UserRole.Admin)
            {
                MessageBox.Show("Access denied. Admin only.", "Security",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            mainContentPanel.Controls.Clear();

            int margin = 30;
            int currentY = margin;

            // Header
            Label headerLabel = new Label();
            headerLabel.Text = "👤 Manage Users";
            headerLabel.Location = new Point(margin, currentY);
            headerLabel.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            headerLabel.ForeColor = Color.FromArgb(44, 62, 80);
            headerLabel.AutoSize = true;
            mainContentPanel.Controls.Add(headerLabel);

            currentY += 60;

            // Add User Button
            Button addUserBtn = new Button();
            addUserBtn.Text = "➕ Add New User";
            addUserBtn.Location = new Point(margin, currentY);
            addUserBtn.Size = new Size(150, 40);
            addUserBtn.BackColor = Color.FromArgb(46, 204, 113);
            addUserBtn.ForeColor = Color.White;
            addUserBtn.FlatStyle = FlatStyle.Flat;
            addUserBtn.FlatAppearance.BorderSize = 0;
            addUserBtn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            addUserBtn.Click += AddNewUser;
            mainContentPanel.Controls.Add(addUserBtn);

            currentY += 60;

            // Users Grid
            DataGridView dgvUsers = new DataGridView();
            dgvUsers.Location = new Point(margin, currentY);
            dgvUsers.Size = new Size(mainContentPanel.Width - 2 * margin, 300);
            dgvUsers.BackgroundColor = Color.White;
            dgvUsers.BorderStyle = BorderStyle.None;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.MultiSelect = false;
            dgvUsers.ReadOnly = true;
            mainContentPanel.Controls.Add(dgvUsers);

            // Load users
            LoadUsersData(dgvUsers);

            currentY += 320;

            // Action Buttons Panel
            Panel actionPanel = new Panel();
            actionPanel.Location = new Point(margin, currentY);
            actionPanel.Size = new Size(mainContentPanel.Width - 2 * margin, 50);
            mainContentPanel.Controls.Add(actionPanel);

            Button editBtn = new Button();
            editBtn.Text = "Edit Selected";
            editBtn.Location = new Point(0, 10);
            editBtn.Size = new Size(100, 35);
            editBtn.BackColor = Color.FromArgb(52, 152, 219);
            editBtn.ForeColor = Color.White;
            editBtn.FlatStyle = FlatStyle.Flat;
            editBtn.Click += (s, e) => EditSelectedUser(dgvUsers);
            actionPanel.Controls.Add(editBtn);

            Button disableBtn = new Button();
            disableBtn.Text = "Disable";
            disableBtn.Location = new Point(110, 10);
            disableBtn.Size = new Size(100, 35);
            disableBtn.BackColor = Color.FromArgb(241, 196, 15);
            disableBtn.ForeColor = Color.White;
            disableBtn.FlatStyle = FlatStyle.Flat;
            disableBtn.Click += (s, e) => ToggleUserStatus(dgvUsers, false);
            actionPanel.Controls.Add(disableBtn);

            Button enableBtn = new Button();
            enableBtn.Text = "Enable";
            enableBtn.Location = new Point(220, 10);
            enableBtn.Size = new Size(100, 35);
            enableBtn.BackColor = Color.FromArgb(46, 204, 113);
            enableBtn.ForeColor = Color.White;
            enableBtn.FlatStyle = FlatStyle.Flat;
            enableBtn.Click += (s, e) => ToggleUserStatus(dgvUsers, true);
            actionPanel.Controls.Add(enableBtn);

            Button deleteBtn = new Button();
            deleteBtn.Text = "Delete";
            deleteBtn.Location = new Point(330, 10);
            deleteBtn.Size = new Size(100, 35);
            deleteBtn.BackColor = Color.FromArgb(231, 76, 60);
            deleteBtn.ForeColor = Color.White;
            deleteBtn.FlatStyle = FlatStyle.Flat;
            deleteBtn.Click += (s, e) => DeleteUser(dgvUsers);
            actionPanel.Controls.Add(deleteBtn);

            Button refreshBtn = new Button();
            refreshBtn.Text = "↻ Refresh";
            refreshBtn.Location = new Point(440, 10);
            refreshBtn.Size = new Size(100, 35);
            refreshBtn.BackColor = Color.FromArgb(52, 152, 219);
            refreshBtn.ForeColor = Color.White;
            refreshBtn.FlatStyle = FlatStyle.Flat;
            refreshBtn.Click += (s, e) => LoadUsersData(dgvUsers);
            actionPanel.Controls.Add(refreshBtn);
        }

        private void LoadUsersData(DataGridView dgv)
        {
            var users = _context.Users
                .OrderBy(u => u.Role)
                .ThenBy(u => u.FullName)
                .ToList()
                .Select(u => new
                {
                    u.UserId,
                    u.FullName,
                    u.Email,
                    u.PhoneNumber,
                    Role = u.Role.ToString(),
                    u.IsActive,
                    u.LoyaltyPoints,
                    Created = u.CreatedAt.ToString("MM/dd/yyyy")
                })
                .ToList();

            dgv.DataSource = users;
            if (dgv.Columns["UserId"] != null)
                dgv.Columns["UserId"].Visible = false;
        }

        private void AddNewUser(object sender, EventArgs e)
        {
            // Create a simple input form
            Form addForm = new Form();
            addForm.Text = "Add New User";
            addForm.Size = new Size(400, 450);
            addForm.StartPosition = FormStartPosition.CenterParent;
            addForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            addForm.MaximizeBox = false;
            addForm.MinimizeBox = false;

            int yPos = 20;
            int margin = 20;

            // Full Name
            Label lblName = new Label() { Text = "Full Name:", Location = new Point(margin, yPos), AutoSize = true };
            TextBox txtName = new TextBox() { Location = new Point(margin, yPos + 25), Size = new Size(340, 25) };
            addForm.Controls.Add(lblName);
            addForm.Controls.Add(txtName);
            yPos += 60;

            // Email
            Label lblEmail = new Label() { Text = "Email:", Location = new Point(margin, yPos), AutoSize = true };
            TextBox txtEmail = new TextBox() { Location = new Point(margin, yPos + 25), Size = new Size(340, 25) };
            addForm.Controls.Add(lblEmail);
            addForm.Controls.Add(txtEmail);
            yPos += 60;

            // Phone
            Label lblPhone = new Label() { Text = "Phone:", Location = new Point(margin, yPos), AutoSize = true };
            TextBox txtPhone = new TextBox() { Location = new Point(margin, yPos + 25), Size = new Size(340, 25) };
            addForm.Controls.Add(lblPhone);
            addForm.Controls.Add(txtPhone);
            yPos += 60;

            // Password
            Label lblPassword = new Label() { Text = "Password:", Location = new Point(margin, yPos), AutoSize = true };
            TextBox txtPassword = new TextBox() { Location = new Point(margin, yPos + 25), Size = new Size(340, 25), UseSystemPasswordChar = true };
            addForm.Controls.Add(lblPassword);
            addForm.Controls.Add(txtPassword);
            yPos += 60;

            // Role
            Label lblRole = new Label() { Text = "Role:", Location = new Point(margin, yPos), AutoSize = true };
            ComboBox cmbRole = new ComboBox() { Location = new Point(margin, yPos + 25), Size = new Size(340, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRole.Items.AddRange(new[] { "Admin", "Staff", "Customer", "Organizer" });
            cmbRole.SelectedIndex = 2; // Default to Customer
            addForm.Controls.Add(lblRole);
            addForm.Controls.Add(cmbRole);
            yPos += 60;

            // Buttons
            Button btnSave = new Button() { Text = "Save", Location = new Point(margin, yPos), Size = new Size(100, 35), BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            Button btnCancel = new Button() { Text = "Cancel", Location = new Point(margin + 120, yPos), Size = new Size(100, 35), BackColor = Color.FromArgb(231, 76, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

            btnSave.Click += (s, args) => {
                if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtEmail.Text))
                {
                    MessageBox.Show("Name and Email are required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                UserRole role = UserRole.Customer;
                switch (cmbRole.SelectedItem.ToString())
                {
                    case "Admin": role = UserRole.Admin; break;
                    case "Staff": role = UserRole.Staff; break;
                    case "Organizer": role = UserRole.Organizer; break;
                }

                var user = new User
                {
                    FullName = txtName.Text,
                    Email = txtEmail.Text,
                    PhoneNumber = txtPhone.Text,
                    PasswordHash = txtPassword.Text,
                    Role = role,
                    LoyaltyPoints = 0,
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };

                _context.Users.Add(user);
                _context.SaveChanges();

                MessageBox.Show("User added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                addForm.Close();

                // Refresh the users grid
                foreach (Control c in mainContentPanel.Controls)
                {
                    if (c is DataGridView dgv)
                    {
                        LoadUsersData(dgv);
                        break;
                    }
                }
            };

            btnCancel.Click += (s, args) => addForm.Close();

            addForm.Controls.Add(btnSave);
            addForm.Controls.Add(btnCancel);

            addForm.ShowDialog();
        }

        private void EditSelectedUser(DataGridView dgv)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a user to edit.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int userId = (int)dgv.SelectedRows[0].Cells["UserId"].Value;
            var user = _context.Users.Find(userId);

            if (user == null) return;

            // Create edit form (similar to add form but with existing data)
            Form editForm = new Form();
            editForm.Text = "Edit User";
            editForm.Size = new Size(400, 400);
            editForm.StartPosition = FormStartPosition.CenterParent;
            editForm.FormBorderStyle = FormBorderStyle.FixedDialog;

            int yPos = 20;
            int margin = 20;

            // Full Name
            Label lblName = new Label() { Text = "Full Name:", Location = new Point(margin, yPos), AutoSize = true };
            TextBox txtName = new TextBox() { Location = new Point(margin, yPos + 25), Size = new Size(340, 25), Text = user.FullName };
            editForm.Controls.Add(lblName);
            editForm.Controls.Add(txtName);
            yPos += 60;

            // Email
            Label lblEmail = new Label() { Text = "Email:", Location = new Point(margin, yPos), AutoSize = true };
            TextBox txtEmail = new TextBox() { Location = new Point(margin, yPos + 25), Size = new Size(340, 25), Text = user.Email };
            editForm.Controls.Add(lblEmail);
            editForm.Controls.Add(txtEmail);
            yPos += 60;

            // Phone
            Label lblPhone = new Label() { Text = "Phone:", Location = new Point(margin, yPos), AutoSize = true };
            TextBox txtPhone = new TextBox() { Location = new Point(margin, yPos + 25), Size = new Size(340, 25), Text = user.PhoneNumber };
            editForm.Controls.Add(lblPhone);
            editForm.Controls.Add(txtPhone);
            yPos += 60;

            // Role
            Label lblRole = new Label() { Text = "Role:", Location = new Point(margin, yPos), AutoSize = true };
            ComboBox cmbRole = new ComboBox() { Location = new Point(margin, yPos + 25), Size = new Size(340, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRole.Items.AddRange(new[] { "Admin", "Staff", "Customer", "Organizer" });
            cmbRole.SelectedIndex = (int)user.Role - 1;
            editForm.Controls.Add(lblRole);
            editForm.Controls.Add(cmbRole);
            yPos += 60;

            // Buttons
            Button btnSave = new Button() { Text = "Save", Location = new Point(margin, yPos), Size = new Size(100, 35), BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            Button btnCancel = new Button() { Text = "Cancel", Location = new Point(margin + 120, yPos), Size = new Size(100, 35), BackColor = Color.FromArgb(231, 76, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

            btnSave.Click += (s, args) => {
                user.FullName = txtName.Text;
                user.Email = txtEmail.Text;
                user.PhoneNumber = txtPhone.Text;

                switch (cmbRole.SelectedItem.ToString())
                {
                    case "Admin": user.Role = UserRole.Admin; break;
                    case "Staff": user.Role = UserRole.Staff; break;
                    case "Organizer": user.Role = UserRole.Organizer; break;
                    case "Customer": user.Role = UserRole.Customer; break;
                }

                _context.SaveChanges();
                MessageBox.Show("User updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                editForm.Close();
                LoadUsersData(dgv);
            };

            btnCancel.Click += (s, args) => editForm.Close();

            editForm.Controls.Add(btnSave);
            editForm.Controls.Add(btnCancel);

            editForm.ShowDialog();
        }

        private void ToggleUserStatus(DataGridView dgv, bool activate)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a user.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int userId = (int)dgv.SelectedRows[0].Cells["UserId"].Value;
            var user = _context.Users.Find(userId);

            if (user != null)
            {
                user.IsActive = activate;
                _context.SaveChanges();
                MessageBox.Show($"User {(activate ? "activated" : "deactivated")} successfully!",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsersData(dgv);
            }
        }

        private void DeleteUser(DataGridView dgv)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a user to delete.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Are you sure you want to delete this user?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                int userId = (int)dgv.SelectedRows[0].Cells["UserId"].Value;
                var user = _context.Users.Find(userId);

                if (user != null)
                {
                    _context.Users.Remove(user);
                    _context.SaveChanges();
                    MessageBox.Show("User deleted successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadUsersData(dgv);
                }
            }
        }

        private Panel CreateStatCard(string title, string name, string icon, int x, int y, int width, int height, Color color)
        {
            Panel card = new Panel();
            card.Location = new Point(x, y);
            card.Size = new Size(width, height);
            card.BackColor = Color.White;

            Label iconLabel = new Label();
            iconLabel.Text = icon;
            iconLabel.Location = new Point(15, 20);
            iconLabel.Font = new Font("Segoe UI", 20);
            iconLabel.AutoSize = true;
            card.Controls.Add(iconLabel);

            Label titleLabel = new Label();
            titleLabel.Text = title;
            titleLabel.Location = new Point(15, 55);
            titleLabel.Font = new Font("Segoe UI", 9);
            titleLabel.ForeColor = Color.FromArgb(127, 140, 141);
            titleLabel.AutoSize = true;
            card.Controls.Add(titleLabel);

            Label valueLabel = new Label();
            valueLabel.Name = name;
            valueLabel.Text = "0";
            valueLabel.Location = new Point(width - 80, 25);
            valueLabel.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            valueLabel.ForeColor = color;
            valueLabel.AutoSize = true;
            card.Controls.Add(valueLabel);

            return card;
        }

        private Panel CreateMiniStat(string title, string name, string icon, int x, int y, int width, int height, Color color)
        {
            Panel card = new Panel();
            card.Location = new Point(x, y);
            card.Size = new Size(width, height);
            card.BackColor = Color.White;

            Label iconLabel = new Label();
            iconLabel.Text = icon;
            iconLabel.Location = new Point(15, 20);
            iconLabel.Font = new Font("Segoe UI", 16);
            iconLabel.AutoSize = true;
            card.Controls.Add(iconLabel);

            Label titleLabel = new Label();
            titleLabel.Text = title;
            titleLabel.Location = new Point(50, 15);
            titleLabel.Font = new Font("Segoe UI", 9);
            titleLabel.ForeColor = Color.FromArgb(127, 140, 141);
            titleLabel.AutoSize = true;
            card.Controls.Add(titleLabel);

            Label valueLabel = new Label();
            valueLabel.Name = name;
            valueLabel.Text = "0";
            valueLabel.Location = new Point(50, 40);
            valueLabel.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            valueLabel.ForeColor = color;
            valueLabel.AutoSize = true;
            card.Controls.Add(valueLabel);

            return card;
        }

        private void StartTimer()
        {
            timer = new Timer();
            timer.Interval = 60000;
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            UpdateAllStats();
        }

        private void UpdateAllStats()
        {
            try
            {
                var today = DateTime.Today;
                var tomorrow = today.AddDays(1);

                // Update stats using the helper method
                UpdateLabelValue("lblTodayBookings", _context.Bookings.Count(b => b.ScheduledDate >= today && b.ScheduledDate < tomorrow).ToString());
                UpdateLabelValue("lblActivePlayers", _context.Bookings.Count(b => b.ScheduledDate >= today && b.ScheduledDate < tomorrow && b.Status == BookingStatus.CheckedIn).ToString());
                UpdateLabelValue("lblTotalCourts", _context.Courts.Count().ToString());

                var todayRevenue = _context.Payments.Where(p => p.PaymentDate >= today && p.PaymentDate < tomorrow).Sum(p => (decimal?)p.FinalAmount) ?? 0;
                UpdateLabelValue("lblTodayRevenue", $"₱{todayRevenue:N0}");

                UpdateLabelValue("lblTotalBookings", _context.Bookings.Count().ToString());
                UpdateLabelValue("lblCheckIns", _context.CheckIns.Count(c => c.CheckInTime >= today && c.CheckInTime < tomorrow).ToString());
                UpdateLabelValue("lblAvailableCourts", _context.Courts.Count(c => c.Status == CourtStatus.Available).ToString());

                var avgPoints = _context.Users.Average(u => (int?)u.LoyaltyPoints) ?? 0;
                UpdateLabelValue("lblAvgPoints", avgPoints.ToString("F1"));
            }
            catch (Exception ex)
            {
                // Silently fail - don't show errors on timer updates
            }
        }

        private void UpdateLabelValue(string labelName, string value)
        {
            foreach (Control control in mainContentPanel.Controls)
            {
                UpdateLabelInControl(control, labelName, value);
            }
        }

        private void UpdateLabelInControl(Control parent, string labelName, string value)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is Label label && label.Name == labelName)
                {
                    label.Text = value;
                    return;
                }

                if (control.HasChildren)
                {
                    UpdateLabelInControl(control, labelName, value);
                }
            }
        }

        private void LoadScheduleData(DataGridView dgv)
        {
            try
            {
                var today = DateTime.Today;
                var tomorrow = today.AddDays(1);

                var bookings = _context.Bookings
                    .Where(b => b.ScheduledDate >= today && b.ScheduledDate < tomorrow)
                    .OrderBy(b => b.TimeSlot.StartTime)
                    .Select(b => new
                    {
                        Time = b.TimeSlot != null ? b.TimeSlot.StartTime + " - " + b.TimeSlot.EndTime : "N/A",
                        Court = b.Court != null ? b.Court.CourtNumber : "N/A",
                        Customer = b.Customer != null ? b.Customer.FullName : "N/A",
                        Players = b.NumberOfPlayers,
                        Status = b.Status.ToString()
                    })
                    .ToList();

                dgv.DataSource = bookings;
            }
            catch (Exception ex)
            {
                // Silently fail
            }
        }

        private void LoadDashboardData()
        {
            UpdateAllStats();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to logout?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _context?.Dispose();
                timer?.Stop();

                LoginForm login = new LoginForm();
                login.Show();
                this.Close();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _context?.Dispose();
            timer?.Stop();
            base.OnFormClosing(e);
        }
    }
}