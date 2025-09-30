using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace HoReCa_Reservations
{
    public partial class SignIn : Form
    {
        SqlConnection con = new SqlConnection();
        Form welcomePage;
        public SignIn(Form welcomePage)
        {

            InitializeComponent();
            //con.ConnectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\sosan\Documents\GitHub\Wildcats\HoReCa Reservations\HoReCa Reservations\Database.mdf"";Integrated Security=True";
            con.ConnectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Database.mdf;Integrated Security=True";
            this.welcomePage = welcomePage;
        }
        private void logIn()
        {
            string user = userBox.Text;
            string pass = pwdBox.Text;
            con.Open();
            try
            {
                
                SqlCommand com = new SqlCommand("SELECT COUNT(*) FROM [User] WHERE Name=@user", con);
                com.Parameters.AddWithValue("@user", user);
                int count = Convert.ToInt32(com.ExecuteScalar());
                if(count>0)
                {
                    com = new SqlCommand("SELECT COUNT(*) FROM [User] WHERE Name=@user AND Password=@pass", con);
                    com.Parameters.AddWithValue("@user", user);
                    com.Parameters.AddWithValue("@pass", pass);
                    count = Convert.ToInt32(com.ExecuteScalar());

                    if (count > 0)
                    {
                        string userId = userBox.Text;
                        // Verifică dacă este owner de hotel
                        com = new SqlCommand("SELECT COUNT(*) FROM [Hotel] WHERE Owner = @userId", con);
                        com.Parameters.AddWithValue("@userId", userId);
                        int countH = Convert.ToInt32(com.ExecuteScalar());

                        if (countH > 0)
                        {
                            MainForm main = new MainForm("H", userId.ToString(), this);
                            main.Show();
                            this.Hide();
                            return;
                        }

                        // Verifică dacă este owner de restaurant
                        com = new SqlCommand("SELECT COUNT(*) FROM [Restaurant] WHERE Owner = @userId", con);
                        com.Parameters.AddWithValue("@userId", userId);
                        int countR = Convert.ToInt32(com.ExecuteScalar());

                        if (countR > 0)
                        {
                            MainForm main = new MainForm("R", userId.ToString(), this);
                            main.Show();
                            this.Hide();
                            return;
                        }

                        // Verifică dacă este owner de catering
                        com = new SqlCommand("SELECT COUNT(*) FROM [Catering] WHERE Owner = @userId", con);
                        com.Parameters.AddWithValue("@userId", userId);
                        int countC = Convert.ToInt32(com.ExecuteScalar());

                        if (countC > 0)
                        {
                            MainForm main = new MainForm("C", userId.ToString(), this);
                            main.Show();
                            this.Hide();
                            return;
                        }

                        // Dacă nu e owner, e client - deschide ClientForm
                        ClientForm clientForm = new ClientForm(this);
                        clientForm.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Wrong password! Please try again.");
                    }
                }
                else
                {
                    DialogResult dialog = MessageBox.Show("User not found. Would you like to register?", "", MessageBoxButtons.YesNo);
                    if (dialog == DialogResult.Yes)
                    {
                        Register register = new Register(this);
                        register.Show();
                        this.Hide();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error");
            }
            finally
            {
                con.Close();
            }
        }
        private void btn1_Click(object sender, EventArgs e)
        {
            logIn();
        }

        private void SignIn_FormClosed(object sender, FormClosedEventArgs e)
        {
          
            welcomePage.Show();
        }

        private void pwdBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                logIn();
            }
        }
    }
}
