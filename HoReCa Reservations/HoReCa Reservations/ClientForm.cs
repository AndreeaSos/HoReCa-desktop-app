using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace HoReCa_Reservations
{
    public partial class ClientForm : Form
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Database.mdf;Integrated Security=True";
        Form signInPage;
        private int currentHotelId = -1;
        private int currentRestaurantId = -1;

        public ClientForm(Form signInPage)
        {
            InitializeComponent();
            AddEventHandlers();
            fillComboBox();
            this.signInPage = signInPage;
        }

        private void fillComboBox()
        {
            hNameBox.Items.Clear();
            rNameBox.Items.Clear();
            cNameBox.Items.Clear();
            SqlConnection con = new SqlConnection(connectionString);
            con.Open();

            SqlCommand hcommand = new SqlCommand("SELECT h.Id, h.Name FROM Hotel h ", con);
            SqlCommand rcommand = new SqlCommand("SELECT r.Id, r.Name FROM Restaurant r ", con);
            SqlCommand ccommand = new SqlCommand("SELECT c.Id, c.Name FROM Catering c", con);

            SqlDataReader sqlReader = hcommand.ExecuteReader();
            while (sqlReader.Read())
            {
                hNameBox.Items.Add(sqlReader[0].ToString() + " - " + sqlReader[1].ToString());
            }
            sqlReader.Close();

            sqlReader = rcommand.ExecuteReader();
            while (sqlReader.Read())
            {
                rNameBox.Items.Add(sqlReader[0].ToString() + " - " + sqlReader[1].ToString());
            }
            sqlReader.Close();

            sqlReader = ccommand.ExecuteReader();
            while (sqlReader.Read())
            {
                cNameBox.Items.Add(sqlReader[0].ToString() + " - " + sqlReader[1].ToString());
            }
            sqlReader.Close();
            con.Close();
        }

        private void AddEventHandlers()
        {
            dateTimePicker1.MinDate = DateTime.Now;
            dateTimePicker2.MinDate = DateTime.Now;
            restaurantDatePicker.MinDate = DateTime.Now;
            btnHotelReserve.Click += BtnHotelReserve_Click;
            btnRestaurantReserve.Click += BtnRestaurantReserve_Click;
            btnCateringRequest.Click += BtnCateringRequest_Click;

            dgvHotelRooms.CellClick += DgvHotelRooms_CellClick;
            dgvRestaurantTables.CellClick += DgvRestaurantTables_CellClick;

            hNameBox.SelectedIndexChanged += (s, e) =>
            {
                if (hNameBox.SelectedIndex >= 0)
                {
                    string selectedItem = hNameBox.Items[hNameBox.SelectedIndex].ToString();
                    currentHotelId = Convert.ToInt32(selectedItem.Substring(0, selectedItem.IndexOf("-")).Trim());
                    LoadHotelRooms(currentHotelId);
                }
            };

            rNameBox.SelectedIndexChanged += (s, e) =>
            {
                if (rNameBox.SelectedIndex >= 0)
                {
                    string selectedItem = rNameBox.Items[rNameBox.SelectedIndex].ToString();
                    currentRestaurantId = Convert.ToInt32(selectedItem.Substring(0, selectedItem.IndexOf("-")).Trim());
                    LoadRestaurantTables(currentRestaurantId);
                }
            };

            cNameBox.SelectedIndexChanged += (s, e) =>
            {
                if (cNameBox.SelectedIndex >= 0)
                {
                    string selectedItem = cNameBox.Items[cNameBox.SelectedIndex].ToString();
                    int currentCateringId = Convert.ToInt32(selectedItem.Substring(0, selectedItem.IndexOf("-")).Trim());
                    LoadCateringPhone(currentCateringId);
                }
                else
                {
                    txtCateringPhone.Text = "";
                }
            };

            dateTimePicker1.ValueChanged += (s, e) =>
            {
                if (dateTimePicker1.Value >= dateTimePicker2.Value)
                {
                    dateTimePicker2.Value = dateTimePicker1.Value.AddDays(1);
                }
                if (currentHotelId > 0)
                {
                    LoadHotelRooms(currentHotelId);
                }
            };

            dateTimePicker2.ValueChanged += (s, e) =>
            {
                if (dateTimePicker2.Value <= dateTimePicker1.Value)
                {
                    dateTimePicker1.Value = dateTimePicker2.Value.AddDays(-1);
                }
                if (currentHotelId > 0)
                {
                    LoadHotelRooms(currentHotelId);
                }
            };

            if (restaurantDatePicker != null && restaurantTimePicker != null)
            {
                restaurantDatePicker.ValueChanged += (s, e) =>
                {
                    if (currentRestaurantId > 0)
                    {
                        LoadRestaurantTables(currentRestaurantId);
                    }
                };

                restaurantTimePicker.ValueChanged += (s, e) =>
                {
                    if (currentRestaurantId > 0)
                    {
                        LoadRestaurantTables(currentRestaurantId);
                    }
                };

                restaurantTimePicker.Format = DateTimePickerFormat.Custom;
                restaurantTimePicker.CustomFormat = "HH:mm";
                restaurantTimePicker.ShowUpDown = true;
            }
        }

        private void BtnHotelReserve_Click(object sender, EventArgs e)
        {
            int index = hNameBox.SelectedIndex;
            if (index == -1)
            {
                MessageBox.Show("Please select a hotel!");
                return;
            }
            string selectedItem = hNameBox.Items[index].ToString();
            int hId = Convert.ToInt32(selectedItem.Substring(0, selectedItem.IndexOf("-")).Trim());
            LoadHotelRooms(hId);
        }

        private void BtnRestaurantReserve_Click(object sender, EventArgs e)
        {
            int index = rNameBox.SelectedIndex;
            if (index == -1)
            {
                MessageBox.Show("Please select a restaurant!");
                return;
            }
            string selectedItem = rNameBox.Items[index].ToString();
            int rId = Convert.ToInt32(selectedItem.Substring(0, selectedItem.IndexOf("-")).Trim());
            LoadRestaurantTables(rId);
        }

        private void BtnCateringRequest_Click(object sender, EventArgs e)
        {
            int index = cNameBox.SelectedIndex;
            if (index == -1)
            {
                MessageBox.Show("Please select a catering service!");
                return;
            }
            string selectedItem = cNameBox.Items[index].ToString();
            int cId = Convert.ToInt32(selectedItem.Substring(0, selectedItem.IndexOf("-")).Trim());

            CheckCateringService(cId);
        }

        private void LoadHotelRooms(int hId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(@"SELECT r.Number, r.Type, r.Occupied, r.Name,r.Price
                                                   FROM Rooms r 
                                                   JOIN Hotel h ON r.H_id = h.Id
                                                   WHERE h.Id = @hId
                                                   ORDER BY r.Name", con);
                    cmd.Parameters.AddWithValue("@hId", hId);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("Hotel not found or no rooms available!");
                        return;
                    }

                    DateTime checkInDate = dateTimePicker1.Value.Date;
                    DateTime checkOutDate = dateTimePicker2.Value.Date;

                    DataTable displayDt = new DataTable();
                    displayDt.Columns.Add("Room", typeof(string));
                    displayDt.Columns.Add("Type", typeof(string));
                    displayDt.Columns.Add("Status", typeof(string));
                    displayDt.Columns.Add("Price/Night", typeof(string));

                    foreach (DataRow row in dt.Rows)
                    {
                        int roomId = Convert.ToInt32(row["Number"]);
                        string roomName = row["Name"].ToString();
                        string roomType = row["Type"].ToString();
                        string occupiedValue = row["Occupied"] != DBNull.Value ? row["Occupied"].ToString() : null;
                        int pricePerNight = Convert.ToInt32(row["Price"]);

                        bool isAvailable = true;

                        if (!string.IsNullOrEmpty(occupiedValue))
                        {
                            string[] reservations = occupiedValue.Split(';');

                            foreach (string reservation in reservations)
                            {
                                if (!string.IsNullOrEmpty(reservation.Trim()))
                                {
                                    if (IsHotelDateRangeConflict(reservation.Trim(), checkInDate, checkOutDate))
                                    {
                                        isAvailable = false;
                                        break;
                                    }
                                }
                            }
                        }

                        displayDt.Rows.Add(
                            roomName,
                            roomType,
                            isAvailable ? "Available" : "Occupied",
                            $"{pricePerNight :0} RON"
                        );
                    }

                    dgvHotelRooms.DataSource = displayDt;

                    foreach (DataGridViewRow row in dgvHotelRooms.Rows)
                    {
                        if (row.Cells["Status"].Value.ToString() == "Occupied")
                        {
                            row.DefaultCellStyle.BackColor = Color.LightCoral;
                        }
                        else
                        {
                            row.DefaultCellStyle.BackColor = Color.LightGreen;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading hotel rooms: " + ex.Message);
                }
            }
        }

        private bool IsHotelDateRangeConflict(string reservationPeriod, DateTime checkInDate, DateTime checkOutDate)
        {
            try
            {
                string[] dateParts = reservationPeriod.Split('-');
                if (dateParts.Length != 2)
                    return false;

                DateTime existingCheckIn = DateTime.ParseExact(dateParts[0].Trim(), "dd.MM.yyyy", null);
                DateTime existingCheckOut = DateTime.ParseExact(dateParts[1].Trim(), "dd.MM.yyyy", null);

                return (checkInDate < existingCheckOut && checkOutDate > existingCheckIn);
            }
            catch
            {
                return false;
            }
        }

        private void LoadRestaurantTables(int rId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(@"SELECT t.Number, t.Type, t.Occupied
                                                   FROM Tables t 
                                                   JOIN Restaurant r ON t.R_id = r.Id
                                                   WHERE r.Id = @rId
                                                   ORDER BY t.Number", con);
                    cmd.Parameters.AddWithValue("@rId", rId);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("Restaurant not found or no tables available!");
                        return;
                    }

                    DateTime reservationDateTime;

                    if (restaurantDatePicker != null && restaurantTimePicker != null)
                    {
                        reservationDateTime = restaurantDatePicker.Value.Date.Add(restaurantTimePicker.Value.TimeOfDay);
                    }
                    else
                    {
                        reservationDateTime = dateTimePicker1.Value.Date.AddHours(19);
                    }

                    DataTable displayDt = new DataTable();
                    displayDt.Columns.Add("Number", typeof(int));
                    displayDt.Columns.Add("Type", typeof(string));
                    displayDt.Columns.Add("Status", typeof(string));
                    displayDt.Columns.Add("ReservationTimes", typeof(string));

                    foreach (DataRow row in dt.Rows)
                    {
                        int tableNumber = Convert.ToInt32(row["Number"]);
                        string tableType = row["Type"].ToString();
                        string occupiedValue = row["Occupied"] != DBNull.Value ? row["Occupied"].ToString() : null;

                        bool isAvailable = true;
                        List<string> reservationTimes = new List<string>();

                        if (!string.IsNullOrEmpty(occupiedValue))
                        {
                            string[] reservations = occupiedValue.Split(';');

                            foreach (string reservation in reservations)
                            {
                                if (!string.IsNullOrEmpty(reservation.Trim()))
                                {
                                    reservationTimes.Add(reservation.Trim());

                                    if (IsRestaurantTimeConflict(reservation.Trim(), reservationDateTime))
                                    {
                                        isAvailable = false;
                                    }
                                }
                            }
                        }

                        displayDt.Rows.Add(
                            tableNumber,
                            tableType,
                            isAvailable ? "Available" : "Occupied",
                            string.Join(", ", reservationTimes)
                        );
                    }

                    dgvRestaurantTables.DataSource = displayDt;
                    if (dgvRestaurantTables.Columns.Contains("ReservationTimes"))
                    {
                        dgvRestaurantTables.Columns["ReservationTimes"].Visible = false;
                    }

                    foreach (DataGridViewRow row in dgvRestaurantTables.Rows)
                    {
                        if (row.Cells["Status"].Value.ToString() == "Occupied")
                        {
                            row.DefaultCellStyle.BackColor = Color.LightCoral;
                        }
                        else
                        {
                            row.DefaultCellStyle.BackColor = Color.LightGreen;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading restaurant tables: " + ex.Message);
                }
            }
        }

        private bool IsRestaurantTimeConflict(string reservationTimeStr, DateTime requestedTime)
        {
            try
            {
                DateTime existingReservation = DateTime.ParseExact(reservationTimeStr, "dd.MM.yyyy HH:mm", null);

                // Each reservation lasts exactly 2 hours
                const int reservationHours = 2;

                DateTime existingEnd = existingReservation.AddHours(reservationHours);
                DateTime newEnd = requestedTime.AddHours(reservationHours);

                return (requestedTime < existingEnd && newEnd > existingReservation);
            }
            catch
            {
                return false;
            }
        }
        private void LoadCateringPhone(int cId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT PhoneNr FROM Catering WHERE Id = @cId", con);
                    cmd.Parameters.AddWithValue("@cId", cId);

                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        txtCateringPhone.Text = "0" + result.ToString(); // Add 0 for the number
                    }
                    else
                    {
                        txtCateringPhone.Text = "";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading catering phone: " + ex.Message);
                }
            }
        }

        private void CheckCateringService(int cId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT Name, PhoneNr FROM Catering WHERE Id = @cId", con);
                    cmd.Parameters.AddWithValue("@cId", cId);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        string cateringName = reader["Name"].ToString();
                        string phoneNumber = reader["PhoneNr"].ToString();

                        lblCateringInfo.Text = $"Catering service '{cateringName}' is available! Contact them at: 0{phoneNumber} for reservations.";
                        lblCateringInfo.ForeColor = Color.Green;
                    }
                    else
                    {
                        lblCateringInfo.Text = $"Catering service not found.";
                        lblCateringInfo.ForeColor = Color.Red;
                    }

                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error checking catering service: " + ex.Message);
                }
            }
        }
        private int GetRoomPriceByName(string roomName, int hotelId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT Price FROM Rooms WHERE Name = @name AND H_id = @hotelId", con);
                    cmd.Parameters.AddWithValue("@name", roomName);
                    cmd.Parameters.AddWithValue("@hotelId", hotelId);

                    object result = cmd.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : 0;
                }
                catch
                {
                    return 0;
                }
            }
        }

        private int GetRoomIdByName(string roomName, int hotelId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT Number FROM Rooms WHERE Name = @name AND H_id = @hotelId", con);
                    cmd.Parameters.AddWithValue("@name", roomName);
                    cmd.Parameters.AddWithValue("@hotelId", hotelId);

                    object result = cmd.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : 0;
                }
                catch
                {
                    return 0;
                }
            }
        }

        private void DgvHotelRooms_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0)
                    return;

                if (e.ColumnIndex == 0)
                {
                    string roomName = dgvHotelRooms.Rows[e.RowIndex].Cells["Room"].Value.ToString();
                    int roomId = GetRoomIdByName(roomName, currentHotelId);

                    int index = hNameBox.SelectedIndex;
                    if (index == -1)
                    {
                        MessageBox.Show("Please select a hotel first!");
                        return;
                    }

                    string selectedItem = hNameBox.Items[index].ToString();
                    string hotelName = selectedItem.Substring(selectedItem.IndexOf("-") + 1).Trim();
                    int hotelId = Convert.ToInt32(selectedItem.Substring(0, selectedItem.IndexOf("-")).Trim());

                    string status = dgvHotelRooms.Rows[e.RowIndex].Cells["Status"].Value.ToString();
                    bool isAvailable = (status == "Available");

                    if (!isAvailable)
                    {
                        DialogResult dr = MessageBox.Show(
                            "This room is currently occupied for the selected dates. Would you like to choose different dates?",
                            "Room Occupied",
                            MessageBoxButtons.YesNo);

                        if (dr == DialogResult.No)
                        {
                            return;
                        }
                        else
                        {
                            MessageBox.Show("Please select different dates and try again.");
                            return;
                        }
                    }

                    int pricePerNight = GetRoomPriceByName(roomName, hotelId);
                    int numberOfNights = (dateTimePicker2.Value.Date - dateTimePicker1.Value.Date).Days;
                    int totalPrice = pricePerNight * numberOfNights;

                    DialogResult result = MessageBox.Show(
                        $"Do you want to reserve room {roomName} at {hotelName}?\n\n" +
                        $"Period: {dateTimePicker1.Value.ToString("dd.MM.yyyy")} to {dateTimePicker2.Value.ToString("dd.MM.yyyy")}\n" +
                        $"Price per night: {pricePerNight} RON\n" +
                        $"Number of nights: {numberOfNights}\n" +
                        $"Total cost: {totalPrice} RON",
                        "Confirm Reservation",
                        MessageBoxButtons.YesNo);

                    if (result == DialogResult.Yes)
                    {
                        ReserveHotelRoom(hotelId, roomId);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error processing reservation: " + ex.Message);
            }
        }

        private void DgvRestaurantTables_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0)
                    return;

                if (e.ColumnIndex == 0)
                {
                    int tableNumber = Convert.ToInt32(dgvRestaurantTables.Rows[e.RowIndex].Cells["Number"].Value);

                    int index = rNameBox.SelectedIndex;
                    if (index == -1)
                    {
                        MessageBox.Show("Please select a restaurant first!");
                        return;
                    }

                    string selectedItem = rNameBox.Items[index].ToString();
                    string restaurantName = selectedItem.Substring(selectedItem.IndexOf("-") + 1).Trim();
                    int restaurantId = Convert.ToInt32(selectedItem.Substring(0, selectedItem.IndexOf("-")).Trim());

                    string status = dgvRestaurantTables.Rows[e.RowIndex].Cells["Status"].Value.ToString();
                    bool isAvailable = (status == "Available");

                    if (!isAvailable)
                    {
                        DialogResult dr = MessageBox.Show(
                            "This table is currently occupied for the selected time. Would you like to choose a different time?",
                            "Table Occupied",
                            MessageBoxButtons.YesNo);

                        if (dr == DialogResult.No)
                        {
                            return;
                        }
                        else
                        {
                            MessageBox.Show("Please select a different time and try again.");
                            return;
                        }
                    }

                    DateTime reservationTime;
                    string timeStr;

                    if (restaurantDatePicker != null && restaurantTimePicker != null)
                    {
                        reservationTime = restaurantDatePicker.Value.Date.Add(restaurantTimePicker.Value.TimeOfDay);
                        timeStr = reservationTime.ToString("dd.MM.yyyy HH:mm");
                    }
                    else
                    {
                        timeStr = Microsoft.VisualBasic.Interaction.InputBox(
                            "Please enter the time for your reservation (HH:MM):",
                            "Reservation Time",
                            "19:00");

                        if (string.IsNullOrEmpty(timeStr))
                        {
                            return; 
                        }

                        try
                        {
                            DateTime parsedTime;
                            if (DateTime.TryParse(timeStr, out parsedTime))
                            {
                                reservationTime = dateTimePicker1.Value.Date.Add(parsedTime.TimeOfDay);
                            }
                            else
                            {
                                TimeSpan timeSpan;
                                if (TimeSpan.TryParse(timeStr, out timeSpan))
                                {
                                    reservationTime = dateTimePicker1.Value.Date.Add(timeSpan);
                                }
                                else
                                {
                                    MessageBox.Show("Invalid time format. Please enter time in HH:MM format.");
                                    return;
                                }
                            }

                            timeStr = reservationTime.ToString("dd.MM.yyyy HH:mm");
                        }
                        catch
                        {
                            MessageBox.Show("Invalid time format. Please enter time in HH:MM format.");
                            return;
                        }
                    }

                    DialogResult result = MessageBox.Show(
                        $"Do you want to reserve table {tableNumber} at {restaurantName} for {timeStr}?",
                        "Confirm Reservation",
                        MessageBoxButtons.YesNo);

                    if (result == DialogResult.Yes)
                    {
                        ReserveRestaurantTable(restaurantId, tableNumber, reservationTime);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error processing reservation: " + ex.Message);
            }
        }

        private void ReserveHotelRoom(int hotelId, int roomNumber)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();

                    string newReservation = $"{dateTimePicker1.Value.ToString("dd.MM.yyyy")}-{dateTimePicker2.Value.ToString("dd.MM.yyyy")}";

                    SqlCommand getCmd = new SqlCommand(
                        "SELECT Occupied FROM Rooms WHERE Number = @number AND H_id = @hotelId",
                        con);
                    getCmd.Parameters.AddWithValue("@number", roomNumber);
                    getCmd.Parameters.AddWithValue("@hotelId", hotelId);

                    object currentValue = getCmd.ExecuteScalar();
                    string occupiedValue = (currentValue != DBNull.Value && currentValue != null) ?
                                           currentValue.ToString() : "";

                    if (!string.IsNullOrEmpty(occupiedValue))
                    {
                        occupiedValue += ";" + newReservation;
                    }
                    else
                    {
                        occupiedValue = newReservation;
                    }

                    SqlCommand updateCmd = new SqlCommand(
                        "UPDATE Rooms SET Occupied = @occupiedValue WHERE Number = @number AND H_id = @hotelId",
                        con);
                    updateCmd.Parameters.AddWithValue("@occupiedValue", occupiedValue);
                    updateCmd.Parameters.AddWithValue("@number", roomNumber);
                    updateCmd.Parameters.AddWithValue("@hotelId", hotelId);
                    int rowsAffected = updateCmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show($"Room {roomNumber} reserved successfully for period {newReservation}!");
                        LoadHotelRooms(hotelId); // Refresh
                    }
                    else
                    {
                        MessageBox.Show("Failed to reserve the room.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error reserving room: " + ex.Message);
                }
            }
        }

        private void ReserveRestaurantTable(int restaurantId, int tableNumber, DateTime reservationTime)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();

                    string newReservation = reservationTime.ToString("dd.MM.yyyy HH:mm");

                    SqlCommand getCmd = new SqlCommand(
                        "SELECT Occupied FROM Tables WHERE Number = @number AND R_id = @restaurantId",
                        con);
                    getCmd.Parameters.AddWithValue("@number", tableNumber);
                    getCmd.Parameters.AddWithValue("@restaurantId", restaurantId);

                    object currentValue = getCmd.ExecuteScalar();
                    string occupiedValue = (currentValue != DBNull.Value && currentValue != null) ?
                                           currentValue.ToString() : "";

                    if (!string.IsNullOrEmpty(occupiedValue))
                    {
                        occupiedValue += ";" + newReservation;
                    }
                    else
                    {
                        occupiedValue = newReservation;
                    }

                    SqlCommand updateCmd = new SqlCommand(
                        "UPDATE Tables SET Occupied = @occupiedValue WHERE Number = @number AND R_id = @restaurantId",
                        con);
                    updateCmd.Parameters.AddWithValue("@occupiedValue", occupiedValue);
                    updateCmd.Parameters.AddWithValue("@number", tableNumber);
                    updateCmd.Parameters.AddWithValue("@restaurantId", restaurantId);
                    int rowsAffected = updateCmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show($"Table {tableNumber} reserved successfully for {newReservation}!");
                        LoadRestaurantTables(restaurantId); // Refresh
                    }
                    else
                    {
                        MessageBox.Show("Failed to reserve the table.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error reserving table: " + ex.Message);
                }
            }
        }

       

        private void ClientForm_FormClosed(object sender, FormClosedEventArgs e)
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

        private void signOutBtn3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       
    }
}