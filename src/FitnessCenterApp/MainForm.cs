using System;
using System.Drawing;
using System.Windows.Forms;
using FitnessCenterApp.UI;

namespace FitnessCenterApp
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            this.Text = "Fitness Center Management System";
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
            CreateNavigationButtons();
        }

        private void CreateNavigationButtons()
        {
            Panel mainPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(240, 240, 240) };

            Label title = new Label
            {
                Text = "FITNESS CENTER MANAGEMENT SYSTEM",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 80
            };

            FlowLayoutPanel buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = true,
                Padding = new Padding(50),
                AutoScroll = true
            };

            AddNavButton(buttonPanel, "📋 MEMBER MANAGEMENT\n(Form 1)\nManage members, phones & emergency contacts", 1, Color.FromArgb(41, 128, 185));
            AddNavButton(buttonPanel, "🎟️ MEMBERSHIP MANAGEMENT\n(Form 2)\nRegister memberships & view plans", 2, Color.FromArgb(46, 204, 113));
            AddNavButton(buttonPanel, "📅 SESSION BOOKING\n(Form 3)\nBook sessions & manage attendance", 3, Color.FromArgb(155, 89, 182));
            AddNavButton(buttonPanel, "🏋️ TRAINER & CLASS MANAGEMENT\n(Form 4)\nManage trainers, classes & schedules", 4, Color.FromArgb(230, 126, 34));
            AddNavButton(buttonPanel, "💰 PAYMENT & REPORTS\n(Form 5)\nProcess payments & view analytics", 5, Color.FromArgb(231, 76, 60));

            mainPanel.Controls.Add(buttonPanel);
            mainPanel.Controls.Add(title);
            this.Controls.Add(mainPanel);
        }

        private void AddNavButton(FlowLayoutPanel panel, string text, int formNumber, Color color)
        {
            Button btn = new Button
            {
                Text = text,
                Size = new Size(350, 100),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(10, 10, 10, 10),
                TextAlign = ContentAlignment.MiddleCenter
            };
            btn.FlatAppearance.BorderSize = 0;

            switch (formNumber)
            {
                case 1: btn.Click += (s, e) => new Form1_MemberManagement().ShowDialog(); break;
                case 2: btn.Click += (s, e) => new Form2_MembershipManagement().ShowDialog(); break;
                case 3: btn.Click += (s, e) => new Form3_SessionBooking().ShowDialog(); break;
                case 4: btn.Click += (s, e) => new Form4_TrainerClassManagement().ShowDialog(); break;
                case 5: btn.Click += (s, e) => new Form5_PaymentReports().ShowDialog(); break;
            }

            panel.Controls.Add(btn);
        }

        private void InitializeComponent()
        {
            // Required for designer compatibility, but empty because we create UI manually.
        }
    }
}