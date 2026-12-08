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
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(181, 69);
            lblName.Name = "lblName";
            lblName.Size = new Size(86, 15);
            lblName.TabIndex = 0;
            lblName.Text = "Student Name:";
            lblName.Click += label1_Click;
            // 
            // txtName
            // 
            txtName.Location = new Point(331, 74);
            txtName.Name = "txtName";
            txtName.Size = new Size(196, 23);
            txtName.TabIndex = 0;
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Location = new Point(181, 120);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(31, 15);
            lblAge.TabIndex = 1;
            lblAge.Text = "Age:";
            // 
            // lblGpa
            // 
            lblGpa.AutoSize = true;
            lblGpa.Location = new Point(181, 173);
            lblGpa.Name = "lblGpa";
            lblGpa.Size = new Size(32, 15);
            lblGpa.TabIndex = 2;
            lblGpa.Text = "GPA:";
            // 
            // txtAge
            // 
            txtAge.Location = new Point(331, 120);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(100, 23);
            txtAge.TabIndex = 1;
            // 
            // txtGpa
            // 
            txtGpa.Location = new Point(331, 170);
            txtGpa.Name = "txtGpa";
            txtGpa.Size = new Size(100, 23);
            txtGpa.TabIndex = 2;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(278, 227);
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
            lstQueue.Location = new Point(181, 275);
            lstQueue.Name = "lstQueue";
            lstQueue.Size = new Size(346, 109);
            lstQueue.TabIndex = 4;
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(572, 346);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(135, 23);
            btnRemove.TabIndex = 5;
            btnRemove.Text = "Remove Selected";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(181, 407);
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
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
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
    }
}
