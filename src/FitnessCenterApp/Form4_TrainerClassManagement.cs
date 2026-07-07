using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using FitnessCenterApp.DAL;

namespace FitnessCenterApp.UI
{
    public partial class Form4_TrainerClassManagement : Form
    {
        private TabControl _tc;
        private DataGridView _dgvTrainers, _dgvClasses, _dgvSessions;
        private bool _isRefreshing = false;

        private TextBox _txtTFirstName, _txtTLastName, _txtTEmail, _txtTSpecialization, _txtTSalary;
        private DateTimePicker _dtpHireDate, _dtpStartDate;
        private NumericUpDown _nudRating;
        private ComboBox _cmbSupervisor;
        private Button _btnTAdd, _btnTUpdate, _btnTDelete;
        private int _selectedTrainerId = -1;

        private TextBox _txtCName, _txtCCategory;
        private NumericUpDown _nudDuration, _nudCapacity;
        private Button _btnCAdd, _btnCUpdate, _btnCDelete;
        private int _selectedClassId = -1;

        private ComboBox _cmbSessionClass, _cmbSessionDay, _cmbSessionTrainer;
        private DateTimePicker _dtpSessionTime;
        private TextBox _txtSessionRoom;
        private Button _btnSAdd, _btnSDelete;
        private int _selectedSessionId = -1;

        public Form4_TrainerClassManagement()
        {
            InitializeComponent();
            if (!this.DesignMode) { RefreshAllData(); }
        }

        private void RefreshAllData()
        {
            _isRefreshing = true;
            LoadTrainers();
            LoadClasses();
            LoadSessions();
            LoadSupervisors();
            LoadClassCombo();
            LoadTrainerCombo();
            _isRefreshing = false;
        }

        private void InitializeComponent()
        {
            this.Text = "Form 4: Trainer & Class Management";
            this.Size = new Size(1250, 750);
            this.StartPosition = FormStartPosition.CenterScreen;

            _tc = new TabControl { Dock = DockStyle.Fill };
            _tc.SelectedIndexChanged += (s, e) => RefreshAllData();

            // ========== TAB 1: TRAINERS ==========
            TabPage tpTrainers = new TabPage("Trainer Management");
            _dgvTrainers = CreateSafeDGV(12, 12, 550, 550);
            _dgvTrainers.SelectionChanged += (s, e) => { if (!_isRefreshing) LoadSelectedTrainer(); };

            GroupBox gTrainer = new GroupBox { Text = "Trainer Details", Location = new Point(580, 12), Size = new Size(620, 550) };
            int y = 35;
            AddField(gTrainer, "First Name:", ref _txtTFirstName, 20, ref y, 180);
            AddField(gTrainer, "Last Name:", ref _txtTLastName, 20, ref y, 180);
            AddField(gTrainer, "Email:", ref _txtTEmail, 20, ref y, 280);
            AddDateField(gTrainer, "Hire Date:", ref _dtpHireDate, 20, ref y);
            AddDateField(gTrainer, "Start Date:", ref _dtpStartDate, 20, ref y);
            AddField(gTrainer, "Spec.:", ref _txtTSpecialization, 20, ref y, 180);
            AddField(gTrainer, "Salary:", ref _txtTSalary, 20, ref y, 120);
            AddNumericField(gTrainer, "Rating (1-5):", ref _nudRating, 20, ref y, 80, 0, 5);
            AddComboField(gTrainer, "Supervisor:", ref _cmbSupervisor, 20, ref y, 250);

            _btnTAdd = CreateButton("ADD", 20, 480, 110, 40, Color.Green);
            _btnTAdd.Click += BtnTAdd_Click;
            _btnTUpdate = CreateButton("UPDATE", 140, 480, 110, 40, Color.Blue);
            _btnTUpdate.Click += BtnTUpdate_Click;
            _btnTDelete = CreateButton("DELETE", 260, 480, 110, 40, Color.Red);
            _btnTDelete.Click += BtnTDelete_Click;
            gTrainer.Controls.AddRange(new Control[] { _btnTAdd, _btnTUpdate, _btnTDelete });
            tpTrainers.Controls.AddRange(new Control[] { _dgvTrainers, gTrainer });

            // ========== TAB 2: CLASSES ==========
            TabPage tpClasses = new TabPage("Class Management");
            _dgvClasses = CreateSafeDGV(12, 12, 550, 550);
            _dgvClasses.SelectionChanged += (s, e) => { if (!_isRefreshing) LoadSelectedClass(); };

            GroupBox gClass = new GroupBox { Text = "Class Details", Location = new Point(580, 12), Size = new Size(620, 450) };
            y = 40;
            AddField(gClass, "Class Name:", ref _txtCName, 20, ref y, 250);
            AddField(gClass, "Category:", ref _txtCCategory, 20, ref y, 180);
            AddNumericField(gClass, "Duration (m):", ref _nudDuration, 20, ref y, 100, 15, 180);
            AddNumericField(gClass, "Max Capacity:", ref _nudCapacity, 20, ref y, 100, 1, 50);

            _btnCAdd = CreateButton("ADD", 20, 300, 110, 40, Color.Green);
            _btnCAdd.Click += BtnCAdd_Click;
            _btnCUpdate = CreateButton("UPDATE", 140, 300, 110, 40, Color.Blue);
            _btnCUpdate.Click += BtnCUpdate_Click;
            _btnCDelete = CreateButton("DELETE", 260, 300, 110, 40, Color.Red);
            _btnCDelete.Click += BtnCDelete_Click;
            gClass.Controls.AddRange(new Control[] { _btnCAdd, _btnCUpdate, _btnCDelete });
            tpClasses.Controls.AddRange(new Control[] { _dgvClasses, gClass });

            // ========== TAB 3: SESSIONS ==========
            TabPage tpSessions = new TabPage("Session Management");
            _dgvSessions = CreateSafeDGV(12, 12, 550, 550);
            _dgvSessions.SelectionChanged += (s, e) => {
                if (_isRefreshing) return;
                if (_dgvSessions.SelectedRows.Count > 0)
                {
                    var row = _dgvSessions.SelectedRows[0];
                    if (row.IsNewRow) { ClearSessionFields(); return; }

                    var val = row.Cells["SessionID"].Value;
                    if (val != null && val != DBNull.Value) _selectedSessionId = Convert.ToInt32(val);
                }
            };

            GroupBox gSession = new GroupBox { Text = "Session Details", Location = new Point(580, 12), Size = new Size(620, 450) };
            y = 40;
            AddComboField(gSession, "Class:", ref _cmbSessionClass, 20, ref y, 250);
            AddComboItemsField(gSession, "Day:", ref _cmbSessionDay, 20, ref y, 150, new[] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" });

            Label lblTime = new Label { Text = "Time:", Location = new Point(20, y), Size = new Size(120, 25) };
            _dtpSessionTime = new DateTimePicker { Location = new Point(140, y), Size = new Size(120, 25), Format = DateTimePickerFormat.Time, ShowUpDown = true };
            gSession.Controls.AddRange(new Control[] { lblTime, _dtpSessionTime });
            y += 45;

            AddComboField(gSession, "Trainer:", ref _cmbSessionTrainer, 20, ref y, 250);
            AddField(gSession, "Room:", ref _txtSessionRoom, 20, ref y, 180);

            _btnSAdd = CreateButton("ADD SESSION", 20, 350, 130, 40, Color.Green);
            _btnSAdd.Click += BtnSAdd_Click;
            _btnSDelete = CreateButton("DELETE", 160, 350, 130, 40, Color.Red);
            _btnSDelete.Click += BtnSDelete_Click;
            gSession.Controls.AddRange(new Control[] { _btnSAdd, _btnSDelete });
            tpSessions.Controls.AddRange(new Control[] { _dgvSessions, gSession });

            _tc.TabPages.AddRange(new TabPage[] { tpTrainers, tpClasses, tpSessions });
            this.Controls.Add(_tc);
        }

        private DataGridView CreateSafeDGV(int x, int y, int w, int h)
        {
            return new DataGridView
            {
                Location = new Point(x, y),
                Size = new Size(w, h),
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                AllowUserToAddRows = true, // ENABLED for reset functionality
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };
        }

        // -------------------- HELPER FIELDS --------------------
        private void AddField(GroupBox g, string label, ref TextBox txt, int x, ref int y, int width)
        {
            g.Controls.Add(new Label { Text = label, Location = new Point(x, y), Size = new Size(120, 25) });
            txt = new TextBox { Location = new Point(x + 120, y), Size = new Size(width, 25) };
            g.Controls.Add(txt); y += 45;
        }

        private void AddDateField(GroupBox g, string label, ref DateTimePicker dtp, int x, ref int y)
        {
            g.Controls.Add(new Label { Text = label, Location = new Point(x, y), Size = new Size(120, 25) });
            dtp = new DateTimePicker { Location = new Point(x + 120, y), Size = new Size(130, 25), Format = DateTimePickerFormat.Short };
            g.Controls.Add(dtp); y += 45;
        }

        private void AddNumericField(GroupBox g, string label, ref NumericUpDown nud, int x, ref int y, int width, decimal min, decimal max)
        {
            g.Controls.Add(new Label { Text = label, Location = new Point(x, y), Size = new Size(120, 25) });
            nud = new NumericUpDown { Location = new Point(x + 120, y), Size = new Size(width, 25), Minimum = min, Maximum = max };
            g.Controls.Add(nud); y += 45;
        }

        private void AddComboField(GroupBox g, string label, ref ComboBox cmb, int x, ref int y, int width)
        {
            g.Controls.Add(new Label { Text = label, Location = new Point(x, y), Size = new Size(120, 25) });
            cmb = new ComboBox { Location = new Point(x + 120, y), Size = new Size(width, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            g.Controls.Add(cmb); y += 45;
        }

        private void AddComboItemsField(GroupBox g, string label, ref ComboBox cmb, int x, ref int y, int width, string[] items)
        {
            g.Controls.Add(new Label { Text = label, Location = new Point(x, y), Size = new Size(120, 25) });
            cmb = new ComboBox { Location = new Point(x + 120, y), Size = new Size(width, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmb.Items.AddRange(items); g.Controls.Add(cmb); y += 45;
        }

        private Button CreateButton(string text, int x, int y, int w, int h, Color color)
        {
            Button btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(w, h),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        // -------------------- CLEAR HELPERS --------------------
        private void ClearTrainerFields()
        {
            _selectedTrainerId = -1;
            _txtTFirstName.Clear(); _txtTLastName.Clear(); _txtTEmail.Clear();
            _txtTSpecialization.Clear(); _txtTSalary.Clear(); _nudRating.Value = 0;
            _cmbSupervisor.SelectedIndex = 0;
        }
        private void ClearClassFields()
        {
            _selectedClassId = -1;
            _txtCName.Clear(); _txtCCategory.Clear();
            _nudDuration.Value = 15; _nudCapacity.Value = 1;
        }
        private void ClearSessionFields()
        {
            _selectedSessionId = -1;
            _cmbSessionClass.SelectedIndex = -1; _cmbSessionTrainer.SelectedIndex = -1;
            _cmbSessionDay.SelectedIndex = -1; _txtSessionRoom.Clear();
        }

        // -------------------- DATA LOADING --------------------
        private void LoadTrainers() { _dgvTrainers.DataSource = DatabaseConnection.ExecuteDataTable("SELECT t.*, s.FirstName+' '+s.LastName AS Supervisor FROM TRAINER t LEFT JOIN TRAINER s ON t.InstructorID=s.TrainerID"); }

        private void LoadSupervisors()
        {
            DataTable dt = DatabaseConnection.ExecuteDataTable("SELECT TrainerID, FirstName+' '+LastName AS Name FROM TRAINER");
            DataRow dr = dt.NewRow(); dr["TrainerID"] = DBNull.Value; dr["Name"] = "-- None --";
            dt.Rows.InsertAt(dr, 0);
            _cmbSupervisor.DisplayMember = "Name"; _cmbSupervisor.ValueMember = "TrainerID"; _cmbSupervisor.DataSource = dt;
        }

        private void LoadSelectedTrainer()
        {
            if (_dgvTrainers.SelectedRows.Count == 0) return;
            var row = _dgvTrainers.SelectedRows[0];
            if (row.IsNewRow) { ClearTrainerFields(); return; }

            var cellVal = row.Cells["TrainerID"].Value;
            if (cellVal == null || cellVal == DBNull.Value) return;

            _selectedTrainerId = Convert.ToInt32(cellVal);
            DataRowView drv = (DataRowView)row.DataBoundItem;
            _txtTFirstName.Text = drv["FirstName"].ToString();
            _txtTLastName.Text = drv["LastName"].ToString();
            _txtTEmail.Text = drv["Email"].ToString();
            _txtTSpecialization.Text = drv["Specialization"].ToString();
            _txtTSalary.Text = drv["Salary"].ToString();
            _nudRating.Value = drv["PerformanceRating"] != DBNull.Value ? Convert.ToDecimal(drv["PerformanceRating"]) : 0;
            _cmbSupervisor.SelectedValue = drv["InstructorID"] != DBNull.Value ? drv["InstructorID"] : DBNull.Value;
        }

        private void LoadClasses() { _dgvClasses.DataSource = DatabaseConnection.ExecuteDataTable("SELECT * FROM CLASS"); }

        private void LoadSelectedClass()
        {
            if (_dgvClasses.SelectedRows.Count == 0) return;
            var row = _dgvClasses.SelectedRows[0];
            if (row.IsNewRow) { ClearClassFields(); return; }

            var cellVal = row.Cells["ClassID"].Value;
            if (cellVal == null || cellVal == DBNull.Value) return;

            _selectedClassId = Convert.ToInt32(cellVal);
            DataRowView drv = (DataRowView)row.DataBoundItem;
            _txtCName.Text = drv["ClassName"].ToString();
            _txtCCategory.Text = drv["Category"].ToString();
            _nudDuration.Value = Convert.ToDecimal(drv["Duration"]);
            _nudCapacity.Value = Convert.ToDecimal(drv["MaxCapacity"]);
        }

        private void LoadSessions() { _dgvSessions.DataSource = DatabaseConnection.ExecuteDataTable("SELECT s.*, c.ClassName, t.FirstName+' '+t.LastName AS Trainer FROM SESSION s JOIN CLASS c ON s.ClassID=c.ClassID JOIN SESSION_CONDUCTS sc ON s.SessionID=sc.SessionID JOIN TRAINER t ON sc.TrainerID=t.TrainerID"); }
        private void LoadClassCombo() { DataTable dt = DatabaseConnection.ExecuteDataTable("SELECT ClassID, ClassName FROM CLASS"); _cmbSessionClass.DisplayMember = "ClassName"; _cmbSessionClass.ValueMember = "ClassID"; _cmbSessionClass.DataSource = dt; }
        private void LoadTrainerCombo() { DataTable dt = DatabaseConnection.ExecuteDataTable("SELECT TrainerID, FirstName+' '+LastName AS Name FROM TRAINER"); _cmbSessionTrainer.DisplayMember = "Name"; _cmbSessionTrainer.ValueMember = "TrainerID"; _cmbSessionTrainer.DataSource = dt; }

        // -------------------- BUTTONS --------------------
        private void BtnTAdd_Click(object sender, EventArgs e)
        {
            int newId = Convert.ToInt32(DatabaseConnection.ExecuteScalar("SELECT ISNULL(MAX(TrainerID),0)+1 FROM TRAINER"));
            object sup = (_cmbSupervisor.SelectedValue is int sId) ? sId : (object)DBNull.Value;
            DatabaseConnection.ExecuteNonQuery(@"INSERT INTO TRAINER (TrainerID, FirstName, LastName, Email, HireDate, StartDate, PerformanceRating, Salary, Specialization, InstructorID) VALUES(@ID, @FN, @LN, @E, @HD, @SD, @R, @S, @Spec, @Sup)",
                new[] { new SqlParameter("@ID", newId), new SqlParameter("@FN", _txtTFirstName.Text), new SqlParameter("@LN", _txtTLastName.Text), new SqlParameter("@E", _txtTEmail.Text), new SqlParameter("@HD", _dtpHireDate.Value), new SqlParameter("@SD", _dtpStartDate.Value), new SqlParameter("@R", (int)_nudRating.Value), new SqlParameter("@S", decimal.Parse(_txtTSalary.Text)), new SqlParameter("@Spec", _txtTSpecialization.Text), new SqlParameter("@Sup", sup) });
            RefreshAllData();
        }

        private void BtnTUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedTrainerId == -1) { MessageBox.Show("Select a trainer to update."); return; }
            object sup = (_cmbSupervisor.SelectedValue is int sId) ? sId : (object)DBNull.Value;
            DatabaseConnection.ExecuteNonQuery(@"UPDATE TRAINER SET FirstName=@FN, LastName=@LN, Email=@E, HireDate=@HD, StartDate=@SD, PerformanceRating=@R, Salary=@S, Specialization=@Spec, InstructorID=@Sup WHERE TrainerID=@ID",
                new[] { new SqlParameter("@ID", _selectedTrainerId), new SqlParameter("@FN", _txtTFirstName.Text), new SqlParameter("@LN", _txtTLastName.Text), new SqlParameter("@E", _txtTEmail.Text), new SqlParameter("@HD", _dtpHireDate.Value), new SqlParameter("@SD", _dtpStartDate.Value), new SqlParameter("@R", (int)_nudRating.Value), new SqlParameter("@S", decimal.Parse(_txtTSalary.Text)), new SqlParameter("@Spec", _txtTSpecialization.Text), new SqlParameter("@Sup", sup) });
            RefreshAllData();
        }

        private void BtnTDelete_Click(object sender, EventArgs e)
        {
            if (_selectedTrainerId == -1) return;
            if (MessageBox.Show("Delete trainer?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            DatabaseConnection.ExecuteNonQuery("UPDATE TRAINER SET InstructorID = NULL WHERE InstructorID = @ID", new[] { new SqlParameter("@ID", _selectedTrainerId) });
            DatabaseConnection.ExecuteNonQuery("DELETE FROM TRAINER WHERE TrainerID = @ID", new[] { new SqlParameter("@ID", _selectedTrainerId) });
            RefreshAllData();
        }

        private void BtnCAdd_Click(object sender, EventArgs e)
        {
            int newId = Convert.ToInt32(DatabaseConnection.ExecuteScalar("SELECT ISNULL(MAX(ClassID),0)+1 FROM CLASS"));
            DatabaseConnection.ExecuteNonQuery("INSERT INTO CLASS (ClassID, ClassName, Category, Duration, MaxCapacity) VALUES(@ID, @Name, @Cat, @Dur, @Cap)",
                new[] { new SqlParameter("@ID", newId), new SqlParameter("@Name", _txtCName.Text), new SqlParameter("@Cat", _txtCCategory.Text), new SqlParameter("@Dur", (int)_nudDuration.Value), new SqlParameter("@Cap", (int)_nudCapacity.Value) });
            RefreshAllData();
        }

        private void BtnCUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedClassId == -1) { MessageBox.Show("Select a class to update."); return; }
            DatabaseConnection.ExecuteNonQuery("UPDATE CLASS SET ClassName=@Name, Category=@Cat, Duration=@Dur, MaxCapacity=@Cap WHERE ClassID=@ID",
                new[] { new SqlParameter("@ID", _selectedClassId), new SqlParameter("@Name", _txtCName.Text), new SqlParameter("@Cat", _txtCCategory.Text), new SqlParameter("@Dur", (int)_nudDuration.Value), new SqlParameter("@Cap", (int)_nudCapacity.Value) });
            RefreshAllData();
        }

        private void BtnCDelete_Click(object sender, EventArgs e)
        {
            if (_selectedClassId == -1) return;
            if (MessageBox.Show("Delete class?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            DatabaseConnection.ExecuteNonQuery("DELETE FROM CLASS WHERE ClassID=@ID", new[] { new SqlParameter("@ID", _selectedClassId) });
            RefreshAllData();
        }

        private void BtnSAdd_Click(object sender, EventArgs e)
        {
            if (_cmbSessionClass.SelectedValue == null || _cmbSessionDay.SelectedItem == null || _cmbSessionTrainer.SelectedValue == null) return;
            int newId = Convert.ToInt32(DatabaseConnection.ExecuteScalar("SELECT ISNULL(MAX(SessionID),0)+1 FROM SESSION"));
            DatabaseConnection.ExecuteNonQuery("INSERT INTO SESSION (SessionID, ClassID, DayOfWeek, Time, Room) VALUES(@ID, @CID, @Day, @Time, @Room)",
                new[] { new SqlParameter("@ID", newId), new SqlParameter("@CID", _cmbSessionClass.SelectedValue), new SqlParameter("@Day", _cmbSessionDay.SelectedItem.ToString()), new SqlParameter("@Time", _dtpSessionTime.Value.TimeOfDay), new SqlParameter("@Room", _txtSessionRoom.Text) });
            DatabaseConnection.ExecuteNonQuery("INSERT INTO SESSION_CONDUCTS VALUES(@SID, @TID)",
                new[] { new SqlParameter("@SID", newId), new SqlParameter("@TID", _cmbSessionTrainer.SelectedValue) });
            RefreshAllData();
        }

        private void BtnSDelete_Click(object sender, EventArgs e)
        {
            if (_selectedSessionId == -1) return;
            DatabaseConnection.ExecuteNonQuery("DELETE FROM SESSION_CONDUCTS WHERE SessionID=@ID", new[] { new SqlParameter("@ID", _selectedSessionId) });
            DatabaseConnection.ExecuteNonQuery("DELETE FROM SESSION WHERE SessionID=@ID", new[] { new SqlParameter("@ID", _selectedSessionId) });
            RefreshAllData();
        }
    }
}