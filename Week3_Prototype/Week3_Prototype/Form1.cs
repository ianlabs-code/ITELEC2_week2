namespace Week3_Prototype
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();

            // Check the name
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show(
                    "Please enter the student name.",
                    "Input Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                lblStatus.Text = "Status: Name is required.";
                txtName.Focus();
                return;
            }

            // Check the age
            if (!int.TryParse(txtAge.Text, out int age) || age <= 0)
            {
                MessageBox.Show(
                    "Please enter a valid age greater than zero.",
                    "Invalid Age",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                lblStatus.Text = "Status: Invalid age.";
                txtAge.Focus();
                return;
            }

            // Check the GPA
            if (!double.TryParse(txtGpa.Text, out double gpa)
                || gpa < 0.0 || gpa > 4.0)
            {
                MessageBox.Show(
                    "GPA must be between 0.0 and 4.0.",
                    "Invalid GPA",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                lblStatus.Text = "Status: Invalid GPA.";
                txtGpa.Focus();
                return;
            }

            try
            {
                // Create the Student object
                Student student = new Student(name, age, gpa);

                // Add the object to the ListBox
                lstQueue.Items.Add(student);

                // Update status
                lblStatus.Text = $"Status: Added {student.Name}.";

                // Clear the input fields
                txtName.Clear();
                txtAge.Clear();
                txtGpa.Clear();

                txtName.Focus();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Student Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }


        private void btnRemove_Click(object sender, EventArgs e)
        {
            // Check if the user selected an item
            if (lstQueue.SelectedItem is not Student selectedStudent)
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

            // Ask for confirmation
            DialogResult result = MessageBox.Show(
                $"Are you sure you want to remove {selectedStudent.Name}?",
                "Confirm Removal",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question
            );

            // Preserve the student unless Yes is selected
            if (result != DialogResult.Yes)
            {
                lblStatus.Text =
                    "Status: Removal cancelled. Student remains in the list.";

                return;
            }

            // Remove the selected Student object
            lstQueue.Items.Remove(selectedStudent);

            lblStatus.Text = $"Status: Removed {selectedStudent.Name}.";
        }

    }
}
