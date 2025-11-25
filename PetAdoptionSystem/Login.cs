using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.SqlClient;

namespace PetAdoptionSystem
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }
        SqlConnection conn = new SqlConnection(@"Data Source=KARL-PC\MSSQLSERVER01;Initial Catalog=""Pet Adoption System"";Integrated Security=True;Trust Server Certificate=True");  

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void login_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void loginBtn_Click(object sender, EventArgs e)
        {
            string username = usernameTxt.Text;
            string password = passwordTxt.Text;
        
            try
            {
                string query = "SELECT * FROM Employees WHERE username = '"+ username +"' AND pass = '"+ password + "'";

                SqlDataAdapter sda = new SqlDataAdapter(query, conn);
                
                DataTable dt = new DataTable();
                sda.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    MessageBox.Show("Login success placeholder");
                }
                else
                {
                    Loginerror loginerror = new Loginerror();
                    loginerror.ShowDialog();
                }
            } catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
