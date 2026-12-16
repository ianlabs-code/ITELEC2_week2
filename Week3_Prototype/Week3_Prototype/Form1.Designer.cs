namespace Week3_Prototype
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblName = new Label();
            txtName = new TextBox();
            lblAge = new Label();
            lblGpa = new Label();
            txtAge = new TextBox();
            txtGpa = new TextBox();
            btnAdd = new Button();
            lstQueue = new ListBox();
            btnRemove = new Button();
            lblStatus = new Label();
            label1 = new Label();
            txtCourse = new TextBox();
            txtYearLevel = new TextBox();
            lblCourse = new Label();
            lblYearLevel = new Label();
            btnUpdate = new Button();
            btnRefresh = new Button();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(71, 66);
            lblName.Name = "lblName";
            lblName.Size = new Size(86, 15);
            lblName.TabIndex = 0;
            lblName.Text = "Student Name:";
            lblName.Click += label1_Click;
            // 
            // txtName
            // 
            txtName.ForeColor = Color.DimGray;
            txtName.Location = new Point(175, 63);
            txtName.Name = "txtName";
            txtName.Size = new Size(509, 23);
            txtName.TabIndex = 0;
            txtName.Text = "Enter full name";
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Location = new Point(71, 109);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(31, 15);
            lblAge.TabIndex = 1;
            lblAge.Text = "Age:";
            // 
            // lblGpa
            // 
            lblGpa.AutoSize = true;
            lblGpa.Location = new Point(71, 163);
            lblGpa.Name = "lblGpa";
            lblGpa.Size = new Size(32, 15);
            lblGpa.TabIndex = 2;
            lblGpa.Text = "GPA:";
            // 
            // txtAge
            // 
            txtAge.ForeColor = Color.DimGray;
            txtAge.Location = new Point(175, 106);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(201, 23);
            txtAge.TabIndex = 1;
            txtAge.Text = "Enter age";
            txtAge.TextChanged += txtAge_TextChanged;
            // 
            // txtGpa
            // 
            txtGpa.ForeColor = Color.DimGray;
            txtGpa.Location = new Point(175, 160);
            txtGpa.Name = "txtGpa";
            txtGpa.Size = new Size(201, 23);
            txtGpa.TabIndex = 2;
            txtGpa.Text = "Enter GPA";
            txtGpa.TextChanged += txtGpa_TextChanged;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(203, 221);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 23);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Add Student";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // lstQueue
            // 
            lstQueue.FormattingEnabled = true;
            lstQueue.Location = new Point(175, 291);
            lstQueue.Name = "lstQueue";
            lstQueue.Size = new Size(357, 109);
            lstQueue.TabIndex = 4;
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(440, 221);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(119, 23);
            btnRemove.TabIndex = 5;
            btnRemove.Text = "Remove Selected";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(574, 365);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(80, 15);
            lblStatus.TabIndex = 6;
            lblStatus.Text = "Status: Ready.";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(362, 19);
            label1.Name = "label1";
            label1.Size = new Size(118, 15);
            label1.TabIndex = 7;
            label1.Text = "STUDENT MANAGER";
            // 
            // txtCourse
            // 
            txtCourse.ForeColor = Color.DimGray;
            txtCourse.Location = new Point(483, 101);
            txtCourse.Name = "txtCourse";
            txtCourse.Size = new Size(201, 23);
            txtCourse.TabIndex = 8;
            txtCourse.Text = "Enter course";
            txtCourse.TextChanged += txtCourse_TextChanged;
            // 
            // txtYearLevel
            // 
            txtYearLevel.ForeColor = Color.DimGray;
            txtYearLevel.Location = new Point(483, 158);
            txtYearLevel.Name = "txtYearLevel";
            txtYearLevel.Size = new Size(201, 23);
            txtYearLevel.TabIndex = 9;
            txtYearLevel.Text = "Enter year level";
            // 
            // lblCourse
            // 
            lblCourse.AutoSize = true;
            lblCourse.Location = new Point(421, 107);
            lblCourse.Name = "lblCourse";
            lblCourse.Size = new Size(47, 15);
            lblCourse.TabIndex = 10;
            lblCourse.Text = "Course:";
            lblCourse.Click += label2_Click;
            // 
            // lblYearLevel
            // 
            lblYearLevel.AutoSize = true;
            lblYearLevel.Location = new Point(421, 163);
            lblYearLevel.Name = "lblYearLevel";
            lblYearLevel.Size = new Size(47, 15);
            lblYearLevel.TabIndex = 11;
            lblYearLevel.Text = "Yr level:";
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(301, 221);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(117, 23);
            btnUpdate.TabIndex = 12;
            btnUpdate.Text = "Update Student";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(580, 221);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(75, 23);
            btnRefresh.TabIndex = 13;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnRefresh);
            Controls.Add(btnUpdate);
            Controls.Add(lblYearLevel);
            Controls.Add(lblCourse);
            Controls.Add(txtYearLevel);
            Controls.Add(txtCourse);
            Controls.Add(label1);
            Controls.Add(lblStatus);
            Controls.Add(btnRemove);
            Controls.Add(lstQueue);
            Controls.Add(btnAdd);
            Controls.Add(txtGpa);
            Controls.Add(txtAge);
            Controls.Add(lblGpa);
            Controls.Add(lblAge);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Student Manager";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private TextBox txtName;
        private Label lblAge;
        private Label lblGpa;
        private TextBox txtAge;
        private TextBox txtGpa;
        private Button btnAdd;
        private ListBox lstQueue;
        private Button btnRemove;
        private Label lblStatus;
        private Label label1;
        private TextBox txtCourse;
        private TextBox txtYearLevel;
        private Label lblCourse;
        private Label lblYearLevel;
        private Button btnUpdate;
        private Button btnRefresh;
    }
}
