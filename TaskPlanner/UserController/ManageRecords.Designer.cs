namespace StudentPortal.UserController
{
    partial class ManageUniversityRecords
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ManageUniversityRecords));
            label1 = new Label();
            label8 = new Label();
            label9 = new Label();
            Addbtn = new Button();
            updatebtn = new Button();
            Deletebtn = new Button();
            dataGridView = new DataGridView();
            programTextbox = new TextBox();
            Deptcbm = new ComboBox();
            Searchcbm = new ComboBox();
            label2 = new Label();
            TextSearch = new TextBox();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.GradientActiveCaption;
            label1.Font = new Font("Times New Roman", 16F, FontStyle.Bold | FontStyle.Italic);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(572, 25);
            label1.Name = "label1";
            label1.Size = new Size(356, 25);
            label1.TabIndex = 0;
            label1.Text = "MANAGE UNIVERSITY RECORDS";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = SystemColors.GradientActiveCaption;
            label8.Font = new Font("Times New Roman", 11F, FontStyle.Bold | FontStyle.Italic);
            label8.ForeColor = SystemColors.ControlText;
            label8.Location = new Point(382, 123);
            label8.Name = "label8";
            label8.Size = new Size(87, 18);
            label8.TabIndex = 0;
            label8.Text = "Department ";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = SystemColors.GradientActiveCaption;
            label9.Font = new Font("Times New Roman", 11F, FontStyle.Bold | FontStyle.Italic);
            label9.ForeColor = SystemColors.ControlText;
            label9.Location = new Point(382, 77);
            label9.Name = "label9";
            label9.Size = new Size(64, 18);
            label9.TabIndex = 0;
            label9.Text = "Program";
            // 
            // Addbtn
            // 
            Addbtn.Location = new Point(869, 72);
            Addbtn.Name = "Addbtn";
            Addbtn.Size = new Size(155, 23);
            Addbtn.TabIndex = 2;
            Addbtn.Text = "Add";
            Addbtn.UseVisualStyleBackColor = true;
            Addbtn.Click += Addbtn_Click;
            // 
            // updatebtn
            // 
            updatebtn.Location = new Point(869, 134);
            updatebtn.Name = "updatebtn";
            updatebtn.Size = new Size(155, 23);
            updatebtn.TabIndex = 2;
            updatebtn.Text = "Update";
            updatebtn.UseVisualStyleBackColor = true;
            updatebtn.Click += updatebtn_Click;
            // 
            // Deletebtn
            // 
            Deletebtn.Location = new Point(869, 105);
            Deletebtn.Name = "Deletebtn";
            Deletebtn.Size = new Size(155, 23);
            Deletebtn.TabIndex = 2;
            Deletebtn.Text = "Delete";
            Deletebtn.UseVisualStyleBackColor = true;
            Deletebtn.Click += Deletebtn_Click;
            // 
            // dataGridView
            // 
            dataGridViewCellStyle1.ForeColor = SystemColors.ControlLight;
            dataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView.BackgroundColor = Color.Snow;
            dataGridView.BorderStyle = BorderStyle.Fixed3D;
            dataGridView.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.ActiveCaption;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.RosyBrown;
            dataGridViewCellStyle2.SelectionForeColor = Color.Gainsboro;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.GradientActiveCaption;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.ButtonFace;
            dataGridViewCellStyle3.SelectionBackColor = Color.RosyBrown;
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dataGridView.DefaultCellStyle = dataGridViewCellStyle3;
            dataGridView.Location = new Point(589, 211);
            dataGridView.Name = "dataGridView";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.ButtonShadow;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = SystemColors.InactiveCaption;
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.ControlLight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.GrayText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dataGridView.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dataGridViewCellStyle5.BackColor = SystemColors.ActiveCaption;
            dataGridViewCellStyle5.Font = new Font("MS Reference Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle5.ForeColor = SystemColors.ButtonFace;
            dataGridViewCellStyle5.SelectionBackColor = Color.RosyBrown;
            dataGridView.RowsDefaultCellStyle = dataGridViewCellStyle5;
            dataGridView.Size = new Size(355, 342);
            dataGridView.TabIndex = 3;
            dataGridView.CellDoubleClick += dataGridView_CellDoubleClick;
            // 
            // programTextbox
            // 
            programTextbox.Location = new Point(511, 77);
            programTextbox.Name = "programTextbox";
            programTextbox.Size = new Size(301, 23);
            programTextbox.TabIndex = 4;
            // 
            // Deptcbm
            // 
            Deptcbm.FormattingEnabled = true;
            Deptcbm.Location = new Point(511, 123);
            Deptcbm.Name = "Deptcbm";
            Deptcbm.Size = new Size(301, 23);
            Deptcbm.TabIndex = 1;
            // 
            // Searchcbm
            // 
            Searchcbm.FormattingEnabled = true;
            Searchcbm.Items.AddRange(new object[] { "Search by Department ", "Search by Program" });
            Searchcbm.Location = new Point(511, 182);
            Searchcbm.Name = "Searchcbm";
            Searchcbm.Size = new Size(169, 23);
            Searchcbm.TabIndex = 1;
            Searchcbm.SelectedIndexChanged += Searchcbm_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.GradientActiveCaption;
            label2.Font = new Font("Times New Roman", 11F, FontStyle.Bold | FontStyle.Italic);
            label2.ForeColor = SystemColors.ControlText;
            label2.Location = new Point(384, 182);
            label2.Name = "label2";
            label2.Size = new Size(52, 18);
            label2.TabIndex = 0;
            label2.Text = "Search";
            // 
            // TextSearch
            // 
            TextSearch.Location = new Point(686, 182);
            TextSearch.Name = "TextSearch";
            TextSearch.Size = new Size(338, 23);
            TextSearch.TabIndex = 4;
            TextSearch.TextChanged += TextSearch_TextChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.Location = new Point(24, 72);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(333, 391);
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // ManageUniversityRecords
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientActiveCaption;
            Controls.Add(pictureBox1);
            Controls.Add(TextSearch);
            Controls.Add(programTextbox);
            Controls.Add(dataGridView);
            Controls.Add(Deletebtn);
            Controls.Add(updatebtn);
            Controls.Add(Addbtn);
            Controls.Add(Searchcbm);
            Controls.Add(Deptcbm);
            Controls.Add(label9);
            Controls.Add(label2);
            Controls.Add(label8);
            Controls.Add(label1);
            Name = "ManageUniversityRecords";
            Size = new Size(1066, 556);
            Load += ManageUniversityRecords_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label8;
        private Label label9;
        private Button Addbtn;
        private Button updatebtn;
        private Button Deletebtn;
        private DataGridView dataGridView;
        private TextBox programTextbox;
        private ComboBox Deptcbm;
        private ComboBox Searchcbm;
        private Label label2;
        private TextBox TextSearch;
        private PictureBox pictureBox1;
    }
}
