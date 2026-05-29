using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChuongTrinhQuanLyKhachSan
{
    public partial class Form1 : Form
    {
        function fn = new function();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string query = "select eid, username, pass from employee";
            DataSet dsLogin = fn.getData(query);

            if (txtUsername.Text == "Nhom1" && txtPassword.Text == "123")
            {
                labelError.Visible = false;
                Dashboard ds = new Dashboard("admin", "0", "Nhom1", "123");
                this.Hide();
                ds.Show();
                return;
            }

            bool isLoginSuccess = false;

            foreach (DataRow row in dsLogin.Tables[0].Rows)
            {
                if (txtUsername.Text == row["username"].ToString() && txtPassword.Text == row["pass"].ToString())
                {
                    isLoginSuccess = true;

                    labelError.Visible = false;

                    Dashboard ds = new Dashboard(
                        "employee",
                        row["eid"].ToString(),
                        row["username"].ToString(),
                        row["pass"].ToString()
                    );

                    this.Hide();
                    ds.Show();
                    break;
                }
            }

            if (!isLoginSuccess)
            {
                labelError.Visible = true;
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void txtUsername_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtPassword.Focus();
            }
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLogin.PerformClick();
            }
        }
    }
}
