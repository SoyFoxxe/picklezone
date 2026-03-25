namespace PICKLEZONE
{
    partial class DashboardForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTotalCourts = new Label();
            lblTodayBookings = new Label();
            lblActivePlayers = new Label();
            lblTodayRevenue = new Label();
            lblWelcome = new Label();
            lblDate = new Label();
            btnNewBooking = new Button();
            btnCheckIn = new Button();
            btnRecordPayment = new Button();
            btnManageCourts = new Button();
            btnLogOut = new Button();
            dgvSchedule = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvSchedule).BeginInit();
            SuspendLayout();
            // 
            // lblTotalCourts
            // 
            lblTotalCourts.AutoSize = true;
            lblTotalCourts.Location = new Point(162, 9);
            lblTotalCourts.Name = "lblTotalCourts";
            lblTotalCourts.Size = new Size(84, 20);
            lblTotalCourts.TabIndex = 0;
            lblTotalCourts.Text = "TotalCourts";
            // 
            // lblTodayBookings
            // 
            lblTodayBookings.AutoSize = true;
            lblTodayBookings.Location = new Point(276, 9);
            lblTodayBookings.Name = "lblTodayBookings";
            lblTodayBookings.Size = new Size(110, 20);
            lblTodayBookings.TabIndex = 1;
            lblTodayBookings.Text = "TodayBookings";
            // 
            // lblActivePlayers
            // 
            lblActivePlayers.AutoSize = true;
            lblActivePlayers.Location = new Point(392, 9);
            lblActivePlayers.Name = "lblActivePlayers";
            lblActivePlayers.Size = new Size(96, 20);
            lblActivePlayers.TabIndex = 2;
            lblActivePlayers.Text = "ActivePlayers";
            // 
            // lblTotalRevenue
            // 
            lblTodayRevenue.AutoSize = true;
            lblTodayRevenue.Location = new Point(510, 9);
            lblTodayRevenue.Name = "lblTotalRevenue";
            lblTodayRevenue.Size = new Size(98, 20);
            lblTodayRevenue.TabIndex = 3;
            lblTodayRevenue.Text = "TotalRevenue";
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Location = new Point(1, 9);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(71, 20);
            lblWelcome.TabIndex = 4;
            lblWelcome.Text = "Welcome";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new Point(1, 29);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(41, 20);
            lblDate.TabIndex = 5;
            lblDate.Text = "Date";
            // 
            // btnNewBooking
            // 
            btnNewBooking.Location = new Point(590, 173);
            btnNewBooking.Name = "btnNewBooking";
            btnNewBooking.Size = new Size(94, 29);
            btnNewBooking.TabIndex = 6;
            btnNewBooking.Text = "NewBooking";
            btnNewBooking.UseVisualStyleBackColor = true;
        
            // 
            // btnCheckIn
            // 
            btnCheckIn.Location = new Point(604, 213);
            btnCheckIn.Name = "btnCheckIn";
            btnCheckIn.Size = new Size(94, 29);
            btnCheckIn.TabIndex = 7;
            btnCheckIn.Text = "CheckIn";
            btnCheckIn.UseVisualStyleBackColor = true;
           
            // 
            // btnRecordPayment
            // 
            btnRecordPayment.Location = new Point(601, 254);
            btnRecordPayment.Name = "btnRecordPayment";
            btnRecordPayment.Size = new Size(94, 29);
            btnRecordPayment.TabIndex = 8;
            btnRecordPayment.Text = "RecordPayment";
            btnRecordPayment.UseVisualStyleBackColor = true;
            
            // 
            // btnManageCourts
            // 
            btnManageCourts.Location = new Point(604, 294);
            btnManageCourts.Name = "btnManageCourts";
            btnManageCourts.Size = new Size(94, 29);
            btnManageCourts.TabIndex = 9;
            btnManageCourts.Text = "ManageCourts";
            btnManageCourts.UseVisualStyleBackColor = true;
            
            // 
            // btnLogOut
            // 
            btnLogOut.Location = new Point(608, 330);
            btnLogOut.Name = "btnLogOut";
            btnLogOut.Size = new Size(94, 29);
            btnLogOut.TabIndex = 10;
            btnLogOut.Text = "LogOut";
            btnLogOut.UseVisualStyleBackColor = true;
           
            // 
            // dgvSchedule
            // 
            dgvSchedule.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSchedule.Location = new Point(215, 69);
            dgvSchedule.Name = "dgvSchedule";
            dgvSchedule.RowHeadersWidth = 51;
            dgvSchedule.Size = new Size(300, 214);
            dgvSchedule.TabIndex = 11;
            
            // 
            // DashboardForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1200, 700);
            Controls.Add(dgvSchedule);
            Controls.Add(btnLogOut);
            Controls.Add(btnManageCourts);
            Controls.Add(btnRecordPayment);
            Controls.Add(btnCheckIn);
            Controls.Add(btnNewBooking);
            Controls.Add(lblDate);
            Controls.Add(lblWelcome);
            Controls.Add(lblTodayRevenue);
            Controls.Add(lblActivePlayers);
            Controls.Add(lblTodayBookings);
            Controls.Add(lblTotalCourts);
            Name = "DashboardForm";
            Text = "PICKLEZONE - Dashboard";
            ((System.ComponentModel.ISupportInitialize)dgvSchedule).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTotalCourts;
        private Label lblTodayBookings;
        private Label lblActivePlayers;
        private Label lblTodayRevenue;
        private Label lblWelcome;
        private Label lblDate;
        private Button btnNewBooking;
        private Button btnCheckIn;
        private Button btnRecordPayment;
        private Button btnManageCourts;
        private Button btnLogOut;
        private DataGridView dgvSchedule;
    }
}