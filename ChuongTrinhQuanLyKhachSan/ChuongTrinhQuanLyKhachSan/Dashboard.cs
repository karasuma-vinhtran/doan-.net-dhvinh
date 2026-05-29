using ChuongTrinhQuanLyKhachSan.All_User_Control;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace ChuongTrinhQuanLyKhachSan
{
    public partial class Dashboard : Form
    {
        private string _role;
        private string _id;
        private string _username;
        private string _password;
        public Dashboard(string role, string id, string username, string password)
        {
            InitializeComponent();
            _role = role;
            _id = id;
            _username = username;
            _password = password;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            uC_AddRoom1.Visible = false;
            uC_CustomerRes1.Visible = false;
            uC_CheckOut1.Visible = false;
            uC_CustomerDetails1.Visible = false;
            uC_Employee1.Visible = false;

            //string result = $"Role: {_role} | Id: {_id} | User: {_username} | Pass: {_password}";
            //MessageBox.Show(result, "Thông tin nhân viên");
        }

        private void Dashboard_Shown(object sender, EventArgs e)
        {
            btnAddRoom.PerformClick();
        }

        private void btnAddRoom_Click(object sender, EventArgs e)
        {
            PanelMoving.Left = btnAddRoom.Left + 50;
            uC_AddRoom1.Visible = true;
            uC_AddRoom1.BringToFront();
        }

        private void btnCustomerRes_Click(object sender, EventArgs e)
        {
            PanelMoving.Left = btnCustomerRes.Left + 50;
            uC_CustomerRes1.Visible = true;
            uC_CustomerRes1.BringToFront();
          
        }

        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            PanelMoving.Left = btnCheckOut.Left + 50;
            uC_CheckOut1.Visible = true;
            uC_CheckOut1.BringToFront();
        }

        private void btnCustomerDetail_Click(object sender, EventArgs e)
        {
            PanelMoving.Left = btnCustomerDetail.Left + 50;
            uC_CustomerDetails1.Visible = true;
            uC_CustomerDetails1.BringToFront();
        }

        private void btnEmployee_Click(object sender, EventArgs e)
        {
            PanelMoving.Left = btnEmployee.Left + 50;
            uC_Employee1.Visible = true;
            uC_Employee1.BringToFront();
        }

        private void btnRevenueReport_Click(object sender, EventArgs e)
        {
            uC_RevenueReport1.Visible = true;
            uC_RevenueReport1.BringToFront();
        }

        private void btnRoomStatusReport_Click(object sender, EventArgs e)
        {
            uC_RoomStatusReport1.Visible = true;
            uC_RoomStatusReport1.BringToFront();
        }
    }
}
