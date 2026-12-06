using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace StudentManager.App
{
    public partial class MainForm : Form
    {
        private readonly string _username;
        private readonly StudentRepository _repository = new StudentRepository();
        private int? _selectedStudentId = null;

        public MainForm(string username)
        {
            InitializeComponent();
            _username = username;
            ConfigureControls();
            RefreshStudentsView();
        }

        private void ConfigureControls()
        {
            lblWelcome.Text = $"Welcome, {_username}";
            lblClock.Text = DateTime.Now.ToString("HH:mm:ss");

            if (cmbMajor.Items.Count == 0)
            {
                cmbMajor.Items.AddRange(new object[] { "CS", "IT", "Business" });
            }
            cmbMajor.DropDownStyle = ComboBoxStyle.DropDownList;

            nudAge.Minimum = 15;
            nudAge.Maximum = 60;

            nudGrade.Minimum = 0;
            nudGrade.Maximum = 100;
            nudGrade.DecimalPlaces = 1;

            dgvStudents.ReadOnly = true;
            dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.MultiSelect = false;

            tmrClock.Interval = 1000;
            tmrClock.Enabled = true;
        }

        private void RefreshStudentsView()
        {
            string search = txtSearch.Text.Trim();
            DataTable dt = _repository.GetAll(search);
            dgvStudents.DataSource = dt;

            if (dgvStudents.Columns["Id"] != null)
            {
                dgvStudents.Columns["Id"].Visible = false;
            }

            UpdateStatistics();
        }

        private void UpdateStatistics()
        {
            var stats = _repository.GetStatistics();
            lblCount.Text = $"Count: {stats.count}";
            lblAverage.Text = stats.count > 0
                ? $"Average: {stats.average:F1}"
                : "Average: N/A";
        }

        private void ClearInputs()
        {
            txtName.Clear();
            nudAge.Value = nudAge.Minimum;
            cmbMajor.SelectedIndex = -1;
            nudGrade.Value = 0;
            _selectedStudentId = null;
            lblLetter.Text = "Letter: -";
            dgvStudents.ClearSelection();
            txtName.Focus();
        }

        private bool ValidateStudentInput(out string name, out string major)
        {
            name = txtName.Text.Trim();
            major = cmbMajor.SelectedItem?.ToString() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter the student's name.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(major))
            {
                MessageBox.Show("Please select a major (CS, IT, or Business).", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbMajor.Focus();
                return false;
            }

            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateStudentInput(out string name, out string major))
                return;

            try
            {
                _repository.Insert(name, (int)nudAge.Value, major, nudGrade.Value);
                RefreshStudentsView();
                ClearInputs();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Database error while adding student: {ex.Message}",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!_selectedStudentId.HasValue)
            {
                MessageBox.Show("Please select a student row first to update.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!ValidateStudentInput(out string name, out string major))
                return;

            try
            {
                _repository.Update(_selectedStudentId.Value, name, (int)nudAge.Value, major, nudGrade.Value);
                RefreshStudentsView();
                ClearInputs();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Database error while updating student: {ex.Message}",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!_selectedStudentId.HasValue)
            {
                MessageBox.Show("Please select a student row first to delete.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult confirm = MessageBox.Show("Are you sure you want to delete the selected student?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                _repository.Delete(_selectedStudentId.Value);
                RefreshStudentsView();
                ClearInputs();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Database error while deleting student: {ex.Message}",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvStudents.CurrentRow == null)
                return;

            DataGridViewRow row = dgvStudents.CurrentRow;
            if (row.Cells["Id"].Value == null || row.Cells["Id"].Value == DBNull.Value)
                return;

            _selectedStudentId = Convert.ToInt32(row.Cells["Id"].Value);
            string name = row.Cells["Name"].Value?.ToString() ?? string.Empty;
            int age = Convert.ToInt32(row.Cells["Age"].Value);
            string major = row.Cells["Major"].Value?.ToString() ?? string.Empty;
            double grade = Convert.ToDouble(row.Cells["Grade"].Value);

            txtName.Text = name;
            nudAge.Value = Math.Min(nudAge.Maximum, Math.Max(nudAge.Minimum, age));
            if (cmbMajor.Items.Contains(major))
                cmbMajor.SelectedItem = major;
            else
                cmbMajor.SelectedIndex = -1;

            nudGrade.Value = Math.Min(nudGrade.Maximum, Math.Max(nudGrade.Minimum, (decimal)grade));

            Student student = new Student(name, age, major, grade);
            lblLetter.Text = $"Letter: {student.GetLetter()}";
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            RefreshStudentsView();
        }

        private void tmrClock_Tick(object sender, EventArgs e)
        {
            lblClock.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void changeColorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (ColorDialog dialog = new ColorDialog())
            {
                dialog.Color = this.BackColor;
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    this.BackColor = dialog.Color;
                }
            }
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Student Manager App\nBuilt with C# Windows Forms and ADO.NET.",
                "About", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

      
    }
}
