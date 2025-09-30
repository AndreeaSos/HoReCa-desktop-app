using System;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace HoReCa_Reservations
{
    public partial class MainForm : Form
    {
        private string ownerType;
        private string businessName;
        private string ownerId;
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Database.mdf;Integrated Security=True";
        Form signInPage;
        public MainForm(string type, string userId, Form signInPage)
        {
            InitializeComponent();
            dgvHotelReservations.DataBindingComplete += dgvHotelReservations_DataBindingComplete;
            dgvRestaurantReservations.DataBindingComplete += dgvRestaurantReservations_DataBindingComplete;
            this.ownerType = type;
            this.ownerId = userId;
            this.signInPage = signInPage;

            dgvHotelReservations.CellClick += DgvHotelReservations_CellClick;
            dgvRestaurantReservations.CellClick += DgvRestaurantReservations_CellClick;
            // Ascunde toate paginile și afișează doar cea relevantă
            switch (type)
            {
                case "H": // Hotel owner
                    tabControl1.TabPages.Clear();
                    tabControl1.TabPages.Add(tabPage1);
                    LoadHotelData();
                    fillComboBox();
                    break;

                case "R": // Restaurant owner
                    tabControl1.TabPages.Clear();
                    tabControl1.TabPages.Add(tabPage2);
                    LoadRestaurantData();
                    break;

                case "C": // Catering owner
                    tabControl1.TabPages.Clear();
                    tabControl1.TabPages.Add(tabPage3);
                    LoadCateringData();
                    break;
            }

            // Adaugă event handlers
            AddEventHandlers();

            // Adaugă coloane pentru butoane în DataGridView
            AddActionColumns();
        }

        private void fillComboBox()
        {
            cateringOptBox.Items.Clear();
            SqlConnection con = new SqlConnection(connectionString);
            con.Open();
            SqlCommand command = new SqlCommand("SELECT Id,Name FROM Catering", con);
            SqlDataReader sqlReader = command.ExecuteReader();
            while (sqlReader.Read())
            {
                cateringOptBox.Items.Add(sqlReader["Id"].ToString() + " - " + sqlReader["Name"].ToString());
            }
            sqlReader.Close();

            command = new SqlCommand("SELECT C_Id FROM Hotel WHERE Owner = @owner", con);
            command.Parameters.AddWithValue("@owner", ownerId);
            sqlReader = command.ExecuteReader();
            int id = -1;
            while (sqlReader.Read())
            {
                if (!(sqlReader["C_Id"] is DBNull))
                    id = Convert.ToInt32(sqlReader["C_Id"]);
            }
            cateringOptBox.SelectedIndex = cateringOptBox.FindString(id.ToString());
            con.Close();
        }

        private void AddActionColumns()
        {
            // Pentru hotel
            if (ownerType == "H" && dgvHotelReservations.Columns["Action"] == null)
            {
                DataGridViewButtonColumn actionColumn = new DataGridViewButtonColumn();
                actionColumn.Name = "Action";
                actionColumn.HeaderText = "Action";
                actionColumn.Text = "Action";
                actionColumn.UseColumnTextForButtonValue = false; // Schimbat în false pentru text personalizat
                actionColumn.Width = 120;
                dgvHotelReservations.Columns.Add(actionColumn);
            }

            // Pentru restaurant
            if (ownerType == "R" && dgvRestaurantReservations.Columns["Action"] == null)
            {
                DataGridViewButtonColumn actionColumn = new DataGridViewButtonColumn();
                actionColumn.Name = "Action";
                actionColumn.HeaderText = "Action";
                actionColumn.Text = "Action";
                actionColumn.UseColumnTextForButtonValue = false; // Schimbat în false pentru text personalizat
                actionColumn.Width = 120;
                dgvRestaurantReservations.Columns.Add(actionColumn);
            }
        }

        private void AddEventHandlers()
        {
            btnUpdateHotelName.Click += BtnUpdateHotelName_Click;
            btnUpdateRestaurantName.Click += BtnUpdateRestaurantName_Click;
            btnUpdateCateringName.Click += BtnUpdateCateringName_Click;

            dgvHotelReservations.CellClick += DgvHotelReservations_CellClick;
            dgvRestaurantReservations.CellClick += DgvRestaurantReservations_CellClick;
        }

        private void DgvHotelReservations_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Verifică dacă click-ul este pe o celulă validă și pe coloana Action
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 &&
                dgvHotelReservations.Columns[e.ColumnIndex].Name == "Action")
            {
                try
                {
                    int roomNumber = Convert.ToInt32(dgvHotelReservations.Rows[e.RowIndex].Cells["Number"].Value);
                    string dateInterval = dgvHotelReservations.Rows[e.RowIndex].Cells["Occupied"].Value?.ToString();

                    // Doar pentru camerele ocupate - șterge rezervarea
                    if (!string.IsNullOrEmpty(dateInterval))
                    {
                        DeleteRoomReservation(roomNumber, dateInterval);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error processing room action: " + ex.Message);
                }
            }
        }

        private void DgvRestaurantReservations_CellClick(object sender, DataGridViewCellEventArgs e)
        { // Verifică dacă click-ul este pe o celulă validă și pe coloana Action
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 &&
                dgvRestaurantReservations.Columns[e.ColumnIndex].Name == "Action")
            {
                try
                {
                    int tableNumber = Convert.ToInt32(dgvRestaurantReservations.Rows[e.RowIndex].Cells["Number"].Value);
                    string dateInterval = dgvRestaurantReservations.Rows[e.RowIndex].Cells["Occupied"].Value?.ToString();
                    if (!string.IsNullOrEmpty(dateInterval) && dateInterval != "Available")

                    {    
                            DeleteTableReservation(tableNumber, dateInterval);
                    }
                    else
                    {
                        // Pentru mesele disponibile - setează în mentenanță
                        // SetTableMaintenance(tableNumber);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error processing table action: " + ex.Message);
                }
            }
        }

     
        private void DeleteRoomReservation(int roomNumber, string intervalToDelete)
        {
            DialogResult result = MessageBox.Show($"Delete reservation '{intervalToDelete}' for room {roomNumber}?",
                                                "Delete Reservation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    try
                    {
                        con.Open();
                        // Obține stringul complet de rezervări pentru camera respectivă
                        SqlCommand selectCmd = new SqlCommand(@"SELECT Occupied FROM Rooms 
                                                             WHERE Name = @number 
                                                             AND H_id = (SELECT Id FROM Hotel WHERE Owner = @owner)", con);
                        selectCmd.Parameters.AddWithValue("@number", roomNumber);
                        selectCmd.Parameters.AddWithValue("@owner", ownerId);

                        string currentOccupied = selectCmd.ExecuteScalar()?.ToString();

                        if (!string.IsNullOrEmpty(currentOccupied))
                        {
                            // Împarte intervalele și elimină intervalul specificat
                            var intervals = currentOccupied.Split(';').Where(x => !string.IsNullOrWhiteSpace(x)).ToList();
                            intervals.Remove(intervalToDelete);

                            // Reconstituie stringul sau setează NULL dacă nu mai sunt intervale
                            string newOccupied = intervals.Count > 0 ? string.Join(";", intervals) : null;

                            // Actualizează baza de date
                            SqlCommand updateCmd = new SqlCommand(@"UPDATE Rooms 
                                                                  SET Occupied = @newOccupied 
                                                                  WHERE Name = @number 
                                                                  AND H_id = (SELECT Id FROM Hotel WHERE Owner = @owner)", con);
                            updateCmd.Parameters.AddWithValue("@newOccupied", (object)newOccupied ?? DBNull.Value);
                            updateCmd.Parameters.AddWithValue("@number", roomNumber);
                            updateCmd.Parameters.AddWithValue("@owner", ownerId);

                            int rowsAffected = updateCmd.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show($"Reservation {intervalToDelete} for room {roomNumber} has been deleted");
                                LoadHotelData(); // Refresh data
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error deleting reservation: " + ex.Message);

                    }
                }
            }
        }

        private void DeleteTableReservation(int tableNumber, string intervalToDelete)
        {
            DialogResult result = MessageBox.Show($"Delete reservation '{intervalToDelete}' for table {tableNumber}?",
                                                "Delete Reservation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    try
                    {
                        con.Open();

                        // Obține stringul complet de rezervări pentru masa respectivă
                        SqlCommand selectCmd = new SqlCommand(@"SELECT Occupied FROM Tables 
                                                             WHERE Name = @number 
                                                             AND R_id = (SELECT Id FROM Restaurant WHERE Owner = @owner)", con);
                        selectCmd.Parameters.AddWithValue("@number", tableNumber);
                        selectCmd.Parameters.AddWithValue("@owner", ownerId);

                        string currentOccupied = selectCmd.ExecuteScalar()?.ToString();

                        if (!string.IsNullOrEmpty(currentOccupied))
                        {
                            // Împarte intervalele și elimină intervalul specificat
                            var intervals = currentOccupied.Split(';').Where(x => !string.IsNullOrWhiteSpace(x)).ToList();
                            intervals.Remove(intervalToDelete);

                            // Reconstituie stringul sau setează NULL dacă nu mai sunt intervale
                            string newOccupied = intervals.Count > 0 ? string.Join(";", intervals) : null;

                            // Actualizează baza de date
                            SqlCommand updateCmd = new SqlCommand(@"UPDATE Tables 
                                                                  SET Occupied = @newOccupied 
                                                                  WHERE Name = @number 
                                                                  AND R_id = (SELECT Id FROM Restaurant WHERE Owner = @owner)", con);
                            updateCmd.Parameters.AddWithValue("@newOccupied", (object)newOccupied ?? DBNull.Value);
                            updateCmd.Parameters.AddWithValue("@number", tableNumber);
                            updateCmd.Parameters.AddWithValue("@owner", ownerId);

                            int rowsAffected = updateCmd.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show($"Reservation {intervalToDelete} for table {tableNumber} has been deleted");
                                LoadRestaurantData(); // Refresh data
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error deleting reservation: " + ex.Message);
                    }
                }
            }
        }


        private void LoadHotelData()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    // Încarcă numele hotelului
                    SqlCommand cmd = new SqlCommand("SELECT Name FROM Hotel WHERE Owner = @owner", con);
                    cmd.Parameters.AddWithValue("@owner", ownerId);
                    txtHotelName.Text = cmd.ExecuteScalar()?.ToString();

                    hOwnerBox.Text = ownerId;

                    // Încarcă camerele și procesează intervalele de rezervare
                    cmd = new SqlCommand(@"SELECT r.Name AS Number, r.Type, r.Occupied FROM Rooms r 
                                 WHERE r.H_id = (SELECT Id FROM Hotel WHERE Owner = @owner)
                                 AND r.Occupied IS NOT NULL AND r.Occupied != ''
                                 ORDER BY r.Number", con);
                    cmd.Parameters.AddWithValue("@owner", ownerId);

                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Columns.Add("Number", typeof(int));
                    dt.Columns.Add("Type", typeof(string));
                    dt.Columns.Add("Occupied", typeof(string));

                    while (reader.Read())


                    {
                        int roomNumber = Convert.ToInt32(reader["Number"]);
                        string roomType = reader["Type"].ToString();
                        string occupiedString = reader["Occupied"]?.ToString();

                        // Împarte intervalele și adaugă o linie pentru fiecare
                        var intervals = occupiedString.Split(';').Where(x => !string.IsNullOrWhiteSpace(x));
                        foreach (string interval in intervals)
                        {
                            dt.Rows.Add(roomNumber, roomType, interval.Trim());
                        }

                    }
                    reader.Close();

                    // Setează sursa de date
                    dgvHotelReservations.DataSource = dt;

                    // Adaugă coloana Action după încărcarea datelor
                    AddActionColumns();

                    // Actualizează butoanele
                    UpdateHotelActionButtons();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading hotel data: " + ex.Message);
                }
            }
        }

        private void dgvHotelReservations_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            UpdateHotelActionButtons();
        }

        private void UpdateHotelActionButtons()
        {
            foreach (DataGridViewRow row in dgvHotelReservations.Rows)
            {
                if (!row.IsNewRow && dgvHotelReservations.Columns["Action"] != null)
                {
                    // Toate rândurile vor avea fundal roșu și butonul "Delete Reservation"
                    row.DefaultCellStyle.BackColor = Color.LightCoral;
                    row.Cells["Action"].Value = "Delete Reservation";
                }
            }
        }


        private void LoadRestaurantData()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    // Încarcă numele restaurantului
                    SqlCommand cmd = new SqlCommand("SELECT Name FROM Restaurant WHERE Owner = @owner", con);
                    cmd.Parameters.AddWithValue("@owner", ownerId);
                    txtRestaurantName.Text = cmd.ExecuteScalar()?.ToString();

                    rOwnerBox.Text = ownerId;

                    // Încarcă mesele și procesează intervalele de rezervare
                    cmd = new SqlCommand(@"SELECT t.Name AS Number, t.Type, t.Occupied FROM Tables t 				
                                         WHERE t.R_id = (SELECT Id FROM Restaurant WHERE Owner = @owner)
                                         ORDER BY t.Name", con);
                    cmd.Parameters.AddWithValue("@owner", ownerId);

                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Columns.Add("Number", typeof(int));
                    dt.Columns.Add("Type", typeof(string));
                    dt.Columns.Add("Occupied", typeof(string));

                    while (reader.Read())

                    {
                        int tableNumber = Convert.ToInt32(reader["Number"]);
                        string tableType = reader["Type"].ToString();
                        string occupiedString = reader["Occupied"]?.ToString();

                        if (!string.IsNullOrEmpty(occupiedString))
                        {
                            var intervals = occupiedString.Split(';').Where(x => !string.IsNullOrWhiteSpace(x));
                            foreach (string interval in intervals)
                            {
                                dt.Rows.Add(tableNumber, tableType, interval.Trim());
                                dgvRestaurantReservations.DataSource = dt;

                                // Adaugă coloana Action după încărcarea datelor
                                AddActionColumns();

                                // Actualizează butoanele
                                UpdateRestaurantActionButtons();
                            }

                        }
                    
                    }
                    reader.Close();
                  
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading restaurant data: " + ex.Message);
                }
            }
        }

        private void dgvRestaurantReservations_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            UpdateRestaurantActionButtons();
        }

        private void UpdateRestaurantActionButtons()
        {
            foreach (DataGridViewRow row in dgvRestaurantReservations.Rows)
            {
                if (!row.IsNewRow && dgvRestaurantReservations.Columns["Action"] != null)
                {
                    var value = row.Cells["Occupied"].Value?.ToString();
                    row.DefaultCellStyle.BackColor = Color.LightCoral;
                    row.Cells["Action"].Value = "Delete Reservation";
                }
            }
        }

        private void LoadCateringData()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    // Încarcă numele serviciului de catering
                    SqlCommand cmd = new SqlCommand("SELECT Name FROM Catering WHERE Owner = @owner", con);
                    cmd.Parameters.AddWithValue("@owner", ownerId);
                    businessName = cmd.ExecuteScalar()?.ToString();
                    txtCateringName.Text = businessName;
                    cOwnerBox.Text = ownerId;
                    cmd = new SqlCommand("SELECT PhoneNr FROM Catering WHERE Owner = @owner", con);
                    cmd.Parameters.AddWithValue("@owner", ownerId);
                    phoneBox.Text = cmd.ExecuteScalar()?.ToString();
                    // Pentru catering, afișăm doar un mesaj informativ
                    DataTable dt = new DataTable();
                    dt.Columns.Add("Information");
                    dt.Rows.Add("Catering services do not have rooms or tables to manage.");
                    dt.Rows.Add("This section is for updating the catering service name only.");
                    dgvCateringReservations.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading catering data: " + ex.Message);
                }
            }
        }

        private void BtnUpdateHotelName_Click(object sender, EventArgs e)
        {
            UpdateBusinessName("Hotel", txtHotelName.Text);
        }

        private void BtnUpdateRestaurantName_Click(object sender, EventArgs e)
        {
            UpdateBusinessName("Restaurant", txtRestaurantName.Text);
        }

        private void BtnUpdateCateringName_Click(object sender, EventArgs e)
        {
            UpdateBusinessName("Catering", txtCateringName.Text);
        }

        private void UpdateBusinessName(string businessType, string newName)
        {
            if (string.IsNullOrWhiteSpace(newName))
            {
                MessageBox.Show("Please enter a name");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand($"UPDATE {businessType} SET Name = @name WHERE Owner = @owner", con);
                    cmd.Parameters.AddWithValue("@name", newName);
                    cmd.Parameters.AddWithValue("@owner", ownerId);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show($"{businessType} name updated successfully!");
                        businessName = newName;
                    }
                    else
                    {
                        MessageBox.Show("Update failed. No rows affected.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating name: " + ex.Message);
                }
            }
        }
        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            signInPage.Show();
        }

        private void signOutBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void signOutBtn1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void signOutBtn2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void DeleteBusiness(string businessType)
        {
            DialogResult dialogResult = MessageBox.Show($"Are you sure you want to delete this {businessType}?", "", MessageBoxButtons.YesNo);
            if (dialogResult == DialogResult.Yes)
            {
                try
                {
                    SqlConnection con = new SqlConnection(connectionString);
                    con.Open();
                    SqlCommand cmd = new SqlCommand($"DELETE FROM {businessType} WHERE Owner = {ownerId}", con);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show($"{businessType} deleted successfully!");
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Delete failed.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting business: " + ex.Message);
                }
            }
        }

        private void deleteHBtn_Click(object sender, EventArgs e)
        {
            DeleteBusiness("Hotel");
        }

        private void deleteRBtn_Click(object sender, EventArgs e)
        {
            DeleteBusiness("Restaurant");
        }

        private void deleteCBtn_Click(object sender, EventArgs e)
        {
            DeleteBusiness("Catering");
        }

        private void udpCateringBtn_Click(object sender, EventArgs e)
        {
            int index = cateringOptBox.SelectedIndex;
            if (index != -1)
            {
                string selectedItem = cateringOptBox.Items[index].ToString();
                int id = selectedItem[0] - '0';
                SqlConnection con = new SqlConnection(connectionString);
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand($"UPDATE Hotel SET C_id = {id} WHERE Owner = @owner ", con);
                    cmd.Parameters.AddWithValue("@owner", ownerId);
                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Hotel catering company updated successfully!");
                    }
                    else
                    {
                        MessageBox.Show("Update failed. No rows affected.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating catering company: " + ex.Message);
                }
            }
        }

        private void UpdateOwnerName(string businessType, string newOwner)
        {
            if (string.IsNullOrWhiteSpace(newOwner))
            {
                MessageBox.Show("Please enter a name");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand($"UPDATE {businessType} SET Owner = @newOwner WHERE Owner = @owner", con);
                    cmd.Parameters.AddWithValue("@newOwner", newOwner);
                    cmd.Parameters.AddWithValue("@owner", ownerId);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    con.Close();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show($"{businessType} name updated successfully!");
                    }
                    else
                    {
                        MessageBox.Show("Update failed. No rows affected.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating name: " + ex.Message);
                }
            }
        }

        private void updHOwnerBtn_Click(object sender, EventArgs e)
        {
            UpdateOwnerName("Hotel", hOwnerBox.Text);
        }

        private void updROwnerBtn_Click(object sender, EventArgs e)
        {
            UpdateOwnerName("Restaurant", rOwnerBox.Text);
        }

        private void updCOwnerBtn_Click(object sender, EventArgs e)
        {
            UpdateOwnerName("Catering", cOwnerBox.Text);
        }

        private void addRoomBtn_Click(object sender, EventArgs e)
        {
            RoomsTablesForm roomsForm = new RoomsTablesForm('r', businessName);
            roomsForm.Show();
            roomsForm.FormClosed += new FormClosedEventHandler(roomsTablesFormClosed);
        }
       
        private void addTableBtn_Click(object sender, EventArgs e)
        {
            RoomsTablesForm roomsForm = new RoomsTablesForm('t', businessName);
            roomsForm.Show();
            roomsForm.FormClosed += new FormClosedEventHandler(roomsTablesFormClosed);
        }


        void roomsTablesFormClosed(object sender, FormClosedEventArgs e)
        {
            switch (ownerType)
            {
                case "H": // Hotel owner
                    LoadHotelData();
                    break;

                case "R": // Restaurant owner
                    LoadRestaurantData();
                    break;
            }
        }

        private void updtPhoneBtn_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlCommand addCatering = new SqlCommand("INSERT INTO [Catering] (PhoneNr) VALUES (@nr) WHERE Name Like @name", con);
                addCatering.Parameters.AddWithValue("@name", businessName);
                addCatering.Parameters.AddWithValue("@nr", phoneBox.Text);
                con.Close();
            }

        }
    }
}