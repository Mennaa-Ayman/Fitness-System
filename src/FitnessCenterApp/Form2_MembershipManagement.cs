using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using FitnessCenterApp.DAL;

namespace FitnessCenterApp.UI
{
    public partial class Form2_MembershipManagement : Form
    {
        private DataGridView _dgvMemberships;
        private ComboBox _cmbMember, _cmbPlan;
        private DateTimePicker _dtpStartDate, _dtpEndDate;
        private TextBox _txtAmount;
        private ComboBox _cmbMethod;
        private Button _btnAdd, _btnUpdate, _btnDelete, _btnRefresh, _btnMakePayment;
        private Label _lblMemberInfo;
        private int _preSelectedMemberId = -1;
        private int _selectedMembershipId = -1;

        public Form2_MembershipManagement(int memberId = -1)
        {
            _preSelectedMemberId = memberId;
            InitializeComponent();
            LoadMemberships();
            LoadMembers();
            LoadPlans();
            if (_preSelectedMemberId != -1) { _cmbMember.SelectedValue = _preSelectedMemberId; _cmbMember.Enabled = false; LoadMemberInfo(); }
        }

        private void InitializeComponent()
        {
            this.Text = "Form 2: Membership Management";
            this.Size = new Size(1100, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            _dgvMemberships = new DataGridView
            {
                Location = new Point(12, 12),
                Size = new Size(650, 450),
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                AllowUserToAddRows = true
            };
            _dgvMemberships.SelectionChanged += (s, e) =>
            {
                if (_dgvMemberships.SelectedRows.Count > 0)
                {
                    var selectedRow = _dgvMemberships.SelectedRows[0];

                    // If you click the blank row, clear everything
                    if (selectedRow.IsNewRow)
                    {
                        ClearForm();
                        return;
                    }

                    var cellValue = selectedRow.Cells["MembershipID"].Value;
                    if (cellValue != null && cellValue != DBNull.Value)
                    {
                        _selectedMembershipId = Convert.ToInt32(cellValue);
      
                        LoadMembershipDetails(_selectedMembershipId);
                    }
                }
            };

            GroupBox grp = new GroupBox { Text = "Membership Details", Location = new Point(680, 12), Size = new Size(380, 350) };

            int y = 30;
            int lblW = 85;
            int inputW = 250;

            AddLabelAndComboBox(grp, "Member:", ref _cmbMember, 10, y, lblW, inputW);

            // Moved up closer to the dropdown and tightened the height
            _lblMemberInfo = new Label { Location = new Point(10 + lblW, y + 25), Size = new Size(inputW, 32), ForeColor = Color.Blue };
            grp.Controls.Add(_lblMemberInfo);

            y += 58; // REDUCED FROM 75: This kills the dead space before the Plan dropdown
            AddLabelAndComboBox(grp, "Plan:", ref _cmbPlan, 10, y, lblW, inputW);
            _cmbPlan.SelectedIndexChanged += (s, e) => UpdateAmountAndEndDate();

            y += 40;
            AddLabelAndDateTimePicker(grp, "Start Date:", ref _dtpStartDate, 10, y, lblW, 150);
            _dtpStartDate.ValueChanged += (s, e) => UpdateEndDate();

            y += 40;
            AddLabelAndDateTimePicker(grp, "End Date:", ref _dtpEndDate, 10, y, lblW, 150);

            y += 40;
            AddLabelAndTextBox(grp, "Amount ($):", ref _txtAmount, 10, y, lblW, 100);

            y += 40;
            AddLabelAndComboBox(grp, "Method:", ref _cmbMethod, 10, y, lblW, 150, new[] { "Card", "Cash", "Bank Transfer" });

            // Buttons shifted up slightly to match the tighter spacing
            _btnAdd = CreateButton("ADD", 25, 285, 100, 35, Color.Green);
            _btnAdd.Click += BtnAdd_Click;
            _btnUpdate = CreateButton("UPDATE", 140, 285, 100, 35, Color.Blue);
            _btnUpdate.Click += BtnUpdate_Click;
            _btnDelete = CreateButton("DELETE", 255, 285, 100, 35, Color.Red);
            _btnDelete.Click += BtnDelete_Click;
            grp.Controls.AddRange(new Control[] { _btnAdd, _btnUpdate, _btnDelete });

            _btnRefresh = CreateButton("REFRESH", 12, 480, 100, 30, Color.Gray);
            _btnRefresh.Click += (s, e) => LoadMemberships();

            _btnMakePayment = CreateButton("MAKE PAYMENT", 120, 480, 130, 30, Color.Gold);
            _btnMakePayment.Click += (s, e) => new Form5_PaymentReports(_selectedMembershipId).ShowDialog();

            this.Controls.AddRange(new Control[] { _dgvMemberships, grp, _btnRefresh, _btnMakePayment });
        }

        // -------------------- FIXED HELPER METHODS (LOCKED ANCHORS) --------------------
        
        private void AddLabelAndComboBox(GroupBox grp, string text, ref ComboBox cmb, int x, int y, int labelW, int cmbW, string[] items = null)
        {
            grp.Controls.Add(new Label { Text = text, Location = new Point(x, y), Size = new Size(labelW, 25), Anchor = AnchorStyles.Top | AnchorStyles.Left });
            cmb = new ComboBox { Location = new Point(x + labelW, y), Size = new Size(cmbW, 25), DropDownStyle = ComboBoxStyle.DropDownList, Anchor = AnchorStyles.Top | AnchorStyles.Left };
            if (items != null) cmb.Items.AddRange(items);
            grp.Controls.Add(cmb);
        }

        private void AddLabelAndDateTimePicker(GroupBox grp, string text, ref DateTimePicker dtp, int x, int y, int labelW, int dtpW)
        {
            grp.Controls.Add(new Label { Text = text, Location = new Point(x, y), Size = new Size(labelW, 25), Anchor = AnchorStyles.Top | AnchorStyles.Left });
            dtp = new DateTimePicker { Location = new Point(x + labelW, y), Size = new Size(dtpW, 25), Format = DateTimePickerFormat.Short, Anchor = AnchorStyles.Top | AnchorStyles.Left };
            grp.Controls.Add(dtp);
        }

        private void AddLabelAndTextBox(GroupBox grp, string text, ref TextBox txt, int x, int y, int labelW, int txtW)
        {
            grp.Controls.Add(new Label { Text = text, Location = new Point(x, y), Size = new Size(labelW, 25), Anchor = AnchorStyles.Top | AnchorStyles.Left });
            txt = new TextBox { Location = new Point(x + labelW, y), Size = new Size(txtW, 25), Anchor = AnchorStyles.Top | AnchorStyles.Left };
            grp.Controls.Add(txt);
        }

        private Button CreateButton(string text, int x, int y, int w, int h, Color color)
        {
            Button btn = new Button { Text = text, Location = new Point(x, y), Size = new Size(w, h), BackColor = color, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Anchor = AnchorStyles.Top | AnchorStyles.Left };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void LoadMemberships()
        {
            string query = @"SELECT ms.MembershipID, m.FirstName+' '+m.LastName AS Member, mp.PlanName,
                            ms.StartDate, ms.EndDate, ms.PaymentStatus, ms.Status, ms.Amount
                            FROM MEMBERSHIP ms JOIN MEMBER m ON ms.MemberID=m.MemberID
                            JOIN MEMBERSHIP_PLAN mp ON ms.PlanID=mp.PlanID ORDER BY ms.MembershipID DESC";
            _dgvMemberships.DataSource = DatabaseConnection.ExecuteDataTable(query);
            _dgvMemberships.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void LoadMembers()
        {
            DataTable dt = DatabaseConnection.ExecuteDataTable("SELECT MemberID, FirstName+' '+LastName AS Name FROM MEMBER");
            _cmbMember.DisplayMember = "Name";
            _cmbMember.ValueMember = "MemberID";
            _cmbMember.DataSource = dt;
        }

        private void LoadPlans()
        {
            DataTable dt = DatabaseConnection.ExecuteDataTable("SELECT PlanID, PlanName FROM MEMBERSHIP_PLAN");
            _cmbPlan.DisplayMember = "PlanName";
            _cmbPlan.ValueMember = "PlanID";
            _cmbPlan.DataSource = dt;
        }

        private void LoadMemberInfo()
        {
            if (_cmbMember.SelectedValue is int memberId)
            {
                DataTable dt = DatabaseConnection.ExecuteDataTable("SELECT FirstName, LastName, Email FROM MEMBER WHERE MemberID=@ID",
                    new[] { new SqlParameter("@ID", memberId) });
                if (dt.Rows.Count > 0)
                    _lblMemberInfo.Text = $"{dt.Rows[0]["FirstName"]} {dt.Rows[0]["LastName"]}\n{dt.Rows[0]["Email"]}";
            }
        }

        private void LoadMembershipDetails(int membershipId)
        {
            string query = "SELECT * FROM MEMBERSHIP WHERE MembershipID = @ID";
            DataTable dt = DatabaseConnection.ExecuteDataTable(query, new[] { new SqlParameter("@ID", membershipId) });

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];

                // Set the dropdowns and dates
                _cmbMember.SelectedValue = row["MemberID"];
                _cmbPlan.SelectedValue = row["PlanID"];
                _dtpStartDate.Value = Convert.ToDateTime(row["StartDate"]);
                _dtpEndDate.Value = Convert.ToDateTime(row["EndDate"]);

                // Handle potentially empty fields (Amount and Method)
                _txtAmount.Text = row["Amount"] != DBNull.Value ? row["Amount"].ToString() : "";
                _cmbMethod.Text = row["Method"] != DBNull.Value ? row["Method"].ToString() : "";

                // Trigger the blue info label to update
                LoadMemberInfo();
            }
        }

        private void UpdateAmountAndEndDate()
        {
            if (_cmbPlan.SelectedValue is int planId)
            {
                DataTable dt = DatabaseConnection.ExecuteDataTable("SELECT Price, DurationMonths FROM MEMBERSHIP_PLAN WHERE PlanID=@ID",
                    new[] { new SqlParameter("@ID", planId) });
                if (dt.Rows.Count > 0)
                {
                    _txtAmount.Text = dt.Rows[0]["Price"].ToString();
                    _dtpEndDate.Value = _dtpStartDate.Value.AddMonths(Convert.ToInt32(dt.Rows[0]["DurationMonths"]));
                }
            }
        }

        private void UpdateEndDate()
        {
            if (_cmbPlan.SelectedValue is int planId)
            {
                DataTable dt = DatabaseConnection.ExecuteDataTable("SELECT DurationMonths FROM MEMBERSHIP_PLAN WHERE PlanID=@ID",
                    new[] { new SqlParameter("@ID", planId) });
                if (dt.Rows.Count > 0)
                    _dtpEndDate.Value = _dtpStartDate.Value.AddMonths(Convert.ToInt32(dt.Rows[0]["DurationMonths"]));
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (_cmbMember.SelectedValue == null || _cmbPlan.SelectedValue == null) { MessageBox.Show("Select member and plan."); return; }

            int newId = Convert.ToInt32(DatabaseConnection.ExecuteScalar("SELECT ISNULL(MAX(MembershipID),0)+1 FROM MEMBERSHIP"));
            string query = @"INSERT INTO MEMBERSHIP (MembershipID, MemberID, PlanID, StartDate, EndDate, PaymentStatus, Status, Amount, Method)
                            VALUES (@ID, @MID, @PID, @SD, @ED, 'Pending', 'Active', @Amt, @Mtd)";
            DatabaseConnection.ExecuteNonQuery(query, new[] {
                new SqlParameter("@ID", newId),
                new SqlParameter("@MID", Convert.ToInt32(_cmbMember.SelectedValue)),
                new SqlParameter("@PID", Convert.ToInt32(_cmbPlan.SelectedValue)),
                new SqlParameter("@SD", _dtpStartDate.Value),
                new SqlParameter("@ED", _dtpEndDate.Value),
                new SqlParameter("@Amt", decimal.Parse(_txtAmount.Text)),
                new SqlParameter("@Mtd", _cmbMethod.Text ?? (object)DBNull.Value)
            });
            MessageBox.Show($"Membership added! ID: {newId}");
            LoadMemberships();
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedMembershipId == -1) { MessageBox.Show("Select a membership first."); return; }
            DatabaseConnection.ExecuteNonQuery("UPDATE MEMBERSHIP SET PlanID=@PID, StartDate=@SD, EndDate=@ED, Amount=@Amt, Method=@Mtd WHERE MembershipID=@ID",
                new[] {
                    new SqlParameter("@ID", _selectedMembershipId),
                    new SqlParameter("@PID", Convert.ToInt32(_cmbPlan.SelectedValue)),
                    new SqlParameter("@SD", _dtpStartDate.Value),
                    new SqlParameter("@ED", _dtpEndDate.Value),
                    new SqlParameter("@Amt", decimal.Parse(_txtAmount.Text)),
                    new SqlParameter("@Mtd", _cmbMethod.Text ?? (object)DBNull.Value)
                });
            MessageBox.Show("Membership updated!");
            LoadMemberships();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedMembershipId == -1) { MessageBox.Show("Select a membership first."); return; }
            if (MessageBox.Show("Delete this membership?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                DatabaseConnection.ExecuteNonQuery("DELETE FROM MEMBERSHIP WHERE MembershipID=@ID", new[] { new SqlParameter("@ID", _selectedMembershipId) });
                MessageBox.Show("Membership deleted!");
                LoadMemberships();
            }
        }

        private void ClearForm()
        {
            _selectedMembershipId = -1;
            _cmbPlan.SelectedIndex = -1;
            _txtAmount.Clear();
            _cmbMethod.SelectedIndex = -1;
            _dtpStartDate.Value = DateTime.Now;
            _dtpEndDate.Value = DateTime.Now.AddMonths(1);
            _lblMemberInfo.Text = "";

            // Only clear the member selection if we aren't in "Pre-selected" mode
            if (_preSelectedMemberId == -1)
            {
                _cmbMember.SelectedIndex = -1;
                _cmbMember.Enabled = true;
            }
        }
    }
}