namespace _09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner
{
    partial class QuanTriHT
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
            this.btnSaoLuu = new System.Windows.Forms.Button();
            this.cboTanSuat = new System.Windows.Forms.ComboBox();
            this.btnThietLap = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.btnPhucHoi = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dtpGio = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.txtFile = new System.Windows.Forms.TextBox();
            this.btnFile = new System.Windows.Forms.PictureBox();
            this.btnNhatKy = new System.Windows.Forms.Button();
            this.dgvNhatKy = new System.Windows.Forms.DataGridView();
            this.btnTaiLai = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnFile)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhatKy)).BeginInit();
            this.SuspendLayout();
            // 
            // btnSaoLuu
            // 
            this.btnSaoLuu.BackColor = System.Drawing.Color.MistyRose;
            this.btnSaoLuu.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold);
            this.btnSaoLuu.Location = new System.Drawing.Point(806, 122);
            this.btnSaoLuu.Name = "btnSaoLuu";
            this.btnSaoLuu.Size = new System.Drawing.Size(269, 38);
            this.btnSaoLuu.TabIndex = 53;
            this.btnSaoLuu.Text = "Sao lưu dữ liệu hiện tại";
            this.btnSaoLuu.UseVisualStyleBackColor = false;
            this.btnSaoLuu.Click += new System.EventHandler(this.btnSaoLuu_Click);
            // 
            // cboTanSuat
            // 
            this.cboTanSuat.Font = new System.Drawing.Font("Times New Roman", 15.75F);
            this.cboTanSuat.FormattingEnabled = true;
            this.cboTanSuat.Location = new System.Drawing.Point(104, 57);
            this.cboTanSuat.Name = "cboTanSuat";
            this.cboTanSuat.Size = new System.Drawing.Size(530, 31);
            this.cboTanSuat.TabIndex = 37;
            this.cboTanSuat.SelectedIndexChanged += new System.EventHandler(this.cboTanSuat_SelectedIndexChanged);
            // 
            // btnThietLap
            // 
            this.btnThietLap.BackColor = System.Drawing.Color.MistyRose;
            this.btnThietLap.Location = new System.Drawing.Point(1230, 95);
            this.btnThietLap.Name = "btnThietLap";
            this.btnThietLap.Size = new System.Drawing.Size(112, 38);
            this.btnThietLap.TabIndex = 10;
            this.btnThietLap.Text = "Thiết lập";
            this.btnThietLap.UseVisualStyleBackColor = false;
            this.btnThietLap.Click += new System.EventHandler(this.btnThietLap_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(5, 59);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(94, 24);
            this.label2.TabIndex = 0;
            this.label2.Text = "Tần suất:";
            // 
            // btnPhucHoi
            // 
            this.btnPhucHoi.BackColor = System.Drawing.Color.MistyRose;
            this.btnPhucHoi.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold);
            this.btnPhucHoi.Location = new System.Drawing.Point(1081, 122);
            this.btnPhucHoi.Name = "btnPhucHoi";
            this.btnPhucHoi.Size = new System.Drawing.Size(269, 38);
            this.btnPhucHoi.TabIndex = 56;
            this.btnPhucHoi.Text = "Phục hồi dữ liệu";
            this.btnPhucHoi.UseVisualStyleBackColor = false;
            this.btnPhucHoi.Click += new System.EventHandler(this.btnPhucHoi_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.label1.Location = new System.Drawing.Point(520, 6);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(315, 32);
            this.label1.TabIndex = 54;
            this.label1.Text = "QUẢN TRỊ HỆ THỐNG";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dtpGio);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.cboTanSuat);
            this.groupBox1.Controls.Add(this.btnThietLap);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(4, 177);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1346, 140);
            this.groupBox1.TabIndex = 55;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thông tin sao lưu tự động";
            // 
            // dtpGio
            // 
            this.dtpGio.CustomFormat = "HH:mm:ss";
            this.dtpGio.Font = new System.Drawing.Font("Times New Roman", 15.75F);
            this.dtpGio.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpGio.Location = new System.Drawing.Point(809, 53);
            this.dtpGio.Name = "dtpGio";
            this.dtpGio.Size = new System.Drawing.Size(530, 32);
            this.dtpGio.TabIndex = 39;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(702, 59);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(101, 24);
            this.label3.TabIndex = 38;
            this.label3.Text = "Thời gian:";
            // 
            // txtFile
            // 
            this.txtFile.Font = new System.Drawing.Font("Times New Roman", 15.75F);
            this.txtFile.Location = new System.Drawing.Point(4, 74);
            this.txtFile.Name = "txtFile";
            this.txtFile.Size = new System.Drawing.Size(1346, 32);
            this.txtFile.TabIndex = 58;
            // 
            // btnFile
            // 
            this.btnFile.BackgroundImage = global::_09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner.Properties.Resources._0f73a5fca4df0d43bb112eb6ec239dc7_removebg_preview;
            this.btnFile.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnFile.Location = new System.Drawing.Point(1316, 76);
            this.btnFile.Name = "btnFile";
            this.btnFile.Size = new System.Drawing.Size(30, 27);
            this.btnFile.TabIndex = 59;
            this.btnFile.TabStop = false;
            this.btnFile.Click += new System.EventHandler(this.btnFile_Click);
            // 
            // btnNhatKy
            // 
            this.btnNhatKy.BackColor = System.Drawing.Color.MistyRose;
            this.btnNhatKy.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold);
            this.btnNhatKy.Location = new System.Drawing.Point(4, 340);
            this.btnNhatKy.Name = "btnNhatKy";
            this.btnNhatKy.Size = new System.Drawing.Size(269, 38);
            this.btnNhatKy.TabIndex = 60;
            this.btnNhatKy.Text = "Xem nhật ký";
            this.btnNhatKy.UseVisualStyleBackColor = false;
            this.btnNhatKy.Click += new System.EventHandler(this.btnNhatKy_Click);
            // 
            // dgvNhatKy
            // 
            this.dgvNhatKy.BackgroundColor = System.Drawing.Color.White;
            this.dgvNhatKy.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNhatKy.Location = new System.Drawing.Point(4, 384);
            this.dgvNhatKy.Name = "dgvNhatKy";
            this.dgvNhatKy.Size = new System.Drawing.Size(1346, 215);
            this.dgvNhatKy.TabIndex = 61;
            // 
            // btnTaiLai
            // 
            this.btnTaiLai.BackColor = System.Drawing.Color.MistyRose;
            this.btnTaiLai.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold);
            this.btnTaiLai.Location = new System.Drawing.Point(1217, 27);
            this.btnTaiLai.Name = "btnTaiLai";
            this.btnTaiLai.Size = new System.Drawing.Size(133, 38);
            this.btnTaiLai.TabIndex = 62;
            this.btnTaiLai.Text = "Tải lại trang";
            this.btnTaiLai.UseVisualStyleBackColor = false;
            this.btnTaiLai.Click += new System.EventHandler(this.btnTaiLai_Click);
            // 
            // QuanTriHT
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1355, 602);
            this.Controls.Add(this.btnTaiLai);
            this.Controls.Add(this.dgvNhatKy);
            this.Controls.Add(this.btnNhatKy);
            this.Controls.Add(this.btnFile);
            this.Controls.Add(this.txtFile);
            this.Controls.Add(this.btnSaoLuu);
            this.Controls.Add(this.btnPhucHoi);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.groupBox1);
            this.Name = "QuanTriHT";
            this.Text = "QuanTriHT";
            this.Load += new System.EventHandler(this.QuanTriHT_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnFile)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhatKy)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnSaoLuu;
        private System.Windows.Forms.ComboBox cboTanSuat;
        private System.Windows.Forms.Button btnThietLap;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnPhucHoi;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtFile;
        private System.Windows.Forms.PictureBox btnFile;
        private System.Windows.Forms.DateTimePicker dtpGio;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnNhatKy;
        private System.Windows.Forms.DataGridView dgvNhatKy;
        private System.Windows.Forms.Button btnTaiLai;
    }
}