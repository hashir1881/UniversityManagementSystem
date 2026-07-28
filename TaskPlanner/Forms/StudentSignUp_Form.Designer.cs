namespace StudentPortal.Forms
{
    partial class StudentSignUp_Form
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
            SubmitBtn = new Button();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            PhoneTextbox = new TextBox();
            label6 = new Label();
            EmailTextbox = new TextBox();
            label8 = new Label();
            label10 = new Label();
            PassTextbox = new TextBox();
            label11 = new Label();
            ConfirmTextbox = new TextBox();
            ProgramTextbox = new ComboBox();
            GenderTextbox = new ComboBox();
            dateTimePicker1 = new DateTimePicker();
            label = new Label();
            NameTextbox = new TextBox();
            errorProvider1 = new ErrorProvider(components);
            passCheck = new CheckBox();
            ConfirmPass = new CheckBox();
            label2 = new Label();
            DepartTextbox = new ComboBox();
            linkLabel1 = new LinkLabel();
            label7 = new Label();
            Note = new Label();
            linkLabel2 = new LinkLabel();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(136, 25);
            label1.Name = "label1";
            label1.Size = new Size(532, 39);
            label1.TabIndex = 0;
            label1.Text = "STUDENT ENROLLMENT FORM";
            // 
            // SubmitBtn
            // 
            SubmitBtn.BackColor = SystemColors.ActiveCaption;
            SubmitBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            SubmitBtn.ForeColor = SystemColors.Control;
            SubmitBtn.Location = new Point(660, 420);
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
            label3.Location = new Point(81, 135);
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
            label4.Location = new Point(81, 170);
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
            label5.Location = new Point(81, 204);
            label5.Name = "label5";
            label5.Size = new Size(123, 34);
            label5.TabIndex = 1;
            label5.Text = "Phone Number";
            // 
            // PhoneTextbox
            // 
            PhoneTextbox.Location = new Point(273, 207);
            PhoneTextbox.Name = "PhoneTextbox";
            PhoneTextbox.Size = new Size(409, 23);
            PhoneTextbox.TabIndex = 0;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Javanese Text", 11F, FontStyle.Bold | FontStyle.Italic);
            label6.ForeColor = SystemColors.ButtonFace;
            label6.Location = new Point(81, 239);
            label6.Name = "label6";
            label6.Size = new Size(120, 34);
            label6.TabIndex = 1;
            label6.Text = "Email Address";
            // 
            // EmailTextbox
            // 
            EmailTextbox.Location = new Point(273, 242);
            EmailTextbox.Name = "EmailTextbox";
            EmailTextbox.Size = new Size(409, 23);
            EmailTextbox.TabIndex = 0;
            EmailTextbox.TextChanged += EmailTextbox_TextChanged;
            EmailTextbox.Leave += EmailTextbox_Leave;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Javanese Text", 11F, FontStyle.Bold | FontStyle.Italic);
            label8.ForeColor = SystemColors.ButtonFace;
            label8.Location = new Point(83, 310);
            label8.Name = "label8";
            label8.Size = new Size(77, 34);
            label8.TabIndex = 1;
            label8.Text = "Program";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Javanese Text", 11F, FontStyle.Bold | FontStyle.Italic);
            label10.ForeColor = SystemColors.ButtonFace;
            label10.Location = new Point(83, 343);
            label10.Name = "label10";
            label10.Size = new Size(83, 34);
            label10.TabIndex = 1;
            label10.Text = "Password";
            // 
            // PassTextbox
            // 
            PassTextbox.Location = new Point(275, 346);
            PassTextbox.Name = "PassTextbox";
            PassTextbox.Size = new Size(409, 23);
            PassTextbox.TabIndex = 0;
            PassTextbox.UseSystemPasswordChar = true;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Javanese Text", 11F, FontStyle.Bold | FontStyle.Italic);
            label11.ForeColor = SystemColors.ButtonFace;
            label11.Location = new Point(79, 375);
            label11.Name = "label11";
            label11.Size = new Size(147, 34);
            label11.TabIndex = 1;
            label11.Text = "Confirm Password";
            // 
            // ConfirmTextbox
            // 
            ConfirmTextbox.Location = new Point(275, 378);
            ConfirmTextbox.Name = "ConfirmTextbox";
            ConfirmTextbox.Size = new Size(409, 23);
            ConfirmTextbox.TabIndex = 0;
            ConfirmTextbox.UseSystemPasswordChar = true;
            // 
            // ProgramTextbox
            // 
            ProgramTextbox.FormattingEnabled = true;
            ProgramTextbox.Location = new Point(274, 311);
            ProgramTextbox.Name = "ProgramTextbox";
            ProgramTextbox.Size = new Size(409, 23);
            ProgramTextbox.TabIndex = 5;
            // 
            // GenderTextbox
            // 
            GenderTextbox.FormattingEnabled = true;
            GenderTextbox.Items.AddRange(new object[] { "Male", "Female" });
            GenderTextbox.Location = new Point(272, 173);
            GenderTextbox.Name = "GenderTextbox";
            GenderTextbox.Size = new Size(409, 23);
            GenderTextbox.TabIndex = 5;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(272, 139);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(412, 23);
            dateTimePicker1.TabIndex = 6;
            // 
            // label
            // 
            label.AutoSize = true;
            label.Font = new Font("Javanese Text", 11F, FontStyle.Bold | FontStyle.Italic);
            label.ForeColor = SystemColors.ButtonFace;
            label.Location = new Point(82, 106);
            label.Name = "label";
            label.Size = new Size(117, 34);
            label.TabIndex = 1;
            label.Text = "Student Name";
            // 
            // NameTextbox
            // 
            NameTextbox.Location = new Point(274, 109);
            NameTextbox.Name = "NameTextbox";
            NameTextbox.Size = new Size(409, 23);
            NameTextbox.TabIndex = 0;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // passCheck
            // 
            passCheck.AutoSize = true;
            passCheck.Location = new Point(696, 349);
            passCheck.Name = "passCheck";
            passCheck.Size = new Size(15, 14);
            passCheck.TabIndex = 7;
            passCheck.UseVisualStyleBackColor = true;
            passCheck.CheckedChanged += passCheck_CheckedChanged;
            // 
            // ConfirmPass
            // 
            ConfirmPass.AutoSize = true;
            ConfirmPass.FlatAppearance.CheckedBackColor = Color.FromArgb(224, 224, 224);
            ConfirmPass.Location = new Point(695, 382);
            ConfirmPass.Name = "ConfirmPass";
            ConfirmPass.Size = new Size(15, 14);
            ConfirmPass.TabIndex = 7;
            ConfirmPass.UseVisualStyleBackColor = true;
            ConfirmPass.CheckedChanged += ConfirmPass_CheckedChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Javanese Text", 11F, FontStyle.Bold | FontStyle.Italic);
            label2.ForeColor = SystemColors.ButtonFace;
            label2.Location = new Point(81, 277);
            label2.Name = "label2";
            label2.Size = new Size(101, 34);
            label2.TabIndex = 1;
            label2.Text = "Department";
            // 
            // DepartTextbox
            // 
            DepartTextbox.FormattingEnabled = true;
            DepartTextbox.Location = new Point(272, 278);
            DepartTextbox.Name = "DepartTextbox";
            DepartTextbox.Size = new Size(409, 23);
            DepartTextbox.TabIndex = 5;
            DepartTextbox.SelectedIndexChanged += DepartTextbox_SelectedIndexChanged;
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.LinkColor = Color.DarkBlue;
            linkLabel1.Location = new Point(743, 77);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(61, 15);
            linkLabel1.TabIndex = 8;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Click Here";
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(615, 78);
            label7.Name = "label7";
            label7.Size = new Size(129, 15);
            label7.TabIndex = 9;
            label7.Text = "Already have Account :";
            // 
            // Note
            // 
            Note.AutoSize = true;
            Note.Font = new Font("Segoe UI", 11F);
            Note.Location = new Point(98, 428);
            Note.Name = "Note";
            Note.Size = new Size(414, 20);
            Note.TabIndex = 9;
            Note.Text = "Note : If you already a student from another University kindly ";
            // 
            // linkLabel2
            // 
            linkLabel2.AutoSize = true;
            linkLabel2.LinkColor = Color.Navy;
            linkLabel2.Location = new Point(504, 431);
            linkLabel2.Name = "linkLabel2";
            linkLabel2.Size = new Size(61, 15);
            linkLabel2.TabIndex = 10;
            linkLabel2.TabStop = true;
            linkLabel2.Text = "Click Here";
            linkLabel2.LinkClicked += linkLabel2_LinkClicked;
            // 
            // StudentSignUp_Form
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(834, 511);
            Controls.Add(linkLabel2);
            Controls.Add(Note);
            Controls.Add(label7);
            Controls.Add(linkLabel1);
            Controls.Add(ConfirmPass);
            Controls.Add(passCheck);
            Controls.Add(dateTimePicker1);
            Controls.Add(GenderTextbox);
            Controls.Add(DepartTextbox);
            Controls.Add(ProgramTextbox);
            Controls.Add(SubmitBtn);
            Controls.Add(ConfirmTextbox);
            Controls.Add(label11);
            Controls.Add(PassTextbox);
            Controls.Add(label2);
            Controls.Add(label10);
            Controls.Add(label8);
            Controls.Add(EmailTextbox);
            Controls.Add(label6);
            Controls.Add(NameTextbox);
            Controls.Add(PhoneTextbox);
            Controls.Add(label);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label1);
            Name = "StudentSignUp_Form";
            Text = "User_Data";
            Load += StudentSignUp_Form_Load;
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button SubmitBtn;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox PhoneTextbox;
        private Label label6;
        private TextBox EmailTextbox;
        private Label label8;
        private Label label10;
        private TextBox PassTextbox;
        private Label label11;
        private TextBox ConfirmTextbox;
        private ComboBox ProgramTextbox;
        private ComboBox GenderTextbox;
        private DateTimePicker dateTimePicker1;
        private Label label;
        private TextBox NameTextbox;
        private ErrorProvider errorProvider1;
        private CheckBox ConfirmPass;
        private CheckBox passCheck;
        private ComboBox DepartTextbox;
        private Label label2;
        private LinkLabel linkLabel1;
        private Label label7;
        private Label Note;
        private LinkLabel linkLabel2;
    }
}