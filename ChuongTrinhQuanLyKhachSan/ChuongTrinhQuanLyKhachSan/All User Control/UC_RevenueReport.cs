using System;
using System.Data;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace ChuongTrinhQuanLyKhachSan.All_User_Control
{
    public partial class UC_RevenueReport : UserControl
    {
        // Khai báo đối tượng class function
        function fn = new function();

        public UC_RevenueReport()
        {
            InitializeComponent();
        }

        private void UC_RevenueReport_Load(object sender, EventArgs e)
        {
            string query = "SELECT DISTINCT YEAR(checkout) as Year FROM customer WHERE checkout IS NOT NULL ORDER BY Year DESC";
            DataSet ds = fn.getData(query);

            cmbYear.Items.Clear();

            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    cmbYear.Items.Add(row["Year"].ToString());
                }
                cmbYear.SelectedIndex = 0;
            }
        }

        private void cmbYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadRevenueData(cmbYear.SelectedItem.ToString());
        }

        private void LoadRevenueData(string year)
        {
            chartRevenue.Series["Doanh Thu"].Points.Clear();
            chartRevenue.Series["Số Lượng Khách"].Points.Clear();

            double totalRevenue = 0;
            int totalOrders = 0;

            string query = $@"
        WITH Months AS (
            SELECT 1 as MonthNum UNION SELECT 2 UNION SELECT 3 UNION SELECT 4 
            UNION SELECT 5 UNION SELECT 6 UNION SELECT 7 UNION SELECT 8 
            UNION SELECT 9 UNION SELECT 10 UNION SELECT 11 UNION SELECT 12
        )
        SELECT m.MonthNum as Month, 
               ISNULL(SUM(r.price), 0) as TotalRevenue, 
               ISNULL(COUNT(c.cid), 0) as OrderCount
        FROM Months m
        LEFT JOIN customer c ON m.MonthNum = MONTH(TRY_CONVERT(DATETIME, c.checkout, 120)) 
                             AND YEAR(TRY_CONVERT(DATETIME, c.checkout, 120)) = {year}
        LEFT JOIN rooms r ON c.roomid = r.roomid
        GROUP BY m.MonthNum
        ORDER BY m.MonthNum";

            DataSet ds = fn.getData(query);

            if (ds != null && ds.Tables.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    string Month = "T" + row["Month"].ToString();
                    double doanhThu = Convert.ToDouble(row["TotalRevenue"]);
                    int OrderCount = Convert.ToInt32(row["OrderCount"]);

                    chartRevenue.Series["Doanh Thu"].Points.AddXY(Month, doanhThu);
                    chartRevenue.Series["Số Lượng Khách"].Points.AddXY(Month, OrderCount);

                    totalRevenue += doanhThu;
                    totalOrders += OrderCount;
                }
            }

            chartRevenue.ChartAreas["ChartArea1"].AxisY.Title = "Doanh Thu";
            chartRevenue.ChartAreas["ChartArea1"].AxisY.MajorGrid.Enabled = false;
            chartRevenue.Series["Doanh Thu"].ChartType = SeriesChartType.Column;
            chartRevenue.Series["Doanh Thu"].IsValueShownAsLabel = true;

            chartRevenue.ChartAreas["ChartArea1"].AxisY2.Enabled = AxisEnabled.True;
            chartRevenue.ChartAreas["ChartArea1"].AxisY2.Title = "Số Lượng Khách";
            chartRevenue.ChartAreas["ChartArea1"].AxisY2.MajorGrid.Enabled = false;
            //chartRevenue.ChartAreas["ChartArea1"].AxisX.MajorGrid.Enabled = false;
            chartRevenue.Series["Số Lượng Khách"].ChartType = SeriesChartType.Line;
            chartRevenue.Series["Số Lượng Khách"].YAxisType = AxisType.Secondary;

            lblTotal.Text = $"Tổng doanh thu: {totalRevenue:N0} VNĐ";
            lblCount.Text = $"Tổng số khách: {totalOrders}";
        }
    }
}