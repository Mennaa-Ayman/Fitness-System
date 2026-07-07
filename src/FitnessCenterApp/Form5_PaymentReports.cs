using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using FitnessCenterApp.DAL;

namespace FitnessCenterApp.UI
{
    public partial class Form5_PaymentReports : Form
    {
        private DataGridView _dgvPayments, _dgvExpired, _dgvPopular, _dgvRevenue;
        private ComboBox _cmbMembership;
        private TextBox _txtAmount;
        private DateTimePicker _dtpPaymentDate;
        private ComboBox _cmbMethod;
        private Button _btnProcess, _btnRefresh;
        private int _preSelectedMembershipId = -1;

        public Form5_PaymentReports(int membershipId = -1)
        {
            _preSelectedMembershipId = membershipId;
            InitializeComponent();
            LoadPayments();
            LoadUnpaidMemberships();
            LoadReports();
            if (_preSelectedMembershipId != -1)
            {
                _cmbMembership.SelectedValue = _preSelectedMembershipId;
                _cmbMembership.Enabled = false;
                LoadAmount();
            }
        }

        private void InitializeComponent()
        {
            this.Text = "Form 5: Payment & Reports";
            this.Size = new Size(1300, 750);
            this.StartPosition = FormStartPosition.CenterScreen;

            TabControl tc = new TabControl { Dock = DockStyle.Fill };

            // ========== TAB 1: Payment Processing ==========
            TabPage tpPayments = new TabPage("Payment Processing");
            Panel pPayments = new Panel { Dock = DockStyle.Fill };

            _dgvPayments = new DataGridView
            {
                Location = new Point(12, 12),
                Size = new Size(800, 400),
                ReadOnly = true,
                AllowUserToAddRows = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            _dgvPayments.SelectionChanged += (s, e) => {
                if (_dgvPayments.SelectedRows.Count > 0)
                {
                    var selectedRow = _dgvPayments.SelectedRows[0];

                    // THE RESET: If you click the blank row, clear the payment inputs
                    if (selectedRow.IsNewRow)
                    {
                        ClearPaymentForm();
                        return;
                    }

                    // SAFETY CHECK: Prevent the DBNull crash if you click a "half-empty" row
                    var cellValue = selectedRow.Cells["MembershipID"].Value;
                    if (cellValue == null || cellValue == DBNull.Value)
                    {
                        ClearPaymentForm();
                    }
                }
            };

            GroupBox gPayment = new GroupBox
            {
                Text = "Process Payment",
                Location = new Point(830, 12),
                Size = new Size(430, 300)
            };

            int y = 30;
            gPayment.Controls.Add(new Label { Text = "Membership:", Location = new Point(10, y), Size = new Size(80, 25) });
            _cmbMembership = new ComboBox
            {
                Location = new Point(100, y),
                Size = new Size(250, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _cmbMembership.SelectedIndexChanged += (s, e) => LoadAmount();
            gPayment.Controls.Add(_cmbMembership);

            y += 40;
            gPayment.Controls.Add(new Label { Text = "Amount ($):", Location = new Point(10, y), Size = new Size(80, 25) });
            _txtAmount = new TextBox { Location = new Point(100, y), Size = new Size(100, 25) };
            gPayment.Controls.Add(_txtAmount);

            y += 40;
            gPayment.Controls.Add(new Label { Text = "Payment Date:", Location = new Point(10, y), Size = new Size(80, 25) });
            _dtpPaymentDate = new DateTimePicker
            {
                Location = new Point(100, y),
                Size = new Size(120, 25),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Now
            };
            gPayment.Controls.Add(_dtpPaymentDate);

            y += 40;
            gPayment.Controls.Add(new Label { Text = "Method:", Location = new Point(10, y), Size = new Size(80, 25) });
            _cmbMethod = new ComboBox
            {
                Location = new Point(100, y),
                Size = new Size(100, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _cmbMethod.Items.AddRange(new object[] { "Card", "Cash", "Bank Transfer" });
            gPayment.Controls.Add(_cmbMethod);

            _btnProcess = new Button
            {
                Text = "PROCESS PAYMENT",
                Location = new Point(100, 230),
                Size = new Size(150, 40),
                BackColor = Color.Green,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            _btnProcess.Click += BtnProcess_Click;
            gPayment.Controls.Add(_btnProcess);

            _btnRefresh = new Button
            {
                Text = "REFRESH",
                Location = new Point(12, 430),
                Size = new Size(100, 30),
                BackColor = Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            _btnRefresh.Click += (s, e) => { LoadPayments(); LoadUnpaidMemberships(); LoadReports(); };

            pPayments.Controls.AddRange(new Control[] { _dgvPayments, gPayment, _btnRefresh });
            tpPayments.Controls.Add(pPayments);

            // ========== TAB 2: Reports ==========
            TabPage tpReports = new TabPage("Reports");
            Panel pReports = new Panel { Dock = DockStyle.Fill };

            GroupBox gExpired = new GroupBox { Text = "Expired Memberships", Location = new Point(12, 12), Size = new Size(550, 250) };
            _dgvExpired = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            gExpired.Controls.Add(_dgvExpired);

            GroupBox gPopular = new GroupBox { Text = "Popular Classes (Top 5)", Location = new Point(580, 12), Size = new Size(550, 250) };
            _dgvPopular = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            gPopular.Controls.Add(_dgvPopular);

            GroupBox gRevenue = new GroupBox { Text = "Revenue by Plan", Location = new Point(12, 280), Size = new Size(1118, 250) };
            _dgvRevenue = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            gRevenue.Controls.Add(_dgvRevenue);

            pReports.Controls.AddRange(new Control[] { gExpired, gPopular, gRevenue });
            tpReports.Controls.Add(pReports);

            tc.TabPages.Add(tpPayments);
            tc.TabPages.Add(tpReports);
            this.Controls.Add(tc);
        }

        // -------------------- DATA LOADING --------------------
        private void LoadPayments()
        {
            // Directly from MEMBERSHIP (no PAYMENT table)
            string query = @"SELECT ms.MembershipID, m.FirstName+' '+m.LastName AS Member, mp.PlanName,
                                    ms.Amount, ms.PaymentDate, ms.Method, ms.PaymentStatus
                            FROM MEMBERSHIP ms
                            JOIN MEMBER m ON ms.MemberID = m.MemberID
                            JOIN MEMBERSHIP_PLAN mp ON ms.PlanID = mp.PlanID
                            WHERE ms.PaymentStatus = 'Paid' AND ms.Amount IS NOT NULL
                            ORDER BY ms.PaymentDate DESC";
            _dgvPayments.DataSource = DatabaseConnection.ExecuteDataTable(query);
        }

        private void LoadUnpaidMemberships()
        {
            string query = @"SELECT ms.MembershipID, m.FirstName+' '+m.LastName+' - '+mp.PlanName AS Info
                            FROM MEMBERSHIP ms
                            JOIN MEMBER m ON ms.MemberID = m.MemberID
                            JOIN MEMBERSHIP_PLAN mp ON ms.PlanID = mp.PlanID
                            WHERE ms.PaymentStatus != 'Paid' OR ms.PaymentStatus IS NULL";
            DataTable dt = DatabaseConnection.ExecuteDataTable(query);
            _cmbMembership.DataSource = dt;
            _cmbMembership.DisplayMember = "Info";
            _cmbMembership.ValueMember = "MembershipID";
        }

        private void LoadReports()
        {
            // Expired memberships (end date < today and paid memberships)
            _dgvExpired.DataSource = DatabaseConnection.ExecuteDataTable(
                @"SELECT m.FirstName+' '+m.LastName AS Member, mp.PlanName, ms.EndDate
                  FROM MEMBERSHIP ms
                  JOIN MEMBER m ON ms.MemberID = m.MemberID
                  JOIN MEMBERSHIP_PLAN mp ON ms.PlanID = mp.PlanID
                  WHERE ms.EndDate < GETDATE() AND ms.PaymentStatus = 'Paid'");

            // Popular classes
            _dgvPopular.DataSource = DatabaseConnection.ExecuteDataTable(
                @"SELECT TOP 5 c.ClassName, COUNT(sb.MemberID) AS Bookings
                  FROM CLASS c
                  LEFT JOIN SESSION s ON c.ClassID = s.ClassID
                  LEFT JOIN SESSION_BOOKING sb ON s.SessionID = sb.SessionID
                  GROUP BY c.ClassID, c.ClassName
                  ORDER BY Bookings DESC");

            // Revenue by plan (from MEMBERSHIP table)
            _dgvRevenue.DataSource = DatabaseConnection.ExecuteDataTable(
                @"SELECT mp.PlanName,
                         COUNT(ms.MembershipID) AS Memberships,
                         ISNULL(SUM(ms.Amount), 0) AS Revenue
                  FROM MEMBERSHIP_PLAN mp
                  LEFT JOIN MEMBERSHIP ms ON mp.PlanID = ms.PlanID AND ms.PaymentStatus = 'Paid'
                  GROUP BY mp.PlanName
                  ORDER BY Revenue DESC");
        }

        private void LoadAmount()
        {
            if (_cmbMembership.SelectedValue is int membershipId)
            {
                DataTable dt = DatabaseConnection.ExecuteDataTable(
                    @"SELECT mp.Price
              FROM MEMBERSHIP ms
              JOIN MEMBERSHIP_PLAN mp ON ms.PlanID = mp.PlanID
              WHERE ms.MembershipID = @ID",
                    new[] { new SqlParameter("@ID", membershipId) });
                if (dt.Rows.Count > 0)
                    _txtAmount.Text = dt.Rows[0]["Price"].ToString();
            }
        }

        // -------------------- PROCESS PAYMENT --------------------
        private void BtnProcess_Click(object sender, EventArgs e)
        {
            if (_cmbMembership.SelectedValue == null || _cmbMembership.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a valid unpaid membership.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(_txtAmount.Text))
            {
                MessageBox.Show("Enter amount.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int membershipId = Convert.ToInt32(_cmbMembership.SelectedValue);
            decimal amount = decimal.Parse(_txtAmount.Text);
            DateTime paymentDate = _dtpPaymentDate.Value;
            string method = _cmbMethod.Text;

            // Update the MEMBERSHIP table with payment info
            string updateQuery = @"UPDATE MEMBERSHIP
                                   SET PaymentStatus = 'Paid',
                                       Amount = @Amount,
                                       PaymentDate = @PaymentDate,
                                       Method = @Method
                                   WHERE MembershipID = @MembershipID";
            int rows = DatabaseConnection.ExecuteNonQuery(updateQuery, new[]
            {
                new SqlParameter("@Amount", amount),
                new SqlParameter("@PaymentDate", paymentDate),
                new SqlParameter("@Method", method),
                new SqlParameter("@MembershipID", membershipId)
            });

            if (rows > 0)
                MessageBox.Show($"Payment processed for membership #{membershipId}!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("Payment failed. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            // Refresh all data
            LoadPayments();
            LoadUnpaidMemberships();
            LoadReports();
        }

        private void ClearPaymentForm()
        {
            // Only clear if the member isn't pre-selected from another form
            if (_preSelectedMembershipId == -1)
            {
                _cmbMembership.SelectedIndex = -1;
                _cmbMembership.Enabled = true;
                _txtAmount.Clear();
            }
            _cmbMethod.SelectedIndex = -1;
            _dtpPaymentDate.Value = DateTime.Now;
        }
    }
}