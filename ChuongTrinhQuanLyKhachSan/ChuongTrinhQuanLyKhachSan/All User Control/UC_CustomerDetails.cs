using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace ChuongTrinhQuanLyKhachSan.All_User_Control
{
    public partial class UC_CustomerDetails : UserControl
    {
        function fn = new function();
        String query;
        public UC_CustomerDetails()
        {
            InitializeComponent();
        }

        private void txtSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (txtSearchBy.SelectedIndex == 0)
            {
                query = "select customer.cname, customer.mobile, customer.nationality, customer.gender, customer.dob, customer.idproof, customer.address, customer.checkin, rooms.roomNo, rooms.roomType, rooms.bed, rooms.price from customer inner join rooms on customer.roomid = rooms.roomid";
                getRecord(query);
            } 
            else if (txtSearchBy.SelectedIndex == 1)
            {
                query = "select customer.cname, customer.mobile, customer.nationality, customer.gender, customer.dob, customer.idproof, customer.address, customer.checkin, rooms.roomNo, rooms.roomType, rooms.bed, rooms.price from customer inner join rooms on customer.roomid = rooms.roomid where checkout is null";
                getRecord(query);
            } 
            else if (txtSearchBy.SelectedIndex == 2)
            {
                query = "select customer.cname, customer.mobile, customer.nationality, customer.gender, customer.dob, customer.idproof, customer.address, customer.checkin, rooms.roomNo, rooms.roomType, rooms.bed, rooms.price from customer inner join rooms on customer.roomid = rooms.roomid where checkout is not null";
                getRecord(query);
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
                // Không cập nhật khóa chính và không cập nhật các cột thuộc bảng 'rooms'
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

        private void getRecord(String query)
        {
            DataSet ds = fn.getData(query);
            guna2DataGridView1.DataSource = ds.Tables[0];

            guna2DataGridView1.Columns["cname"].HeaderText = "Tên Khách Hàng";
            guna2DataGridView1.Columns["mobile"].HeaderText = "Số Điện Thoại";
            guna2DataGridView1.Columns["nationality"].HeaderText = "Quốc Tịch";
            guna2DataGridView1.Columns["gender"].HeaderText = "Giới Tính";
            guna2DataGridView1.Columns["dob"].HeaderText = "Ngày Sinh";
            guna2DataGridView1.Columns["idproof"].HeaderText = "CMND/CCCD";
            guna2DataGridView1.Columns["address"].HeaderText = "Địa Chỉ";
            guna2DataGridView1.Columns["checkin"].HeaderText = "Ngày Check-in";
            guna2DataGridView1.Columns["roomNo"].HeaderText = "Số Phòng";
            guna2DataGridView1.Columns["roomType"].HeaderText = "Loại Phòng";
            guna2DataGridView1.Columns["bed"].HeaderText = "Giường";
            guna2DataGridView1.Columns["price"].HeaderText = "Giá Phòng";

            guna2DataGridView1.ColumnHeadersHeight = 35;
            guna2DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
    }
}
