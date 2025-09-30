namespace HoReCa_Reservations
{
    partial class Register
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
            userBox = new TextBox();
            label2 = new Label();
            label3 = new Label();
            pwBox = new TextBox();
            confirmPwBox = new TextBox();
            ownerCheck = new CheckBox();
            ownerBox = new TextBox();
            registerBtn = new Button();
            nameLabel = new Label();
            hBtn = new RadioButton();
            groupBox1 = new GroupBox();
            cBtn = new RadioButton();
            rBtn = new RadioButton();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.OldLace;
            label1.BorderStyle = BorderStyle.FixedSingle;
            label1.Font = new Font("Segoe Print", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(179, 289);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(87, 51);
            label1.TabIndex = 0;
            label1.Text = "User";
            // 
            // userBox
            // 
            userBox.Location = new Point(481, 279);
            userBox.Margin = new Padding(5, 4, 5, 4);
            userBox.Name = "userBox";
            userBox.Size = new Size(366, 41);
            userBox.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.OldLace;
            label2.BorderStyle = BorderStyle.FixedSingle;
            label2.Font = new Font("Segoe Print", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ActiveCaptionText;
            label2.Location = new Point(151, 381);
            label2.Margin = new Padding(5, 0, 5, 0);
            label2.Name = "label2";
            label2.Size = new Size(158, 51);
            label2.TabIndex = 2;
            label2.Text = "Password";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.OldLace;
            label3.BorderStyle = BorderStyle.FixedSingle;
            label3.Font = new Font("Segoe Print", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ActiveCaptionText;
            label3.Location = new Point(109, 502);
            label3.Margin = new Padding(5, 0, 5, 0);
            label3.Name = "label3";
            label3.Size = new Size(283, 51);
            label3.TabIndex = 3;
            label3.Text = "Confirm password";
            // 
            // pwBox
            // 
            pwBox.Location = new Point(481, 389);
            pwBox.Margin = new Padding(5, 4, 5, 4);
            pwBox.Name = "pwBox";
            pwBox.Size = new Size(366, 41);
            pwBox.TabIndex = 4;
            pwBox.UseSystemPasswordChar = true;
            // 
            // confirmPwBox
            // 
            confirmPwBox.Location = new Point(481, 510);
            confirmPwBox.Margin = new Padding(5, 4, 5, 4);
            confirmPwBox.Name = "confirmPwBox";
            confirmPwBox.Size = new Size(366, 41);
            confirmPwBox.TabIndex = 5;
            confirmPwBox.UseSystemPasswordChar = true;
            // 
            // ownerCheck
            // 
            ownerCheck.AutoSize = true;
            ownerCheck.BackColor = Color.OldLace;
            ownerCheck.Font = new Font("Segoe Script", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ownerCheck.Location = new Point(130, 1020);
            ownerCheck.Margin = new Padding(5, 4, 5, 4);
            ownerCheck.Name = "ownerCheck";
            ownerCheck.Size = new Size(205, 37);
            ownerCheck.TabIndex = 6;
            ownerCheck.Text = "I am an owner";
            ownerCheck.UseVisualStyleBackColor = false;
            ownerCheck.CheckedChanged += ownerCheck_CheckedChanged;
            // 
            // ownerBox
            // 
            ownerBox.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ownerBox.HideSelection = false;
            ownerBox.Location = new Point(481, 1020);
            ownerBox.Margin = new Padding(5, 4, 5, 4);
            ownerBox.Name = "ownerBox";
            ownerBox.Size = new Size(345, 39);
            ownerBox.TabIndex = 7;
            ownerBox.Visible = false;
            // 
            // registerBtn
            // 
            registerBtn.BackColor = Color.OldLace;
            registerBtn.Font = new Font("Segoe Script", 15.8571434F, FontStyle.Regular, GraphicsUnit.Point, 0);
            registerBtn.Location = new Point(98, 1106);
            registerBtn.Margin = new Padding(5, 4, 5, 4);
            registerBtn.Name = "registerBtn";
            registerBtn.Size = new Size(275, 91);
            registerBtn.TabIndex = 8;
            registerBtn.Text = "REGISTER";
            registerBtn.UseVisualStyleBackColor = false;
            registerBtn.Click += registerBtn_Click;
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.BackColor = Color.OldLace;
            nameLabel.Location = new Point(481, 982);
            nameLabel.Margin = new Padding(4, 0, 4, 0);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(196, 34);
            nameLabel.TabIndex = 9;
            nameLabel.Text = "Ho/Re/Ca Name";
            nameLabel.Visible = false;
            // 
            // hBtn
            // 
            hBtn.AutoSize = true;
            hBtn.Location = new Point(6, 30);
            hBtn.Name = "hBtn";
            hBtn.Size = new Size(97, 38);
            hBtn.TabIndex = 10;
            hBtn.TabStop = true;
            hBtn.Text = "Hotel";
            hBtn.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Transparent;
            groupBox1.Controls.Add(cBtn);
            groupBox1.Controls.Add(rBtn);
            groupBox1.Controls.Add(hBtn);
            groupBox1.Location = new Point(481, 1028);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(353, 168);
            groupBox1.TabIndex = 11;
            groupBox1.TabStop = false;
            groupBox1.Visible = false;
            // 
            // cBtn
            // 
            cBtn.AutoSize = true;
            cBtn.Location = new Point(6, 118);
            cBtn.Name = "cBtn";
            cBtn.Size = new Size(137, 38);
            cBtn.TabIndex = 12;
            cBtn.TabStop = true;
            cBtn.Text = "Catering";
            cBtn.UseVisualStyleBackColor = true;
            // 
            // rBtn
            // 
            rBtn.AutoSize = true;
            rBtn.Location = new Point(6, 74);
            rBtn.Name = "rBtn";
            rBtn.Size = new Size(165, 38);
            rBtn.TabIndex = 11;
            rBtn.TabStop = true;
            rBtn.Text = "Restaurant";
            rBtn.UseVisualStyleBackColor = true;
            // 
            // Register
            // 
            AutoScaleDimensions = new SizeF(14F, 34F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Horeca_register_img;
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(938, 1360);
            Controls.Add(nameLabel);
            Controls.Add(registerBtn);
            Controls.Add(ownerBox);
            Controls.Add(ownerCheck);
            Controls.Add(confirmPwBox);
            Controls.Add(pwBox);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(userBox);
            Controls.Add(label1);
            Controls.Add(groupBox1);
            Font = new Font("Segoe Script", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(5, 4, 5, 4);
            Name = "Register";
            Text = "Register";
            FormClosed += Register_FormClosed;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox userBox;
        private Label label2;
        private Label label3;
        private TextBox pwBox;
        private TextBox confirmPwBox;
        private CheckBox ownerCheck;
        private TextBox ownerBox;
        private Button registerBtn;
        private Label nameLabel;
        private RadioButton hBtn;
        private GroupBox groupBox1;
        private RadioButton cBtn;
        private RadioButton rBtn;
    }
}