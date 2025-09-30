namespace HoReCa_Reservations
{
    partial class SignIn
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
            btn1 = new Button();
            pwdBox = new TextBox();
            userBox = new TextBox();
            lb2 = new Label();
            lb1 = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // btn1
            // 
            btn1.Location = new Point(125, 330);
            btn1.Margin = new Padding(4);
            btn1.Name = "btn1";
            btn1.Size = new Size(118, 51);
            btn1.TabIndex = 9;
            btn1.Text = "Sign In";
            btn1.UseVisualStyleBackColor = true;
            btn1.Click += btn1_Click;
            // 
            // pwdBox
            // 
            pwdBox.BackColor = Color.GhostWhite;
            pwdBox.Location = new Point(173, 212);
            pwdBox.Margin = new Padding(4);
            pwdBox.Name = "pwdBox";
            pwdBox.Size = new Size(155, 45);
            pwdBox.TabIndex = 8;
            pwdBox.UseSystemPasswordChar = true;
            pwdBox.KeyPress += pwdBox_KeyPress;
            // 
            // userBox
            // 
            userBox.BackColor = Color.GhostWhite;
            userBox.Location = new Point(173, 108);
            userBox.Margin = new Padding(4);
            userBox.Name = "userBox";
            userBox.Size = new Size(155, 45);
            userBox.TabIndex = 7;
            // 
            // lb2
            // 
            lb2.AutoSize = true;
            lb2.Location = new Point(47, 215);
            lb2.Margin = new Padding(4, 0, 4, 0);
            lb2.Name = "lb2";
            lb2.Size = new Size(116, 36);
            lb2.TabIndex = 6;
            lb2.Text = "Password";
            // 
            // lb1
            // 
            lb1.AutoSize = true;
            lb1.Location = new Point(42, 111);
            lb1.Margin = new Padding(4, 0, 4, 0);
            lb1.Name = "lb1";
            lb1.Size = new Size(121, 36);
            lb1.TabIndex = 5;
            lb1.Text = "Username";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Script MT Bold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(105, 30);
            label1.Name = "label1";
            label1.Size = new Size(229, 51);
            label1.TabIndex = 10;
            label1.Text = "Sign in page";
            // 
            // SignIn
            // 
            AutoScaleDimensions = new SizeF(13F, 36F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Lavender;
            ClientSize = new Size(388, 472);
            Controls.Add(label1);
            Controls.Add(btn1);
            Controls.Add(pwdBox);
            Controls.Add(userBox);
            Controls.Add(lb2);
            Controls.Add(lb1);
            Font = new Font("Segoe Print", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.SteelBlue;
            Margin = new Padding(4);
            Name = "SignIn";
            Text = "Sign In";
            FormClosed += SignIn_FormClosed;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn1;
        private TextBox pwdBox;
        private TextBox userBox;
        private Label lb2;
        private Label lb1;
        private Label label1;
    }
}