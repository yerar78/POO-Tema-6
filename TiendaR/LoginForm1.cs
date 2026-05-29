using LoginDemo;
using Microsoft.VisualBasic.ApplicationServices;

namespace TiendaR
{
    public partial class LoginForm1 : Form
    {
        public LoginForm1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (tbUser.Text == "Tienda" && tbPassword.Text == "Story88")

            {
                MessageBox.Show("Login successful!");
                MainForm mainForm = new MainForm();
                mainForm.Show();
                this.Hide();

            }
            else
            {
                MessageBox.Show("Invallide username or password.");
            }
        }

        private void tbPassword_TextChanged(object sender, EventArgs e)
        {
            tbPassword.PasswordChar = '*';
            tbPassword.UseSystemPasswordChar = true;

        }

    }

}
