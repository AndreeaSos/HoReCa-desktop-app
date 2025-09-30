namespace HoReCa_Reservations
{
    partial class ClientForm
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
            tabPage3 = new TabPage();
            txtCateringPhone = new TextBox();
            lblCateringPhone = new Label();
            cNameBox = new ComboBox();
            signOutBtn3 = new Button();
            lblCateringName = new Label();
            btnCateringRequest = new Button();
            lblCateringInfo = new Label();
            tabPage2 = new TabPage();
            rNameBox = new ComboBox();
            signOutBtn1 = new Button();
            lblRestaurantName = new Label();
            btnRestaurantReserve = new Button();
            lblRestaurantTables = new Label();
            dgvRestaurantTables = new DataGridView();
            restaurantReserveButton = new DataGridViewButtonColumn();
            lblRestaurantDate = new Label();
            restaurantDatePicker = new DateTimePicker();
            lblRestaurantTime = new Label();
            restaurantTimePicker = new DateTimePicker();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            hNameBox = new ComboBox();
            signOutBtn = new Button();
            label2 = new Label();
            label1 = new Label();
            dateTimePicker2 = new DateTimePicker();
            dateTimePicker1 = new DateTimePicker();
            lblHotelName = new Label();
            btnHotelReserve = new Button();
            lblHotelRooms = new Label();
            dgvHotelRooms = new DataGridView();
            hotelReserveButton = new DataGridViewButtonColumn();
            tabPage3.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRestaurantTables).BeginInit();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHotelRooms).BeginInit();
            SuspendLayout();
            // 
            // tabPage3
            // 
            tabPage3.BackColor = Color.Lavender;
            tabPage3.Controls.Add(txtCateringPhone);
            tabPage3.Controls.Add(lblCateringPhone);
            tabPage3.Controls.Add(cNameBox);
            tabPage3.Controls.Add(signOutBtn3);
            tabPage3.Controls.Add(lblCateringName);
            tabPage3.Controls.Add(btnCateringRequest);
            tabPage3.Controls.Add(lblCateringInfo);
            tabPage3.Location = new Point(4, 45);
            tabPage3.Margin = new Padding(2, 3, 2, 3);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(2, 3, 2, 3);
            tabPage3.Size = new Size(1394, 542);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Catering Services";
            // 
            // txtCateringPhone
            // 
            txtCateringPhone.BackColor = Color.WhiteSmoke;
            txtCateringPhone.ForeColor = Color.SteelBlue;
            txtCateringPhone.Location = new Point(232, 82);
            txtCateringPhone.Margin = new Padding(2, 3, 2, 3);
            txtCateringPhone.Name = "txtCateringPhone";
            txtCateringPhone.ReadOnly = true;
            txtCateringPhone.Size = new Size(358, 45);
            txtCateringPhone.TabIndex = 14;
            // 
            // lblCateringPhone
            // 
            lblCateringPhone.AutoSize = true;
            lblCateringPhone.Location = new Point(25, 80);
            lblCateringPhone.Margin = new Padding(2, 0, 2, 0);
            lblCateringPhone.Name = "lblCateringPhone";
            lblCateringPhone.Size = new Size(180, 36);
            lblCateringPhone.TabIndex = 13;
            lblCateringPhone.Text = "Phone Number:";
            // 
            // cNameBox
            // 
            cNameBox.DropDownStyle = ComboBoxStyle.DropDownList;
            cNameBox.ForeColor = Color.SteelBlue;
            cNameBox.FormattingEnabled = true;
            cNameBox.Location = new Point(232, 26);
            cNameBox.Margin = new Padding(2, 3, 2, 3);
            cNameBox.Name = "cNameBox";
            cNameBox.Size = new Size(358, 44);
            cNameBox.TabIndex = 12;
            // 
            // signOutBtn3
            // 
            signOutBtn3.Location = new Point(1243, 25);
            signOutBtn3.Margin = new Padding(2, 3, 2, 3);
            signOutBtn3.Name = "signOutBtn3";
            signOutBtn3.Size = new Size(130, 40);
            signOutBtn3.TabIndex = 11;
            signOutBtn3.Text = "Sign Out";
            signOutBtn3.UseVisualStyleBackColor = true;
            signOutBtn3.Click += signOutBtn3_Click;
            // 
            // lblCateringName
            // 
            lblCateringName.AutoSize = true;
            lblCateringName.Location = new Point(25, 26);
            lblCateringName.Margin = new Padding(2, 0, 2, 0);
            lblCateringName.Name = "lblCateringName";
            lblCateringName.Size = new Size(182, 36);
            lblCateringName.TabIndex = 0;
            lblCateringName.Text = "Catering Name:";
            // 
            // btnCateringRequest
            // 
            btnCateringRequest.Location = new Point(692, 25);
            btnCateringRequest.Margin = new Padding(2, 3, 2, 3);
            btnCateringRequest.Name = "btnCateringRequest";
            btnCateringRequest.Size = new Size(134, 45);
            btnCateringRequest.TabIndex = 2;
            btnCateringRequest.Text = "Check Service";
            btnCateringRequest.UseVisualStyleBackColor = true;
            // 
            // lblCateringInfo
            // 
            lblCateringInfo.AutoSize = true;
            lblCateringInfo.Font = new Font("Segoe UI", 12F);
            lblCateringInfo.Location = new Point(25, 130);
            lblCateringInfo.Margin = new Padding(2, 0, 2, 0);
            lblCateringInfo.Name = "lblCateringInfo";
            lblCateringInfo.Size = new Size(614, 38);
            lblCateringInfo.TabIndex = 3;
            lblCateringInfo.Text = "Enter catering service name to check availability.";
            // 
            // tabPage2
            // 
            tabPage2.BackColor = Color.Lavender;
            tabPage2.Controls.Add(rNameBox);
            tabPage2.Controls.Add(signOutBtn1);
            tabPage2.Controls.Add(lblRestaurantName);
            tabPage2.Controls.Add(btnRestaurantReserve);
            tabPage2.Controls.Add(lblRestaurantTables);
            tabPage2.Controls.Add(dgvRestaurantTables);
            tabPage2.Controls.Add(lblRestaurantDate);
            tabPage2.Controls.Add(restaurantDatePicker);
            tabPage2.Controls.Add(lblRestaurantTime);
            tabPage2.Controls.Add(restaurantTimePicker);
            tabPage2.Font = new Font("Segoe Print", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tabPage2.Location = new Point(4, 39);
            tabPage2.Margin = new Padding(2, 3, 2, 3);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(2, 3, 2, 3);
            tabPage2.Size = new Size(1394, 548);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Restaurant Reservations";
            // 
            // rNameBox
            // 
            rNameBox.DropDownStyle = ComboBoxStyle.DropDownList;
            rNameBox.ForeColor = Color.SteelBlue;
            rNameBox.FormattingEnabled = true;
            rNameBox.Location = new Point(237, 26);
            rNameBox.Margin = new Padding(2, 3, 2, 3);
            rNameBox.Name = "rNameBox";
            rNameBox.Size = new Size(281, 44);
            rNameBox.TabIndex = 11;
            // 
            // signOutBtn1
            // 
            signOutBtn1.Location = new Point(1253, 26);
            signOutBtn1.Margin = new Padding(2, 3, 2, 3);
            signOutBtn1.Name = "signOutBtn1";
            signOutBtn1.Size = new Size(134, 44);
            signOutBtn1.TabIndex = 10;
            signOutBtn1.Text = "Sign Out";
            signOutBtn1.UseVisualStyleBackColor = true;
            signOutBtn1.Click += signOutBtn1_Click;
            // 
            // lblRestaurantName
            // 
            lblRestaurantName.AutoSize = true;
            lblRestaurantName.Location = new Point(25, 26);
            lblRestaurantName.Margin = new Padding(2, 0, 2, 0);
            lblRestaurantName.Name = "lblRestaurantName";
            lblRestaurantName.Size = new Size(208, 36);
            lblRestaurantName.TabIndex = 0;
            lblRestaurantName.Text = "Restaurant Name:";
            // 
            // btnRestaurantReserve
            // 
            btnRestaurantReserve.Location = new Point(546, 24);
            btnRestaurantReserve.Margin = new Padding(2, 3, 2, 3);
            btnRestaurantReserve.Name = "btnRestaurantReserve";
            btnRestaurantReserve.Size = new Size(135, 46);
            btnRestaurantReserve.TabIndex = 2;
            btnRestaurantReserve.Text = "Check Availability";
            btnRestaurantReserve.UseVisualStyleBackColor = true;
            // 
            // lblRestaurantTables
            // 
            lblRestaurantTables.AutoSize = true;
            lblRestaurantTables.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblRestaurantTables.Location = new Point(25, 69);
            lblRestaurantTables.Margin = new Padding(2, 0, 2, 0);
            lblRestaurantTables.Name = "lblRestaurantTables";
            lblRestaurantTables.Size = new Size(234, 38);
            lblRestaurantTables.TabIndex = 3;
            lblRestaurantTables.Text = "Available Tables:";
            // 
            // dgvRestaurantTables
            // 
            dgvRestaurantTables.AllowUserToAddRows = false;
            dgvRestaurantTables.AllowUserToDeleteRows = false;
            dgvRestaurantTables.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvRestaurantTables.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRestaurantTables.BackgroundColor = Color.Lavender;
            dgvRestaurantTables.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRestaurantTables.Columns.AddRange(new DataGridViewColumn[] { restaurantReserveButton });
            dgvRestaurantTables.Location = new Point(25, 120);
            dgvRestaurantTables.Margin = new Padding(2, 3, 2, 3);
            dgvRestaurantTables.Name = "dgvRestaurantTables";
            dgvRestaurantTables.ReadOnly = true;
            dgvRestaurantTables.RowHeadersWidth = 51;
            dgvRestaurantTables.Size = new Size(656, 367);
            dgvRestaurantTables.TabIndex = 4;
            // 
            // restaurantReserveButton
            // 
            restaurantReserveButton.HeaderText = "Action";
            restaurantReserveButton.MinimumWidth = 6;
            restaurantReserveButton.Name = "restaurantReserveButton";
            restaurantReserveButton.ReadOnly = true;
            restaurantReserveButton.Text = "Reserve";
            restaurantReserveButton.UseColumnTextForButtonValue = true;
            // 
            // lblRestaurantDate
            // 
            lblRestaurantDate.AutoSize = true;
            lblRestaurantDate.Location = new Point(734, 104);
            lblRestaurantDate.Margin = new Padding(2, 0, 2, 0);
            lblRestaurantDate.Name = "lblRestaurantDate";
            lblRestaurantDate.Size = new Size(201, 36);
            lblRestaurantDate.TabIndex = 12;
            lblRestaurantDate.Text = "Reservation Date:";
            // 
            // restaurantDatePicker
            // 
            restaurantDatePicker.CalendarForeColor = Color.SteelBlue;
            restaurantDatePicker.Location = new Point(981, 104);
            restaurantDatePicker.Margin = new Padding(4);
            restaurantDatePicker.Name = "restaurantDatePicker";
            restaurantDatePicker.Size = new Size(404, 45);
            restaurantDatePicker.TabIndex = 13;
            restaurantDatePicker.Value = new DateTime(2025, 5, 18, 0, 0, 0, 0);
            // 
            // lblRestaurantTime
            // 
            lblRestaurantTime.AutoSize = true;
            lblRestaurantTime.Location = new Point(731, 199);
            lblRestaurantTime.Margin = new Padding(2, 0, 2, 0);
            lblRestaurantTime.Name = "lblRestaurantTime";
            lblRestaurantTime.Size = new Size(204, 36);
            lblRestaurantTime.TabIndex = 14;
            lblRestaurantTime.Text = "Reservation Time:";
            // 
            // restaurantTimePicker
            // 
            restaurantTimePicker.CustomFormat = "HH:mm";
            restaurantTimePicker.Format = DateTimePickerFormat.Custom;
            restaurantTimePicker.Location = new Point(1136, 193);
            restaurantTimePicker.Margin = new Padding(4);
            restaurantTimePicker.Name = "restaurantTimePicker";
            restaurantTimePicker.ShowUpDown = true;
            restaurantTimePicker.Size = new Size(249, 45);
            restaurantTimePicker.TabIndex = 15;
            restaurantTimePicker.Value = new DateTime(2025, 5, 18, 19, 0, 0, 0);
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Margin = new Padding(2, 3, 2, 3);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1402, 591);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.Lavender;
            tabPage1.Controls.Add(hNameBox);
            tabPage1.Controls.Add(signOutBtn);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(label1);
            tabPage1.Controls.Add(dateTimePicker2);
            tabPage1.Controls.Add(dateTimePicker1);
            tabPage1.Controls.Add(lblHotelName);
            tabPage1.Controls.Add(btnHotelReserve);
            tabPage1.Controls.Add(lblHotelRooms);
            tabPage1.Controls.Add(dgvHotelRooms);
            tabPage1.Location = new Point(4, 45);
            tabPage1.Margin = new Padding(2, 3, 2, 3);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(2, 3, 2, 3);
            tabPage1.Size = new Size(1394, 542);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Hotel Reservations";
            // 
            // hNameBox
            // 
            hNameBox.DropDownStyle = ComboBoxStyle.DropDownList;
            hNameBox.ForeColor = Color.SteelBlue;
            hNameBox.FormattingEnabled = true;
            hNameBox.Location = new Point(176, 22);
            hNameBox.Margin = new Padding(2, 3, 2, 3);
            hNameBox.Name = "hNameBox";
            hNameBox.Size = new Size(380, 44);
            hNameBox.TabIndex = 12;
            // 
            // signOutBtn
            // 
            signOutBtn.Location = new Point(1223, 12);
            signOutBtn.Margin = new Padding(2, 3, 2, 3);
            signOutBtn.Name = "signOutBtn";
            signOutBtn.Size = new Size(134, 45);
            signOutBtn.TabIndex = 9;
            signOutBtn.Text = "Sign Out";
            signOutBtn.UseVisualStyleBackColor = true;
            signOutBtn.Click += signOutBtn_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(737, 326);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(125, 36);
            label2.TabIndex = 8;
            label2.Text = "Check Out";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(746, 90);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(106, 36);
            label1.TabIndex = 7;
            label1.Text = "Check In";
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.CalendarForeColor = Color.SteelBlue;
            dateTimePicker2.Location = new Point(897, 317);
            dateTimePicker2.Margin = new Padding(4);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(469, 45);
            dateTimePicker2.TabIndex = 6;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.CalendarForeColor = Color.SteelBlue;
            dateTimePicker1.Location = new Point(897, 90);
            dateTimePicker1.Margin = new Padding(4);
            dateTimePicker1.MinDate = new DateTime(2025, 6, 1, 16, 0, 17, 0);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(469, 45);
            dateTimePicker1.TabIndex = 5;
            dateTimePicker1.Value = new DateTime(2025, 6, 1, 16, 0, 17, 0);
            // 
            // lblHotelName
            // 
            lblHotelName.AutoSize = true;
            lblHotelName.Location = new Point(25, 26);
            lblHotelName.Margin = new Padding(2, 0, 2, 0);
            lblHotelName.Name = "lblHotelName";
            lblHotelName.Size = new Size(147, 36);
            lblHotelName.TabIndex = 0;
            lblHotelName.Text = "Hotel Name:";
            // 
            // btnHotelReserve
            // 
            btnHotelReserve.Location = new Point(576, 21);
            btnHotelReserve.Margin = new Padding(2, 3, 2, 3);
            btnHotelReserve.Name = "btnHotelReserve";
            btnHotelReserve.Size = new Size(147, 45);
            btnHotelReserve.TabIndex = 2;
            btnHotelReserve.Text = "Check Availability";
            btnHotelReserve.UseVisualStyleBackColor = true;
            // 
            // lblHotelRooms
            // 
            lblHotelRooms.AutoSize = true;
            lblHotelRooms.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblHotelRooms.Location = new Point(25, 69);
            lblHotelRooms.Margin = new Padding(2, 0, 2, 0);
            lblHotelRooms.Name = "lblHotelRooms";
            lblHotelRooms.Size = new Size(242, 38);
            lblHotelRooms.TabIndex = 3;
            lblHotelRooms.Text = "Available Rooms:";
            // 
            // dgvHotelRooms
            // 
            dgvHotelRooms.AllowUserToAddRows = false;
            dgvHotelRooms.AllowUserToDeleteRows = false;
            dgvHotelRooms.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvHotelRooms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHotelRooms.BackgroundColor = Color.Lavender;
            dgvHotelRooms.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHotelRooms.Columns.AddRange(new DataGridViewColumn[] { hotelReserveButton });
            dgvHotelRooms.Location = new Point(25, 110);
            dgvHotelRooms.Margin = new Padding(2, 3, 2, 3);
            dgvHotelRooms.Name = "dgvHotelRooms";
            dgvHotelRooms.ReadOnly = true;
            dgvHotelRooms.RowHeadersWidth = 51;
            dgvHotelRooms.Size = new Size(698, 420);
            dgvHotelRooms.TabIndex = 4;
            // 
            // hotelReserveButton
            // 
            hotelReserveButton.HeaderText = "Action";
            hotelReserveButton.MinimumWidth = 6;
            hotelReserveButton.Name = "hotelReserveButton";
            hotelReserveButton.ReadOnly = true;
            hotelReserveButton.Text = "Reserve";
            hotelReserveButton.UseColumnTextForButtonValue = true;
            // 
            // ClientForm
            // 
            AutoScaleDimensions = new SizeF(13F, 36F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Lavender;
            ClientSize = new Size(1402, 591);
            Controls.Add(tabControl1);
            Font = new Font("Segoe Print", 9F);
            ForeColor = Color.SteelBlue;
            Margin = new Padding(2, 3, 2, 3);
            Name = "ClientForm";
            Text = "HoReCa Reservations";
            FormClosed += ClientForm_FormClosed;
            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRestaurantTables).EndInit();
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHotelRooms).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabPage tabPage3;
        private TextBox txtCateringPhone; 
        private Label lblCateringPhone;  
        private Label lblCateringName;
        private Button btnCateringRequest;
        private Label lblCateringInfo;
        private TabPage tabPage2;
        private Label lblRestaurantName;
        private Button btnRestaurantReserve;
        private Label lblRestaurantTables;
        private DataGridView dgvRestaurantTables;
        private DataGridViewButtonColumn restaurantReserveButton;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private DateTimePicker dateTimePicker1;
        private Label lblHotelName;
        private Button btnHotelReserve;
        private Label lblHotelRooms;
        private DataGridView dgvHotelRooms;
        private DataGridViewButtonColumn hotelReserveButton;
        private Label label2;
        private Label label1;
        private DateTimePicker dateTimePicker2;
        private Button signOutBtn;
        private Button signOutBtn3;
        private Button signOutBtn1;
        private ComboBox cNameBox;
        private ComboBox rNameBox;
        private ComboBox hNameBox;
        private Label lblRestaurantDate;
        private DateTimePicker restaurantDatePicker;
        private Label lblRestaurantTime;
        private DateTimePicker restaurantTimePicker;
    }
}