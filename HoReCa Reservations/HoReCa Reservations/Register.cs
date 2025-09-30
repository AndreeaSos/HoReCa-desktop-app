using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.Design.Behavior;

namespace HoReCa_Reservations
{

    public partial class Register : Form
    {
        Form welcomePage;
        SqlConnection con = new SqlConnection();
        public Register(Form welcomePage)
        {
            InitializeComponent();
            this.welcomePage = welcomePage;
            con.ConnectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Database.mdf;Integrated Security=True";
        }

        private void ownerCheck_CheckedChanged(object sender, EventArgs e)
        {
            if (ownerCheck.Checked)
            {
                ownerBox.Show();
                nameLabel.Show();
                groupBox1.Show();
            }

            else
            {
                ownerBox.Hide();
                nameLabel.Hide();
                groupBox1.Hide();
            }
        }

        private void Register_FormClosed(object sender, FormClosedEventArgs e)
        {
            welcomePage.Show();
        }

        private void registerBtn_Click(object sender, EventArgs e)
        {
            if (pwBox.Text == confirmPwBox.Text)
            {
                string user = userBox.Text;
                string pass = pwBox.Text;
                string name = ownerBox.Text;
                try
                {
                    con.Open();
                    SqlCommand com = new SqlCommand("SELECT COUNT(*) FROM [User] WHERE Name=@user", con);
                    com.Parameters.AddWithValue("@user", user);
                    int count = Convert.ToInt32(com.ExecuteScalar());
                    con.Close();

                    if (count == 0)
                    {
                        con.Open();
                        SqlCommand insert = new SqlCommand("INSERT INTO [User] (Name,Password) VALUES (@user,@pwd)", con);
                        insert.Parameters.AddWithValue("@user", user);
                        insert.Parameters.AddWithValue("@pwd", pass);
                        insert.ExecuteNonQuery();
                        con.Close();
                        if (ownerCheck.Checked && ownerBox.Text != "")
                        {
                            if (hBtn.Checked)
                            {
                                con.Open();
                                using (SqlCommand nullHotel = new SqlCommand("SELECT * FROM [Hotel] WHERE Name=@name", con))
                                {
                                    nullHotel.Parameters.AddWithValue("@name", name);
                                    using (SqlDataReader reader1 = nullHotel.ExecuteReader())
                                    {
                                        if (reader1.HasRows)
                                        {
                                            con.Close();
                                            con.Open();
                                            using (SqlCommand nullOwner = new SqlCommand("SELECT * FROM [Hotel] WHERE Name=@name AND Owner IS NULL", con))
                                            {
                                                nullOwner.Parameters.AddWithValue("@name", name);
                                                using (SqlDataReader reader = nullOwner.ExecuteReader())
                                                {
                                                    if (reader.HasRows)
                                                    {
                                                        con.Close();
                                                        con.Open();
                                                        SqlCommand addOwner = new SqlCommand("UPDATE [Hotel] SET Owner = @user WHERE Name=@name AND Owner IS NULL", con);
                                                        addOwner.Parameters.AddWithValue("@user", user);
                                                        addOwner.Parameters.AddWithValue("@name", name);
                                                        addOwner.ExecuteNonQuery();
                                                        con.Close();            
                                                    }
                                                    else
                                                    {
                                                        MessageBox.Show("Owner of Hotel: " + name + " is not empty");
                                                    }

                                                }
                                            }
                                        }
                                        else
                                        {
                                            con.Close();
                                            con.Open();
                                            SqlCommand addHotel = new SqlCommand("INSERT INTO [Hotel] (Owner,Name) VALUES (@user,@name)", con);
                                            addHotel.Parameters.AddWithValue("@user", user);
                                            addHotel.Parameters.AddWithValue("@name", name);
                                            addHotel.ExecuteNonQuery();
                                            con.Close();

                                            RoomsTablesForm roomsForm = new RoomsTablesForm('r', name);
                                            roomsForm.Show();
                                            roomsForm.FormClosed += new FormClosedEventHandler(roomsTablesFormClosed);
                                        }
                                    }
                                }
                            }
                            else if (rBtn.Checked)
                            {
                                con.Open();
                                using (SqlCommand nullRestaurant = new SqlCommand("SELECT * FROM [Restaurant] WHERE Name=@name", con))
                                {
                                    nullRestaurant.Parameters.AddWithValue("@name", name);
                                    using (SqlDataReader reader1 = nullRestaurant.ExecuteReader())
                                    {
                                        if (reader1.HasRows)
                                        {
                                            con.Close();
                                            con.Open();
                                            using (SqlCommand nullOwner = new SqlCommand("SELECT * FROM [Restaurant] WHERE Name=@name AND Owner IS NULL", con))
                                            {
                                                nullOwner.Parameters.AddWithValue("@name", name);
                                                using (SqlDataReader reader = nullOwner.ExecuteReader())
                                                {
                                                    if (reader.HasRows)
                                                    {
                                                        con.Close();
                                                        con.Open();
                                                        SqlCommand addOwner = new SqlCommand("UPDATE [Restaurant] SET Owner = @user WHERE Name=@name AND Owner IS NULL", con);
                                                        addOwner.Parameters.AddWithValue("@user", user);
                                                        addOwner.Parameters.AddWithValue("@name", name);
                                                        addOwner.ExecuteNonQuery();
                                                        con.Close();
                                                    }
                                                    else
                                                    {
                                                        MessageBox.Show("Owner of Restaurant: " + name + " is not empty");
                                                    }

                                                }
                                            }
                                        }
                                        else
                                        {
                                            con.Close();
                                            con.Open();
                                            SqlCommand addRestaurant = new SqlCommand("INSERT INTO [Restaurant] (Owner,Name) VALUES (@user,@name)", con);
                                            addRestaurant.Parameters.AddWithValue("@user", user);
                                            addRestaurant.Parameters.AddWithValue("@name", name);
                                            addRestaurant.ExecuteNonQuery();
                                            con.Close();

                                            RoomsTablesForm roomsForm = new RoomsTablesForm('t', name);
                                            roomsForm.Show();
                                            roomsForm.FormClosed += new FormClosedEventHandler(roomsTablesFormClosed);
                                        }
                                    }
                                }
                            }
                            else if (cBtn.Checked)
                            {
                                con.Open();
                                using (SqlCommand nullCatering = new SqlCommand("SELECT * FROM [Catering] WHERE Name=@name", con))
                                {
                                    nullCatering.Parameters.AddWithValue("@name", name);
                                    using (SqlDataReader reader1 = nullCatering.ExecuteReader())
                                    {
                                        if (reader1.HasRows)
                                        {
                                            con.Close();
                                            con.Open();
                                            using (SqlCommand nullOwner = new SqlCommand("SELECT * FROM [Catering] WHERE Name=@name AND Owner IS NULL", con))
                                            {
                                                nullOwner.Parameters.AddWithValue("@name", name);
                                                using (SqlDataReader reader = nullOwner.ExecuteReader())
                                                {
                                                    if (reader.HasRows)
                                                    {
                                                        con.Close();
                                                        con.Open();
                                                        SqlCommand addOwner = new SqlCommand("UPDATE [Catering] SET Owner = @user WHERE Name=@name AND Owner IS NULL", con);
                                                        addOwner.Parameters.AddWithValue("@user", user);
                                                        addOwner.Parameters.AddWithValue("@name", name);
                                                        addOwner.ExecuteNonQuery();
                                                        con.Close();
                                                    }
                                                    else
                                                    {
                                                        MessageBox.Show("Owner of Catering: " + name + " is not empty");
                                                    }

                                                }
                                            }
                                        }
                                        else
                                        {
                                            con.Close();
                                            string value;
                                            int phoneNr;
                                            do
                                            {
                                                value = Interaction.InputBox("Enter Phone nr:", "Catering Create", "a");
                                            } while (!Int32.TryParse(value, out phoneNr));
                                            con.Open();
                                            SqlCommand addCatering = new SqlCommand("INSERT INTO [Catering] (Owner,Name,PhoneNr) VALUES (@user,@name,@nr)", con);
                                            addCatering.Parameters.AddWithValue("@user", user);
                                            addCatering.Parameters.AddWithValue("@name", name);
                                            addCatering.Parameters.AddWithValue("@nr", phoneNr);
                                            addCatering.ExecuteNonQuery();
                                            con.Close();
                                        }
                                    }
                                }
                            }
                        }
                        MessageBox.Show("User successfully registered!");
                    }
                    else
                    {
                        MessageBox.Show("This username is already taken.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error", "Eroare");
                }
            }
            else
            {
                MessageBox.Show("Passwords don't match.");
            }
        }
        void roomsTablesFormClosed(object sender, FormClosedEventArgs e)
        {
            this.Close();
        }

    }
}
