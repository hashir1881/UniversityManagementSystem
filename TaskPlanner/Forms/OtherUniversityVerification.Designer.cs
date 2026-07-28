namespace StudentPortal.Forms
{
    partial class OtherUniversityVerification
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
            Fetchbtn = new Button();
            EmailTextbox = new TextBox();
            label6 = new Label();
            stdnametextbox = new TextBox();
            label = new Label();
            label1 = new Label();
            label3 = new Label();
            universitydropdowncbm = new ComboBox();
            proceedsignbtn = new Button();
            verificationDataGrid = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)verificationDataGrid).BeginInit();
            SuspendLayout();
            // 
            // Fetchbtn
            // 
            Fetchbtn.BackColor = SystemColors.ActiveCaption;
            Fetchbtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            Fetchbtn.ForeColor = SystemColors.Control;
            Fetchbtn.Location = new Point(607, 176);
            Fetchbtn.Name = "Fetchbtn";
            Fetchbtn.Size = new Size(109, 39);
            Fetchbtn.TabIndex = 25;
            Fetchbtn.Text = "FETCH DATA";
            Fetchbtn.UseVisualStyleBackColor = false;
            Fetchbtn.Click += Fetchbtn_Click;
            // 
            // EmailTextbox
            // 
            EmailTextbox.Location = new Point(254, 135);
            EmailTextbox.Name = "EmailTextbox";
            EmailTextbox.Size = new Size(409, 23);
            EmailTextbox.TabIndex = 13;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Javanese Text", 11F, FontStyle.Bold | FontStyle.Italic);
            label6.ForeColor = SystemColors.ButtonFace;
            label6.Location = new Point(61, 132);
            label6.Name = "label6";
            label6.Size = new Size(120, 34);
            label6.TabIndex = 19;
            label6.Text = "Email Address";
            // 
            // stdnametextbox
            // 
            stdnametextbox.Location = new Point(255, 71);
            stdnametextbox.Name = "stdnametextbox";
            stdnametextbox.Size = new Size(409, 23);
            stdnametextbox.TabIndex = 12;
            // 
            // label
            // 
            label.AutoSize = true;
            label.Font = new Font("Javanese Text", 11F, FontStyle.Bold | FontStyle.Italic);
            label.ForeColor = SystemColors.ButtonFace;
            label.Location = new Point(63, 68);
            label.Name = "label";
            label.Size = new Size(117, 34);
            label.TabIndex = 18;
            label.Text = "Student Name";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(219, 9);
            label1.Name = "label1";
            label1.Size = new Size(382, 39);
            label1.TabIndex = 10;
            label1.Text = "Student Verification Form";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Javanese Text", 11F, FontStyle.Bold | FontStyle.Italic);
            label3.ForeColor = SystemColors.ButtonFace;
            label3.Location = new Point(62, 100);
            label3.Name = "label3";
            label3.Size = new Size(136, 34);
            label3.TabIndex = 18;
            label3.Text = "University Name";
            // 
            // universitydropdowncbm
            // 
            universitydropdowncbm.FormattingEnabled = true;
            universitydropdowncbm.Location = new Point(254, 104);
            universitydropdowncbm.Name = "universitydropdowncbm";
            universitydropdowncbm.Size = new Size(409, 23);
            universitydropdowncbm.TabIndex = 27;
            // 
            // proceedsignbtn
            // 
            proceedsignbtn.BackColor = SystemColors.ActiveCaption;
            proceedsignbtn.ForeColor = SystemColors.ButtonFace;
            proceedsignbtn.Location = new Point(430, 184);
            proceedsignbtn.Name = "proceedsignbtn";
            proceedsignbtn.Size = new Size(171, 31);
            proceedsignbtn.TabIndex = 28;
            proceedsignbtn.Text = "Proceed To SignUp";
            proceedsignbtn.UseVisualStyleBackColor = false;
            proceedsignbtn.Click += proceedsignbtn_Click;
            // 
            // verificationDataGrid
            // 
            verificationDataGrid.BackgroundColor = SystemColors.GradientInactiveCaption;
            verificationDataGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            verificationDataGrid.GridColor = SystemColors.InactiveCaptionText;
            verificationDataGrid.Location = new Point(29, 257);
            verificationDataGrid.Name = "verificationDataGrid";
            verificationDataGrid.Size = new Size(732, 225);
            verificationDataGrid.TabIndex = 29;
            // 
            // OtherUniversityVerification
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(820, 494);
            Controls.Add(verificationDataGrid);
            Controls.Add(universitydropdowncbm);
            Controls.Add(Fetchbtn);
            Controls.Add(EmailTextbox);
            Controls.Add(label6);
            Controls.Add(label3);
            Controls.Add(stdnametextbox);
            Controls.Add(label);
            Controls.Add(label1);
            Controls.Add(proceedsignbtn);
            Name = "OtherUniversityVerification";
            Text = "OtherUniversityVerification";
            Load += OtherUniversityVerification_Load;
            ((System.ComponentModel.ISupportInitialize)verificationDataGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button Fetchbtn;
        private TextBox EmailTextbox;
        private Label label6;
        private TextBox stdnametextbox;
        private Label label;
        private Label label1;
        private Label label3;
        private ComboBox universitydropdowncbm;
        private Button proceedsignbtn;
        private DataGridView verificationDataGrid;
    }
}