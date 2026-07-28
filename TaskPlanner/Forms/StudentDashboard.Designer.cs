namespace StudentPortal.Forms
{
    partial class StudentDashboard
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
            leftpanel = new Panel();
            RegisteredCoursesbtn = new Button();
            RegisteredforCoursesbtn = new Button();
            PanelLeft = new Panel();
            leftpanel.SuspendLayout();
            SuspendLayout();
            // 
            // leftpanel
            // 
            leftpanel.BackColor = Color.RosyBrown;
            leftpanel.Controls.Add(RegisteredCoursesbtn);
            leftpanel.Controls.Add(RegisteredforCoursesbtn);
            leftpanel.Location = new Point(12, 12);
            leftpanel.Name = "leftpanel";
            leftpanel.Size = new Size(200, 480);
            leftpanel.TabIndex = 0;
            // 
            // RegisteredCoursesbtn
            // 
            RegisteredCoursesbtn.BackColor = Color.MistyRose;
            RegisteredCoursesbtn.Font = new Font("Times New Roman", 12F, FontStyle.Bold | FontStyle.Italic);
            RegisteredCoursesbtn.Location = new Point(28, 197);
            RegisteredCoursesbtn.Name = "RegisteredCoursesbtn";
            RegisteredCoursesbtn.Size = new Size(136, 51);
            RegisteredCoursesbtn.TabIndex = 0;
            RegisteredCoursesbtn.Text = "Registered Courses";
            RegisteredCoursesbtn.UseVisualStyleBackColor = false;
            // 
            // RegisteredforCoursesbtn
            // 
            RegisteredforCoursesbtn.BackColor = Color.MistyRose;
            RegisteredforCoursesbtn.Font = new Font("Times New Roman", 12F, FontStyle.Bold | FontStyle.Italic);
            RegisteredforCoursesbtn.Location = new Point(28, 127);
            RegisteredforCoursesbtn.Name = "RegisteredforCoursesbtn";
            RegisteredforCoursesbtn.Size = new Size(136, 47);
            RegisteredforCoursesbtn.TabIndex = 0;
            RegisteredforCoursesbtn.Text = "Courses for Registration";
            RegisteredforCoursesbtn.UseVisualStyleBackColor = false;
            RegisteredforCoursesbtn.Click += RegisteredforCoursesbtn_Click;
            // 
            // PanelLeft
            // 
            PanelLeft.BackColor = Color.RosyBrown;
            PanelLeft.Location = new Point(218, 12);
            PanelLeft.Name = "PanelLeft";
            PanelLeft.Size = new Size(1499, 480);
            PanelLeft.TabIndex = 0;
            // 
            // StudentDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1729, 504);
            Controls.Add(PanelLeft);
            Controls.Add(leftpanel);
            Name = "StudentDashboard";
            Text = "StudentDashboard";
            leftpanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel leftpanel;
        private Button RegisteredforCoursesbtn;
        private Panel PanelLeft;
        private Button RegisteredCoursesbtn;
    }
}