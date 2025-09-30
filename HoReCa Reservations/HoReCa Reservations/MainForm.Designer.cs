namespace HoReCa_Reservations
{
    partial class MainForm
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
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            addRoomBtn = new Button();
            label2 = new Label();
            hOwnerBox = new TextBox();
            deleteHBtn = new Button();
            udpCateringBtn = new Button();
            label1 = new Label();
            cateringOptBox = new ComboBox();
            signOutBtn = new Button();
            lblHotelName = new Label();
            txtHotelName = new TextBox();
            btnUpdateHotelName = new Button();
            lblHotelReservations = new Label();
            dgvHotelReservations = new DataGridView();
            tabPage2 = new TabPage();
            addTableBtn = new Button();
            label3 = new Label();
            rOwnerBox = new TextBox();
            deleteRBtn = new Button();
            signOutBtn1 = new Button();
            lblRestaurantName = new Label();
            txtRestaurantName = new TextBox();
            btnUpdateRestaurantName = new Button();
            lblRestaurantReservations = new Label();
            dgvRestaurantReservations = new DataGridView();
            tabPage3 = new TabPage();
            updtPhoneBtn = new Button();
            label5 = new Label();
            phoneBox = new TextBox();
            label4 = new Label();
            cOwnerBox = new TextBox();
            deleteCBtn = new Button();
            signOutBtn2 = new Button();
            lblCateringName = new Label();
            txtCateringName = new TextBox();
            btnUpdateCateringName = new Button();
            lblCateringReservations = new Label();
            dgvCateringReservations = new DataGridView();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHotelReservations).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRestaurantReservations).BeginInit();
            tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCateringReservations).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1095, 988);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.LightSteelBlue;
            tabPage1.Controls.Add(addRoomBtn);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(hOwnerBox);
            tabPage1.Controls.Add(deleteHBtn);
            tabPage1.Controls.Add(udpCateringBtn);
            tabPage1.Controls.Add(label1);
            tabPage1.Controls.Add(cateringOptBox);
            tabPage1.Controls.Add(signOutBtn);
            tabPage1.Controls.Add(lblHotelName);
            tabPage1.Controls.Add(txtHotelName);
            tabPage1.Controls.Add(btnUpdateHotelName);
            tabPage1.Controls.Add(lblHotelReservations);
            tabPage1.Controls.Add(dgvHotelReservations);
            tabPage1.Location = new Point(4, 39);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1087, 945);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Hotel Management";
            // 
            // addRoomBtn
            // 
            addRoomBtn.Location = new Point(897, 32);
            addRoomBtn.Name = "addRoomBtn";
            addRoomBtn.Size = new Size(160, 40);
            addRoomBtn.TabIndex = 12;
            addRoomBtn.Text = "Add Rooms";
            addRoomBtn.UseVisualStyleBackColor = true;
            addRoomBtn.Click += addRoomBtn_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 96);
            label2.Name = "label2";
            label2.Size = new Size(141, 30);
            label2.TabIndex = 10;
            label2.Text = "Owner Name:";
            // 
            // hOwnerBox
            // 
            hOwnerBox.Location = new Point(204, 92);
            hOwnerBox.Name = "hOwnerBox";
            hOwnerBox.Size = new Size(300, 35);
            hOwnerBox.TabIndex = 11;
            // 
            // deleteHBtn
            // 
            deleteHBtn.Location = new Point(898, 96);
            deleteHBtn.Name = "deleteHBtn";
            deleteHBtn.Size = new Size(160, 40);
            deleteHBtn.TabIndex = 9;
            deleteHBtn.Text = "Delete Hotel";
            deleteHBtn.UseVisualStyleBackColor = true;
            deleteHBtn.Click += deleteHBtn_Click;
            // 
            // udpCateringBtn
            // 
            udpCateringBtn.Location = new Point(534, 162);
            udpCateringBtn.Name = "udpCateringBtn";
            udpCateringBtn.Size = new Size(184, 42);
            udpCateringBtn.TabIndex = 8;
            udpCateringBtn.Text = "Update Catering";
            udpCateringBtn.UseVisualStyleBackColor = true;
            udpCateringBtn.Click += udpCateringBtn_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 160);
            label1.Name = "label1";
            label1.Size = new Size(167, 30);
            label1.TabIndex = 7;
            label1.Text = "Catering Service:";
            // 
            // cateringOptBox
            // 
            cateringOptBox.DropDownStyle = ComboBoxStyle.DropDownList;
            cateringOptBox.FormattingEnabled = true;
            cateringOptBox.Location = new Point(204, 162);
            cateringOptBox.Name = "cateringOptBox";
            cateringOptBox.Size = new Size(300, 38);
            cateringOptBox.TabIndex = 6;
            // 
            // signOutBtn
            // 
            signOutBtn.Location = new Point(897, 164);
            signOutBtn.Name = "signOutBtn";
            signOutBtn.Size = new Size(160, 40);
            signOutBtn.TabIndex = 5;
            signOutBtn.Text = "Sign Out";
            signOutBtn.UseVisualStyleBackColor = true;
            signOutBtn.Click += signOutBtn_Click;
            // 
            // lblHotelName
            // 
            lblHotelName.AutoSize = true;
            lblHotelName.Location = new Point(30, 30);
            lblHotelName.Name = "lblHotelName";
            lblHotelName.Size = new Size(130, 30);
            lblHotelName.TabIndex = 0;
            lblHotelName.Text = "Hotel Name:";
            // 
            // txtHotelName
            // 
            txtHotelName.Location = new Point(204, 30);
            txtHotelName.Name = "txtHotelName";
            txtHotelName.Size = new Size(300, 35);
            txtHotelName.TabIndex = 1;
            // 
            // btnUpdateHotelName
            // 
            btnUpdateHotelName.Location = new Point(534, 30);
            btnUpdateHotelName.Name = "btnUpdateHotelName";
            btnUpdateHotelName.Size = new Size(184, 42);
            btnUpdateHotelName.TabIndex = 2;
            btnUpdateHotelName.Text = "Update Name";
            btnUpdateHotelName.UseVisualStyleBackColor = true;
            btnUpdateHotelName.Click += BtnUpdateHotelName_Click;
            // 
            // lblHotelReservations
            // 
            lblHotelReservations.AutoSize = true;
            lblHotelReservations.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblHotelReservations.Location = new Point(30, 206);
            lblHotelReservations.Name = "lblHotelReservations";
            lblHotelReservations.Size = new Size(203, 38);
            lblHotelReservations.TabIndex = 3;
            lblHotelReservations.Text = "Rooms Status:";
            // 
            // dgvHotelReservations
            // 
            dgvHotelReservations.AllowUserToAddRows = false;
            dgvHotelReservations.AllowUserToDeleteRows = false;
            dgvHotelReservations.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvHotelReservations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHotelReservations.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHotelReservations.Location = new Point(30, 268);
            dgvHotelReservations.Name = "dgvHotelReservations";
            dgvHotelReservations.ReadOnly = true;
            dgvHotelReservations.RowHeadersWidth = 51;
            dgvHotelReservations.Size = new Size(1028, 648);
            dgvHotelReservations.TabIndex = 4;
            // 
            // tabPage2
            // 
            tabPage2.BackColor = Color.LightSteelBlue;
            tabPage2.Controls.Add(addTableBtn);
            tabPage2.Controls.Add(label3);
            tabPage2.Controls.Add(rOwnerBox);
            tabPage2.Controls.Add(deleteRBtn);
            tabPage2.Controls.Add(signOutBtn1);
            tabPage2.Controls.Add(lblRestaurantName);
            tabPage2.Controls.Add(txtRestaurantName);
            tabPage2.Controls.Add(btnUpdateRestaurantName);
            tabPage2.Controls.Add(lblRestaurantReservations);
            tabPage2.Controls.Add(dgvRestaurantReservations);
            tabPage2.Location = new Point(4, 39);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1087, 945);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Restaurant Management";
            // 
            // addTableBtn
            // 
            addTableBtn.Location = new Point(864, 6);
            addTableBtn.Name = "addTableBtn";
            addTableBtn.Size = new Size(194, 40);
            addTableBtn.TabIndex = 15;
            addTableBtn.Text = "Add Tables";
            addTableBtn.UseVisualStyleBackColor = true;
            addTableBtn.Click += addTableBtn_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(30, 98);
            label3.Name = "label3";
            label3.Size = new Size(141, 30);
            label3.TabIndex = 13;
            label3.Text = "Owner Name:";
            // 
            // rOwnerBox
            // 
            rOwnerBox.Location = new Point(224, 90);
            rOwnerBox.Name = "rOwnerBox";
            rOwnerBox.Size = new Size(300, 35);
            rOwnerBox.TabIndex = 14;
            // 
            // deleteRBtn
            // 
            deleteRBtn.Location = new Point(864, 73);
            deleteRBtn.Name = "deleteRBtn";
            deleteRBtn.Size = new Size(194, 40);
            deleteRBtn.TabIndex = 11;
            deleteRBtn.Text = "Delete Restaurant";
            deleteRBtn.UseVisualStyleBackColor = true;
            deleteRBtn.Click += deleteRBtn_Click;
            // 
            // signOutBtn1
            // 
            signOutBtn1.Location = new Point(864, 138);
            signOutBtn1.Name = "signOutBtn1";
            signOutBtn1.Size = new Size(194, 40);
            signOutBtn1.TabIndex = 10;
            signOutBtn1.Text = "Sign Out";
            signOutBtn1.UseVisualStyleBackColor = true;
            signOutBtn1.Click += signOutBtn1_Click;
            // 
            // lblRestaurantName
            // 
            lblRestaurantName.AutoSize = true;
            lblRestaurantName.Location = new Point(30, 30);
            lblRestaurantName.Name = "lblRestaurantName";
            lblRestaurantName.Size = new Size(179, 30);
            lblRestaurantName.TabIndex = 0;
            lblRestaurantName.Text = "Restaurant Name:";
            // 
            // txtRestaurantName
            // 
            txtRestaurantName.Location = new Point(225, 26);
            txtRestaurantName.Name = "txtRestaurantName";
            txtRestaurantName.Size = new Size(300, 35);
            txtRestaurantName.TabIndex = 1;
            // 
            // btnUpdateRestaurantName
            // 
            btnUpdateRestaurantName.Location = new Point(536, 20);
            btnUpdateRestaurantName.Name = "btnUpdateRestaurantName";
            btnUpdateRestaurantName.Size = new Size(184, 48);
            btnUpdateRestaurantName.TabIndex = 2;
            btnUpdateRestaurantName.Text = "Update Name";
            btnUpdateRestaurantName.UseVisualStyleBackColor = true;
            // 
            // lblRestaurantReservations
            // 
            lblRestaurantReservations.AutoSize = true;
            lblRestaurantReservations.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblRestaurantReservations.Location = new Point(30, 128);
            lblRestaurantReservations.Name = "lblRestaurantReservations";
            lblRestaurantReservations.Size = new Size(195, 38);
            lblRestaurantReservations.TabIndex = 3;
            lblRestaurantReservations.Text = "Tables Status:";
            // 
            // dgvRestaurantReservations
            // 
            dgvRestaurantReservations.AllowUserToAddRows = false;
            dgvRestaurantReservations.AllowUserToDeleteRows = false;
            dgvRestaurantReservations.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvRestaurantReservations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRestaurantReservations.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRestaurantReservations.Location = new Point(30, 184);
            dgvRestaurantReservations.Name = "dgvRestaurantReservations";
            dgvRestaurantReservations.ReadOnly = true;
            dgvRestaurantReservations.RowHeadersWidth = 51;
            dgvRestaurantReservations.Size = new Size(1028, 732);
            dgvRestaurantReservations.TabIndex = 4;
            // 
            // tabPage3
            // 
            tabPage3.BackColor = Color.LightSteelBlue;
            tabPage3.Controls.Add(updtPhoneBtn);
            tabPage3.Controls.Add(label5);
            tabPage3.Controls.Add(phoneBox);
            tabPage3.Controls.Add(label4);
            tabPage3.Controls.Add(cOwnerBox);
            tabPage3.Controls.Add(deleteCBtn);
            tabPage3.Controls.Add(signOutBtn2);
            tabPage3.Controls.Add(lblCateringName);
            tabPage3.Controls.Add(txtCateringName);
            tabPage3.Controls.Add(btnUpdateCateringName);
            tabPage3.Controls.Add(lblCateringReservations);
            tabPage3.Controls.Add(dgvCateringReservations);
            tabPage3.Location = new Point(4, 39);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(1087, 945);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Catering Management";
            // 
            // updtPhoneBtn
            // 
            updtPhoneBtn.Location = new Point(520, 143);
            updtPhoneBtn.Name = "updtPhoneBtn";
            updtPhoneBtn.Size = new Size(166, 40);
            updtPhoneBtn.TabIndex = 18;
            updtPhoneBtn.Text = "Update Nr.";
            updtPhoneBtn.UseVisualStyleBackColor = true;
            updtPhoneBtn.Click += updtPhoneBtn_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(77, 151);
            label5.Name = "label5";
            label5.Size = new Size(106, 30);
            label5.TabIndex = 16;
            label5.Text = "Phone Nr:";
            // 
            // phoneBox
            // 
            phoneBox.Location = new Point(204, 148);
            phoneBox.Name = "phoneBox";
            phoneBox.Size = new Size(300, 35);
            phoneBox.TabIndex = 17;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(42, 88);
            label4.Name = "label4";
            label4.Size = new Size(141, 30);
            label4.TabIndex = 14;
            label4.Text = "Owner Name:";
            // 
            // cOwnerBox
            // 
            cOwnerBox.Location = new Point(204, 88);
            cOwnerBox.Name = "cOwnerBox";
            cOwnerBox.Size = new Size(300, 35);
            cOwnerBox.TabIndex = 15;
            // 
            // deleteCBtn
            // 
            deleteCBtn.Location = new Point(872, 30);
            deleteCBtn.Name = "deleteCBtn";
            deleteCBtn.Size = new Size(186, 40);
            deleteCBtn.TabIndex = 13;
            deleteCBtn.Text = "Delete Catering";
            deleteCBtn.UseVisualStyleBackColor = true;
            deleteCBtn.Click += deleteCBtn_Click;
            // 
            // signOutBtn2
            // 
            signOutBtn2.Location = new Point(872, 146);
            signOutBtn2.Name = "signOutBtn2";
            signOutBtn2.Size = new Size(186, 40);
            signOutBtn2.TabIndex = 12;
            signOutBtn2.Text = "Sign Out";
            signOutBtn2.UseVisualStyleBackColor = true;
            signOutBtn2.Click += signOutBtn2_Click;
            // 
            // lblCateringName
            // 
            lblCateringName.AutoSize = true;
            lblCateringName.Location = new Point(30, 30);
            lblCateringName.Name = "lblCateringName";
            lblCateringName.Size = new Size(158, 30);
            lblCateringName.TabIndex = 0;
            lblCateringName.Text = "Catering Name:";
            // 
            // txtCateringName
            // 
            txtCateringName.Location = new Point(204, 30);
            txtCateringName.Name = "txtCateringName";
            txtCateringName.Size = new Size(300, 35);
            txtCateringName.TabIndex = 1;
            // 
            // btnUpdateCateringName
            // 
            btnUpdateCateringName.Location = new Point(520, 30);
            btnUpdateCateringName.Name = "btnUpdateCateringName";
            btnUpdateCateringName.Size = new Size(166, 40);
            btnUpdateCateringName.TabIndex = 2;
            btnUpdateCateringName.Text = "Update Name";
            btnUpdateCateringName.UseVisualStyleBackColor = true;
            // 
            // lblCateringReservations
            // 
            lblCateringReservations.AutoSize = true;
            lblCateringReservations.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCateringReservations.Location = new Point(30, 223);
            lblCateringReservations.Name = "lblCateringReservations";
            lblCateringReservations.Size = new Size(184, 38);
            lblCateringReservations.TabIndex = 3;
            lblCateringReservations.Text = "Information:";
            // 
            // dgvCateringReservations
            // 
            dgvCateringReservations.AllowUserToAddRows = false;
            dgvCateringReservations.AllowUserToDeleteRows = false;
            dgvCateringReservations.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCateringReservations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCateringReservations.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCateringReservations.Location = new Point(30, 264);
            dgvCateringReservations.Name = "dgvCateringReservations";
            dgvCateringReservations.ReadOnly = true;
            dgvCateringReservations.RowHeadersWidth = 51;
            dgvCateringReservations.Size = new Size(1028, 653);
            dgvCateringReservations.TabIndex = 4;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1095, 988);
            Controls.Add(tabControl1);
            Name = "MainForm";
            Text = "HoReCa Management System";
            FormClosed += MainForm_FormClosed;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHotelReservations).EndInit();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRestaurantReservations).EndInit();
            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCateringReservations).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;

        // Hotel controls
        private Label lblHotelName;
        private TextBox txtHotelName;
        private Button btnUpdateHotelName;
        private Label lblHotelReservations;
        private DataGridView dgvHotelReservations;

        // Restaurant controls
        private Label lblRestaurantName;
        private TextBox txtRestaurantName;
        private Button btnUpdateRestaurantName;
        private Label lblRestaurantReservations;
        private DataGridView dgvRestaurantReservations;

        // Catering controls
        private Label lblCateringName;
        private TextBox txtCateringName;
        private Button btnUpdateCateringName;
        private Label lblCateringReservations;
        private DataGridView dgvCateringReservations;
        private Button deleteHBtn;
        private Button udpCateringBtn;
        private Label label1;
        private ComboBox cateringOptBox;
        private Button signOutBtn;
        private Button deleteRBtn;
        private Button signOutBtn1;
        private Button deleteCBtn;
        private Button signOutBtn2;
        private Label label2;
        private TextBox hOwnerBox;
        private Label label3;
        private TextBox rOwnerBox;
        private Label label4;
        private TextBox cOwnerBox;
        private Button addRoomBtn;
        private Button addTableBtn;
        private Button updtPhoneBtn;
        private Label label5;
        private TextBox phoneBox;
    }
}