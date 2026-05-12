namespace _09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner
{
    partial class BanHang
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.btnMoCa = new System.Windows.Forms.ToolStripMenuItem();
            this.kếtCaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnThemKH = new System.Windows.Forms.ToolStripMenuItem();
            this.btnTimKiemKH = new System.Windows.Forms.ToolStripMenuItem();
            this.btnTKSP = new System.Windows.Forms.ToolStripMenuItem();
            this.btnTKHD = new System.Windows.Forms.ToolStripMenuItem();
            this.panel1 = new System.Windows.Forms.Panel();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.MistyRose;
            this.menuStrip1.Dock = System.Windows.Forms.DockStyle.Left;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnMoCa,
            this.kếtCaToolStripMenuItem,
            this.btnThemKH,
            this.btnTimKiemKH,
            this.btnTKSP,
            this.btnTKHD});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(251, 602);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // btnMoCa
            // 
            this.btnMoCa.BackColor = System.Drawing.Color.MistyRose;
            this.btnMoCa.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Bold);
            this.btnMoCa.Name = "btnMoCa";
            this.btnMoCa.Size = new System.Drawing.Size(238, 30);
            this.btnMoCa.Text = "Mở ca";
            this.btnMoCa.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMoCa.Click += new System.EventHandler(this.btnMoCa_Click);
            // 
            // kếtCaToolStripMenuItem
            // 
            this.kếtCaToolStripMenuItem.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Bold);
            this.kếtCaToolStripMenuItem.Name = "kếtCaToolStripMenuItem";
            this.kếtCaToolStripMenuItem.Size = new System.Drawing.Size(238, 30);
            this.kếtCaToolStripMenuItem.Text = "Kết ca";
            this.kếtCaToolStripMenuItem.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.kếtCaToolStripMenuItem.Click += new System.EventHandler(this.kếtCaToolStripMenuItem_Click);
            // 
            // btnThemKH
            // 
            this.btnThemKH.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Bold);
            this.btnThemKH.Name = "btnThemKH";
            this.btnThemKH.Size = new System.Drawing.Size(238, 30);
            this.btnThemKH.Text = "Thêm khách hàng";
            this.btnThemKH.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnThemKH.Click += new System.EventHandler(this.btnThemKH_Click);
            // 
            // btnTimKiemKH
            // 
            this.btnTimKiemKH.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Bold);
            this.btnTimKiemKH.Name = "btnTimKiemKH";
            this.btnTimKiemKH.Size = new System.Drawing.Size(238, 30);
            this.btnTimKiemKH.Text = "Tìm kiếm khách hàng";
            this.btnTimKiemKH.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTimKiemKH.Click += new System.EventHandler(this.btnTimKiemKH_Click);
            // 
            // btnTKSP
            // 
            this.btnTKSP.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Bold);
            this.btnTKSP.Name = "btnTKSP";
            this.btnTKSP.Size = new System.Drawing.Size(238, 30);
            this.btnTKSP.Text = "Tìm kiếm sản phẩm";
            this.btnTKSP.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTKSP.Click += new System.EventHandler(this.tìmKiếmSảnPhẩmToolStripMenuItem_Click);
            // 
            // btnTKHD
            // 
            this.btnTKHD.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Bold);
            this.btnTKHD.Name = "btnTKHD";
            this.btnTKHD.Size = new System.Drawing.Size(238, 30);
            this.btnTKHD.Text = "Tìm kiếm hóa đơn";
            this.btnTKHD.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTKHD.Click += new System.EventHandler(this.btnTKHD_Click);
            // 
            // panel1
            // 
            this.panel1.Location = new System.Drawing.Point(254, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1080, 602);
            this.panel1.TabIndex = 1;
            // 
            // BanHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1336, 602);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "BanHang";
            this.Text = "BanHang";
            this.Load += new System.EventHandler(this.BanHang_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem btnMoCa;
        private System.Windows.Forms.ToolStripMenuItem kếtCaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem btnThemKH;
        private System.Windows.Forms.ToolStripMenuItem btnTimKiemKH;
        private System.Windows.Forms.ToolStripMenuItem btnTKSP;
        private System.Windows.Forms.ToolStripMenuItem btnTKHD;
        private System.Windows.Forms.Panel panel1;
    }
}