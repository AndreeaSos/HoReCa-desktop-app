using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HoReCa_Reservations
{
    public partial class RoomsTablesForm : Form
    {
        char type;
        string businessName;
        SqlConnection con = new SqlConnection();
        public RoomsTablesForm(char type, string businessName)
        {
            con.ConnectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Database.mdf;Integrated Security=True";
            this.type = type;
            this.businessName = businessName;
            InitializeComponent();
            switch (type)
            {
                case 'r':
                    nrLabel.Text = "Room Nr";
                    typeLabel.Text = "Room Type";
                    addBtn.Text = "Add Room";
                    typeCombo.Items.Add("Single");
                    typeCombo.Items.Add("Double");
                    typeCombo.Items.Add("Twin");
                    typeCombo.Items.Add("Family");
                    priceLabel.Text = "Price / Night";
                    break;
                case 't':
                    nrLabel.Text = "Table Nr";
                    typeLabel.Text = "Table Type";
                    addBtn.Text = "Add Table";
                    typeCombo.Items.Add("Single");
                    typeCombo.Items.Add("Double");
                    typeCombo.Items.Add("Triple");
                    typeCombo.Items.Add("Six Seats");
                    typeCombo.Items.Add("Ten Seats");
                    priceLabel.Text = "";
                    priceBox.Visible = false;
                    break;
            }
        }

        private void addBtn_Click(object sender, EventArgs e)
        {
            if (type == 'r')
            {
                if (nrBox.Text != "" && typeCombo.SelectedIndex != -1)
                {
                    con.Open();
                    SqlCommand getHotelId = new SqlCommand("SELECT Id FROM [Hotel] WHERE Name LIKE @Name", con);
                    getHotelId.Parameters.AddWithValue("@Name", businessName);
                    int hotelId = Convert.ToInt32(getHotelId.ExecuteScalar());

                    SqlCommand addRoom = new SqlCommand("INSERT INTO [Rooms] (Name,H_id,Type,Price) VALUES (@Number,@H_id,@Type,@Price)", con);
                    int price = Convert.ToInt32(priceBox.Text);
                    addRoom.Parameters.AddWithValue("@Number", nrBox.Text);
                    addRoom.Parameters.AddWithValue("@Type", typeCombo.SelectedItem);
                    addRoom.Parameters.AddWithValue("@H_id", hotelId);
                    addRoom.Parameters.AddWithValue("@Price", price);

                    addRoom.ExecuteNonQuery();

                    con.Close();
                    DialogResult dialogResult = MessageBox.Show("Would you like to add another room?", "", MessageBoxButtons.YesNo);
                    if (dialogResult == DialogResult.Yes)
                    {
                        nrBox.Text = "";
                        typeCombo.SelectedIndex = -1;
                        priceBox.Text = "";
                    }
                    else
                    {
                        this.Close();
                    }
                }
                else
                {
                    MessageBox.Show("Please select all values");
                }

            }
            else if (type == 't')
            {
                if (nrBox.Text != "" && typeCombo.SelectedIndex != -1)
                {
                    con.Open();
                    SqlCommand getRestaurantId = new SqlCommand("SELECT Id FROM [Restaurant] WHERE Name LIKE @Name", con);
                    getRestaurantId.Parameters.AddWithValue("@Name", businessName);
                    int restaurantId = Convert.ToInt32(getRestaurantId.ExecuteScalar());

                    SqlCommand addTable = new SqlCommand("INSERT INTO [Tables]  (Name,R_id,Type) VALUES (@Number,@R_id,@Type)", con);
                    addTable.Parameters.AddWithValue("@Number", nrBox.Text);
                    addTable.Parameters.AddWithValue("@Type", typeCombo.SelectedItem);
                    addTable.Parameters.AddWithValue("@R_id", restaurantId);
                    addTable.ExecuteNonQuery();

                    con.Close();
                    DialogResult dialogResult = MessageBox.Show("Would you like to add another table?", "", MessageBoxButtons.YesNo);
                    if (dialogResult == DialogResult.Yes)
                    {
                        nrBox.Text = "";
                        typeCombo.SelectedIndex = -1;
                    }
                    else
                    {
                        this.Close();
                    }
                }
                else
                {
                    MessageBox.Show("Please select all values");
                }
            }
        }

    }
}
