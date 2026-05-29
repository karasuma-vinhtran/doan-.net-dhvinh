namespace ChuongTrinhQuanLyKhachSan.All_User_Control
{
    partial class UC_RoomStatusReport
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea4 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            this.panelTotal = new Guna.UI2.WinForms.Guna2Panel();
            this.lblTotalLabel = new System.Windows.Forms.Label();
            this.lblTotalValue = new System.Windows.Forms.Label();
            this.panelAvailable = new Guna.UI2.WinForms.Guna2Panel();
            this.lblAvailLabel = new System.Windows.Forms.Label();
            this.lblAvailValue = new System.Windows.Forms.Label();
            this.panelBooked = new Guna.UI2.WinForms.Guna2Panel();
            this.lblBookedLabel = new System.Windows.Forms.Label();
            this.lblBookedValue = new System.Windows.Forms.Label();
            this.dgvRoomStatus = new System.Windows.Forms.DataGridView();
            this.cmbStatus = new Guna.UI2.WinForms.Guna2ComboBox();
            this.chartRoomStatus = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.label1 = new System.Windows.Forms.Label();
            this.panelTotal.SuspendLayout();
            this.panelAvailable.SuspendLayout();
            this.panelBooked.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRoomStatus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartRoomStatus)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTotal
            // 
            this.panelTotal.BackColor = System.Drawing.Color.Transparent;
            this.panelTotal.BorderRadius = 15;
            this.panelTotal.Controls.Add(this.lblTotalLabel);
            this.panelTotal.Controls.Add(this.lblTotalValue);
            this.panelTotal.FillColor = System.Drawing.Color.SlateBlue;
            this.panelTotal.Location = new System.Drawing.Point(50, 75);
            this.panelTotal.Name = "panelTotal";
            this.panelTotal.Size = new System.Drawing.Size(200, 100);
            this.panelTotal.TabIndex = 1;
            // 
            // lblTotalLabel
            // 
            this.lblTotalLabel.ForeColor = System.Drawing.Color.White;
            this.lblTotalLabel.Location = new System.Drawing.Point(20, 20);
            this.lblTotalLabel.Name = "lblTotalLabel";
            this.lblTotalLabel.Size = new System.Drawing.Size(100, 23);
            this.lblTotalLabel.TabIndex = 0;
            this.lblTotalLabel.Text = "Tổng Phòng";
            // 
            // lblTotalValue
            // 
            this.lblTotalValue.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTotalValue.ForeColor = System.Drawing.Color.White;
            this.lblTotalValue.Location = new System.Drawing.Point(20, 45);
            this.lblTotalValue.Name = "lblTotalValue";
            this.lblTotalValue.Size = new System.Drawing.Size(100, 43);
            this.lblTotalValue.TabIndex = 1;
            // 
            // panelAvailable
            // 
            this.panelAvailable.BackColor = System.Drawing.Color.Transparent;
            this.panelAvailable.BorderRadius = 15;
            this.panelAvailable.Controls.Add(this.lblAvailLabel);
            this.panelAvailable.Controls.Add(this.lblAvailValue);
            this.panelAvailable.FillColor = System.Drawing.Color.SeaGreen;
            this.panelAvailable.Location = new System.Drawing.Point(272, 75);
            this.panelAvailable.Name = "panelAvailable";
            this.panelAvailable.Size = new System.Drawing.Size(200, 100);
            this.panelAvailable.TabIndex = 2;
            // 
            // lblAvailLabel
            // 
            this.lblAvailLabel.ForeColor = System.Drawing.Color.White;
            this.lblAvailLabel.Location = new System.Drawing.Point(20, 20);
            this.lblAvailLabel.Name = "lblAvailLabel";
            this.lblAvailLabel.Size = new System.Drawing.Size(100, 23);
            this.lblAvailLabel.TabIndex = 0;
            this.lblAvailLabel.Text = "Phòng Trống";
            // 
            // lblAvailValue
            // 
            this.lblAvailValue.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblAvailValue.ForeColor = System.Drawing.Color.White;
            this.lblAvailValue.Location = new System.Drawing.Point(20, 45);
            this.lblAvailValue.Name = "lblAvailValue";
            this.lblAvailValue.Size = new System.Drawing.Size(100, 43);
            this.lblAvailValue.TabIndex = 1;
            // 
            // panelBooked
            // 
            this.panelBooked.BackColor = System.Drawing.Color.Transparent;
            this.panelBooked.BorderRadius = 15;
            this.panelBooked.Controls.Add(this.lblBookedLabel);
            this.panelBooked.Controls.Add(this.lblBookedValue);
            this.panelBooked.FillColor = System.Drawing.Color.Tomato;
            this.panelBooked.Location = new System.Drawing.Point(498, 75);
            this.panelBooked.Name = "panelBooked";
            this.panelBooked.Size = new System.Drawing.Size(200, 100);
            this.panelBooked.TabIndex = 3;
            // 
            // lblBookedLabel
            // 
            this.lblBookedLabel.ForeColor = System.Drawing.Color.White;
            this.lblBookedLabel.Location = new System.Drawing.Point(20, 20);
            this.lblBookedLabel.Name = "lblBookedLabel";
            this.lblBookedLabel.Size = new System.Drawing.Size(100, 23);
            this.lblBookedLabel.TabIndex = 0;
            this.lblBookedLabel.Text = "Đã Đặt";
            // 
            // lblBookedValue
            // 
            this.lblBookedValue.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblBookedValue.ForeColor = System.Drawing.Color.White;
            this.lblBookedValue.Location = new System.Drawing.Point(20, 45);
            this.lblBookedValue.Name = "lblBookedValue";
            this.lblBookedValue.Size = new System.Drawing.Size(100, 43);
            this.lblBookedValue.TabIndex = 1;
            // 
            // dgvRoomStatus
            // 
            this.dgvRoomStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRoomStatus.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRoomStatus.ColumnHeadersHeight = 29;
            this.dgvRoomStatus.Location = new System.Drawing.Point(50, 257);
            this.dgvRoomStatus.Name = "dgvRoomStatus";
            this.dgvRoomStatus.RowHeadersWidth = 51;
            this.dgvRoomStatus.Size = new System.Drawing.Size(850, 400);
            this.dgvRoomStatus.TabIndex = 4;
            this.dgvRoomStatus.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgvRoomStatus_DataBindingComplete);
            // 
            // cmbStatus
            // 
            this.cmbStatus.BackColor = System.Drawing.Color.Transparent;
            this.cmbStatus.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FocusedColor = System.Drawing.Color.Empty;
            this.cmbStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbStatus.ItemHeight = 30;
            this.cmbStatus.Location = new System.Drawing.Point(50, 200);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(200, 36);
            this.cmbStatus.TabIndex = 0;
            this.cmbStatus.SelectedIndexChanged += new System.EventHandler(this.cmbStatus_SelectedIndexChanged);
            // 
            // chartRoomStatus
            // 
            this.chartRoomStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            chartArea4.Name = "ChartArea1";
            this.chartRoomStatus.ChartAreas.Add(chartArea4);
            this.chartRoomStatus.Location = new System.Drawing.Point(964, 200);
            this.chartRoomStatus.Name = "chartRoomStatus";
            this.chartRoomStatus.Size = new System.Drawing.Size(400, 400);
            this.chartRoomStatus.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(15, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(327, 37);
            this.label1.TabIndex = 6;
            this.label1.Text = "Thống Kê Theo Phòng";
            // 
            // UC_RoomStatusReport
            // 
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.panelTotal);
            this.Controls.Add(this.panelAvailable);
            this.Controls.Add(this.panelBooked);
            this.Controls.Add(this.dgvRoomStatus);
            this.Controls.Add(this.chartRoomStatus);
            this.Name = "UC_RoomStatusReport";
            this.Size = new System.Drawing.Size(1673, 682);
            this.Load += new System.EventHandler(this.UC_RoomStatusReport_Load);
            this.panelTotal.ResumeLayout(false);
            this.panelAvailable.ResumeLayout(false);
            this.panelBooked.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRoomStatus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartRoomStatus)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private Guna.UI2.WinForms.Guna2Panel panelTotal;
        private System.Windows.Forms.Label lblTotalLabel;
        private System.Windows.Forms.Label lblTotalValue;
        private Guna.UI2.WinForms.Guna2Panel panelAvailable;
        private System.Windows.Forms.Label lblAvailLabel;
        private System.Windows.Forms.Label lblAvailValue;
        private Guna.UI2.WinForms.Guna2Panel panelBooked;
        private System.Windows.Forms.Label lblBookedLabel;
        private System.Windows.Forms.Label lblBookedValue;
        private System.Windows.Forms.DataGridView dgvRoomStatus;
        private Guna.UI2.WinForms.Guna2ComboBox cmbStatus;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartRoomStatus;
        private System.Windows.Forms.Label label1;
    }
}