using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChuongTrinhQuanLyKhachSan.All_User_Control
{
    public partial class UC_CheckOut : UserControl
    {
        function fn = new function();
        String query;
        public UC_CheckOut()
        {
            InitializeComponent();
        }

        private void UC_CheckOut_Load(object sender, EventArgs e)
        {
            query = "select customer.cid, customer.cname, customer.mobile, customer.nationality, customer.gender, customer.dob, customer.idproof, customer.address, customer.checkin, rooms.roomNo, rooms.roomType, rooms.bed, rooms.price from customer inner join rooms on customer.roomid = rooms.roomid where chekout = 'NO'";
            DataSet ds = fn.getData(query);
            guna2DataGridView1.DataSource = ds.Tables[0];

            guna2DataGridView1.Columns["cid"].HeaderText = "Mã Khách Hàng";
            guna2DataGridView1.Columns["cname"].HeaderText = "Tên Khách Hàng";
            guna2DataGridView1.Columns["mobile"].HeaderText = "Số Điện Thoại";
            guna2DataGridView1.Columns["nationality"].HeaderText = "Quốc Tịch";
            guna2DataGridView1.Columns["gender"].HeaderText = "Giới Tính";
            guna2DataGridView1.Columns["dob"].HeaderText = "Ngày Sinh";
            guna2DataGridView1.Columns["idproof"].HeaderText = "CMND/CCCD";
            guna2DataGridView1.Columns["address"].HeaderText = "Địa Chỉ";
            guna2DataGridView1.Columns["checkin"].HeaderText = "Ngày Check-in";
            guna2DataGridView1.Columns["roomNo"].HeaderText = "Số phòng";
            guna2DataGridView1.Columns["roomType"].HeaderText = "Loại phòng";
            guna2DataGridView1.Columns["bed"].HeaderText = "Loại giường";
            guna2DataGridView1.Columns["price"].HeaderText = "Giá tiền";

            guna2DataGridView1.ColumnHeadersHeight = 35;
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {
            query = "select customer.cid, customer.cname, customer.mobile, customer.nationality, customer.gender, customer.dob, customer.idproof, customer.address, customer.checkin, rooms.roomNo, rooms.roomType, rooms.bed, rooms.price from customer inner join rooms on customer.roomid = rooms.roomid where cname like '" + txtName.Text + "%' and chekout = 'NO'";
            DataSet ds = fn.getData(query);
            guna2DataGridView1.DataSource = ds.Tables[0];

            guna2DataGridView1.Columns["cid"].HeaderText = "Mã Khách Hàng";
            guna2DataGridView1.Columns["cname"].HeaderText = "Tên Khách Hàng";
            guna2DataGridView1.Columns["mobile"].HeaderText = "Số Điện Thoại";
            guna2DataGridView1.Columns["nationality"].HeaderText = "Quốc Tịch";
            guna2DataGridView1.Columns["gender"].HeaderText = "Giới Tính";
            guna2DataGridView1.Columns["dob"].HeaderText = "Ngày Sinh";
            guna2DataGridView1.Columns["idproof"].HeaderText = "CMND/CCCD";
            guna2DataGridView1.Columns["address"].HeaderText = "Địa Chỉ";
            guna2DataGridView1.Columns["checkin"].HeaderText = "Ngày Check-in";
            guna2DataGridView1.Columns["roomNo"].HeaderText = "Số phòng";
            guna2DataGridView1.Columns["roomType"].HeaderText = "Loại phòng";
            guna2DataGridView1.Columns["bed"].HeaderText = "Loại giường";
            guna2DataGridView1.Columns["price"].HeaderText = "Giá tiền";

            guna2DataGridView1.ColumnHeadersHeight = 35;
        }

        int id;
        private void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (guna2DataGridView1.Rows[e.RowIndex].Cells[e.RowIndex].Value != null)
            {
                id = int.Parse(guna2DataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString());
                txtCName.Text = guna2DataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
                txtRoom.Text = guna2DataGridView1.Rows[e.RowIndex].Cells[9].Value.ToString();
            }
        }

        private void guna2DataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            guna2DataGridView1.CommitEdit(DataGridViewDataErrorContexts.Commit);

            DataGridViewRow row = guna2DataGridView1.Rows[e.RowIndex];
            string cid = row.Cells["cid"].Value.ToString();

            string query = "UPDATE customer SET ";
            List<SqlParameter> paramList = new List<SqlParameter>();

            foreach (DataGridViewColumn col in guna2DataGridView1.Columns)
            {
                if (col.Name != "cid" && col.Name != "roomNo" && col.Name != "roomType" && col.Name != "bed" && col.Name != "price")
                {
                    query += col.Name + " = @" + col.Name + ", ";
                    paramList.Add(new SqlParameter("@" + col.Name, row.Cells[col.Name].Value ?? DBNull.Value));
                }
            }

            query = query.TrimEnd(',', ' ') + " WHERE cid = @cid";
            paramList.Add(new SqlParameter("@cid", cid));

            fn.updateDataByParam(query, paramList.ToArray());
        }

        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            if (txtCName.Text != "")
            {
                if (MessageBox.Show("Bạn có chất chắn không?", "Xác Nhận", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
                {
                    String cdate = txtCheckOutDate.Text;
                    query = "update customer set chekout = 'YES', checkout = '" + cdate + "' where cid = " + id + " update rooms set booked = 'NO' where roomNo = '" + txtRoom.Text + "'";
                    fn.setData(query, "Thanh Toán Thành Công");
                    UC_CheckOut_Load(this, null);
                    clearAll();
                }
            } else
            {
                MessageBox.Show("Không Có Khách Hàng Để Lựa Chọn", "Thông Tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        public void clearAll()
        {
            txtCName.Clear();
            txtName.Clear();
            txtRoom.Clear();
            txtCheckOutDate.ResetText();
        }
    }
}
