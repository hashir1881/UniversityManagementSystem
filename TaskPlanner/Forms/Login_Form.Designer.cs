namespace StudentPortal.Forms
{
    partial class Login_Form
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login_Form));
            label1 = new Label();
            groupBox1 = new GroupBox();
            linkLabel1 = new LinkLabel();
            button1 = new Button();
            checkBox1 = new CheckBox();
            PassTextbox = new TextBox();
            userTextbox = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            imageList1 = new ImageList(components);
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            errorProvider1 = new ErrorProvider(components);
            errorProvider2 = new ErrorProvider(components);
            linkLabel2 = new LinkLabel();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider2).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 26.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Honeydew;
            label1.Location = new Point(351, 10);
            label1.Name = "label1";
            label1.Size = new Size(121, 41);
            label1.TabIndex = 0;
            label1.Text = "Sign In";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(linkLabel2);
            groupBox1.Controls.Add(linkLabel1);
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(checkBox1);
            groupBox1.Controls.Add(PassTextbox);
            groupBox1.Controls.Add(userTextbox);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(431, 86);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(436, 338);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Sign In";
            // 
            // linkLabel1
            // 
            linkLabel1.ActiveLinkColor = Color.Maroon;
            linkLabel1.AutoSize = true;
            linkLabel1.BackColor = SystemColors.ActiveCaption;
            linkLabel1.DisabledLinkColor = Color.Gray;
            linkLabel1.LinkColor = Color.DarkSlateGray;
            linkLabel1.Location = new Point(364, 253);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(51, 15);
            linkLabel1.TabIndex = 5;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Sign Up ";
            // 
            // button1
            // 
            button1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            button1.BackColor = SystemColors.InactiveCaption;
            button1.ForeColor = Color.Honeydew;
            button1.Location = new Point(32, 205);
            button1.Name = "button1";
            button1.Size = new Size(386, 42);
            button1.TabIndex = 4;
            button1.Text = "Sign In";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.ForeColor = Color.Honeydew;
            checkBox1.Location = new Point(409, 131);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(15, 14);
            checkBox1.TabIndex = 2;
            checkBox1.TextImageRelation = TextImageRelation.TextBeforeImage;
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // PassTextbox
            // 
            PassTextbox.Location = new Point(144, 126);
            PassTextbox.Name = "PassTextbox";
            PassTextbox.Size = new Size(256, 23);
            PassTextbox.TabIndex = 1;
            PassTextbox.UseSystemPasswordChar = true;
            PassTextbox.Leave += PassTextbox_Leave;
            // 
            // userTextbox
            // 
            userTextbox.Location = new Point(145, 74);
            userTextbox.Name = "userTextbox";
            userTextbox.Size = new Size(257, 23);
            userTextbox.TabIndex = 0;
            userTextbox.Leave += userTextbox_Leave;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 9F);
            label4.ForeColor = Color.Honeydew;
            label4.Location = new Point(243, 253);
            label4.Name = "label4";
            label4.Size = new Size(118, 15);
            label4.TabIndex = 0;
            label4.Text = "don't have an account ?";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 12F);
            label3.ForeColor = Color.Honeydew;
            label3.Location = new Point(27, 130);
            label3.Name = "label3";
            label3.Size = new Size(94, 19);
            label3.TabIndex = 0;
            label3.Text = "PASSWORD";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F);
            label2.ForeColor = Color.Honeydew;
            label2.Location = new Point(28, 77);
            label2.Name = "label2";
            label2.Size = new Size(99, 19);
            label2.TabIndex = 0;
            label2.Text = "STUDENT ID";
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageSize = new Size(16, 16);
            imageList1.TransparentColor = Color.Transparent;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(13, 89);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(404, 338);
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImage = (Image)resources.GetObject("pictureBox2.BackgroundImage");
            pictureBox2.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox2.Location = new Point(477, 12);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(45, 41);
            pictureBox2.TabIndex = 3;
            pictureBox2.TabStop = false;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // errorProvider2
            // 
            errorProvider2.ContainerControl = this;
            // 
            // linkLabel2
            // 
            linkLabel2.ActiveLinkColor = Color.Maroon;
            linkLabel2.AutoSize = true;
            linkLabel2.BackColor = SystemColors.ActiveCaption;
            linkLabel2.DisabledLinkColor = Color.Gray;
            linkLabel2.LinkColor = Color.DarkSlateGray;
            linkLabel2.Location = new Point(316, 160);
            linkLabel2.Name = "linkLabel2";
            linkLabel2.Size = new Size(95, 15);
            linkLabel2.TabIndex = 5;
            linkLabel2.TabStop = true;
            linkLabel2.Text = "Forgot Password";
            // 
            // Login_Form
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(879, 476);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Name = "Login_Form";
            Text = "Login_Form";
            Leave += Login_Form_Leave;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox groupBox1;
        private CheckBox checkBox1;
        private TextBox PassTextbox;
        private TextBox userTextbox;
        private Label label3;
        private Label label2;
        private Button button1;
        private LinkLabel linkLabel1;
        private Label label4;
        private ImageList imageList1;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private ErrorProvider errorProvider1;
        private ErrorProvider errorProvider2;
        private LinkLabel linkLabel2;
    }
}