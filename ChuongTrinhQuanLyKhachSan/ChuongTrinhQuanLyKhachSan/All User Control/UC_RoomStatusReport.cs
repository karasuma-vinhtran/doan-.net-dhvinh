using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace ChuongTrinhQuanLyKhachSan.All_User_Control
{
    public partial class UC_RoomStatusReport : UserControl
    {
        // Giả sử bạn có class Function để kết nối DB
        function fn = new function();

        public UC_RoomStatusReport()
        {
            InitializeComponent();
        }

        private void UC_RoomStatusReport_Load(object sender, EventArgs e)
        {
            // Thiết lập ComboBox
            cmbStatus.Items.Add("Tất cả");
            cmbStatus.Items.Add("Chưa Đặt");
            cmbStatus.Items.Add("Đã Đặt");
            cmbStatus.SelectedIndex = 0;

            LoadRoomData("Tất cả");
        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadRoomData(cmbStatus.Text);
        }

        public void LoadRoomData(string filter)
        {
            string query = "SELECT roomNo as [Số Phòng], roomType as [Loại Phòng], bed as [Giường], price as [Giá], booked as [Trạng Thái] FROM rooms";

            if (filter == "Chưa Đặt")
                query += " WHERE booked = 'NO'";
            else if (filter == "Đã Đặt")
                query += " WHERE booked = 'YES'";

            DataSet ds = fn.getData(query);
            dgvRoomStatus.DataSource = ds.Tables[0];

            UpdateStatistics();
            LoadChart();
            FormatDataGridView();
        }

        private void UpdateStatistics()
        {
            // Lấy tổng số liệu từ DB để hiển thị lên 3 Panel
            string qTotal = "SELECT COUNT(*) FROM rooms";
            string qAvail = "SELECT COUNT(*) FROM rooms WHERE booked = 'NO'";
            string qBooked = "SELECT COUNT(*) FROM rooms WHERE booked = 'YES'";

            lblTotalValue.Text = fn.getData(qTotal).Tables[0].Rows[0][0].ToString();
            lblAvailValue.Text = fn.getData(qAvail).Tables[0].Rows[0][0].ToString();
            lblBookedValue.Text = fn.getData(qBooked).Tables[0].Rows[0][0].ToString();
        }

        private void LoadChart()
        {
            chartRoomStatus.Series.Clear();
            Series series = chartRoomStatus.Series.Add("Trạng Thái");
            series.ChartType = SeriesChartType.Pie;

            int available = int.Parse(lblAvailValue.Text);
            int booked = int.Parse(lblBookedValue.Text);

            series.Points.AddXY("Chưa Đặt", available);
            series.Points.AddXY("Đã Đặt", booked);

            series.Points[0].Color = Color.SeaGreen;
            series.Points[1].Color = Color.Tomato;
        }

        private void dgvRoomStatus_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            FormatDataGridView();
        }

        private void FormatDataGridView()
        {
            if (this.DesignMode) return;

            foreach (DataGridViewRow row in dgvRoomStatus.Rows)
            {
                if (row.Cells["Trạng Thái"].Value != null)
                {
                    string status = row.Cells["Trạng Thái"].Value.ToString();
                    row.DefaultCellStyle.BackColor = (status == "YES") ? Color.FromArgb(255, 235, 235) : Color.FromArgb(235, 255, 235);
                }
            }
        }
    }
}