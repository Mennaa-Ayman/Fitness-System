using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using FitnessCenterApp.DAL;

namespace FitnessCenterApp.UI
{
    public partial class Form3_SessionBooking : Form
    {
        private DataGridView _dgvAvailable, _dgvBookings;
        private ComboBox _cmbMember;
        private DateTimePicker _dtpBookingDate;
        private Button _btnBook, _btnCancel, _btnRefresh;
        private Label _lblMemberInfo;
        private int _preSelectedMemberId = -1;
        private int _selectedSessionId = -1;

        public Form3_SessionBooking(int memberId = -1)
        {
            _preSelectedMemberId = memberId;
            InitializeComponent();
            LoadMembers();
            LoadAvailableSessions();
            if (_preSelectedMemberId != -1) { _cmbMember.SelectedValue = _preSelectedMemberId; _cmbMember.Enabled = false; LoadMemberBookings(); LoadMemberInfo(); }
        }

        private void InitializeComponent()
        {
            this.Text = "Form 3: Session Booking";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;

            Panel topPanel = new Panel { Height = 80, Dock = DockStyle.Top };
            int y = 15;
            topPanel.Controls.Add(new Label { Text = "Member:", Location = new Point(10, y), Size = new Size(60, 25) });
            _cmbMember = new ComboBox { Location = new Point(70, y), Size = new Size(200, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            _cmbMember.SelectedIndexChanged += (s, e) => { LoadMemberInfo(); LoadMemberBookings(); };
            topPanel.Controls.Add(_cmbMember);

            _lblMemberInfo = new Label { Location = new Point(280, y), Size = new Size(300, 40), ForeColor = Color.Blue };
            topPanel.Controls.Add(_lblMemberInfo);

            topPanel.Controls.Add(new Label { Text = "Booking Date:", Location = new Point(600, y), Size = new Size(90, 25) });
            _dtpBookingDate = new DateTimePicker { Location = new Point(690, y), Size = new Size(120, 25), Format = DateTimePickerFormat.Short, Value = DateTime.Now };
            topPanel.Controls.Add(_dtpBookingDate);

            _btnBook = new Button { Text = "BOOK SELECTED", Location = new Point(830, y), Size = new Size(120, 30), BackColor = Color.Green, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            _btnBook.Click += BtnBook_Click;
            topPanel.Controls.Add(_btnBook);

            _btnCancel = new Button { Text = "CANCEL BOOKING", Location = new Point(960, y), Size = new Size(120, 30), BackColor = Color.Red, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            _btnCancel.Click += BtnCancel_Click;
            topPanel.Controls.Add(_btnCancel);

            _btnRefresh = new Button { Text = "REFRESH", Location = new Point(1090, y), Size = new Size(90, 30), BackColor = Color.Gray, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            _btnRefresh.Click += (s, e) => { LoadAvailableSessions(); LoadMemberBookings(); };
            topPanel.Controls.Add(_btnRefresh);

            TabControl tc = new TabControl { Dock = DockStyle.Fill };
            TabPage tpAvailable = new TabPage("Available Sessions");

            _dgvAvailable = new DataGridView { 
                Dock = DockStyle.Fill, 
                ReadOnly = true, 
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, 
                AllowUserToAddRows = true 
            };

            _dgvAvailable.SelectionChanged += (s, e) => {
                if (_dgvAvailable.SelectedRows.Count > 0)
                {
                    var selectedRow = _dgvAvailable.SelectedRows[0];

                    // If you click the blank row, reset the selection
                    if (selectedRow.IsNewRow)
                    {
                        _selectedSessionId = -1;
                        return;
                    }

                    var cellValue = selectedRow.Cells["SessionID"].Value;

                    // NULL CHECK: Prevents the DBNull crash
                    if (cellValue != null && cellValue != DBNull.Value)
                    {
                        _selectedSessionId = Convert.ToInt32(cellValue);
                    }
                    else
                    {
                        _selectedSessionId = -1; // Reset if something goes wrong
                    }
                }
            };
            tpAvailable.Controls.Add(_dgvAvailable);

            TabPage tpBookings = new TabPage("My Bookings");

            _dgvBookings = new DataGridView { 
                Dock = DockStyle.Fill, 
                ReadOnly = true, 
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, 
                AllowUserToAddRows = false 
            };
            tpBookings.Controls.Add(_dgvBookings);

            tc.TabPages.Add(tpAvailable);
            tc.TabPages.Add(tpBookings);

            this.Controls.Add(tc);
            this.Controls.Add(topPanel);
        }

        private void LoadMembers()
        {
            DataTable dt = DatabaseConnection.ExecuteDataTable("SELECT MemberID, FirstName+' '+LastName AS Name FROM MEMBER");
            _cmbMember.DisplayMember = "Name";
            _cmbMember.ValueMember = "MemberID";
            _cmbMember.DataSource = dt;
        }

        private void LoadMemberInfo()
        {
            if (_cmbMember.SelectedValue is int memberId)
            {
                DataTable dt = DatabaseConnection.ExecuteDataTable("SELECT FirstName, LastName, Email FROM MEMBER WHERE MemberID=@ID",
                    new[] { new Microsoft.Data.SqlClient.SqlParameter("@ID", memberId) });
                if (dt.Rows.Count > 0)
                    _lblMemberInfo.Text = $"{dt.Rows[0]["FirstName"]} {dt.Rows[0]["LastName"]}\n{dt.Rows[0]["Email"]}";
            }
        }

        private void LoadAvailableSessions()
        {
            string query = @"SELECT s.SessionID, c.ClassName, s.DayOfWeek, CONVERT(VARCHAR(10), s.Time, 108) AS Time,
                                    s.Room, c.MaxCapacity,
                                    (SELECT COUNT(*) FROM SESSION_BOOKING WHERE SessionID=s.SessionID AND Status IN ('Confirmed','Attended')) AS Booked,
                                    c.MaxCapacity - (SELECT COUNT(*) FROM SESSION_BOOKING WHERE SessionID=s.SessionID AND Status IN ('Confirmed','Attended')) AS Available,
                                    t.FirstName+' '+t.LastName AS Trainer
                            FROM SESSION s JOIN CLASS c ON s.ClassID=c.ClassID
                            JOIN SESSION_CONDUCTS sc ON s.SessionID=sc.SessionID
                            JOIN TRAINER t ON sc.TrainerID=t.TrainerID ORDER BY s.DayOfWeek, s.Time";
            _dgvAvailable.DataSource = DatabaseConnection.ExecuteDataTable(query);
            _dgvAvailable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            foreach (DataGridViewRow row in _dgvAvailable.Rows)
                if (Convert.ToInt32(row.Cells["Available"].Value) == 0)
                    row.DefaultCellStyle.BackColor = Color.LightCoral;
                else if (Convert.ToInt32(row.Cells["Available"].Value) <= 2)
                    row.DefaultCellStyle.BackColor = Color.LightYellow;
                else
                    row.DefaultCellStyle.BackColor = Color.LightGreen;
        }

        private void LoadMemberBookings()
        {
            if (_cmbMember.SelectedValue is int memberId)
            {
                string query = @"SELECT sb.SessionID, c.ClassName, s.DayOfWeek, CONVERT(VARCHAR(10), s.Time, 108) AS Time,
                                sb.BookingDate, sb.Status
                        FROM SESSION_BOOKING sb JOIN SESSION s ON sb.SessionID=s.SessionID
                        JOIN CLASS c ON s.ClassID=c.ClassID WHERE sb.MemberID=@MID ORDER BY sb.BookingDate DESC";
                _dgvBookings.DataSource = DatabaseConnection.ExecuteDataTable(query, new[] { new Microsoft.Data.SqlClient.SqlParameter("@MID", memberId) });
                _dgvBookings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        private void BtnBook_Click(object sender, EventArgs e)
        {
            if (_cmbMember.SelectedValue == null) { MessageBox.Show("Select a member."); return; }
            if (_selectedSessionId == -1) { MessageBox.Show("Please select a session from the list first."); return; }

            string checkQuery = "SELECT COUNT(*) FROM SESSION_BOOKING WHERE MemberID=@MID AND SessionID=@SID";
            int existing = Convert.ToInt32(DatabaseConnection.ExecuteScalar(checkQuery, new[] { new  Microsoft.Data.SqlClient.SqlParameter("@MID", _cmbMember.SelectedValue), new  Microsoft.Data.SqlClient.SqlParameter("@SID", _selectedSessionId) }));
            if (existing > 0) { MessageBox.Show("Already booked this session!"); return; }

            string capacityQuery = @"SELECT c.MaxCapacity, (SELECT COUNT(*) FROM SESSION_BOOKING WHERE SessionID=@SID AND Status IN ('Confirmed','Attended')) AS Booked
                                    FROM SESSION s JOIN CLASS c ON s.ClassID=c.ClassID WHERE s.SessionID=@SID";
            DataTable dt = DatabaseConnection.ExecuteDataTable(capacityQuery, new[] { new  Microsoft.Data.SqlClient.SqlParameter("@SID", _selectedSessionId) });
            if (dt.Rows.Count > 0 && Convert.ToInt32(dt.Rows[0]["Booked"]) >= Convert.ToInt32(dt.Rows[0]["MaxCapacity"]))
            { MessageBox.Show("Session is full!"); return; }

            DatabaseConnection.ExecuteNonQuery("INSERT INTO SESSION_BOOKING VALUES(@MID, @SID, @Date, 'Confirmed')",
                new[] { new  Microsoft.Data.SqlClient.SqlParameter("@MID", _cmbMember.SelectedValue), new  Microsoft.Data.SqlClient.SqlParameter("@SID", _selectedSessionId), new  Microsoft.Data.SqlClient.SqlParameter("@Date", _dtpBookingDate.Value) });
            MessageBox.Show("Booked successfully!");
            LoadAvailableSessions();
            LoadMemberBookings();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            if (_dgvBookings.SelectedRows.Count == 0) { MessageBox.Show("Select a booking to cancel."); return; }

            var val = _dgvBookings.SelectedRows[0].Cells["SessionID"].Value;

            // safety check for null
            if (val == null || val == DBNull.Value)
            {
                MessageBox.Show("Please select a valid booking.");
                return;
            }

            int sessionId = Convert.ToInt32(_dgvBookings.SelectedRows[0].Cells["SessionID"].Value);
            if (MessageBox.Show("Cancel this booking?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                DatabaseConnection.ExecuteNonQuery("DELETE FROM SESSION_BOOKING WHERE MemberID=@MID AND SessionID=@SID",
                    new[] { new  Microsoft.Data.SqlClient.SqlParameter("@MID", _cmbMember.SelectedValue), new  Microsoft.Data.SqlClient.SqlParameter("@SID", sessionId) });
                MessageBox.Show("Booking cancelled!");
                LoadAvailableSessions();
                LoadMemberBookings();
            }
        }
    }
}