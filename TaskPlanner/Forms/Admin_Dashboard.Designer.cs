namespace StudentPortal.Forms
{
    partial class Admin_Dashboard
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
            label1 = new Label();
            panelRight = new Panel();
            button4 = new Button();
            CrudBtn = new Button();
            StudentBtn = new Button();
            panelLeft = new Panel();
            panelRight.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 16F, FontStyle.Bold | FontStyle.Italic);
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(828, 0);
            label1.Name = "label1";
            label1.Size = new Size(231, 25);
            label1.TabIndex = 0;
            label1.Text = "ADMIN DASHBOARD";
            // 
            // panelRight
            // 
            panelRight.BackColor = SystemColors.GradientActiveCaption;
            panelRight.Controls.Add(button4);
            panelRight.Controls.Add(CrudBtn);
            panelRight.Controls.Add(StudentBtn);
            panelRight.Location = new Point(4, 28);
            panelRight.Name = "panelRight";
            panelRight.Size = new Size(142, 549);
            panelRight.TabIndex = 3;
            // 
            // button4
            // 
            button4.Location = new Point(12, 508);
            button4.Name = "button4";
            button4.Size = new Size(84, 23);
            button4.TabIndex = 1;
            button4.Text = "LOGOUT";
            button4.UseVisualStyleBackColor = true;
            // 
            // CrudBtn
            // 
            CrudBtn.Location = new Point(15, 234);
            CrudBtn.Name = "CrudBtn";
            CrudBtn.Size = new Size(105, 56);
            CrudBtn.TabIndex = 1;
            CrudBtn.Text = "Manage University Records";
            CrudBtn.UseVisualStyleBackColor = true;
            CrudBtn.Click += CrudBtn_Click;
            // 
            // StudentBtn
            // 
            StudentBtn.Location = new Point(14, 173);
            StudentBtn.Name = "StudentBtn";
            StudentBtn.Size = new Size(108, 46);
            StudentBtn.TabIndex = 1;
            StudentBtn.Text = "Manage Student Records";
            StudentBtn.UseVisualStyleBackColor = true;
            StudentBtn.Click += StudentBtn_Click;
            // 
            // panelLeft
            // 
            panelLeft.Location = new Point(152, 28);
            panelLeft.Name = "panelLeft";
            panelLeft.Size = new Size(1616, 612);
            panelLeft.TabIndex = 13;
            panelLeft.Paint += panelLeft_Paint;
            // 
            // Admin_Dashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1804, 612);
            Controls.Add(panelLeft);
            Controls.Add(panelRight);
            Controls.Add(label1);
            Name = "Admin_Dashboard";
            Text = "Admin_Dashboard";
            Load += Admin_Dashboard_Load;
            panelRight.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Panel panelRight;
        private Button button4;
        private Button StudentBtn;
        private Button CrudBtn;
        public Panel panelLeft;
    }
}