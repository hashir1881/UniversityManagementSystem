namespace StudentPortal.UserController
{
    partial class RegistrationCourses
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
            flpCourses = new FlowLayoutPanel();
            label1 = new Label();
            AvailableCoursesdgv = new DataGridView();
            label3 = new Label();
            SelectedCoursesdgv = new DataGridView();
            Countlabel = new Label();
            dropbtn = new Button();
            semesterlbl = new Label();
            label2 = new Label();
            Registerbtn = new Button();
            flpCourses.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)AvailableCoursesdgv).BeginInit();
            ((System.ComponentModel.ISupportInitialize)SelectedCoursesdgv).BeginInit();
            SuspendLayout();
            // 
            // flpCourses
            // 
            flpCourses.Controls.Add(label1);
            flpCourses.Controls.Add(AvailableCoursesdgv);
            flpCourses.Controls.Add(label3);
            flpCourses.Controls.Add(SelectedCoursesdgv);
            flpCourses.Location = new Point(28, 102);
            flpCourses.Name = "flpCourses";
            flpCourses.Size = new Size(1361, 361);
            flpCourses.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(3, 0);
            label1.Name = "label1";
            label1.Size = new Size(106, 15);
            label1.TabIndex = 0;
            label1.Text = "Available Courses :";
            // 
            // AvailableCoursesdgv
            // 
            AvailableCoursesdgv.BackgroundColor = Color.RosyBrown;
            AvailableCoursesdgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            AvailableCoursesdgv.Location = new Point(115, 3);
            AvailableCoursesdgv.Name = "AvailableCoursesdgv";
            AvailableCoursesdgv.Size = new Size(568, 341);
            AvailableCoursesdgv.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = SystemColors.ButtonFace;
            label3.Location = new Point(689, 0);
            label3.Name = "label3";
            label3.Size = new Size(102, 15);
            label3.TabIndex = 0;
            label3.Text = "Selected Courses :";
            // 
            // SelectedCoursesdgv
            // 
            SelectedCoursesdgv.BackgroundColor = Color.RosyBrown;
            SelectedCoursesdgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            SelectedCoursesdgv.Location = new Point(797, 3);
            SelectedCoursesdgv.Name = "SelectedCoursesdgv";
            SelectedCoursesdgv.Size = new Size(554, 173);
            SelectedCoursesdgv.TabIndex = 1;
            // 
            // Countlabel
            // 
            Countlabel.AutoSize = true;
            Countlabel.ForeColor = SystemColors.ButtonFace;
            Countlabel.Location = new Point(28, 65);
            Countlabel.Name = "Countlabel";
            Countlabel.Size = new Size(138, 15);
            Countlabel.TabIndex = 0;
            Countlabel.Text = "Selected Courses Count :";
            // 
            // dropbtn
            // 
            dropbtn.Location = new Point(925, 76);
            dropbtn.Name = "dropbtn";
            dropbtn.Size = new Size(110, 23);
            dropbtn.TabIndex = 1;
            dropbtn.Text = "Drop Course";
            dropbtn.UseVisualStyleBackColor = true;
            dropbtn.Click += dropbtn_Click;
            // 
            // semesterlbl
            // 
            semesterlbl.AutoSize = true;
            semesterlbl.Font = new Font("Segoe UI", 12F);
            semesterlbl.ForeColor = SystemColors.ButtonFace;
            semesterlbl.Location = new Point(98, 17);
            semesterlbl.Name = "semesterlbl";
            semesterlbl.Size = new Size(91, 21);
            semesterlbl.TabIndex = 0;
            semesterlbl.Text = "SEMESTER :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.ForeColor = SystemColors.ButtonFace;
            label2.Location = new Point(412, 17);
            label2.Name = "label2";
            label2.Size = new Size(117, 21);
            label2.TabIndex = 0;
            label2.Text = "DEPARTMENT  :";
            // 
            // Registerbtn
            // 
            Registerbtn.Location = new Point(459, 73);
            Registerbtn.Name = "Registerbtn";
            Registerbtn.Size = new Size(110, 23);
            Registerbtn.TabIndex = 1;
            Registerbtn.Text = "Register Course";
            Registerbtn.UseVisualStyleBackColor = true;
            Registerbtn.Click += Registerbtn_Click;
            // 
            // RegistrationCourses
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.RosyBrown;
            Controls.Add(Registerbtn);
            Controls.Add(dropbtn);
            Controls.Add(label2);
            Controls.Add(semesterlbl);
            Controls.Add(Countlabel);
            Controls.Add(flpCourses);
            Name = "RegistrationCourses";
            Size = new Size(1413, 504);
            Load += RegistrationCourses_Load;
            flpCourses.ResumeLayout(false);
            flpCourses.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)AvailableCoursesdgv).EndInit();
            ((System.ComponentModel.ISupportInitialize)SelectedCoursesdgv).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel flpCourses;
        private Label Countlabel;
        private Button dropbtn;
        private Label label1;
        private DataGridView AvailableCoursesdgv;
        private Label label3;
        private DataGridView SelectedCoursesdgv;
        private Label semesterlbl;
        private Label label2;
        private Button Registerbtn;
    }
}
