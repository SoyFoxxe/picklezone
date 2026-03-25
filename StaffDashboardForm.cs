using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using PICKLEZONE.Data;
using PICKLEZONE.Models;
using System.Data.Entity;
using Timer = System.Windows.Forms.Timer;

namespace PICKLEZONE
{
    public partial class StaffDashboardForm : Form
    {
        private User _currentUser;
        private ApplicationDbContext _context;
        private Timer? timer;
        private Panel sidebarPanel;
        private Panel mainContentPanel;
        private Button activeButton;

        // Sidebar buttons
        private Button btnOverview;
        private Button btnTodayBookings;
        private Button btnCheckIn;
        private Button btnCustomerNotes;
        private Button btnCustomerProfile;
        private Button btnRecordPayment;
        private Button btnCustomerHistory;
        private Button btnLoyaltyRewards;
        private Button btnLogout;

        public StaffDashboardForm(User user)
        {
            _currentUser = user;
            _context = new ApplicationDbContext();

            this.Text = "PICKLEZONE - Staff Dashboard";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(240, 242, 245);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;

            BuildDashboard();
            LoadDashboardData();
            StartTimer();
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

            // Staff Info Panel
            Panel staffInfoPanel = new Panel();
            staffInfoPanel.BackColor = Color.FromArgb(52, 73, 94);
            staffInfoPanel.Size = new Size(280, 100);
            staffInfoPanel.Location = new Point(0, 80);
            sidebarPanel.Controls.Add(staffInfoPanel);

            Label lblStaffName = new Label();
            lblStaffName.Text = _currentUser.FullName;
            lblStaffName.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblStaffName.ForeColor = Color.White;
            lblStaffName.Location = new Point(20, 25);
            lblStaffName.AutoSize = true;
            staffInfoPanel.Controls.Add(lblStaffName);

            Label lblStaffRole = new Label();
            lblStaffRole.Text = "Staff Member";
            lblStaffRole.Font = new Font("Segoe UI", 10);
            lblStaffRole.ForeColor = Color.FromArgb(189, 195, 199);
            lblStaffRole.Location = new Point(20, 55);
            lblStaffRole.AutoSize = true;
            staffInfoPanel.Controls.Add(lblStaffRole);

            // ========== SIDEBAR BUTTONS ==========
            int buttonY = 200;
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

            // Check-In Players Button (using the safe combined method)
            btnCheckIn = CreateSidebarButton("✅ Check-In/Out Players", buttonY);
            btnCheckIn.Click += (s, e) => { ShowCheckInOut(); SetActiveButton(btnCheckIn); };
            sidebarPanel.Controls.Add(btnCheckIn);
            buttonY += buttonHeight;

            // Customer Notes Button
            btnCustomerNotes = CreateSidebarButton("📝  Customer Notes", buttonY);
            btnCustomerNotes.Click += (s, e) => { ShowCustomerNotes(); SetActiveButton(btnCustomerNotes); };
            sidebarPanel.Controls.Add(btnCustomerNotes);
            buttonY += buttonHeight;

            // Customer Profile Button
            btnCustomerProfile = CreateSidebarButton("👤  Manage Customer", buttonY);
            btnCustomerProfile.Click += (s, e) => { ShowCustomerProfile(); SetActiveButton(btnCustomerProfile); };
            sidebarPanel.Controls.Add(btnCustomerProfile);
            buttonY += buttonHeight;

            // Record Payment Button
            btnRecordPayment = CreateSidebarButton("💰  Record Payment", buttonY);
            btnRecordPayment.Click += (s, e) => { ShowRecordPayment(); SetActiveButton(btnRecordPayment); };
            sidebarPanel.Controls.Add(btnRecordPayment);
            buttonY += buttonHeight;

            // Customer History Button
            btnCustomerHistory = CreateSidebarButton("📋  Customer History", buttonY);
            btnCustomerHistory.Click += (s, e) => { ShowCustomerHistory(); SetActiveButton(btnCustomerHistory); };
            sidebarPanel.Controls.Add(btnCustomerHistory);
            buttonY += buttonHeight;

            // Loyalty Rewards Button
            btnLoyaltyRewards = CreateSidebarButton("⭐  Loyalty Rewards", buttonY);
            btnLoyaltyRewards.Click += (s, e) => { ShowLoyaltyRewards(); SetActiveButton(btnLoyaltyRewards); };
            sidebarPanel.Controls.Add(btnLoyaltyRewards);
            buttonY += buttonHeight;

            // Logout Button at bottom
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

        // ========== OVERVIEW PAGE ==========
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
            lblWelcomeBig.Text = $"Welcome, {_currentUser.FullName}! 👋";
            lblWelcomeBig.Location = new Point(30, 30);
            lblWelcomeBig.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblWelcomeBig.ForeColor = Color.FromArgb(44, 62, 80);
            lblWelcomeBig.AutoSize = true;
            headerPanel.Controls.Add(lblWelcomeBig);

            Label lblDate = new Label();
            lblDate.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy");
            lblDate.Location = new Point(30, 65);
            lblDate.Font = new Font("Segoe UI", 12);
            lblDate.ForeColor = Color.FromArgb(52, 152, 219);
            lblDate.AutoSize = true;
            headerPanel.Controls.Add(lblDate);

            Label lblRole = new Label();
            lblRole.Text = "Staff Member";
            lblRole.Location = new Point(headerPanel.Width - 150, 40);
            lblRole.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblRole.ForeColor = Color.FromArgb(127, 140, 141);
            lblRole.AutoSize = true;
            headerPanel.Controls.Add(lblRole);

            currentY += 120;

            // Quick Actions Title
            Label quickActionsTitle = new Label();
            quickActionsTitle.Text = "Quick Actions";
            quickActionsTitle.Location = new Point(margin, currentY);
            quickActionsTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            quickActionsTitle.ForeColor = Color.FromArgb(44, 62, 80);
            quickActionsTitle.AutoSize = true;
            mainContentPanel.Controls.Add(quickActionsTitle);

            currentY += 50;

            // Quick Action Buttons - All using safe methods
            int buttonWidth = 200;
            int buttonHeight = 80;
            int startX = margin;

            CreateActionButton("📅 New Booking", startX, currentY, buttonWidth, buttonHeight, Color.FromArgb(52, 152, 219), () => ShowTodayBookings());
            CreateActionButton("✅ Check-In", startX + buttonWidth + 20, currentY, buttonWidth, buttonHeight, Color.FromArgb(46, 204, 113), () => ShowCheckInOut());
            CreateActionButton("💰 Record Payment", startX + 2 * (buttonWidth + 20), currentY, buttonWidth, buttonHeight, Color.FromArgb(155, 89, 182), () => ShowRecordPayment());
            CreateActionButton("📝 Add Note", startX + 3 * (buttonWidth + 20), currentY, buttonWidth, buttonHeight, Color.FromArgb(241, 196, 15), () => ShowCustomerNotes());

            currentY += buttonHeight + 40;

            // Today's Schedule Section
            Label scheduleTitle = new Label();
            scheduleTitle.Text = "Today's Schedule";
            scheduleTitle.Location = new Point(margin, currentY);
            scheduleTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            scheduleTitle.ForeColor = Color.FromArgb(44, 62, 80);
            scheduleTitle.AutoSize = true;
            mainContentPanel.Controls.Add(scheduleTitle);

            currentY += 40;

            // DataGridView for schedule
            DataGridView dgvSchedule = new DataGridView();
            dgvSchedule.Location = new Point(margin, currentY);
            dgvSchedule.Size = new Size(mainContentPanel.Width - 2 * margin, 250);
            dgvSchedule.BackgroundColor = Color.White;
            dgvSchedule.BorderStyle = BorderStyle.None;
            dgvSchedule.RowHeadersVisible = false;
            dgvSchedule.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSchedule.ReadOnly = true;
            dgvSchedule.AllowUserToAddRows = false;
            mainContentPanel.Controls.Add(dgvSchedule);

            LoadTodaySchedule(dgvSchedule);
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
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.Click += new EventHandler((s, e) => clickAction());

            btn.MouseEnter += (s, e) => btn.BackColor = ControlPaint.Dark(color, 0.1f);
            btn.MouseLeave += (s, e) => btn.BackColor = color;

            mainContentPanel.Controls.Add(btn);
        }

        private void LoadTodaySchedule(DataGridView dgv)
        {
            try
            {
                var today = DateTime.Today;
                var tomorrow = today.AddDays(1);

                var bookings = _context.Bookings
                    .Where(b => b.ScheduledDate >= today && b.ScheduledDate < tomorrow)
                    .OrderBy(b => b.TimeSlot.StartTime)
                    .ToList();

                var schedule = bookings
                    .Select(b => new
                    {
                        Time = b.TimeSlot != null ? $"{b.TimeSlot.StartTime} - {b.TimeSlot.EndTime}" : "N/A",
                        Court = b.Court != null ? b.Court.CourtNumber : "N/A",
                        Customer = b.Customer != null ? b.Customer.FullName : "N/A",
                        Players = b.NumberOfPlayers,
                        Status = b.Status.ToString()
                    })
                    .ToList();

                dgv.DataSource = schedule;
            }
            catch (Exception ex)
            {
                // Silently fail
            }
        }

        // ========== TODAY'S BOOKINGS PAGE ==========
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

            // Stats Cards
            int cardWidth = 200;
            int cardHeight = 100;

            // Get today's data
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);
            var bookings = _context.Bookings
                .Where(b => b.ScheduledDate >= today && b.ScheduledDate < tomorrow)
                .ToList();

            // Total Bookings Card
            Panel totalCard = CreateStatCard("Total Bookings", "totalBookings", "📊", margin, currentY, cardWidth, cardHeight, Color.FromArgb(52, 152, 219));
            UpdateLabelInControl(totalCard, "totalBookings", bookings.Count.ToString());
            mainContentPanel.Controls.Add(totalCard);

            // Checked In Card
            Panel checkedCard = CreateStatCard("Checked In", "checkedIn", "✅", margin + cardWidth + 20, currentY, cardWidth, cardHeight, Color.FromArgb(46, 204, 113));
            int checkedCount = bookings.Count(b => b.Status == BookingStatus.CheckedIn);
            UpdateLabelInControl(checkedCard, "checkedIn", checkedCount.ToString());
            mainContentPanel.Controls.Add(checkedCard);

            // Pending Card
            Panel pendingCard = CreateStatCard("Pending", "pending", "⏳", margin + 2 * (cardWidth + 20), currentY, cardWidth, cardHeight, Color.FromArgb(241, 196, 15));
            int pendingCount = bookings.Count(b => b.Status == BookingStatus.Confirmed || b.Status == BookingStatus.Pending);
            UpdateLabelInControl(pendingCard, "pending", pendingCount.ToString());
            mainContentPanel.Controls.Add(pendingCard);

            currentY += cardHeight + 40;

            // Action Buttons
            Button btnNewBooking = new Button();
            btnNewBooking.Text = "+ New Booking";
            btnNewBooking.Location = new Point(margin, currentY);
            btnNewBooking.Size = new Size(150, 40);
            btnNewBooking.BackColor = Color.FromArgb(52, 152, 219);
            btnNewBooking.ForeColor = Color.White;
            btnNewBooking.FlatStyle = FlatStyle.Flat;
            btnNewBooking.FlatAppearance.BorderSize = 0;
            btnNewBooking.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnNewBooking.Click += new EventHandler((s, e) => ShowNewBookingForm());
            mainContentPanel.Controls.Add(btnNewBooking);

            Button btnRefresh = new Button();
            btnRefresh.Text = "↻ Refresh";
            btnRefresh.Location = new Point(margin + 170, currentY);
            btnRefresh.Size = new Size(100, 40);
            btnRefresh.BackColor = Color.FromArgb(46, 204, 113);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnRefresh.Click += new EventHandler((s, e) => ShowTodayBookings());
            mainContentPanel.Controls.Add(btnRefresh);

            currentY += 60;

            // Bookings Grid
            DataGridView dgvBookings = new DataGridView();
            dgvBookings.Location = new Point(margin, currentY);
            dgvBookings.Size = new Size(mainContentPanel.Width - 2 * margin, 300);
            dgvBookings.BackgroundColor = Color.White;
            dgvBookings.BorderStyle = BorderStyle.None;
            dgvBookings.RowHeadersVisible = false;
            dgvBookings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBookings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBookings.MultiSelect = false;
            dgvBookings.ReadOnly = true;
            dgvBookings.AllowUserToAddRows = false;
            mainContentPanel.Controls.Add(dgvBookings);

            // Load bookings
            // Load bookings
            var bookingList = bookings
                .OrderBy(b => b.TimeSlot.StartTime)
                .Select(b => new
                {
                    b.BookingId,
                    Time = b.TimeSlot != null ? $"{b.TimeSlot.StartTime} - {b.TimeSlot.EndTime}" : "N/A",
                    Court = b.Court != null ? b.Court.CourtNumber : "N/A",
                    Customer = b.Customer != null ? b.Customer.FullName : "N/A",
                    Players = b.NumberOfPlayers,
                    Status = b.Status.ToString(),
                    // Use Payments collection instead of Payment
                    Amount = b.Payments != null && b.Payments.Any() ? $"₱{b.Payments.First().FinalAmount}" : "Unpaid"
                })
                .ToList();

            dgvBookings.DataSource = bookingList;
            if (dgvBookings.Columns["BookingId"] != null)
                dgvBookings.Columns["BookingId"].Visible = false;

            currentY += 320;

            // Action Panel
            Panel actionPanel = new Panel();
            actionPanel.Location = new Point(margin, currentY);
            actionPanel.Size = new Size(mainContentPanel.Width - 2 * margin, 50);
            mainContentPanel.Controls.Add(actionPanel);

            Button btnCheckIn = new Button();
            btnCheckIn.Text = "Check-In Selected";
            btnCheckIn.Location = new Point(0, 10);
            btnCheckIn.Size = new Size(120, 35);
            btnCheckIn.BackColor = Color.FromArgb(46, 204, 113);
            btnCheckIn.ForeColor = Color.White;
            btnCheckIn.FlatStyle = FlatStyle.Flat;
            btnCheckIn.Click += (s, e) => CheckInSelected(dgvBookings);
            actionPanel.Controls.Add(btnCheckIn);

            Button btnCancel = new Button();
            btnCancel.Text = "Cancel Booking";
            btnCancel.Location = new Point(130, 10);
            btnCancel.Size = new Size(120, 35);
            btnCancel.BackColor = Color.FromArgb(231, 76, 60);
            btnCancel.ForeColor = Color.White;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Click += (s, e) => CancelSelectedBooking(dgvBookings);
            actionPanel.Controls.Add(btnCancel);

            Button btnViewDetails = new Button();
            btnViewDetails.Text = "View Details";
            btnViewDetails.Location = new Point(260, 10);
            btnViewDetails.Size = new Size(120, 35);
            btnViewDetails.BackColor = Color.FromArgb(52, 152, 219);
            btnViewDetails.ForeColor = Color.White;
            btnViewDetails.FlatStyle = FlatStyle.Flat;
            btnViewDetails.Click += (s, e) => ViewBookingDetails(dgvBookings);
            actionPanel.Controls.Add(btnViewDetails);
        }

        private void CheckInSelected(DataGridView dgv)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a booking to check in.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int bookingId = (int)dgv.SelectedRows[0].Cells["BookingId"].Value;
            var booking = _context.Bookings.Find(bookingId);

            if (booking != null)
            {
                booking.Status = BookingStatus.CheckedIn;

                var checkIn = new CheckIn
                {
                    BookingId = bookingId,
                    CustomerId = booking.CustomerId,
                    StaffId = _currentUser.UserId,
                    CheckInTime = DateTime.Now,
                    NumberOfPlayers = booking.NumberOfPlayers
                };

                _context.CheckIns.Add(checkIn);
                _context.SaveChanges();

                MessageBox.Show("Customer checked in successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ShowTodayBookings();
            }
        }

        private void CancelSelectedBooking(DataGridView dgv)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a booking to cancel.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Are you sure you want to cancel this booking?",
                "Confirm Cancel", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                int bookingId = (int)dgv.SelectedRows[0].Cells["BookingId"].Value;
                var booking = _context.Bookings.Find(bookingId);

                if (booking != null)
                {
                    booking.Status = BookingStatus.Cancelled;
                    _context.SaveChanges();
                    MessageBox.Show("Booking cancelled successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ShowTodayBookings();
                }
            }
        }

        private void ViewBookingDetails(DataGridView dgv)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a booking to view.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int bookingId = (int)dgv.SelectedRows[0].Cells["BookingId"].Value;

            var booking = _context.Bookings
                .Include("Customer")
                .Include("Court")
                .Include("TimeSlot")
                .Include("Payments")  // Changed from "Payment" to "Payments"
                .FirstOrDefault(b => b.BookingId == bookingId);

            if (booking != null)
            {
                var payment = booking.Payments?.FirstOrDefault();  // Get first payment if exists

                string details = $"Booking Details:\n\n" +
                                $"Customer: {booking.Customer?.FullName}\n" +
                                $"Court: {booking.Court?.CourtNumber}\n" +
                                $"Date: {booking.ScheduledDate:MM/dd/yyyy}\n" +
                                $"Time: {booking.TimeSlot?.StartTime} - {booking.TimeSlot?.EndTime}\n" +
                                $"Players: {booking.NumberOfPlayers}\n" +
                                $"Status: {booking.Status}\n" +
                                $"Payment: {(payment != null ? $"₱{payment.FinalAmount}" : "Unpaid")}";

                MessageBox.Show(details, "Booking Details",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ShowCustomerNotes()
        {
            mainContentPanel.Controls.Clear();

            int margin = 30;
            int currentY = margin;

            // Header
            Label headerLabel = new Label();
            headerLabel.Text = "📝 Customer Notes";
            headerLabel.Location = new Point(margin, currentY);
            headerLabel.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            headerLabel.ForeColor = Color.FromArgb(44, 62, 80);
            headerLabel.AutoSize = true;
            mainContentPanel.Controls.Add(headerLabel);

            currentY += 50;

            // Customer Selection
            Panel customerPanel = new Panel();
            customerPanel.Location = new Point(margin, currentY);
            customerPanel.Size = new Size(mainContentPanel.Width - 2 * margin, 60);
            customerPanel.BackColor = Color.White;
            mainContentPanel.Controls.Add(customerPanel);

            Label selectCustomer = new Label();
            selectCustomer.Text = "Select Customer:";
            selectCustomer.Location = new Point(15, 20);
            selectCustomer.Font = new Font("Segoe UI", 10);
            selectCustomer.ForeColor = Color.FromArgb(44, 62, 80);
            selectCustomer.AutoSize = true;
            customerPanel.Controls.Add(selectCustomer);

            ComboBox cmbCustomers = new ComboBox();
            cmbCustomers.Location = new Point(140, 17);
            cmbCustomers.Size = new Size(300, 30);
            cmbCustomers.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCustomers.Font = new Font("Segoe UI", 10);
            customerPanel.Controls.Add(cmbCustomers);

            // Load customers
            var customers = _context.Users
                .Where(u => u.Role == UserRole.Customer)
                .OrderBy(u => u.FullName)
                .ToList();

            cmbCustomers.DataSource = customers;
            cmbCustomers.DisplayMember = "FullName";
            cmbCustomers.ValueMember = "UserId";

            currentY += 80;

            // Split view - Notes on left, New Note on right
            Panel leftPanel = new Panel();
            leftPanel.Location = new Point(margin, currentY);
            leftPanel.Size = new Size(400, 400);
            leftPanel.BackColor = Color.White;
            mainContentPanel.Controls.Add(leftPanel);

            Label notesTitle = new Label();
            notesTitle.Text = "Customer Notes";
            notesTitle.Location = new Point(15, 15);
            notesTitle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            notesTitle.ForeColor = Color.FromArgb(44, 62, 80);
            notesTitle.AutoSize = true;
            leftPanel.Controls.Add(notesTitle);

            ListBox lstNotes = new ListBox();
            lstNotes.Location = new Point(15, 45);
            lstNotes.Size = new Size(370, 340);
            lstNotes.Font = new Font("Segoe UI", 10);
            lstNotes.SelectionMode = SelectionMode.None;
            leftPanel.Controls.Add(lstNotes);

            Panel rightPanel = new Panel();
            rightPanel.Location = new Point(margin + 420, currentY);
            rightPanel.Size = new Size(mainContentPanel.Width - 2 * margin - 440, 400);
            rightPanel.BackColor = Color.White;
            mainContentPanel.Controls.Add(rightPanel);

            Label newNoteTitle = new Label();
            newNoteTitle.Text = "Add New Note";
            newNoteTitle.Location = new Point(15, 15);
            newNoteTitle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            newNoteTitle.ForeColor = Color.FromArgb(44, 62, 80);
            newNoteTitle.AutoSize = true;
            rightPanel.Controls.Add(newNoteTitle);

            Label noteTypeLabel = new Label();
            noteTypeLabel.Text = "Note Type:";
            noteTypeLabel.Location = new Point(15, 50);
            noteTypeLabel.Font = new Font("Segoe UI", 10);
            noteTypeLabel.AutoSize = true;
            rightPanel.Controls.Add(noteTypeLabel);

            ComboBox cmbNoteType = new ComboBox();
            cmbNoteType.Location = new Point(15, 75);
            cmbNoteType.Size = new Size(200, 30);
            cmbNoteType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbNoteType.Items.AddRange(new[] { "General", "Complaint", "Preference", "Special Request", "Reminder" });
            cmbNoteType.SelectedIndex = 0;
            rightPanel.Controls.Add(cmbNoteType);

            CheckBox chkImportant = new CheckBox();
            chkImportant.Text = "Mark as Important";
            chkImportant.Location = new Point(230, 75);
            chkImportant.Size = new Size(150, 25);
            rightPanel.Controls.Add(chkImportant);

            Label noteContentLabel = new Label();
            noteContentLabel.Text = "Note Content:";
            noteContentLabel.Location = new Point(15, 115);
            noteContentLabel.Font = new Font("Segoe UI", 10);
            noteContentLabel.AutoSize = true;
            rightPanel.Controls.Add(noteContentLabel);

            TextBox txtNote = new TextBox();
            txtNote.Location = new Point(15, 140);
            txtNote.Size = new Size(350, 100);
            txtNote.Multiline = true;
            txtNote.ScrollBars = ScrollBars.Vertical;
            rightPanel.Controls.Add(txtNote);

            Button btnSaveNote = new Button();
            btnSaveNote.Text = "Save Note";
            btnSaveNote.Location = new Point(15, 250);
            btnSaveNote.Size = new Size(150, 40);
            btnSaveNote.BackColor = Color.FromArgb(52, 152, 219);
            btnSaveNote.ForeColor = Color.White;
            btnSaveNote.FlatStyle = FlatStyle.Flat;
            btnSaveNote.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnSaveNote.Click += (s, e) => SaveCustomerNote(
                (int)cmbCustomers.SelectedValue,
                cmbNoteType.SelectedItem.ToString(),
                txtNote,
                chkImportant.Checked,
                lstNotes
            );
            rightPanel.Controls.Add(btnSaveNote);

            // Load notes when customer changes
            cmbCustomers.SelectedIndexChanged += (s, e) => {
                if (cmbCustomers.SelectedValue is int customerId)
                {
                    LoadCustomerNotes(customerId, lstNotes);
                }
            };
        }

        private void LoadCustomerNotes(int customerId, ListBox lstNotes)
        {
            var notes = _context.CustomerNotes
                .Where(n => n.CustomerId == customerId)
                .OrderByDescending(n => n.CreatedAt)
                .ToList()
                .Select(n => new
                {
                    Display = $"{(n.IsImportant ? "⭐ " : "")}[{n.CreatedAt:MM/dd/yyyy HH:mm}] {n.Type}: {n.Content}"
                })
                .ToList();

            lstNotes.DataSource = notes;
            lstNotes.DisplayMember = "Display";
        }

        private void SaveCustomerNote(int customerId, string type, TextBox txtNote, bool isImportant, ListBox lstNotes)
        {
            string content = txtNote.Text;

            if (string.IsNullOrWhiteSpace(content))
            {
                MessageBox.Show("Please enter note content.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            NoteType noteType = NoteType.General;
            switch (type)
            {
                case "Complaint": noteType = NoteType.Complaint; break;
                case "Preference": noteType = NoteType.Preference; break;
                case "Special Request": noteType = NoteType.SpecialRequest; break;
                case "Reminder": noteType = NoteType.Reminder; break;
            }

            var note = new CustomerNote
            {
                CustomerId = customerId,
                StaffId = _currentUser.UserId,
                Content = content,
                Type = noteType,
                IsImportant = isImportant,
                CreatedAt = DateTime.Now
            };

            _context.CustomerNotes.Add(note);
            _context.SaveChanges();

            MessageBox.Show("Note saved successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            LoadCustomerNotes(customerId, lstNotes);
            txtNote.Clear();
        }

        // ===== CUSTOMER PROFILE METHODS =====
        private void ShowAddCustomerModal()
        {
            Form addForm = new Form();
            addForm.Text = "Add New Customer";
            addForm.Size = new Size(450, 420);
            addForm.StartPosition = FormStartPosition.CenterParent;
            addForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            addForm.MaximizeBox = false;
            addForm.BackColor = Color.White;

            int m = 25, y = 20;

            addForm.Controls.Add(new Label { Text = "👤 Register New Customer", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.FromArgb(44, 62, 80), AutoSize = true, Location = new Point(m, y) }); y += 45;

            addForm.Controls.Add(new Label { Text = "Full Name:", Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.FromArgb(44, 62, 80), AutoSize = true, Location = new Point(m, y) }); y += 22;
            TextBox txtName = new TextBox { Location = new Point(m, y), Size = new Size(380, 28), Font = new Font("Segoe UI", 10) };
            addForm.Controls.Add(txtName); y += 40;

            addForm.Controls.Add(new Label { Text = "Email:", Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.FromArgb(44, 62, 80), AutoSize = true, Location = new Point(m, y) }); y += 22;
            TextBox txtEmail = new TextBox { Location = new Point(m, y), Size = new Size(380, 28), Font = new Font("Segoe UI", 10) };
            addForm.Controls.Add(txtEmail); y += 40;

            addForm.Controls.Add(new Label { Text = "Phone Number:", Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.FromArgb(44, 62, 80), AutoSize = true, Location = new Point(m, y) }); y += 22;
            TextBox txtPhone = new TextBox { Location = new Point(m, y), Size = new Size(380, 28), Font = new Font("Segoe UI", 10) };
            addForm.Controls.Add(txtPhone); y += 40;

            addForm.Controls.Add(new Label { Text = "Password:", Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.FromArgb(44, 62, 80), AutoSize = true, Location = new Point(m, y) }); y += 22;
            TextBox txtPassword = new TextBox { Location = new Point(m, y), Size = new Size(380, 28), Font = new Font("Segoe UI", 10), PasswordChar = '*' };
            addForm.Controls.Add(txtPassword); y += 45;

            Button btnSave = new Button { Text = "Register Customer", Location = new Point(m, y), Size = new Size(170, 38), BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtPhone.Text))
                {
                    MessageBox.Show("Full Name and Phone Number are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!string.IsNullOrWhiteSpace(txtEmail.Text) && _context.Users.Any(u => u.Email == txtEmail.Text.Trim()))
                {
                    MessageBox.Show("A customer with this email already exists.", "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var customer = new User
                {
                    FullName = txtName.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    PhoneNumber = txtPhone.Text.Trim(),
                    PasswordHash = string.IsNullOrWhiteSpace(txtPassword.Text) ? "changeme" : txtPassword.Text,
                    Role = UserRole.Customer,
                    LoyaltyPoints = 0,
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };
                _context.Users.Add(customer);
                _context.SaveChanges();
                MessageBox.Show($"Customer '{customer.FullName}' registered successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                addForm.Close();
            };
            addForm.Controls.Add(btnSave);

            Button btnCancel = new Button { Text = "Cancel", Location = new Point(m + 185, y), Size = new Size(90, 38), BackColor = Color.FromArgb(149, 165, 166), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10) };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => addForm.Close();
            addForm.Controls.Add(btnCancel);

            addForm.ShowDialog();
        }

        private void ShowCustomerProfile()
        {
            mainContentPanel.Controls.Clear();

            int margin = 30;
            int currentY = margin;

            // Header
            Label headerLabel = new Label();
            headerLabel.Text = "👤 Manage Customer Profile";
            headerLabel.Location = new Point(margin, currentY);
            headerLabel.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            headerLabel.ForeColor = Color.FromArgb(44, 62, 80);
            headerLabel.AutoSize = true;
            mainContentPanel.Controls.Add(headerLabel);

            currentY += 10;

            Button btnAddCustomer = new Button();
            btnAddCustomer.Text = "➕ Add New Customer";
            btnAddCustomer.Location = new Point(mainContentPanel.Width - 220, currentY - 10);
            btnAddCustomer.Size = new Size(180, 38);
            btnAddCustomer.BackColor = Color.FromArgb(46, 204, 113);
            btnAddCustomer.ForeColor = Color.White;
            btnAddCustomer.FlatStyle = FlatStyle.Flat;
            btnAddCustomer.FlatAppearance.BorderSize = 0;
            btnAddCustomer.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnAddCustomer.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddCustomer.Click += (s, e) => { ShowAddCustomerModal(); ShowCustomerProfile(); };
            mainContentPanel.Controls.Add(btnAddCustomer);

            currentY += 50;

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

            TextBox txtSearch = new TextBox();
            txtSearch.Location = new Point(130, 17);
            txtSearch.Size = new Size(300, 30);
            searchPanel.Controls.Add(txtSearch);

            Button btnSearch = new Button();
            btnSearch.Text = "Search";
            btnSearch.Location = new Point(440, 15);
            btnSearch.Size = new Size(80, 30);
            btnSearch.BackColor = Color.FromArgb(52, 152, 219);
            btnSearch.ForeColor = Color.White;
            btnSearch.FlatStyle = FlatStyle.Flat;
            searchPanel.Controls.Add(btnSearch);

            currentY += 80;

            DataGridView dgvCustomers = new DataGridView();
            dgvCustomers.Location = new Point(margin, currentY);
            dgvCustomers.Size = new Size(mainContentPanel.Width - 2 * margin, 200);
            dgvCustomers.BackgroundColor = Color.White;
            dgvCustomers.BorderStyle = BorderStyle.None;
            dgvCustomers.RowHeadersVisible = false;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.MultiSelect = false;
            dgvCustomers.ReadOnly = true;
            mainContentPanel.Controls.Add(dgvCustomers);

            LoadCustomerList(dgvCustomers, "");

            btnSearch.Click += (s, e) => LoadCustomerList(dgvCustomers, txtSearch.Text);

            currentY += 220;

            Panel editPanel = new Panel();
            editPanel.Location = new Point(margin, currentY);
            editPanel.Size = new Size(mainContentPanel.Width - 2 * margin, 250);
            editPanel.BackColor = Color.White;
            mainContentPanel.Controls.Add(editPanel);

            Label editTitle = new Label();
            editTitle.Text = "Edit Customer Details";
            editTitle.Location = new Point(15, 15);
            editTitle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            editTitle.ForeColor = Color.FromArgb(44, 62, 80);
            editTitle.AutoSize = true;
            editPanel.Controls.Add(editTitle);

            Label lblName = new Label();
            lblName.Text = "Full Name:";
            lblName.Location = new Point(15, 50);
            lblName.Font = new Font("Segoe UI", 10);
            lblName.AutoSize = true;
            editPanel.Controls.Add(lblName);

            TextBox txtName = new TextBox();
            txtName.Name = "txtEditName";
            txtName.Location = new Point(15, 75);
            txtName.Size = new Size(300, 30);
            editPanel.Controls.Add(txtName);

            Label lblEmail = new Label();
            lblEmail.Text = "Email:";
            lblEmail.Location = new Point(330, 50);
            lblEmail.Font = new Font("Segoe UI", 10);
            lblEmail.AutoSize = true;
            editPanel.Controls.Add(lblEmail);

            TextBox txtEmail = new TextBox();
            txtEmail.Name = "txtEditEmail";
            txtEmail.Location = new Point(330, 75);
            txtEmail.Size = new Size(300, 30);
            editPanel.Controls.Add(txtEmail);

            Label lblPhone = new Label();
            lblPhone.Text = "Phone:";
            lblPhone.Location = new Point(15, 120);
            lblPhone.Font = new Font("Segoe UI", 10);
            lblPhone.AutoSize = true;
            editPanel.Controls.Add(lblPhone);

            TextBox txtPhone = new TextBox();
            txtPhone.Name = "txtEditPhone";
            txtPhone.Location = new Point(15, 145);
            txtPhone.Size = new Size(300, 30);
            editPanel.Controls.Add(txtPhone);

            CheckBox chkActive = new CheckBox();
            chkActive.Text = "Active";
            chkActive.Location = new Point(330, 145);
            chkActive.Size = new Size(100, 25);
            editPanel.Controls.Add(chkActive);

            Button btnUpdate = new Button();
            btnUpdate.Text = "Update Customer";
            btnUpdate.Location = new Point(15, 190);
            btnUpdate.Size = new Size(150, 40);
            btnUpdate.BackColor = Color.FromArgb(46, 204, 113);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Click += (s, e) => UpdateCustomer(dgvCustomers, txtName, txtEmail, txtPhone, chkActive);
            editPanel.Controls.Add(btnUpdate);

            Button btnReset = new Button();
            btnReset.Text = "Reset";
            btnReset.Location = new Point(180, 190);
            btnReset.Size = new Size(100, 40);
            btnReset.BackColor = Color.FromArgb(52, 152, 219);
            btnReset.ForeColor = Color.White;
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.Click += (s, e) => ClearEditForm(txtName, txtEmail, txtPhone, chkActive);
            editPanel.Controls.Add(btnReset);

            dgvCustomers.SelectionChanged += (s, e) => {
                if (dgvCustomers.SelectedRows.Count > 0)
                {
                    int userId = (int)dgvCustomers.SelectedRows[0].Cells["UserId"].Value;
                    var user = _context.Users.Find(userId);
                    if (user != null)
                    {
                        txtName.Text = user.FullName;
                        txtEmail.Text = user.Email;
                        txtPhone.Text = user.PhoneNumber;
                        chkActive.Checked = user.IsActive;
                    }
                }
            };
        }

        private void LoadCustomerList(DataGridView dgv, string search)
        {
            var query = _context.Users.Where(u => u.Role == UserRole.Customer);

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(u => u.FullName.Contains(search) || u.Email.Contains(search));
            }

            var customers = query
                .OrderBy(u => u.FullName)
                .ToList()
                .Select(u => new
                {
                    u.UserId,
                    u.FullName,
                    u.Email,
                    u.PhoneNumber,
                    u.LoyaltyPoints,
                    Status = u.IsActive ? "Active" : "Inactive"
                })
                .ToList();

            dgv.DataSource = customers;
            if (dgv.Columns["UserId"] != null)
                dgv.Columns["UserId"].Visible = false;
        }

        private void UpdateCustomer(DataGridView dgv, TextBox name, TextBox email, TextBox phone, CheckBox active)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a customer to update.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int userId = (int)dgv.SelectedRows[0].Cells["UserId"].Value;
            var user = _context.Users.Find(userId);

            if (user != null)
            {
                user.FullName = name.Text;
                user.Email = email.Text;
                user.PhoneNumber = phone.Text;
                user.IsActive = active.Checked;

                _context.SaveChanges();

                MessageBox.Show("Customer updated successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadCustomerList(dgv, "");
                ClearEditForm(name, email, phone, active);
            }
        }

        private void ClearEditForm(TextBox name, TextBox email, TextBox phone, CheckBox active)
        {
            name.Clear();
            email.Clear();
            phone.Clear();
            active.Checked = true;
        }

        // ========== RECORD PAYMENT PAGE ==========
        private void ShowRecordPayment()
        {
            mainContentPanel.Controls.Clear();

            int margin = 30;
            int currentY = margin;

            // Header
            Label headerLabel = new Label();
            headerLabel.Text = "💰 Record Payment";
            headerLabel.Location = new Point(margin, currentY);
            headerLabel.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            headerLabel.ForeColor = Color.FromArgb(44, 62, 80);
            headerLabel.AutoSize = true;
            mainContentPanel.Controls.Add(headerLabel);

            currentY += 50;

            // Booking Selection
            Panel bookingPanel = new Panel();
            bookingPanel.Location = new Point(margin, currentY);
            bookingPanel.Size = new Size(mainContentPanel.Width - 2 * margin, 100);
            bookingPanel.BackColor = Color.White;
            mainContentPanel.Controls.Add(bookingPanel);

            Label selectBooking = new Label();
            selectBooking.Text = "Select Booking:";
            selectBooking.Location = new Point(15, 20);
            selectBooking.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            selectBooking.ForeColor = Color.FromArgb(44, 62, 80);
            selectBooking.AutoSize = true;
            bookingPanel.Controls.Add(selectBooking);

            ComboBox cmbBookings = new ComboBox();
            cmbBookings.Name = "cmbBookings";
            cmbBookings.Location = new Point(15, 45);
            cmbBookings.Size = new Size(500, 30);
            cmbBookings.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBookings.Font = new Font("Segoe UI", 10);
            bookingPanel.Controls.Add(cmbBookings);

            Button btnLoadBooking = new Button();
            btnLoadBooking.Text = "Load Booking";
            btnLoadBooking.Location = new Point(530, 45);
            btnLoadBooking.Size = new Size(100, 30);
            btnLoadBooking.BackColor = Color.FromArgb(52, 152, 219);
            btnLoadBooking.ForeColor = Color.White;
            btnLoadBooking.FlatStyle = FlatStyle.Flat;
            btnLoadBooking.Click += (s, e) => LoadBookingForPayment(cmbBookings);
            bookingPanel.Controls.Add(btnLoadBooking);

            // Get all booking IDs that have payments
            // Get all booking IDs that have payments
            var paidBookingIds = _context.Payments.Select(p => p.BookingId).ToList();

            var unpaidBookings = _context.Bookings
                .Where(b => !paidBookingIds.Contains(b.BookingId) && b.Status != BookingStatus.Cancelled)
                .OrderBy(b => b.ScheduledDate)
                .ToList()
                .Select(b => new
                {
                    b.BookingId,
                    Display = $"#{b.BookingId} - {b.Customer?.FullName} - {b.ScheduledDate:MM/dd/yyyy} - Court {b.Court?.CourtNumber}"
                })
                .ToList();

            cmbBookings.DataSource = unpaidBookings;
            cmbBookings.DisplayMember = "Display";
            cmbBookings.ValueMember = "BookingId";

            currentY += 120;

            // Payment Form
            Panel paymentPanel = new Panel();
            paymentPanel.Location = new Point(margin, currentY);
            paymentPanel.Size = new Size(mainContentPanel.Width - 2 * margin, 300);
            paymentPanel.BackColor = Color.White;
            paymentPanel.Visible = false;
            paymentPanel.Name = "paymentPanel";
            mainContentPanel.Controls.Add(paymentPanel);

            Label paymentTitle = new Label();
            paymentTitle.Text = "Payment Details";
            paymentTitle.Location = new Point(15, 15);
            paymentTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            paymentTitle.ForeColor = Color.FromArgb(44, 62, 80);
            paymentTitle.AutoSize = true;
            paymentPanel.Controls.Add(paymentTitle);

            Label bookingInfo = new Label();
            bookingInfo.Name = "bookingInfo";
            bookingInfo.Location = new Point(15, 50);
            bookingInfo.Font = new Font("Segoe UI", 10);
            bookingInfo.ForeColor = Color.FromArgb(52, 152, 219);
            bookingInfo.AutoSize = true;
            paymentPanel.Controls.Add(bookingInfo);

            Label lblAmount = new Label();
            lblAmount.Text = "Amount Due:";
            lblAmount.Location = new Point(15, 90);
            lblAmount.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblAmount.AutoSize = true;
            paymentPanel.Controls.Add(lblAmount);

            Label lblAmountValue = new Label();
            lblAmountValue.Name = "lblAmountValue";
            lblAmountValue.Location = new Point(120, 90);
            lblAmountValue.Font = new Font("Segoe UI", 10);
            lblAmountValue.ForeColor = Color.FromArgb(44, 62, 80);
            lblAmountValue.AutoSize = true;
            paymentPanel.Controls.Add(lblAmountValue);

            Label lblMethod = new Label();
            lblMethod.Text = "Payment Method:";
            lblMethod.Location = new Point(15, 130);
            lblMethod.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblMethod.AutoSize = true;
            paymentPanel.Controls.Add(lblMethod);

            ComboBox cmbMethod = new ComboBox();
            cmbMethod.Location = new Point(140, 127);
            cmbMethod.Size = new Size(200, 30);
            cmbMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMethod.Items.AddRange(new[] { "Cash", "GCash", "Maya", "Credit Card", "Bank Transfer" });
            cmbMethod.SelectedIndex = 0;
            paymentPanel.Controls.Add(cmbMethod);

            Label lblPaid = new Label();
            lblPaid.Text = "Amount Paid:";
            lblPaid.Location = new Point(15, 170);
            lblPaid.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblPaid.AutoSize = true;
            paymentPanel.Controls.Add(lblPaid);

            TextBox txtPaid = new TextBox();
            txtPaid.Location = new Point(140, 167);
            txtPaid.Size = new Size(200, 30);
            txtPaid.Text = "0";
            paymentPanel.Controls.Add(txtPaid);

            CheckBox chkUsePoints = new CheckBox();
            chkUsePoints.Text = "Use Loyalty Points";
            chkUsePoints.Location = new Point(15, 210);
            chkUsePoints.Size = new Size(150, 25);
            paymentPanel.Controls.Add(chkUsePoints);

            Label lblPointsAvailable = new Label();
            lblPointsAvailable.Name = "lblPointsAvailable";
            lblPointsAvailable.Location = new Point(170, 210);
            lblPointsAvailable.Font = new Font("Segoe UI", 9);
            lblPointsAvailable.ForeColor = Color.FromArgb(127, 140, 141);
            lblPointsAvailable.AutoSize = true;
            paymentPanel.Controls.Add(lblPointsAvailable);

            Button btnProcess = new Button();
            btnProcess.Text = "Process Payment";
            btnProcess.Location = new Point(15, 250);
            btnProcess.Size = new Size(200, 40);
            btnProcess.BackColor = Color.FromArgb(46, 204, 113);
            btnProcess.ForeColor = Color.White;
            btnProcess.FlatStyle = FlatStyle.Flat;
            btnProcess.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnProcess.Click += (s, e) => ProcessPayment(cmbBookings, cmbMethod, txtPaid, chkUsePoints);
            paymentPanel.Controls.Add(btnProcess);
        }

        private void LoadBookingForPayment(ComboBox cmb)
        {
            if (cmb.SelectedValue == null) return;

            int bookingId = (int)cmb.SelectedValue;

            // Use Include with the correct property name
            var booking = _context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Court)
                .Include(b => b.TimeSlot)
                .FirstOrDefault(b => b.BookingId == bookingId);

            if (booking != null)
            {
                var paymentPanel = mainContentPanel.Controls.Find("paymentPanel", true).FirstOrDefault() as Panel;
                if (paymentPanel != null)
                {
                    paymentPanel.Visible = true;

                    var bookingInfo = paymentPanel.Controls.Find("bookingInfo", true).FirstOrDefault() as Label;
                    if (bookingInfo != null)
                    {
                        bookingInfo.Text = $"Booking #{bookingId} - {booking.Customer?.FullName} - Court {booking.Court?.CourtNumber} at {booking.TimeSlot?.StartTime}";
                    }

                    var lblAmount = paymentPanel.Controls.Find("lblAmountValue", true).FirstOrDefault() as Label;
                    if (lblAmount != null)
                    {
                        lblAmount.Text = $"₱{booking.TimeSlot?.Price}";
                    }

                    var lblPoints = paymentPanel.Controls.Find("lblPointsAvailable", true).FirstOrDefault() as Label;
                    if (lblPoints != null && booking.Customer != null)
                    {
                        lblPoints.Text = $"Available: {booking.Customer.LoyaltyPoints} points";
                    }
                }
            }
        }
        private void ProcessPayment(ComboBox cmbBooking, ComboBox cmbMethod, TextBox txtPaid, CheckBox chkPoints)
        {
            if (cmbBooking.SelectedValue == null) return;

            int bookingId = (int)cmbBooking.SelectedValue;
            var booking = _context.Bookings
                .Include("Customer")
                .Include("TimeSlot")
                .FirstOrDefault(b => b.BookingId == bookingId);

            if (booking == null) return;

            if (!decimal.TryParse(txtPaid.Text, out decimal paid) || paid <= 0)
            {
                MessageBox.Show("Please enter a valid amount.", "Invalid Amount",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal amountDue = booking.TimeSlot?.Price ?? 0;
            decimal finalAmount = paid;
            int pointsUsed = 0;

            if (chkPoints.Checked && booking.Customer != null)
            {
                pointsUsed = Math.Min(booking.Customer.LoyaltyPoints, (int)(amountDue / 10));
                finalAmount -= pointsUsed * 10;
                booking.Customer.LoyaltyPoints -= pointsUsed;
            }

            PaymentMethod method = PaymentMethod.Cash;
            switch (cmbMethod.SelectedItem.ToString())
            {
                case "GCash": method = PaymentMethod.GCash; break;
                case "Maya": method = PaymentMethod.Maya; break;
                case "Credit Card": method = PaymentMethod.CreditCard; break;
                case "Bank Transfer": method = PaymentMethod.BankTransfer; break;
            }

            var payment = new Payment
            {
                BookingId = bookingId,
                CustomerId = booking.CustomerId,
                StaffId = _currentUser.UserId,
                Amount = amountDue,
                FinalAmount = finalAmount,
                PaymentMethod = method,
                Status = finalAmount >= amountDue ? PaymentStatus.Paid : PaymentStatus.Partial,
                PaymentDate = DateTime.Now,
                LoyaltyPointsUsed = pointsUsed > 0 ? pointsUsed : null
            };

            _context.Payments.Add(payment);

            int pointsEarned = (int)(finalAmount / 100);
            if (pointsEarned > 0 && booking.Customer != null)
            {
                booking.Customer.LoyaltyPoints += pointsEarned;
            }

            _context.SaveChanges();

            MessageBox.Show($"Payment recorded successfully!\nAmount: ₱{finalAmount}\nPoints Earned: {pointsEarned}",
                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            cmbBooking.SelectedIndex = -1;
            var paymentPanel = mainContentPanel.Controls.Find("paymentPanel", true).FirstOrDefault() as Panel;
            if (paymentPanel != null)
                paymentPanel.Visible = false;
        }

        // ========== CUSTOMER HISTORY PAGE ==========
        private void ShowCustomerHistory()
        {
            mainContentPanel.Controls.Clear();

            int margin = 30;
            int currentY = margin;

            Label headerLabel = new Label();
            headerLabel.Text = "📋 Customer History";
            headerLabel.Location = new Point(margin, currentY);
            headerLabel.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            headerLabel.ForeColor = Color.FromArgb(44, 62, 80);
            headerLabel.AutoSize = true;
            mainContentPanel.Controls.Add(headerLabel);

            currentY += 50;

            Panel customerPanel = new Panel();
            customerPanel.Location = new Point(margin, currentY);
            customerPanel.Size = new Size(mainContentPanel.Width - 2 * margin, 60);
            customerPanel.BackColor = Color.White;
            mainContentPanel.Controls.Add(customerPanel);

            Label selectCustomer = new Label();
            selectCustomer.Text = "Select Customer:";
            selectCustomer.Location = new Point(15, 20);
            selectCustomer.Font = new Font("Segoe UI", 10);
            selectCustomer.ForeColor = Color.FromArgb(44, 62, 80);
            selectCustomer.AutoSize = true;
            customerPanel.Controls.Add(selectCustomer);

            ComboBox cmbCustomers = new ComboBox();
            cmbCustomers.Location = new Point(140, 17);
            cmbCustomers.Size = new Size(400, 30);
            cmbCustomers.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCustomers.Font = new Font("Segoe UI", 10);
            customerPanel.Controls.Add(cmbCustomers);

            var customers = _context.Users
                .Where(u => u.Role == UserRole.Customer)
                .OrderBy(u => u.FullName)
                .ToList();

            cmbCustomers.DataSource = customers;
            cmbCustomers.DisplayMember = "FullName";
            cmbCustomers.ValueMember = "UserId";

            currentY += 80;

            Panel infoPanel = new Panel();
            infoPanel.Location = new Point(margin, currentY);
            infoPanel.Size = new Size(mainContentPanel.Width - 2 * margin, 100);
            infoPanel.BackColor = Color.FromArgb(52, 73, 94);
            infoPanel.Visible = false;
            infoPanel.Name = "infoPanel";
            mainContentPanel.Controls.Add(infoPanel);

            Label customerName = new Label();
            customerName.Name = "customerName";
            customerName.Location = new Point(20, 20);
            customerName.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            customerName.ForeColor = Color.White;
            customerName.AutoSize = true;
            infoPanel.Controls.Add(customerName);

            Label customerEmail = new Label();
            customerEmail.Name = "customerEmail";
            customerEmail.Location = new Point(20, 50);
            customerEmail.Font = new Font("Segoe UI", 10);
            customerEmail.ForeColor = Color.FromArgb(189, 195, 199);
            customerEmail.AutoSize = true;
            infoPanel.Controls.Add(customerEmail);

            Label customerPoints = new Label();
            customerPoints.Name = "customerPoints";
            customerPoints.Location = new Point(mainContentPanel.Width - 2 * margin - 200, 35);
            customerPoints.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            customerPoints.ForeColor = Color.FromArgb(241, 196, 15);
            customerPoints.AutoSize = true;
            infoPanel.Controls.Add(customerPoints);

            currentY += 120;

            Label bookingsTitle = new Label();
            bookingsTitle.Text = "Booking History";
            bookingsTitle.Location = new Point(margin, currentY);
            bookingsTitle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            bookingsTitle.ForeColor = Color.FromArgb(44, 62, 80);
            bookingsTitle.AutoSize = true;
            mainContentPanel.Controls.Add(bookingsTitle);

            currentY += 30;

            DataGridView dgvHistory = new DataGridView();
            dgvHistory.Location = new Point(margin, currentY);
            dgvHistory.Size = new Size(mainContentPanel.Width - 2 * margin, 150);
            dgvHistory.BackgroundColor = Color.White;
            dgvHistory.BorderStyle = BorderStyle.None;
            dgvHistory.RowHeadersVisible = false;
            dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistory.ReadOnly = true;
            dgvHistory.AllowUserToAddRows = false;
            mainContentPanel.Controls.Add(dgvHistory);

            currentY += 170;

            Label paymentTitle = new Label();
            paymentTitle.Text = "Payment History";
            paymentTitle.Location = new Point(margin, currentY);
            paymentTitle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            paymentTitle.ForeColor = Color.FromArgb(44, 62, 80);
            paymentTitle.AutoSize = true;
            mainContentPanel.Controls.Add(paymentTitle);

            currentY += 30;

            DataGridView dgvPayments = new DataGridView();
            dgvPayments.Location = new Point(margin, currentY);
            dgvPayments.Size = new Size(mainContentPanel.Width - 2 * margin, 150);
            dgvPayments.BackgroundColor = Color.White;
            dgvPayments.BorderStyle = BorderStyle.None;
            dgvPayments.RowHeadersVisible = false;
            dgvPayments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPayments.ReadOnly = true;
            dgvPayments.AllowUserToAddRows = false;
            mainContentPanel.Controls.Add(dgvPayments);

            cmbCustomers.SelectedIndexChanged += (s, e) => {
                if (cmbCustomers.SelectedValue is int customerId)
                {
                    LoadCustomerHistory(customerId, infoPanel, dgvHistory, dgvPayments);
                }
            };
        }

        private void LoadCustomerHistory(int customerId, Panel infoPanel, DataGridView dgvHistory, DataGridView dgvPayments)
        {
            var customer = _context.Users
                .Include("Bookings.Court")
                .Include("Bookings.TimeSlot")
                .FirstOrDefault(u => u.UserId == customerId);

            if (customer != null)
            {
                infoPanel.Visible = true;

                var nameLabel = infoPanel.Controls.Find("customerName", true).FirstOrDefault() as Label;
                if (nameLabel != null)
                    nameLabel.Text = customer.FullName;

                var emailLabel = infoPanel.Controls.Find("customerEmail", true).FirstOrDefault() as Label;
                if (emailLabel != null)
                    emailLabel.Text = customer.Email;

                var pointsLabel = infoPanel.Controls.Find("customerPoints", true).FirstOrDefault() as Label;
                if (pointsLabel != null)
                    pointsLabel.Text = $"⭐ {customer.LoyaltyPoints} Points";

                // Booking History - Execute query first, then format
                var bookings = customer.Bookings
                    .OrderByDescending(b => b.ScheduledDate)
                    .ToList() // Execute query here
                    .Select(b => new
                    {
                        Date = b.ScheduledDate.ToString("MM/dd/yyyy"),
                        Time = b.TimeSlot != null ? $"{b.TimeSlot.StartTime} - {b.TimeSlot.EndTime}" : "N/A",
                        Court = b.Court != null ? b.Court.CourtNumber : "N/A",
                        Status = b.Status.ToString(),
                        Players = b.NumberOfPlayers
                    })
                    .ToList();

                dgvHistory.DataSource = bookings;

                // Payment History - Execute query first, then format
                var payments = _context.Payments
                    .Where(p => p.CustomerId == customerId)
                    .OrderByDescending(p => p.PaymentDate)
                    .ToList() // Execute query here
                    .Select(p => new
                    {
                        Date = p.PaymentDate.ToString("MM/dd/yyyy"),
                        Amount = $"₱{p.FinalAmount}",
                        Method = p.PaymentMethod.ToString(),
                        Status = p.Status.ToString(),
                        Booking = $"#{p.BookingId}"
                    })
                    .ToList();

                dgvPayments.DataSource = payments;
            }
        }

        // ========== LOYALTY REWARDS PAGE ==========
        private void ShowLoyaltyRewards()
        {
            mainContentPanel.Controls.Clear();
            Label lbl = new Label();
            lbl.Text = "Loyalty Rewards";
            lbl.Location = new Point(50, 50);
            lbl.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            lbl.ForeColor = Color.FromArgb(44, 62, 80);
            lbl.AutoSize = true;
            mainContentPanel.Controls.Add(lbl);

            int margin = 50;
            int currentY = 120;

            Label searchLabel = new Label();
            searchLabel.Text = "Search Customer:";
            searchLabel.Location = new Point(margin, currentY);
            searchLabel.Font = new Font("Segoe UI", 12);
            searchLabel.ForeColor = Color.FromArgb(44, 62, 80);
            searchLabel.AutoSize = true;
            mainContentPanel.Controls.Add(searchLabel);

            TextBox txtSearch = new TextBox();
            txtSearch.Location = new Point(margin, currentY + 30);
            txtSearch.Size = new Size(300, 30);
            txtSearch.Font = new Font("Segoe UI", 12);
            mainContentPanel.Controls.Add(txtSearch);

            Button btnSearch = new Button();
            btnSearch.Text = "Search";
            btnSearch.Location = new Point(margin + 320, currentY + 28);
            btnSearch.Size = new Size(100, 35);
            btnSearch.BackColor = Color.FromArgb(52, 152, 219);
            btnSearch.ForeColor = Color.White;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.FlatAppearance.BorderSize = 0;
            mainContentPanel.Controls.Add(btnSearch);

            currentY += 80;

            DataGridView dgvCustomers = new DataGridView();
            dgvCustomers.Location = new Point(margin, currentY);
            dgvCustomers.Size = new Size(mainContentPanel.Width - 2 * margin, 300);
            dgvCustomers.BackgroundColor = Color.White;
            dgvCustomers.BorderStyle = BorderStyle.None;
            dgvCustomers.RowHeadersVisible = false;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.ReadOnly = true;
            mainContentPanel.Controls.Add(dgvCustomers);

            var customers = _context.Users
                .Where(u => u.Role == UserRole.Customer)
                .ToList()
                .Select(u => new
                {
                    u.UserId,
                    u.FullName,
                    u.Email,
                    u.PhoneNumber,
                    LoyaltyPoints = u.LoyaltyPoints,
                    Tier = GetLoyaltyTier(u.LoyaltyPoints)
                })
                .ToList();

            dgvCustomers.DataSource = customers;

            btnSearch.Click += (s, e) => {
                var searchResults = _context.Users
                    .Where(u => u.Role == UserRole.Customer &&
                               (u.FullName.Contains(txtSearch.Text) ||
                                u.Email.Contains(txtSearch.Text)))
                    .ToList()
                    .Select(u => new
                    {
                        u.UserId,
                        u.FullName,
                        u.Email,
                        u.PhoneNumber,
                        LoyaltyPoints = u.LoyaltyPoints,
                        Tier = GetLoyaltyTier(u.LoyaltyPoints)
                    })
                    .ToList();

                dgvCustomers.DataSource = searchResults;
            };
        }

        // ========== NEW BOOKING FORM ==========
        private void ShowNewBookingForm()
        {
            Form bookingForm = new Form();
            bookingForm.Text = "New Booking";
            bookingForm.Size = new Size(500, 600);
            bookingForm.StartPosition = FormStartPosition.CenterParent;
            bookingForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            bookingForm.MaximizeBox = false;
            bookingForm.MinimizeBox = false;
            bookingForm.BackColor = Color.White;

            int margin = 30;
            int currentY = 20;

            Label titleLabel = new Label();
            titleLabel.Text = "📅 Create New Booking";
            titleLabel.Location = new Point(margin, currentY);
            titleLabel.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(44, 62, 80);
            titleLabel.AutoSize = true;
            bookingForm.Controls.Add(titleLabel);

            currentY += 50;

            Label lblCustomer = new Label();
            lblCustomer.Text = "Select Customer:";
            lblCustomer.Location = new Point(margin, currentY);
            lblCustomer.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblCustomer.ForeColor = Color.FromArgb(44, 62, 80);
            lblCustomer.AutoSize = true;
            bookingForm.Controls.Add(lblCustomer);

            currentY += 25;

            ComboBox cmbCustomer = new ComboBox();
            cmbCustomer.Location = new Point(margin, currentY);
            cmbCustomer.Size = new Size(400, 30);
            cmbCustomer.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCustomer.Font = new Font("Segoe UI", 10);

            var customers = _context.Users
                .Where(u => u.Role == UserRole.Customer && u.IsActive)
                .OrderBy(u => u.FullName)
                .ToList();

            cmbCustomer.DataSource = customers;
            cmbCustomer.DisplayMember = "FullName";
            cmbCustomer.ValueMember = "UserId";
            bookingForm.Controls.Add(cmbCustomer);

            currentY += 50;

            Label lblCourt = new Label();
            lblCourt.Text = "Select Court:";
            lblCourt.Location = new Point(margin, currentY);
            lblCourt.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblCourt.ForeColor = Color.FromArgb(44, 62, 80);
            lblCourt.AutoSize = true;
            bookingForm.Controls.Add(lblCourt);

            currentY += 25;

            ComboBox cmbCourt = new ComboBox();
            cmbCourt.Location = new Point(margin, currentY);
            cmbCourt.Size = new Size(400, 30);
            cmbCourt.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCourt.Font = new Font("Segoe UI", 10);

            var courts = _context.Courts
                .Where(c => c.IsActive)
                .OrderBy(c => c.CourtNumber)
                .ToList();

            cmbCourt.DataSource = courts;
            cmbCourt.DisplayMember = "CourtNumber";
            cmbCourt.ValueMember = "CourtId";
            bookingForm.Controls.Add(cmbCourt);

            currentY += 50;

            Label lblDate = new Label();
            lblDate.Text = "Select Date:";
            lblDate.Location = new Point(margin, currentY);
            lblDate.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblDate.ForeColor = Color.FromArgb(44, 62, 80);
            lblDate.AutoSize = true;
            bookingForm.Controls.Add(lblDate);

            currentY += 25;

            DateTimePicker dtpDate = new DateTimePicker();
            dtpDate.Location = new Point(margin, currentY);
            dtpDate.Size = new Size(200, 30);
            dtpDate.MinDate = DateTime.Today;
            dtpDate.Font = new Font("Segoe UI", 10);
            bookingForm.Controls.Add(dtpDate);

            currentY += 50;

            Label lblTimeSlot = new Label();
            lblTimeSlot.Text = "Select Time Slot:";
            lblTimeSlot.Location = new Point(margin, currentY);
            lblTimeSlot.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblTimeSlot.ForeColor = Color.FromArgb(44, 62, 80);
            lblTimeSlot.AutoSize = true;
            bookingForm.Controls.Add(lblTimeSlot);

            currentY += 25;

            ComboBox cmbTimeSlot = new ComboBox();
            cmbTimeSlot.Location = new Point(margin, currentY);
            cmbTimeSlot.Size = new Size(400, 30);
            cmbTimeSlot.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTimeSlot.Font = new Font("Segoe UI", 10);
            cmbTimeSlot.Enabled = false;
            bookingForm.Controls.Add(cmbTimeSlot);

            currentY += 50;

            Label lblPlayers = new Label();
            lblPlayers.Text = "Number of Players:";
            lblPlayers.Location = new Point(margin, currentY);
            lblPlayers.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblPlayers.ForeColor = Color.FromArgb(44, 62, 80);
            lblPlayers.AutoSize = true;
            bookingForm.Controls.Add(lblPlayers);

            currentY += 25;

            NumericUpDown nudPlayers = new NumericUpDown();
            nudPlayers.Location = new Point(margin, currentY);
            nudPlayers.Size = new Size(100, 30);
            nudPlayers.Minimum = 1;
            nudPlayers.Maximum = 4;
            nudPlayers.Value = 2;
            nudPlayers.Font = new Font("Segoe UI", 10);
            bookingForm.Controls.Add(nudPlayers);

            currentY += 50;

            Label lblRequests = new Label();
            lblRequests.Text = "Special Requests (Optional):";
            lblRequests.Location = new Point(margin, currentY);
            lblRequests.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblRequests.ForeColor = Color.FromArgb(44, 62, 80);
            lblRequests.AutoSize = true;
            bookingForm.Controls.Add(lblRequests);

            currentY += 25;

            TextBox txtRequests = new TextBox();
            txtRequests.Location = new Point(margin, currentY);
            txtRequests.Size = new Size(400, 100);
            txtRequests.Multiline = true;
            txtRequests.ScrollBars = ScrollBars.Vertical;
            txtRequests.Font = new Font("Segoe UI", 10);
            bookingForm.Controls.Add(txtRequests);

            currentY += 120;

            Button btnCreate = new Button();
            btnCreate.Text = "Create Booking";
            btnCreate.Location = new Point(margin, currentY);
            btnCreate.Size = new Size(150, 40);
            btnCreate.BackColor = Color.FromArgb(46, 204, 113);
            btnCreate.ForeColor = Color.White;
            btnCreate.FlatStyle = FlatStyle.Flat;
            btnCreate.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnCreate.Click += (s, e) => CreateBooking(
                cmbCustomer.SelectedValue,
                cmbCourt.SelectedValue,
                cmbTimeSlot.SelectedValue,
                dtpDate.Value,
                (int)nudPlayers.Value,
                txtRequests.Text,
                bookingForm
            );
            bookingForm.Controls.Add(btnCreate);

            Button btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Location = new Point(margin + 170, currentY);
            btnCancel.Size = new Size(100, 40);
            btnCancel.BackColor = Color.FromArgb(231, 76, 60);
            btnCancel.ForeColor = Color.White;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnCancel.Click += (s, e) => bookingForm.Close();
            bookingForm.Controls.Add(btnCancel);

            cmbCourt.SelectedIndexChanged += (s, e) => LoadAvailableTimeSlots(cmbCourt, dtpDate, cmbTimeSlot);
            dtpDate.ValueChanged += (s, e) => LoadAvailableTimeSlots(cmbCourt, dtpDate, cmbTimeSlot);

            bookingForm.ShowDialog();
        }

        private void LoadAvailableTimeSlots(ComboBox cmbCourt, DateTimePicker dtpDate, ComboBox cmbTimeSlot)
        {
            if (cmbCourt.SelectedValue == null) return;

            int courtId = (int)cmbCourt.SelectedValue;
            DateTime selectedDate = dtpDate.Value.Date;

            var allTimeSlots = _context.TimeSlots
                .Where(t => t.CourtId == courtId)
                .OrderBy(t => t.StartTime)
                .ToList();

            var bookedSlotIds = _context.Bookings
                .Where(b => b.CourtId == courtId &&
                           b.ScheduledDate == selectedDate &&
                           b.Status != BookingStatus.Cancelled &&
                           b.Status != BookingStatus.Completed)
                .Select(b => b.TimeSlotId)
                .ToList();

            var availableSlots = allTimeSlots
                .Where(t => !bookedSlotIds.Contains(t.TimeSlotId))
                .Select(t => new
                {
                    t.TimeSlotId,
                    Display = $"{t.StartTime} - {t.EndTime} (₱{t.Price})"
                })
                .ToList();

            cmbTimeSlot.DataSource = availableSlots;
            cmbTimeSlot.DisplayMember = "Display";
            cmbTimeSlot.ValueMember = "TimeSlotId";
            cmbTimeSlot.Enabled = availableSlots.Any();

            if (!availableSlots.Any())
            {
                MessageBox.Show($"No available time slots for Court {cmbCourt.Text} on {selectedDate:MM/dd/yyyy}.\nAll slots are already booked.",
                    "Fully Booked", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void CreateBooking(object customerIdObj, object courtIdObj, object timeSlotIdObj, DateTime date, int players, string requests, Form bookingForm)
        {
            if (customerIdObj == null || courtIdObj == null || timeSlotIdObj == null)
            {
                MessageBox.Show("Please select customer, court, and time slot.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int customerId = (int)customerIdObj;
            int courtId = (int)courtIdObj;
            int timeSlotId = (int)timeSlotIdObj;

            bool isAvailable = !_context.Bookings.Any(b =>
                b.CourtId == courtId &&
                b.ScheduledDate == date &&
                b.TimeSlotId == timeSlotId &&
                b.Status != BookingStatus.Cancelled &&
                b.Status != BookingStatus.Completed);

            if (!isAvailable)
            {
                MessageBox.Show("This time slot is no longer available. Another booking was made while you were filling the form.\nPlease select another time slot.",
                    "⚠️ SLOT ALREADY BOOKED", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var timeSlot = _context.TimeSlots.Find(timeSlotId);

            var confirmResult = MessageBox.Show(
                $"Confirm booking:\n\n" +
                $"Court: {_context.Courts.Find(courtId)?.CourtNumber}\n" +
                $"Date: {date:MM/dd/yyyy}\n" +
                $"Time: {timeSlot?.StartTime} - {timeSlot?.EndTime}\n" +
                $"Price: ₱{timeSlot?.Price}\n" +
                $"Players: {players}\n\n" +
                $"Create this booking?",
                "Confirm Booking", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmResult != DialogResult.Yes)
                return;

            var booking = new Booking
            {
                CustomerId = customerId,
                CourtId = courtId,
                TimeSlotId = timeSlotId,
                StaffId = _currentUser.UserId,
                ScheduledDate = date,
                BookingDate = DateTime.Now,
                CreatedAt = DateTime.Now,
                Status = BookingStatus.Confirmed,
                NumberOfPlayers = players,
                SpecialRequests = requests
            };

            _context.Bookings.Add(booking);
            _context.SaveChanges();

            MessageBox.Show($"✅ Booking created successfully!\n\n" +
                            $"Booking ID: {booking.BookingId}\n" +
                            $"Court: {_context.Courts.Find(courtId)?.CourtNumber}\n" +
                            $"Date: {date:MM/dd/yyyy}\n" +
                            $"Time: {timeSlot?.StartTime} - {timeSlot?.EndTime}\n" +
                            $"Amount: ₱{timeSlot?.Price}",
                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            bookingForm.Close();
            ShowTodayBookings();
        }

        // ========== CHECK-IN/OUT PAGE (SAFE VERSION) ==========
        private void ShowCheckInOut()
        {
            mainContentPanel.Controls.Clear();

            int margin = 30;
            int currentY = margin;

            Label headerLabel = new Label();
            headerLabel.Text = "✅ Check-In / Check-Out Players";
            headerLabel.Location = new Point(margin, currentY);
            headerLabel.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            headerLabel.ForeColor = Color.FromArgb(44, 62, 80);
            headerLabel.AutoSize = true;
            mainContentPanel.Controls.Add(headerLabel);

            currentY += 60;

            TabControl tabControl = new TabControl();
            tabControl.Location = new Point(margin, currentY);
            tabControl.Size = new Size(mainContentPanel.Width - 2 * margin, 550);
            tabControl.Font = new Font("Segoe UI", 10);
            mainContentPanel.Controls.Add(tabControl);

            // ========== CHECK-IN TAB ==========
            TabPage checkInTab = new TabPage("Check-In Players");
            checkInTab.BackColor = Color.White;
            tabControl.TabPages.Add(checkInTab);

            int tabMargin = 20;
            int tabY = 30;

            Panel searchPanel = new Panel();
            searchPanel.Location = new Point(tabMargin, tabY);
            searchPanel.Size = new Size(checkInTab.Width - 2 * tabMargin, 60);
            searchPanel.BackColor = Color.FromArgb(248, 249, 250);
            checkInTab.Controls.Add(searchPanel);

            Label searchLabel = new Label();
            searchLabel.Text = "Search Booking:";
            searchLabel.Location = new Point(15, 20);
            searchLabel.Font = new Font("Segoe UI", 10);
            searchLabel.AutoSize = true;
            searchPanel.Controls.Add(searchLabel);

            TextBox txtSearchIn = new TextBox();
            txtSearchIn.Location = new Point(130, 17);
            txtSearchIn.Size = new Size(300, 30);
            searchPanel.Controls.Add(txtSearchIn);

            Button btnSearchIn = new Button();
            btnSearchIn.Text = "Search";
            btnSearchIn.Location = new Point(440, 15);
            btnSearchIn.Size = new Size(80, 30);
            btnSearchIn.BackColor = Color.FromArgb(52, 152, 219);
            btnSearchIn.ForeColor = Color.White;
            btnSearchIn.FlatStyle = FlatStyle.Flat;

            tabY += 80;

            Label pendingLabel = new Label();
            pendingLabel.Text = "Today's Bookings Ready for Check-In";
            pendingLabel.Location = new Point(tabMargin, tabY);
            pendingLabel.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            pendingLabel.ForeColor = Color.FromArgb(44, 62, 80);
            pendingLabel.AutoSize = true;
            checkInTab.Controls.Add(pendingLabel);

            tabY += 30;

            DataGridView dgvCheckIn = new DataGridView();
            dgvCheckIn.Location = new Point(tabMargin, tabY);
            dgvCheckIn.Size = new Size(checkInTab.Width - 2 * tabMargin, 250);
            dgvCheckIn.BackgroundColor = Color.White;
            dgvCheckIn.BorderStyle = BorderStyle.None;
            dgvCheckIn.RowHeadersVisible = false;
            dgvCheckIn.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCheckIn.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCheckIn.ReadOnly = true;
            checkInTab.Controls.Add(dgvCheckIn);

            btnSearchIn.Click += (s, e) => LoadCheckInBookings(dgvCheckIn, txtSearchIn.Text);
            searchPanel.Controls.Add(btnSearchIn);

            tabY += 270;

            Button btnPerformCheckIn = new Button();
            btnPerformCheckIn.Text = "✓ CHECK-IN SELECTED";
            btnPerformCheckIn.Location = new Point(tabMargin, tabY);
            btnPerformCheckIn.Size = new Size(200, 45);
            btnPerformCheckIn.BackColor = Color.FromArgb(46, 204, 113);
            btnPerformCheckIn.ForeColor = Color.White;
            btnPerformCheckIn.FlatStyle = FlatStyle.Flat;
            btnPerformCheckIn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnPerformCheckIn.Click += (s, e) => PerformCheckInFromGrid(dgvCheckIn);
            checkInTab.Controls.Add(btnPerformCheckIn);

            LoadCheckInBookings(dgvCheckIn, "");

            // ========== CHECK-OUT TAB ==========
            TabPage checkOutTab = new TabPage("Check-Out Players");
            checkOutTab.BackColor = Color.White;
            tabControl.TabPages.Add(checkOutTab);

            tabY = 30;

            Panel searchOutPanel = new Panel();
            searchOutPanel.Location = new Point(tabMargin, tabY);
            searchOutPanel.Size = new Size(checkOutTab.Width - 2 * tabMargin, 60);
            searchOutPanel.BackColor = Color.FromArgb(248, 249, 250);
            checkOutTab.Controls.Add(searchOutPanel);

            Label searchOutLabel = new Label();
            searchOutLabel.Text = "Search Checked-In Players:";
            searchOutLabel.Location = new Point(15, 20);
            searchOutLabel.Font = new Font("Segoe UI", 10);
            searchOutLabel.AutoSize = true;
            searchOutPanel.Controls.Add(searchOutLabel);

            TextBox txtSearchOut = new TextBox();
            txtSearchOut.Location = new Point(180, 17);
            txtSearchOut.Size = new Size(300, 30);
            searchOutPanel.Controls.Add(txtSearchOut);

            Button btnSearchOut = new Button();
            btnSearchOut.Text = "Search";
            btnSearchOut.Location = new Point(490, 15);
            btnSearchOut.Size = new Size(80, 30);
            btnSearchOut.BackColor = Color.FromArgb(52, 152, 219);
            btnSearchOut.ForeColor = Color.White;
            btnSearchOut.FlatStyle = FlatStyle.Flat;

            tabY += 80;

            Label activeLabel = new Label();
            activeLabel.Text = "Currently Checked-In Players";
            activeLabel.Location = new Point(tabMargin, tabY);
            activeLabel.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            activeLabel.ForeColor = Color.FromArgb(44, 62, 80);
            activeLabel.AutoSize = true;
            checkOutTab.Controls.Add(activeLabel);

            tabY += 30;

            DataGridView dgvCheckOut = new DataGridView();
            dgvCheckOut.Location = new Point(tabMargin, tabY);
            dgvCheckOut.Size = new Size(checkOutTab.Width - 2 * tabMargin, 250);
            dgvCheckOut.BackgroundColor = Color.White;
            dgvCheckOut.BorderStyle = BorderStyle.None;
            dgvCheckOut.RowHeadersVisible = false;
            dgvCheckOut.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCheckOut.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCheckOut.ReadOnly = true;
            checkOutTab.Controls.Add(dgvCheckOut);

            btnSearchOut.Click += (s, e) => LoadCheckOutBookings(dgvCheckOut, txtSearchOut.Text);
            searchOutPanel.Controls.Add(btnSearchOut);

            tabY += 270;

            Button btnPerformCheckOut = new Button();
            btnPerformCheckOut.Text = "↩ CHECK-OUT SELECTED";
            btnPerformCheckOut.Location = new Point(tabMargin, tabY);
            btnPerformCheckOut.Size = new Size(200, 45);
            btnPerformCheckOut.BackColor = Color.FromArgb(241, 196, 15);
            btnPerformCheckOut.ForeColor = Color.White;
            btnPerformCheckOut.FlatStyle = FlatStyle.Flat;
            btnPerformCheckOut.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnPerformCheckOut.Click += (s, e) => PerformCheckOut(dgvCheckOut);
            checkOutTab.Controls.Add(btnPerformCheckOut);

            Label timeInfo = new Label();
            timeInfo.Text = "Note: Players can check out anytime before their booking ends.";
            timeInfo.Location = new Point(tabMargin + 220, tabY + 10);
            timeInfo.Font = new Font("Segoe UI", 9, FontStyle.Italic);
            timeInfo.ForeColor = Color.FromArgb(127, 140, 141);
            timeInfo.AutoSize = true;
            checkOutTab.Controls.Add(timeInfo);

            LoadCheckOutBookings(dgvCheckOut, "");
        }

        // ========== CHECK-IN/OUT HELPER METHODS ==========
        private void LoadCheckInBookings(DataGridView dgv, string search)
        {
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);

            var bookings = (from b in _context.Bookings
                            join c in _context.Users on b.CustomerId equals c.UserId into customerJoin
                            from customer in customerJoin.DefaultIfEmpty()
                            join court in _context.Courts on b.CourtId equals court.CourtId into courtJoin
                            from court in courtJoin.DefaultIfEmpty()
                            join ts in _context.TimeSlots on b.TimeSlotId equals ts.TimeSlotId into slotJoin
                            from ts in slotJoin.DefaultIfEmpty()
                            where b.ScheduledDate >= today && b.ScheduledDate < tomorrow
                                  && b.Status == BookingStatus.Confirmed
                            select new
                            {
                                b.BookingId,
                                Time = ts != null ? ts.StartTime + " - " + ts.EndTime : "N/A",
                                Court = court != null ? court.CourtNumber : "N/A",
                                Customer = customer != null ? customer.FullName : "N/A",
                                b.NumberOfPlayers
                            })
                            .OrderBy(x => x.Time)
                            .ToList();

            if (!string.IsNullOrWhiteSpace(search))
            {
                bookings = bookings
                    .Where(x => x.Customer.Contains(search) || x.Court.Contains(search))
                    .ToList();
            }

            dgv.DataSource = bookings;
            if (dgv.Columns["BookingId"] != null)
                dgv.Columns["BookingId"].Visible = false;
        }

        private void LoadCheckOutBookings(DataGridView dgv, string search)
        {
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);

            var query = from b in _context.Bookings
                        join ci in _context.CheckIns on b.BookingId equals ci.BookingId
                        where b.ScheduledDate >= today && b.ScheduledDate < tomorrow &&
                              b.Status == BookingStatus.CheckedIn
                        select new { Booking = b, CheckIn = ci };

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(x => x.Booking.Customer.FullName.Contains(search) ||
                                         x.Booking.Court.CourtNumber.Contains(search));
            }

            var bookings = query
                .OrderBy(x => x.Booking.TimeSlot.StartTime)
                .ToList()
                .Select(x => new
                {
                    x.Booking.BookingId,
                    Time = x.Booking.TimeSlot != null ? $"{x.Booking.TimeSlot.StartTime} - {x.Booking.TimeSlot.EndTime}" : "N/A",
                    Court = x.Booking.Court != null ? x.Booking.Court.CourtNumber : "N/A",
                    Customer = x.Booking.Customer != null ? x.Booking.Customer.FullName : "N/A",
                    Players = x.Booking.NumberOfPlayers,
                    CheckInTime = x.CheckIn.CheckInTime.ToString("hh:mm tt"),
                    TimeRemaining = CalculateTimeRemaining(x.Booking)
                })
                .ToList();

            dgv.DataSource = bookings;
            if (dgv.Columns["BookingId"] != null)
                dgv.Columns["BookingId"].Visible = false;
        }

        private string CalculateTimeRemaining(Booking booking)
        {
            if (booking.TimeSlot == null) return "N/A";

            var endTime = booking.ScheduledDate.Date.Add(booking.TimeSlot.EndTime);
            var now = DateTime.Now;

            if (now >= endTime)
                return "Booking ended";

            var remaining = endTime - now;
            return $"{(int)remaining.TotalHours}h {remaining.Minutes}m remaining";
        }

        private void PerformCheckInFromGrid(DataGridView dgv)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a booking to check in.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int bookingId = (int)dgv.SelectedRows[0].Cells["BookingId"].Value;
            var booking = _context.Bookings.Find(bookingId);

            if (booking != null)
            {
                if (booking.Status == BookingStatus.CheckedIn)
                {
                    MessageBox.Show("This booking is already checked in.", "Already Checked In",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                booking.Status = BookingStatus.CheckedIn;

                var checkIn = new CheckIn
                {
                    BookingId = bookingId,
                    CustomerId = booking.CustomerId,
                    StaffId = _currentUser.UserId,
                    CheckInTime = DateTime.Now,
                    NumberOfPlayers = booking.NumberOfPlayers
                };

                _context.CheckIns.Add(checkIn);
                _context.SaveChanges();

                MessageBox.Show($"✅ Customer checked in successfully at {DateTime.Now:hh:mm tt}!\n\n" +
                               $"They can play until {booking.TimeSlot?.EndTime}.",
                    "Check-In Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadCheckInBookings(dgv, "");

                var tabControl = mainContentPanel.Controls.OfType<TabControl>().FirstOrDefault();
                if (tabControl != null && tabControl.TabPages.Count > 1)
                {
                    var checkOutGrid = tabControl.TabPages[1].Controls.OfType<DataGridView>().FirstOrDefault();
                    if (checkOutGrid != null)
                        LoadCheckOutBookings(checkOutGrid, "");
                }
            }
        }

        private void PerformCheckOut(DataGridView dgv)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a player to check out.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int bookingId = (int)dgv.SelectedRows[0].Cells["BookingId"].Value;
            var booking = _context.Bookings.Find(bookingId);

            if (booking != null)
            {
                var checkIn = _context.CheckIns.FirstOrDefault(c => c.BookingId == bookingId);

                if (checkIn == null)
                {
                    MessageBox.Show("No check-in record found for this booking.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                checkIn.CheckOutTime = DateTime.Now;
                booking.Status = BookingStatus.Completed;

                var court = _context.Courts.Find(booking.CourtId);
                if (court != null)
                {
                    court.Status = CourtStatus.Available;
                }

                _context.SaveChanges();

                TimeSpan playDuration = checkIn.CheckOutTime.Value - checkIn.CheckInTime;
                string durationText = $"{(int)playDuration.TotalHours}h {playDuration.Minutes}m";

                MessageBox.Show($"✅ Player checked out successfully!\n\n" +
                               $"Check-in: {checkIn.CheckInTime:hh:mm tt}\n" +
                               $"Check-out: {checkIn.CheckOutTime.Value:hh:mm tt}\n" +
                               $"Duration: {durationText}\n" +
                               $"Court {booking.Court?.CourtNumber} is now available.",
                    "Check-Out Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadCheckOutBookings(dgv, "");

                var tabControl = mainContentPanel.Controls.OfType<TabControl>().FirstOrDefault();
                if (tabControl != null && tabControl.TabPages.Count > 0)
                {
                    var checkInGrid = tabControl.TabPages[0].Controls.OfType<DataGridView>().FirstOrDefault();
                    if (checkInGrid != null)
                        LoadCheckInBookings(checkInGrid, "");
                }
            }
        }

        // ========== HELPER METHODS ==========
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

        private string GetLoyaltyTier(int points)
        {
            if (points >= 1000) return "Platinum";
            if (points >= 500) return "Gold";
            if (points >= 200) return "Silver";
            return "Bronze";
        }

        private void LoadDashboardData()
        {
            // Staff dashboard doesn't need heavy data loading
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
            // Refresh data if needed
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to logout?", "Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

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