using Microsoft.Data.SqlClient;

namespace Week3_Prototype
{
    public partial class Form1 : Form
    {
        private readonly StudentRepository repo = new StudentRepository();

        public Form1()
        {
            InitializeComponent();
            LoadStudents();
        }

        private void LoadStudents()
        {
            try
            {
                var students = repo.GetAll();

                lstQueue.DataSource = null;
                lstQueue.DisplayMember = nameof(Student.FullName);
                lstQueue.ValueMember = nameof(Student.StudentId);
                lstQueue.DataSource = students;

                lblStatus.Text = $"Loaded {students.Count} student(s).";
            }
            catch (SqlException)
            {
                lblStatus.Text = "Database connection failed.";
                MessageBox.Show(
                    "Cannot load student records. Please check the database connection.",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private bool TryReadForm(out Student student)
        {
            student = new Student();

            string name = txtName.Text.Trim();
            string course = txtCourse.Text.Trim();
            string yearText = txtYearLevel.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter the student name.");
                lblStatus.Text = "Status: Name is required.";
                txtName.Focus();
                return false;
            }

            if (name.Length > 100)
            {
                MessageBox.Show("Name must not exceed 100 characters.");
                lblStatus.Text = "Status: Name too long.";
                txtName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(course))
            {
                MessageBox.Show("Please enter the course.");
                lblStatus.Text = "Status: Course is required.";
                txtCourse.Focus();
                return false;
            }

            if (course.Length > 20)
            {
                MessageBox.Show("Course must not exceed 20 characters.");
                lblStatus.Text = "Status: Course too long.";
                txtCourse.Focus();
                return false;
            }

            if (!int.TryParse(yearText, out int year))
            {
                MessageBox.Show("Year level must be a number.");
                lblStatus.Text = "Status: Invalid year level.";
                txtYearLevel.Focus();
                return false;
            }

            if (year < 1 || year > 4)
            {
                MessageBox.Show("Year level must be from 1 to 4.");
                lblStatus.Text = "Status: Year level must be 1–4.";
                txtYearLevel.Focus();
                return false;
            }

            student.FullName = name;
            student.Course = course;
            student.YearLevel = year;
            return true;
        }

        private void ClearInputs()
        {
            txtName.Clear();
            txtCourse.Clear();
            txtYearLevel.Clear();
            txtName.Focus();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!TryReadForm(out Student student))
                return;

            try
            {
                repo.Add(student);
                ClearInputs();
                LoadStudents();
                lblStatus.Text = $"Status: Added {student.FullName}.";
            }
            catch (SqlException)
            {
                lblStatus.Text = "Status: Failed to add student.";
                MessageBox.Show(
                    "Unable to save the student. Please check the database.",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (lstQueue.SelectedItem is not Student selected)
            {
                MessageBox.Show("Please select a student to update.");
                lblStatus.Text = "Status: No student selected.";
                return;
            }

            if (!TryReadForm(out Student updated))
                return;

            updated.StudentId = selected.StudentId;

            try
            {
                int rows = repo.Update(updated);
                LoadStudents();
                ClearInputs();
                lblStatus.Text = rows > 0
                    ? $"Status: Updated {updated.FullName}."
                    : "Status: No student record was updated.";
            }
            catch (SqlException)
            {
                lblStatus.Text = "Status: Failed to update student.";
                MessageBox.Show(
                    "Unable to update the student.",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (lstQueue.SelectedItem is not Student selected)
            {
                MessageBox.Show(
                    "Please select a student to remove.",
                    "No Selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                lblStatus.Text = "Status: No student selected.";
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Are you sure you want to remove {selected.FullName}?",
                "Confirm Removal",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
            {
                lblStatus.Text = "Status: Removal cancelled. Student remains in the list.";
                return;
            }

            try
            {
                int rows = repo.Delete(selected.StudentId);
                LoadStudents();
                ClearInputs();
                lblStatus.Text = rows > 0
                    ? $"Status: Removed {selected.FullName}."
                    : "Status: No student record was deleted.";
            }
            catch (SqlException)
            {
                lblStatus.Text = "Status: Failed to delete student.";
                MessageBox.Show(
                    "Unable to delete the student.",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void lstQueue_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstQueue.SelectedItem is Student selected)
            {
                txtName.Text = selected.FullName;
                txtCourse.Text = selected.Course;
                txtYearLevel.Text = selected.YearLevel.ToString();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void txtGpa_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtCourse_TextChanged(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void txtAge_TextChanged(object sender, EventArgs e)
        {
        }
    }
}