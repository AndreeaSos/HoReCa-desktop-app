namespace HoReCa_Reservations
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            SignIn signIn = new SignIn(this);
            signIn.Show();
            this.Hide();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Register register = new Register(this);
            register.Show();
            this.Hide();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }


    }
}
