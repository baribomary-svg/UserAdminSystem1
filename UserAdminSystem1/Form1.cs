using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UserAdminSystem1
{
    public partial class Form1 : Form
    {
        Administrator admin = new Administrator("Maryleen", "admin", "1234");

        public Form1()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void lblStatus_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtNewPassword.Enabled = false;
            btnUpdatePassword.Enabled = false;

            txtNewname.Enabled = false;
            btnUpdatePassword.Enabled = false;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (admin.verifyLogin(txtID.Text, txtPassword.Text))
            {
                lblStatus.Text = "Login Succesfull!";

                txtNewPassword.Enabled = true;
                btnUpdatePassword.Enabled = true;

                txtNewname.Enabled = true;
                btnUpdateName.Enabled = true;
            }
            else
            {
                lblStatus.Text = "Login Failed!";
            }

        }

        private void btnUpdatePassword_Click(object sender, EventArgs e)
        {
            admin.updatePassword(txtNewPassword.Text);

            lblStatus.Text = "Password Updated!";
        }

        private void btnUpdateName_Click(object sender, EventArgs e)
        {

            admin.updateAdminName(txtNewname.Text);

            lblStatus.Text = "Admin Name Updated!";
        }
    }
}
    

