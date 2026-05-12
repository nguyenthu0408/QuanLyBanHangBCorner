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

namespace _09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner
{
    public partial class TraCuuHoaDon : Form
    {
        KetNoi kn = new KetNoi();
        private string nguoiDangNhap;
        public TraCuuHoaDon(string tenDN)
        {
            InitializeComponent();
            nguoiDangNhap = tenDN;
        }
        private void LoadSuggestSDTKhach()
        {
            KetNoi kn = new KetNoi();

            string sql = "SELECT Sdt_Kh FROM KhachHang";

            DataTable dt = kn.LayBang(sql, null);

            AutoCompleteStringCollection danhSach = new AutoCompleteStringCollection();

            foreach (DataRow row in dt.Rows)
            {
                danhSach.Add(row["Sdt_Kh"].ToString());
            }

            txtTKKhachHang.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtTKKhachHang.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtTKKhachHang.AutoCompleteCustomSource = danhSach;
        }

        private void LoadSuggestMaNV()
        {
            KetNoi kn = new KetNoi();

            string sql = "SELECT Ma_Nv FROM NhanVien";

            DataTable dt = kn.LayBang(sql, null);

            AutoCompleteStringCollection danhSach = new AutoCompleteStringCollection();

            foreach (DataRow row in dt.Rows)
            {
                danhSach.Add(row["Ma_Nv"].ToString());
            }

            txtTKNguoiLapHD.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtTKNguoiLapHD.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtTKNguoiLapHD.AutoCompleteCustomSource = danhSach;
        }

        private void LoadAutoSuggestMaHD()
        {
            KetNoi kn = new KetNoi();

            string sql = "SELECT Ma_Hd FROM HoaDon";

            DataTable dt = kn.LayBang(sql, null);
            AutoCompleteStringCollection goiY = new AutoCompleteStringCollection();

            foreach (DataRow row in dt.Rows)
            {
                goiY.Add(row["Ma_Hd"].ToString());
            }
            txtTKMaHD.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtTKMaHD.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtTKMaHD.AutoCompleteCustomSource = goiY;
        }
        private void LoadDanhSachHoaDon()
        {
            try
            {
                string sql = @"
SELECT 
    Ma_Hd AS [Mã HD],
    Ma_Nv AS [Người lập],
    Ma_Ca AS [Mã ca],
    Sdt_Kh AS [SĐT khách],
    Ngay_Hd AS [Thời gian],
    Pttt_Hd AS [PTTT],
    Tongtien_Hd AS [Tổng tiền],
    Chietkhau_Hd AS [Chiết khấu],
    Ma_CT AS [CTKM]
FROM HoaDon
ORDER BY Ngay_Hd DESC";

                DataTable dt = kn.LayBang(sql, null);
                dgvDSHD.DataSource = dt;

                dgvDSHD.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvDSHD.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvDSHD.MultiSelect = false;
                dgvDSHD.ReadOnly = true;
                dgvDSHD.AllowUserToAddRows = false;
                dgvDSHD.AllowUserToResizeRows = false;
                dgvDSHD.RowHeadersVisible = false;

                dgvDSHD.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDSHD.ColumnHeadersDefaultCellStyle.Font = new Font("Times New Roman", 11, FontStyle.Bold);
                dgvDSHD.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;

                dgvDSHD.DefaultCellStyle.Font = new Font("Times New Roman", 11, FontStyle.Regular);
                dgvDSHD.DefaultCellStyle.ForeColor = Color.Black;
                dgvDSHD.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dgvDSHD.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
                dgvDSHD.DefaultCellStyle.SelectionBackColor = Color.LightSkyBlue;
                dgvDSHD.DefaultCellStyle.SelectionForeColor = Color.Black;

                dgvDSHD.Columns["Tổng tiền"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvDSHD.Columns["Tổng tiền"].DefaultCellStyle.Format = "N0"; 
                dgvDSHD.Columns["Chiết khấu"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvDSHD.Columns["Chiết khấu"].DefaultCellStyle.Format = "P2"; 

                dgvDSHD.Columns["Mã HD"].Width = 80;
                dgvDSHD.Columns["Người lập"].Width = 80;
                dgvDSHD.Columns["SĐT khách"].Width = 100;
                dgvDSHD.Columns["Thời gian"].Width = 120;
                dgvDSHD.Columns["Tổng tiền"].Width = 140;
                dgvDSHD.Columns["Chiết khấu"].Width = 80;
                dgvDSHD.Columns["PTTT"].Width = 150;
                dgvDSHD.Columns["CTKM"].Width = 100;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách hóa đơn: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void TraCuuHoaDon_Load(object sender, EventArgs e)
        {
            LoadDanhSachHoaDon();
            dtpTKNgayHD.ShowCheckBox = true;
            dtpTKNgayHD.Checked = false;
            LoadAutoSuggestMaHD();
            LoadSuggestMaNV();
            LoadSuggestSDTKhach();
        }
        private void LoadCTHD(string maHD)
        {
            try
            {
                string sql = @"
SELECT 
    c.Ma_Sp AS [Mã SP],
    s.Ten_Sp AS [Tên SP],
    c.Soluong_Sp AS [Số lượng],
    c.Dongia_Sp AS [Đơn giá],
    c.Chietkhau_Sp AS [Chiết khấu]
FROM CTHD c
LEFT JOIN SanPham s ON c.Ma_Sp = s.Ma_Sp
WHERE c.Ma_Hd = @MaHD";

                SqlParameter[] parameters = new SqlParameter[]
                {
            new SqlParameter("@MaHD", maHD)
                };

                DataTable dt = kn.LayBang(sql, parameters);
                dgvCTHD.DataSource = dt;

                dgvCTHD.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvCTHD.MultiSelect = false;
                dgvCTHD.ReadOnly = true;
                dgvCTHD.AllowUserToAddRows = false;
                dgvCTHD.RowHeadersVisible = false;
                dgvCTHD.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                dgvCTHD.Columns["Mã SP"].Width = 80;
                dgvCTHD.Columns["Tên SP"].Width = 200;
                dgvCTHD.Columns["Số lượng"].Width = 80;
                dgvCTHD.Columns["Đơn giá"].Width = 80;
                dgvCTHD.Columns["Chiết khấu"].Width = 130;
                dgvCTHD.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvCTHD.ColumnHeadersDefaultCellStyle.Font = new Font("Times New Roman", 11, FontStyle.Bold);
                dgvCTHD.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
                dgvCTHD.DefaultCellStyle.Font = new Font("Times New Roman", 11, FontStyle.Regular);
                dgvCTHD.DefaultCellStyle.ForeColor = Color.Black;
                dgvCTHD.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dgvCTHD.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
                dgvCTHD.DefaultCellStyle.SelectionBackColor = Color.LightSkyBlue;
                dgvCTHD.DefaultCellStyle.SelectionForeColor = Color.Black;
                dgvCTHD.Columns["Số lượng"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvCTHD.Columns["Đơn giá"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvCTHD.Columns["Đơn giá"].DefaultCellStyle.Format = "N0";
                dgvCTHD.Columns["Chiết khấu"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvCTHD.Columns["Chiết khấu"].DefaultCellStyle.Format = "P2";

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải chi tiết hóa đơn: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void dgvDSHD_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvDSHD.Rows[e.RowIndex];
                txtMaHD.Text = row.Cells["Mã HD"].Value.ToString();
                txtMaNV.Text = row.Cells["Người lập"].Value.ToString();
                txtMaCa.Text = row.Cells["Mã ca"].Value.ToString();
                txtSDT.Text = row.Cells["SĐT khách"].Value != DBNull.Value ? row.Cells["SĐT khách"].Value.ToString() : "";
                dtpTG.Value = Convert.ToDateTime(row.Cells["Thời gian"].Value);
                txtPTTT.Text = row.Cells["PTTT"].Value.ToString();
                txtTong.Text = Convert.ToDecimal(row.Cells["Tổng tiền"].Value).ToString("N0");
                txtCK.Text = row.Cells["Chiết khấu"].Value != DBNull.Value ? (Convert.ToDouble(row.Cells["Chiết khấu"].Value) * 100).ToString("0.##") : "";
                txtKM.Text = row.Cells["CTKM"].Value != DBNull.Value ? row.Cells["CTKM"].Value.ToString() : "";
                LoadCTHD(txtMaHD.Text);
                txtMaHD.ReadOnly = true;
                txtMaNV.ReadOnly = true;
                txtMaCa.ReadOnly = true;
                txtSDT.ReadOnly = true;
                dtpTG.Enabled = false;
                txtPTTT.ReadOnly = true;
                txtTong.ReadOnly = true;
                txtCK.ReadOnly = true;
                txtKM.ReadOnly = true;
            }
        }

        private void btnTimNCC_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra người dùng nhập ít nhất một tiêu chí
                if (string.IsNullOrWhiteSpace(txtTKMaHD.Text) &&
                    string.IsNullOrWhiteSpace(txtTKNguoiLapHD.Text) &&
                    string.IsNullOrWhiteSpace(txtTKKhachHang.Text) &&
                    !dtpTKNgayHD.Checked)
                {
                    MessageBox.Show("Vui lòng nhập ít nhất một tiêu chí tìm kiếm!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string sql = @"
SELECT 
    hd.Ma_Hd AS [Mã HD],
    hd.Ma_Nv AS [Người lập],
    hd.Ma_Ca AS [Mã ca],
    hd.Sdt_Kh AS [SĐT khách],
    hd.Ngay_Hd AS [Thời gian],
    hd.Pttt_Hd AS [PTTT],
    hd.Tongtien_Hd AS [Tổng tiền],
    hd.Chietkhau_Hd AS [Chiết khấu],
    hd.Ma_CT AS [CTKM]
FROM HoaDon hd
WHERE 1=1";

                List<SqlParameter> parameters = new List<SqlParameter>();

                if (!string.IsNullOrWhiteSpace(txtTKMaHD.Text))
                {
                    sql += " AND hd.Ma_Hd LIKE @Ma_Hd";
                    parameters.Add(new SqlParameter("@Ma_Hd", "%" + txtTKMaHD.Text.Trim() + "%"));
                }

                if (!string.IsNullOrWhiteSpace(txtTKNguoiLapHD.Text))
                {
                    sql += " AND hd.Ma_Nv LIKE @Ma_Nv";
                    parameters.Add(new SqlParameter("@Ma_Nv", "%" + txtTKNguoiLapHD.Text.Trim() + "%"));
                }

                if (!string.IsNullOrWhiteSpace(txtTKKhachHang.Text))
                {
                    sql += " AND hd.Sdt_Kh LIKE @Sdt_Kh";
                    parameters.Add(new SqlParameter("@Sdt_Kh", "%" + txtTKKhachHang.Text.Trim() + "%"));
                }

                if (dtpTKNgayHD.Checked)
                {
                    sql += " AND CAST(hd.Ngay_Hd AS DATE) = @Ngay_Hd";
                    parameters.Add(new SqlParameter("@Ngay_Hd", dtpTKNgayHD.Value.Date));
                }

                sql += " ORDER BY hd.Ngay_Hd DESC";

                DataTable dt = kn.LayBang(sql, parameters.ToArray());

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy hóa đơn nào phù hợp!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dgvDSHD.DataSource = null;
                    return;
                }

                dgvDSHD.DataSource = dt;

                // --- Căn chỉnh và format giống LoadDanhSachHoaDon ---
                dgvDSHD.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvDSHD.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvDSHD.MultiSelect = false;
                dgvDSHD.ReadOnly = true;
                dgvDSHD.AllowUserToAddRows = false;
                dgvDSHD.AllowUserToResizeRows = false;
                dgvDSHD.RowHeadersVisible = false;

                dgvDSHD.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDSHD.ColumnHeadersDefaultCellStyle.Font = new Font("Times New Roman", 11, FontStyle.Bold);
                dgvDSHD.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;

                dgvDSHD.DefaultCellStyle.Font = new Font("Times New Roman", 11, FontStyle.Regular);
                dgvDSHD.DefaultCellStyle.ForeColor = Color.Black;
                dgvDSHD.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dgvDSHD.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
                dgvDSHD.DefaultCellStyle.SelectionBackColor = Color.LightSkyBlue;
                dgvDSHD.DefaultCellStyle.SelectionForeColor = Color.Black;

                dgvDSHD.Columns["Tổng tiền"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvDSHD.Columns["Tổng tiền"].DefaultCellStyle.Format = "N0";
                dgvDSHD.Columns["Chiết khấu"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvDSHD.Columns["Chiết khấu"].DefaultCellStyle.Format = "P2";

                dgvDSHD.Columns["Mã HD"].Width = 80;
                dgvDSHD.Columns["Người lập"].Width = 80;
                dgvDSHD.Columns["SĐT khách"].Width = 100;
                dgvDSHD.Columns["Thời gian"].Width = 120;
                dgvDSHD.Columns["Tổng tiền"].Width = 140;
                dgvDSHD.Columns["Chiết khấu"].Width = 80;
                dgvDSHD.Columns["PTTT"].Width = 150;
                dgvDSHD.Columns["CTKM"].Width = 100;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            txtTKMaHD.Clear();
            txtTKNguoiLapHD.Clear();
            txtTKKhachHang.Clear();
            dtpTKNgayHD.Checked = false;
            dgvCTHD.DataSource = null;
            txtMaHD.Clear();
            txtMaNV.Clear();
            txtMaCa.Clear();
            txtSDT.Clear();
            dtpTG.Value = DateTime.Now;
            txtPTTT.Clear();
            txtTong.Clear();
            txtCK.Clear();
            txtKM.Clear();
            txtMaHD.ReadOnly = false;
            txtMaNV.ReadOnly = false;
            txtMaCa.ReadOnly = false;
            txtSDT.ReadOnly = false;
            dtpTG.Enabled = true;
            txtPTTT.ReadOnly = false;
            txtTong.ReadOnly = false;
            txtCK.ReadOnly = false;
            txtKM.ReadOnly = false;
            LoadDanhSachHoaDon();
        }
    }
}
