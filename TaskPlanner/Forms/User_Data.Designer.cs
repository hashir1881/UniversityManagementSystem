namespace StudentPortal.Forms
{
    partial class User_Data
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            label1 = new Label();
            label2 = new Label();
            IdTextbox = new TextBox();
            SubmitBtn = new Button();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            PhoneTextbox = new TextBox();
            label6 = new Label();
            EmailTextbox = new TextBox();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            PassTextbox = new TextBox();
            label11 = new Label();
            ConfirmTextbox = new TextBox();
            DepartTExtbox = new ComboBox();
            ProgramTextbox = new ComboBox();
            SemesterTextbox = new ComboBox();
            GenderTextbox = new ComboBox();
            dateTimePicker1 = new DateTimePicker();
            label = new Label();
            NameTextbox = new TextBox();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 16F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(286, 11);
            label1.Name = "label1";
            label1.Size = new Size(171, 25);
            label1.TabIndex = 0;
            label1.Text = "SIGN UP FORM";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Javanese Text", 11F, FontStyle.Bold | FontStyle.Italic);
            label2.ForeColor = SystemColors.ButtonFace;
            label2.Location = new Point(102, 52);
            label2.Name = "label2";
            label2.Size = new Size(169, 34);
            label2.TabIndex = 1;
            label2.Text = "Student Roll Number";
            // 
            // IdTextbox
            // 
            IdTextbox.Location = new Point(294, 55);
            IdTextbox.Name = "IdTextbox";
            IdTextbox.Size = new Size(409, 23);
            IdTextbox.TabIndex = 0;
            // 
            // SubmitBtn
            // 
            SubmitBtn.BackColor = SystemColors.ActiveCaption;
            SubmitBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            SubmitBtn.ForeColor = SystemColors.Control;
            SubmitBtn.Location = new Point(679, 448);
            SubmitBtn.Name = "SubmitBtn";
            SubmitBtn.Size = new Size(109, 39);
            SubmitBtn.TabIndex = 4;
            SubmitBtn.Text = "SUBMIT";
            SubmitBtn.UseVisualStyleBackColor = false;
            SubmitBtn.Click += SubmitBtn_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Javanese Text", 11F, FontStyle.Bold | FontStyle.Italic);
            label3.ForeColor = SystemColors.ButtonFace;
            label3.Location = new Point(101, 112);
            label3.Name = "label3";
            label3.Size = new Size(114, 34);
            label3.TabIndex = 1;
            label3.Text = "Date Of Birth";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Javanese Text", 11F, FontStyle.Bold | FontStyle.Italic);
            label4.ForeColor = SystemColors.ButtonFace;
            label4.Location = new Point(101, 147);
            label4.Name = "label4";
            label4.Size = new Size(68, 34);
            label4.TabIndex = 1;
            label4.Text = "Gender";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Javanese Text", 11F, FontStyle.Bold | FontStyle.Italic);
            label5.ForeColor = SystemColors.ButtonFace;
            label5.Location = new Point(101, 181);
            label5.Name = "label5";
            label5.Size = new Size(123, 34);
            label5.TabIndex = 1;
            label5.Text = "Phone Number";
            // 
            // PhoneTextbox
            // 
            PhoneTextbox.Location = new Point(293, 184);
            PhoneTextbox.Name = "PhoneTextbox";
            PhoneTextbox.Size = new Size(409, 23);
            PhoneTextbox.TabIndex = 0;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Javanese Text", 11F, FontStyle.Bold | FontStyle.Italic);
            label6.ForeColor = SystemColors.ButtonFace;
            label6.Location = new Point(101, 216);
            label6.Name = "label6";
            label6.Size = new Size(120, 34);
            label6.TabIndex = 1;
            label6.Text = "Email Address";
            // 
            // EmailTextbox
            // 
            EmailTextbox.Location = new Point(293, 219);
            EmailTextbox.Name = "EmailTextbox";
            EmailTextbox.Size = new Size(409, 23);
            EmailTextbox.TabIndex = 0;
            EmailTextbox.TextChanged += EmailTextbox_TextChanged;
            EmailTextbox.Leave += EmailTextbox_Leave;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Javanese Text", 11F, FontStyle.Bold | FontStyle.Italic);
            label7.ForeColor = SystemColors.ButtonFace;
            label7.Location = new Point(101, 250);
            label7.Name = "label7";
            label7.Size = new Size(101, 34);
            label7.TabIndex = 1;
            label7.Text = "Department";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Javanese Text", 11F, FontStyle.Bold | FontStyle.Italic);
            label8.ForeColor = SystemColors.ButtonFace;
            label8.Location = new Point(101, 285);
            label8.Name = "label8";
            label8.Size = new Size(77, 34);
            label8.TabIndex = 1;
            label8.Text = "Program";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Javanese Text", 11F, FontStyle.Bold | FontStyle.Italic);
            label9.ForeColor = SystemColors.ButtonFace;
            label9.Location = new Point(101, 318);
            label9.Name = "label9";
            label9.Size = new Size(81, 34);
            label9.TabIndex = 1;
            label9.Text = "Semester";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Javanese Text", 11F, FontStyle.Bold | FontStyle.Italic);
            label10.ForeColor = SystemColors.ButtonFace;
            label10.Location = new Point(101, 351);
            label10.Name = "label10";
            label10.Size = new Size(83, 34);
            label10.TabIndex = 1;
            label10.Text = "Password";
            // 
            // PassTextbox
            // 
            PassTextbox.Location = new Point(293, 354);
            PassTextbox.Name = "PassTextbox";
            PassTextbox.Size = new Size(409, 23);
            PassTextbox.TabIndex = 0;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Javanese Text", 11F, FontStyle.Bold | FontStyle.Italic);
            label11.ForeColor = SystemColors.ButtonFace;
            label11.Location = new Point(97, 383);
            label11.Name = "label11";
            label11.Size = new Size(147, 34);
            label11.TabIndex = 1;
            label11.Text = "Confirm Password";
            // 
            // ConfirmTextbox
            // 
            ConfirmTextbox.Location = new Point(293, 386);
            ConfirmTextbox.Name = "ConfirmTextbox";
            ConfirmTextbox.Size = new Size(409, 23);
            ConfirmTextbox.TabIndex = 0;
            // 
            // DepartTExtbox
            // 
            DepartTExtbox.FormattingEnabled = true;
            DepartTExtbox.Items.AddRange(new object[] { "1. Department of Computing (CS)", "2. Department of Business Administration (BBA)", "3. Department of Electrical Engineering (EE)", "4. Department of Natural Sciences (NS)" });
            DepartTExtbox.Location = new Point(293, 250);
            DepartTExtbox.Name = "DepartTExtbox";
            DepartTExtbox.Size = new Size(409, 23);
            DepartTExtbox.TabIndex = 5;
            // 
            // ProgramTextbox
            // 
            ProgramTextbox.FormattingEnabled = true;
            ProgramTextbox.Items.AddRange(new object[] { "Program 1: BS Computer Science (BSCS)", "Program 2: BS Software Engineering (BSSE)", "Program 3: Bachelor of Business Administration (BBA)", "", "", "Program 4: Master of Business Administration (MBA)", "Program 5: BS Electrical Engineering (BSEE)", "", "", "Program 6: BS Computer Engineering (BSCE)", "Program 7: BS Mathematics (BSM)", "", "", "Program 8: BS Physics (BSP)" });
            ProgramTextbox.Location = new Point(293, 285);
            ProgramTextbox.Name = "ProgramTextbox";
            ProgramTextbox.Size = new Size(409, 23);
            ProgramTextbox.TabIndex = 5;
            // 
            // SemesterTextbox
            // 
            SemesterTextbox.FormattingEnabled = true;
            SemesterTextbox.Location = new Point(293, 317);
            SemesterTextbox.Name = "SemesterTextbox";
            SemesterTextbox.Size = new Size(409, 23);
            SemesterTextbox.TabIndex = 5;
            // 
            // GenderTextbox
            // 
            GenderTextbox.FormattingEnabled = true;
            GenderTextbox.Items.AddRange(new object[] { "Male", "Female" });
            GenderTextbox.Location = new Point(292, 150);
            GenderTextbox.Name = "GenderTextbox";
            GenderTextbox.Size = new Size(409, 23);
            GenderTextbox.TabIndex = 5;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(292, 116);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(412, 23);
            dateTimePicker1.TabIndex = 6;
            // 
            // label
            // 
            label.AutoSize = true;
            label.Font = new Font("Javanese Text", 11F, FontStyle.Bold | FontStyle.Italic);
            label.ForeColor = SystemColors.ButtonFace;
            label.Location = new Point(102, 83);
            label.Name = "label";
            label.Size = new Size(117, 34);
            label.TabIndex = 1;
            label.Text = "Student Name";
            // 
            // NameTextbox
            // 
            NameTextbox.Location = new Point(294, 86);
            NameTextbox.Name = "NameTextbox";
            NameTextbox.Size = new Size(409, 23);
            NameTextbox.TabIndex = 0;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // User_Data
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(834, 511);
            Controls.Add(dateTimePicker1);
            Controls.Add(SemesterTextbox);
            Controls.Add(GenderTextbox);
            Controls.Add(ProgramTextbox);
            Controls.Add(DepartTExtbox);
            Controls.Add(SubmitBtn);
            Controls.Add(ConfirmTextbox);
            Controls.Add(label11);
            Controls.Add(PassTextbox);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(EmailTextbox);
            Controls.Add(label6);
            Controls.Add(NameTextbox);
            Controls.Add(PhoneTextbox);
            Controls.Add(label);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(IdTextbox);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "User_Data";
            Text = "User_Data";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox IdTextbox;
        private Button SubmitBtn;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox PhoneTextbox;
        private Label label6;
        private TextBox EmailTextbox;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private TextBox PassTextbox;
        private Label label11;
        private TextBox ConfirmTextbox;
        private ComboBox DepartTExtbox;
        private ComboBox ProgramTextbox;
        private ComboBox SemesterTextbox;
        private ComboBox GenderTextbox;
        private DateTimePicker dateTimePicker1;
        private Label label;
        private TextBox NameTextbox;
        private ErrorProvider errorProvider1;
    }
}