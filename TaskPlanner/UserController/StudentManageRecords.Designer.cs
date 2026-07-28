namespace StudentPortal.UserController
{
    partial class StudentManageRecords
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            SearchTextbox = new TextBox();
            label2 = new Label();
            Deletebtn = new Button();
            updatebtn = new Button();
            StudentDataGrid = new DataGridView();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            FormNumTextbox = new TextBox();
            AdmissionTextbox = new TextBox();
            EmailTextbox = new TextBox();
            PhoneTextbox = new TextBox();
            StudentTextbox = new TextBox();
            DepartmentCbm = new ComboBox();
            ProgramCbm = new ComboBox();
            SemesterCbm = new ComboBox();
            StatusCbm = new ComboBox();
            label12 = new Label();
            GenderCbm = new ComboBox();
            button1 = new Button();
            iblTotal = new Label();
            iblActive = new Label();
            iblInActive = new Label();
            iblGraduated = new Label();
            iblSuspended = new Label();
            ClearBtn = new Button();
            filtercbm = new ComboBox();
            label13 = new Label();
            ((System.ComponentModel.ISupportInitialize)StudentDataGrid).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 16F, FontStyle.Bold | FontStyle.Italic);
            label1.Location = new Point(677, 0);
            label1.Name = "label1";
            label1.Size = new Size(314, 25);
            label1.TabIndex = 1;
            label1.Text = "STUDENT MANAGE RECORD";
            // 
            // SearchTextbox
            // 
            SearchTextbox.Location = new Point(458, 320);
            SearchTextbox.Name = "SearchTextbox";
            SearchTextbox.Size = new Size(416, 23);
            SearchTextbox.TabIndex = 2;
            SearchTextbox.TextChanged += SearchTextbox_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 9F);
            label2.Location = new Point(395, 324);
            label2.Name = "label2";
            label2.Size = new Size(54, 15);
            label2.TabIndex = 3;
            label2.Text = "SEARCH";
            // 
            // Deletebtn
            // 
            Deletebtn.Location = new Point(800, 273);
            Deletebtn.Name = "Deletebtn";
            Deletebtn.Size = new Size(74, 23);
            Deletebtn.TabIndex = 4;
            Deletebtn.Text = "Delete";
            Deletebtn.UseVisualStyleBackColor = true;
            Deletebtn.Click += Deletebtn_Click;
            // 
            // updatebtn
            // 
            updatebtn.Location = new Point(719, 273);
            updatebtn.Name = "updatebtn";
            updatebtn.Size = new Size(75, 23);
            updatebtn.TabIndex = 5;
            updatebtn.Text = "Update";
            updatebtn.UseVisualStyleBackColor = true;
            updatebtn.Click += updatebtn_Click;
            // 
            // StudentDataGrid
            // 
            StudentDataGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            StudentDataGrid.Location = new Point(111, 350);
            StudentDataGrid.Name = "StudentDataGrid";
            StudentDataGrid.Size = new Size(1479, 182);
            StudentDataGrid.TabIndex = 7;
            StudentDataGrid.CellDoubleClick += StudentDataGrid_CellDoubleClick;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 9F);
            label3.Location = new Point(47, 150);
            label3.Name = "label3";
            label3.Size = new Size(99, 15);
            label3.TabIndex = 3;
            label3.Text = "FORM NUMBER";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 9F);
            label4.Location = new Point(47, 121);
            label4.Name = "label4";
            label4.Size = new Size(103, 15);
            label4.TabIndex = 3;
            label4.Text = "STUDENT NAME";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 9F);
            label5.Location = new Point(407, 181);
            label5.Name = "label5";
            label5.Size = new Size(102, 15);
            label5.TabIndex = 3;
            label5.Text = "EMAIL ADDRESS";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 9F);
            label6.Location = new Point(407, 214);
            label6.Name = "label6";
            label6.Size = new Size(104, 15);
            label6.TabIndex = 3;
            label6.Text = "PHONE NUMBER";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 9F);
            label7.Location = new Point(43, 210);
            label7.Name = "label7";
            label7.Size = new Size(129, 15);
            label7.TabIndex = 3;
            label7.Text = "DEPARTMENT NAME";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Times New Roman", 9F);
            label8.Location = new Point(407, 119);
            label8.Name = "label8";
            label8.Size = new Size(112, 15);
            label8.TabIndex = 3;
            label8.Text = "PROGRAM NAME ";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Times New Roman", 9F);
            label9.Location = new Point(42, 242);
            label9.Name = "label9";
            label9.Size = new Size(128, 15);
            label9.TabIndex = 3;
            label9.Text = "CURRENT SEMESTER";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Times New Roman", 9F);
            label10.Location = new Point(406, 247);
            label10.Name = "label10";
            label10.Size = new Size(113, 15);
            label10.TabIndex = 3;
            label10.Text = "STUDENT STATUS ";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Times New Roman", 9F);
            label11.Location = new Point(46, 178);
            label11.Name = "label11";
            label11.Size = new Size(110, 15);
            label11.TabIndex = 3;
            label11.Text = "ADMISSION DATE";
            // 
            // FormNumTextbox
            // 
            FormNumTextbox.Location = new Point(178, 142);
            FormNumTextbox.Name = "FormNumTextbox";
            FormNumTextbox.Size = new Size(198, 23);
            FormNumTextbox.TabIndex = 2;
            // 
            // AdmissionTextbox
            // 
            AdmissionTextbox.Location = new Point(178, 175);
            AdmissionTextbox.Name = "AdmissionTextbox";
            AdmissionTextbox.Size = new Size(198, 23);
            AdmissionTextbox.TabIndex = 2;
            // 
            // EmailTextbox
            // 
            EmailTextbox.Location = new Point(542, 176);
            EmailTextbox.Name = "EmailTextbox";
            EmailTextbox.Size = new Size(197, 23);
            EmailTextbox.TabIndex = 2;
            // 
            // PhoneTextbox
            // 
            PhoneTextbox.Location = new Point(543, 209);
            PhoneTextbox.Name = "PhoneTextbox";
            PhoneTextbox.Size = new Size(197, 23);
            PhoneTextbox.TabIndex = 2;
            // 
            // StudentTextbox
            // 
            StudentTextbox.Location = new Point(178, 113);
            StudentTextbox.Name = "StudentTextbox";
            StudentTextbox.Size = new Size(198, 23);
            StudentTextbox.TabIndex = 2;
            // 
            // DepartmentCbm
            // 
            DepartmentCbm.FormattingEnabled = true;
            DepartmentCbm.Location = new Point(178, 210);
            DepartmentCbm.Name = "DepartmentCbm";
            DepartmentCbm.Size = new Size(198, 23);
            DepartmentCbm.TabIndex = 8;
            DepartmentCbm.SelectedIndexChanged += DepartmentCbm_SelectedIndexChanged;
            DepartmentCbm.TextChanged += DepartmentCbm_TextChanged;
            // 
            // ProgramCbm
            // 
            ProgramCbm.FormattingEnabled = true;
            ProgramCbm.Location = new Point(539, 115);
            ProgramCbm.Name = "ProgramCbm";
            ProgramCbm.Size = new Size(198, 23);
            ProgramCbm.TabIndex = 8;
            // 
            // SemesterCbm
            // 
            SemesterCbm.FormattingEnabled = true;
            SemesterCbm.Location = new Point(179, 239);
            SemesterCbm.Name = "SemesterCbm";
            SemesterCbm.Size = new Size(198, 23);
            SemesterCbm.TabIndex = 8;
            // 
            // StatusCbm
            // 
            StatusCbm.FormattingEnabled = true;
            StatusCbm.Location = new Point(543, 239);
            StatusCbm.Name = "StatusCbm";
            StatusCbm.Size = new Size(198, 23);
            StatusCbm.TabIndex = 8;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Times New Roman", 9F);
            label12.Location = new Point(407, 147);
            label12.Name = "label12";
            label12.Size = new Size(56, 15);
            label12.TabIndex = 3;
            label12.Text = "GENDER";
            // 
            // GenderCbm
            // 
            GenderCbm.FormattingEnabled = true;
            GenderCbm.Location = new Point(539, 144);
            GenderCbm.Name = "GenderCbm";
            GenderCbm.Size = new Size(197, 23);
            GenderCbm.TabIndex = 8;
            GenderCbm.SelectedIndexChanged += GenderCbm_SelectedIndexChanged;
            // 
            // button1
            // 
            button1.Location = new Point(1118, 318);
            button1.Name = "button1";
            button1.Size = new Size(123, 26);
            button1.TabIndex = 6;
            button1.Text = "GENERATE ID CARD";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // iblTotal
            // 
            iblTotal.AutoSize = true;
            iblTotal.Font = new Font("Times New Roman", 12F);
            iblTotal.Location = new Point(64, 64);
            iblTotal.Name = "iblTotal";
            iblTotal.Size = new Size(96, 19);
            iblTotal.TabIndex = 9;
            iblTotal.Text = "Total Student :";
            // 
            // iblActive
            // 
            iblActive.AutoSize = true;
            iblActive.Font = new Font("Times New Roman", 12F);
            iblActive.Location = new Point(267, 64);
            iblActive.Name = "iblActive";
            iblActive.Size = new Size(105, 19);
            iblActive.TabIndex = 9;
            iblActive.Text = "Active Student :";
            // 
            // iblInActive
            // 
            iblInActive.AutoSize = true;
            iblInActive.Font = new Font("Times New Roman", 12F);
            iblInActive.Location = new Point(477, 64);
            iblInActive.Name = "iblInActive";
            iblInActive.Size = new Size(120, 19);
            iblInActive.TabIndex = 9;
            iblInActive.Text = "In Active Student :";
            // 
            // iblGraduated
            // 
            iblGraduated.AutoSize = true;
            iblGraduated.Font = new Font("Times New Roman", 12F);
            iblGraduated.Location = new Point(680, 64);
            iblGraduated.Name = "iblGraduated";
            iblGraduated.Size = new Size(130, 19);
            iblGraduated.TabIndex = 9;
            iblGraduated.Text = "Graduated Student :";
            // 
            // iblSuspended
            // 
            iblSuspended.AutoSize = true;
            iblSuspended.Font = new Font("Times New Roman", 12F);
            iblSuspended.Location = new Point(888, 64);
            iblSuspended.Name = "iblSuspended";
            iblSuspended.Size = new Size(133, 19);
            iblSuspended.TabIndex = 9;
            iblSuspended.Text = "Suspended Student :";
            // 
            // ClearBtn
            // 
            ClearBtn.Location = new Point(638, 273);
            ClearBtn.Name = "ClearBtn";
            ClearBtn.Size = new Size(75, 23);
            ClearBtn.TabIndex = 10;
            ClearBtn.Text = "Clear";
            ClearBtn.UseVisualStyleBackColor = true;
            ClearBtn.Click += ClearBtn_Click;
            // 
            // filtercbm
            // 
            filtercbm.FormattingEnabled = true;
            filtercbm.Location = new Point(965, 321);
            filtercbm.Name = "filtercbm";
            filtercbm.Size = new Size(121, 23);
            filtercbm.TabIndex = 11;
            filtercbm.SelectedIndexChanged += filtercbm_SelectedIndexChanged;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Times New Roman", 9F);
            label13.Location = new Point(896, 325);
            label13.Name = "label13";
            label13.Size = new Size(51, 15);
            label13.TabIndex = 3;
            label13.Text = "Filter By";
            // 
            // StudentManageRecords
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientActiveCaption;
            Controls.Add(filtercbm);
            Controls.Add(ClearBtn);
            Controls.Add(iblSuspended);
            Controls.Add(iblInActive);
            Controls.Add(iblGraduated);
            Controls.Add(iblActive);
            Controls.Add(iblTotal);
            Controls.Add(StatusCbm);
            Controls.Add(SemesterCbm);
            Controls.Add(ProgramCbm);
            Controls.Add(GenderCbm);
            Controls.Add(DepartmentCbm);
            Controls.Add(StudentDataGrid);
            Controls.Add(Deletebtn);
            Controls.Add(updatebtn);
            Controls.Add(button1);
            Controls.Add(label11);
            Controls.Add(label13);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label12);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(StudentTextbox);
            Controls.Add(PhoneTextbox);
            Controls.Add(EmailTextbox);
            Controls.Add(AdmissionTextbox);
            Controls.Add(FormNumTextbox);
            Controls.Add(SearchTextbox);
            Controls.Add(label1);
            Name = "StudentManageRecords";
            Size = new Size(1618, 554);
            Load += StudentManageRecords_Load;
            ((System.ComponentModel.ISupportInitialize)StudentDataGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private TextBox SearchTextbox;
        private Label label2;
        private Button Deletebtn;
        private Button updatebtn;
        private DataGridView StudentDataGrid;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private TextBox FormNumTextbox;
        private TextBox AdmissionTextbox;
        private TextBox EmailTextbox;
        private TextBox PhoneTextbox;
        private TextBox StudentTextbox;
        private ComboBox DepartmentCbm;
        private ComboBox ProgramCbm;
        private ComboBox SemesterCbm;
        private ComboBox StatusCbm;
        private Label label12;
        private ComboBox GenderCbm;
        private Button button1;
        private Label iblTotal;
        private Label iblActive;
        private Label iblInActive;
        private Label iblGraduated;
        private Label iblSuspended;
        private Button ClearBtn;
        private ComboBox filtercbm;
        private Label label13;
    }
}
