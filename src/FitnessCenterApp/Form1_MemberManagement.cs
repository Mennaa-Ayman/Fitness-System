using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using FitnessCenterApp.DAL;

namespace FitnessCenterApp.UI
{
    public partial class Form1_MemberManagement : Form
    {
        private DataGridView _dgvMembers;
        private TextBox _txtFirstName, _txtLastName, _txtEmail, _txtStreet, _txtCity, _txtState;
        private ComboBox _cmbGender, _cmbInvitationStatus;
        private DateTimePicker _dtpDOB, _dtpJoinDate, _dtpInvitationDate;
        private NumericUpDown _nudDiscount;
        private ListBox _lstPhones;
        private TextBox _txtNewPhone;
        private Button _btnAdd, _btnUpdate, _btnDelete, _btnRefresh, _btnAddPhone, _btnRemovePhone;
        private Button _btnRegisterMembership, _btnViewBookings;
        private int _selectedMemberId = -1;

        public Form1_MemberManagement()
        {
            InitializeComponent();
            LoadMembers();
        }

        private void InitializeComponent()
        {
            this.Text = "Form 1: Member Management";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;

            _dgvMembers = new DataGridView
            {
                Location = new Point(12, 12),
                Size = new Size(600, 450),
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = true
            };
            _dgvMembers.SelectionChanged += DgvMembers_SelectionChanged;

            GroupBox grpDetails = new GroupBox { Text = "Member Details", Location = new Point(630, 12), Size = new Size(540, 350) };
            int y = 30;

            // --- CLEAN TWO-COLUMN ALIGNMENT ---
            // This locks the fields into a rigid grid so they never overlap again.
            int col1X = 10, col1LblW = 90;
            int col2X = 270, col2LblW = 90;

            AddLabelAndTextBox(grpDetails, "First Name:", ref _txtFirstName, col1X, y, col1LblW, 150);
            AddLabelAndTextBox(grpDetails, "Last Name:", ref _txtLastName, col2X, y, col2LblW, 150);

            y += 35;
            AddLabelAndComboBox(grpDetails, "Gender:", ref _cmbGender, col1X, y, col1LblW, 80, new[] { "M", "F" });
            Label lblDOB = new Label { Text = "DOB:", Location = new Point(col2X, y), Size = new Size(col2LblW, 25) };
            _dtpDOB = new DateTimePicker { Location = new Point(col2X + col2LblW, y), Size = new Size(150, 25), Format = DateTimePickerFormat.Short };
            grpDetails.Controls.Add(lblDOB);
            grpDetails.Controls.Add(_dtpDOB);

            y += 35;
            // Email and Street span the full width since they are longer
            AddLabelAndTextBox(grpDetails, "Email:", ref _txtEmail, col1X, y, col1LblW, 410);

            y += 35;
            AddLabelAndDateTimePicker(grpDetails, "Join Date:", ref _dtpJoinDate, col1X, y, col1LblW, 120);
            AddLabelAndComboBox(grpDetails, "Invitation:", ref _cmbInvitationStatus, col2X, y, col2LblW, 120, new[] { "Pending", "Accepted", "Expired" });

            y += 35;
            AddLabelAndNumericUpDown(grpDetails, "Discount (%):", ref _nudDiscount, col1X, y, col1LblW, 120, 0, 100);
            AddLabelAndDateTimePicker(grpDetails, "Invite Date:", ref _dtpInvitationDate, col2X, y, col2LblW, 120);

            y += 35;
            AddLabelAndTextBox(grpDetails, "Street:", ref _txtStreet, col1X, y, col1LblW, 410);

            y += 35;
            AddLabelAndTextBox(grpDetails, "City:", ref _txtCity, col1X, y, col1LblW, 150);
            AddLabelAndTextBox(grpDetails, "State:", ref _txtState, col2X, y, col2LblW, 150);

            // Properly spaced buttons so the text doesn't clip
            _btnAdd = CreateButton("ADD", 10, 300, 70, 35, Color.Green);
            _btnAdd.Click += BtnAdd_Click;
            _btnUpdate = CreateButton("UPDATE", 85, 300, 75, 35, Color.Blue);
            _btnUpdate.Click += BtnUpdate_Click;
            _btnDelete = CreateButton("DELETE", 165, 300, 70, 35, Color.Red);
            _btnDelete.Click += BtnDelete_Click;
            _btnRegisterMembership = CreateButton("REGISTER MEMBERSHIP", 240, 300, 155, 35, Color.Orange);
            _btnRegisterMembership.Click += BtnRegisterMembership_Click;
            _btnViewBookings = CreateButton("VIEW BOOKINGS", 400, 300, 120, 35, Color.Purple);
            _btnViewBookings.Click += BtnViewBookings_Click;

            grpDetails.Controls.AddRange(new Control[] { _btnAdd, _btnUpdate, _btnDelete, _btnRegisterMembership, _btnViewBookings });

            GroupBox grpPhones = new GroupBox { Text = "Phone Numbers", Location = new Point(630, 375), Size = new Size(540, 150) };
            _lstPhones = new ListBox { Location = new Point(10, 25), Size = new Size(200, 100) };
            _txtNewPhone = new TextBox { Location = new Point(220, 25), Size = new Size(150, 25) };
            _btnAddPhone = CreateButton("Add", 380, 25, 60, 25, Color.Green);
            _btnAddPhone.Click += BtnAddPhone_Click;
            _btnRemovePhone = CreateButton("Remove", 380, 60, 60, 25, Color.Red);
            _btnRemovePhone.Click += BtnRemovePhone_Click;
            grpPhones.Controls.AddRange(new Control[] { _lstPhones, _txtNewPhone, _btnAddPhone, _btnRemovePhone });

            _btnRefresh = CreateButton("REFRESH", 12, 480, 100, 30, Color.Gray);
            _btnRefresh.Click += (s, e) => LoadMembers();

            this.Controls.AddRange(new Control[] { _dgvMembers, grpDetails, grpPhones, _btnRefresh });
        }

        // Helper methods (unchanged)
        private void AddLabelAndTextBox(GroupBox grp, string labelText, ref TextBox txt, int x, int y, int labelWidth, int txtWidth)
        {
            Label lbl = new Label { Text = labelText, Location = new Point(x, y), Size = new Size(labelWidth, 25) };
            txt = new TextBox { Location = new Point(x + labelWidth, y), Size = new Size(txtWidth, 25) };
            grp.Controls.Add(lbl);
            grp.Controls.Add(txt);
        }
        private void AddLabelAndComboBox(GroupBox grp, string labelText, ref ComboBox cmb, int x, int y, int labelWidth, int cmbWidth, string[] items)
        {
            Label lbl = new Label { Text = labelText, Location = new Point(x, y), Size = new Size(labelWidth, 25) };
            cmb = new ComboBox { Location = new Point(x + labelWidth, y), Size = new Size(cmbWidth, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmb.Items.AddRange(items);
            grp.Controls.Add(lbl);
            grp.Controls.Add(cmb);
        }
        private void AddLabelAndDateTimePicker(GroupBox grp, string labelText, ref DateTimePicker dtp, int x, int y, int labelWidth, int dtpWidth)
        {
            Label lbl = new Label { Text = labelText, Location = new Point(x, y), Size = new Size(labelWidth, 25) };
            dtp = new DateTimePicker { Location = new Point(x + labelWidth, y), Size = new Size(dtpWidth, 25), Format = DateTimePickerFormat.Short };
            grp.Controls.Add(lbl);
            grp.Controls.Add(dtp);
        }
        private void AddLabelAndNumericUpDown(GroupBox grp, string labelText, ref NumericUpDown nud, int x, int y, int labelWidth, int nudWidth, decimal min, decimal max)
        {
            Label lbl = new Label { Text = labelText, Location = new Point(x, y), Size = new Size(labelWidth, 25) };
            nud = new NumericUpDown { Location = new Point(x + labelWidth, y), Size = new Size(nudWidth, 25), Minimum = min, Maximum = max, DecimalPlaces = 2 };
            grp.Controls.Add(lbl);
            grp.Controls.Add(nud);
        }
        private Button CreateButton(string text, int x, int y, int width, int height, Color color)
        {
            Button btn = new Button { Text = text, Location = new Point(x, y), Size = new Size(width, height), BackColor = color, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void LoadMembers()
        {
            string query = @"SELECT MemberID, FirstName, LastName, Gender, Email, JoinDate, InvitationStatus, City,
                            (SELECT COUNT(*) FROM MEMBER_PHONE WHERE MemberID = M.MemberID) AS PhoneCount
                            FROM MEMBER M ORDER BY MemberID";
            DataTable dt = DatabaseConnection.ExecuteDataTable(query);
            _dgvMembers.DataSource = dt;
            if (_dgvMembers.Columns.Contains("MemberID")) _dgvMembers.Columns["MemberID"].HeaderText = "ID";
            if (_dgvMembers.Columns.Contains("FirstName")) _dgvMembers.Columns["FirstName"].HeaderText = "First Name";
            if (_dgvMembers.Columns.Contains("LastName")) _dgvMembers.Columns["LastName"].HeaderText = "Last Name";
            _dgvMembers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void LoadMemberDetails(int memberId)
        {
            if (memberId <= 0) return;

            string query = "SELECT * FROM MEMBER WHERE MemberID = @ID";
            DataTable dt = DatabaseConnection.ExecuteDataTable(query, new[] { new SqlParameter("@ID", memberId) });
            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                _txtFirstName.Text = row["FirstName"].ToString();
                _txtLastName.Text = row["LastName"].ToString();
                _cmbGender.Text = row["Gender"].ToString();
                if (row["DateOfBirth"] != DBNull.Value) _dtpDOB.Value = Convert.ToDateTime(row["DateOfBirth"]);
                _txtEmail.Text = row["Email"].ToString();
                if (row["JoinDate"] != DBNull.Value) _dtpJoinDate.Value = Convert.ToDateTime(row["JoinDate"]);
                _cmbInvitationStatus.Text = row["InvitationStatus"].ToString();
                _nudDiscount.Value = row["InvitationDiscount"] != DBNull.Value ? Convert.ToDecimal(row["InvitationDiscount"]) : 0;
                if (row["InvitationDate"] != DBNull.Value) _dtpInvitationDate.Value = Convert.ToDateTime(row["InvitationDate"]);
                _txtStreet.Text = row["Street"].ToString();
                _txtCity.Text = row["City"].ToString();
                _txtState.Text = row["State"].ToString();
            }
            _lstPhones.Items.Clear();
            string phoneQuery = "SELECT PhoneNumber FROM MEMBER_PHONE WHERE MemberID = @ID";
            DataTable phoneDt = DatabaseConnection.ExecuteDataTable(phoneQuery, new[] { new SqlParameter("@ID", memberId) });
            foreach (DataRow row in phoneDt.Rows)
                _lstPhones.Items.Add(row["PhoneNumber"].ToString());
        }

        private void DgvMembers_SelectionChanged(object sender, EventArgs e)
        {
            if (_dgvMembers.SelectedRows.Count > 0)
            {
                var selectedRow = _dgvMembers.SelectedRows[0];

                if (selectedRow.IsNewRow)
                {
                    ClearForm();
                    return;
                }

                // Otherwise, load the existing member's details
                var cellValue = selectedRow.Cells["MemberID"].Value;
                if (cellValue != null && cellValue != DBNull.Value)
                {
                    _selectedMemberId = Convert.ToInt32(cellValue);
                    LoadMemberDetails(_selectedMemberId);
                }
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtFirstName.Text) || string.IsNullOrWhiteSpace(_txtLastName.Text))
            {
                MessageBox.Show("First Name and Last Name are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(_txtEmail.Text))
            {
                MessageBox.Show("Email is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check duplicate email
            string checkEmail = "SELECT COUNT(*) FROM MEMBER WHERE Email = @Email";
            int existing = Convert.ToInt32(DatabaseConnection.ExecuteScalar(checkEmail, new[] { new SqlParameter("@Email", _txtEmail.Text) }));
            if (existing > 0)
            {
                MessageBox.Show("A member with this email already exists.", "Duplicate Email", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int newId = Convert.ToInt32(DatabaseConnection.ExecuteScalar("SELECT ISNULL(MAX(MemberID), 0) + 1 FROM MEMBER"));
            string query = @"INSERT INTO MEMBER (MemberID, FirstName, LastName, Gender, DateOfBirth, Email, JoinDate,
                            InvitationStatus, InvitationDiscount, InvitationDate, Street, City, State)
                            VALUES (@ID, @FN, @LN, @G, @DOB, @E, @JD, @IS, @IDisc, @IDate, @S, @C, @ST)";
            SqlParameter[] parameters = {
                new SqlParameter("@ID", newId), new SqlParameter("@FN", _txtFirstName.Text), new SqlParameter("@LN", _txtLastName.Text),
                new SqlParameter("@G", _cmbGender.Text), new SqlParameter("@DOB", _dtpDOB.Value), new SqlParameter("@E", _txtEmail.Text),
                new SqlParameter("@JD", _dtpJoinDate.Value), new SqlParameter("@IS", _cmbInvitationStatus.Text),
                new SqlParameter("@IDisc", _nudDiscount.Value), new SqlParameter("@IDate", _dtpInvitationDate.Value),
                new SqlParameter("@S", _txtStreet.Text), new SqlParameter("@C", _txtCity.Text), new SqlParameter("@ST", _txtState.Text)
            };
            DatabaseConnection.ExecuteNonQuery(query, parameters);
            MessageBox.Show($"Member added! ID: {newId}", "Success");
            LoadMembers();
            ClearForm();
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedMemberId == -1) { MessageBox.Show("Select a member first."); return; }

            // Check duplicate email (if changed)
            string currentEmail = DatabaseConnection.ExecuteScalar("SELECT Email FROM MEMBER WHERE MemberID=@ID", new[] { new SqlParameter("@ID", _selectedMemberId) })?.ToString();
            if (currentEmail != _txtEmail.Text)
            {
                string checkEmail = "SELECT COUNT(*) FROM MEMBER WHERE Email = @Email AND MemberID != @ID";
                int existing = Convert.ToInt32(DatabaseConnection.ExecuteScalar(checkEmail, new[] { new SqlParameter("@Email", _txtEmail.Text), new SqlParameter("@ID", _selectedMemberId) }));
                if (existing > 0)
                {
                    MessageBox.Show("Another member already uses this email.", "Duplicate Email", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            string query = @"UPDATE MEMBER SET FirstName=@FN, LastName=@LN, Gender=@G, DateOfBirth=@DOB, Email=@E,
                            JoinDate=@JD, InvitationStatus=@IS, InvitationDiscount=@IDisc, InvitationDate=@IDate,
                            Street=@S, City=@C, State=@ST WHERE MemberID=@ID";
            SqlParameter[] parameters = {
                new SqlParameter("@ID", _selectedMemberId), new SqlParameter("@FN", _txtFirstName.Text), new SqlParameter("@LN", _txtLastName.Text),
                new SqlParameter("@G", _cmbGender.Text), new SqlParameter("@DOB", _dtpDOB.Value), new SqlParameter("@E", _txtEmail.Text),
                new SqlParameter("@JD", _dtpJoinDate.Value), new SqlParameter("@IS", _cmbInvitationStatus.Text),
                new SqlParameter("@IDisc", _nudDiscount.Value), new SqlParameter("@IDate", _dtpInvitationDate.Value),
                new SqlParameter("@S", _txtStreet.Text), new SqlParameter("@C", _txtCity.Text), new SqlParameter("@ST", _txtState.Text)
            };
            DatabaseConnection.ExecuteNonQuery(query, parameters);
            MessageBox.Show("Member updated!", "Success");
            LoadMembers();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedMemberId == -1) { MessageBox.Show("Select a member first."); return; }
            if (MessageBox.Show("Delete this member? All related data will be permanently deleted.", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                SqlParameter[] NewIdParam() => new[] { new SqlParameter("@ID", _selectedMemberId) };

                DatabaseConnection.ExecuteNonQuery("UPDATE MEMBER SET ReferredBy = NULL WHERE ReferredBy = @ID", NewIdParam());
                DatabaseConnection.ExecuteNonQuery("DELETE FROM EMERGENCY_CONTACT WHERE MemberID = @ID", NewIdParam());
                DatabaseConnection.ExecuteNonQuery("DELETE FROM MEMBER_PHONE WHERE MemberID = @ID", NewIdParam());
                DatabaseConnection.ExecuteNonQuery("DELETE FROM SESSION_BOOKING WHERE MemberID = @ID", NewIdParam());
                DatabaseConnection.ExecuteNonQuery("DELETE FROM MEMBERSHIP WHERE MemberID = @ID", NewIdParam());
                DatabaseConnection.ExecuteNonQuery("DELETE FROM MEMBER WHERE MemberID = @ID", NewIdParam());

                MessageBox.Show("Member deleted successfully.", "Success");
                LoadMembers();
                ClearForm();
            }
        }

        private void BtnAddPhone_Click(object sender, EventArgs e)
        {
            if (_selectedMemberId == -1) { MessageBox.Show("Select a member first."); return; }
            if (string.IsNullOrWhiteSpace(_txtNewPhone.Text)) { MessageBox.Show("Enter phone number."); return; }
            DatabaseConnection.ExecuteNonQuery("INSERT INTO MEMBER_PHONE VALUES(@MID, @Phone)",
                new[] { new SqlParameter("@MID", _selectedMemberId), new SqlParameter("@Phone", _txtNewPhone.Text) });
            _lstPhones.Items.Add(_txtNewPhone.Text);
            _txtNewPhone.Clear();
        }

        private void BtnRemovePhone_Click(object sender, EventArgs e)
        {
            if (_lstPhones.SelectedItem == null) { MessageBox.Show("Select a phone to remove."); return; }
            DatabaseConnection.ExecuteNonQuery("DELETE FROM MEMBER_PHONE WHERE MemberID=@MID AND PhoneNumber=@Phone",
                new[] { new SqlParameter("@MID", _selectedMemberId), new SqlParameter("@Phone", _lstPhones.SelectedItem.ToString()) });
            _lstPhones.Items.Remove(_lstPhones.SelectedItem);
        }

        private void BtnRegisterMembership_Click(object sender, EventArgs e)
        {
            if (_selectedMemberId == -1) { MessageBox.Show("Select a member first."); return; }
            new Form2_MembershipManagement(_selectedMemberId).ShowDialog();
        }

        private void BtnViewBookings_Click(object sender, EventArgs e)
        {
            if (_selectedMemberId == -1) { MessageBox.Show("Select a member first."); return; }
            new Form3_SessionBooking(_selectedMemberId).ShowDialog();
        }

        private void ClearForm()
        {
            _txtFirstName.Clear(); _txtLastName.Clear(); _cmbGender.SelectedIndex = -1;
            _txtEmail.Clear(); _txtStreet.Clear(); _txtCity.Clear(); _txtState.Clear();
            _lstPhones.Items.Clear(); _selectedMemberId = -1;
            _nudDiscount.Value = 0; _cmbInvitationStatus.SelectedIndex = 0;
        }
    }
}