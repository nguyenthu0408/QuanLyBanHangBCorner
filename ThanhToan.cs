using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner
{
    public partial class ThanhToan : Form
    {
        KetNoi kn = new KetNoi();
        private string nguoiDangNhap;
        public ThanhToan(string tenDN)
        {
            InitializeComponent();
            nguoiDangNhap = tenDN;
        }

        private void ThanhToan_Load(object sender, EventArgs e)
        {
            LoadSanPham();
            LoadKhachHang();
            LoadCTKhuyenMai();
            KhoiTaoDSSP();
            rdoTienMat.CheckedChanged += rdoHinhThuc_CheckedChanged;
            rdoTheTinDung.CheckedChanged += rdoHinhThuc_CheckedChanged;
            rdoChuyenKhoan.CheckedChanged += rdoHinhThuc_CheckedChanged;
            rdoMoMo.CheckedChanged += rdoHinhThuc_CheckedChanged;

        }
        private void KhoiTaoDSSP()
        {
            dgvDSSP.Columns.Clear();
            dgvDSSP.Columns.Add("Ma_Sp", "Mã SP");
            dgvDSSP.Columns.Add("Ten_Sp", "Tên SP");
            DataGridViewTextBoxColumn slCol = new DataGridViewTextBoxColumn();
            slCol.Name = "SoLuong";
            slCol.HeaderText = "Số lượng";
            slCol.ValueType = typeof(int);
            dgvDSSP.Columns.Add(slCol);
            DataGridViewTextBoxColumn dgCol = new DataGridViewTextBoxColumn();
            dgCol.Name = "DonGia";
            dgCol.HeaderText = "Đơn giá";
            dgCol.ValueType = typeof(decimal);
            dgvDSSP.Columns.Add(dgCol);
            DataGridViewTextBoxColumn ckCol = new DataGridViewTextBoxColumn();
            ckCol.Name = "ChietKhau";
            ckCol.HeaderText = "Chiết khấu";
            ckCol.ValueType = typeof(decimal);
            ckCol.ReadOnly = true;
            dgvDSSP.Columns.Add(ckCol);
            DataGridViewTextBoxColumn ttCol = new DataGridViewTextBoxColumn();
            ttCol.Name = "ThanhTien";
            ttCol.HeaderText = "Thành tiền";
            ttCol.ValueType = typeof(decimal);
            ttCol.ReadOnly = true;
            dgvDSSP.Columns.Add(ttCol);
            dgvDSSP.AllowUserToAddRows = false;
            dgvDSSP.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDSSP.MultiSelect = false;
            dgvDSSP.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDSSP.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDSSP.MultiSelect = false;
            dgvDSSP.ReadOnly = true;
            dgvDSSP.AllowUserToAddRows = false;
            dgvDSSP.AllowUserToResizeRows = false;
            dgvDSSP.RowHeadersVisible = false;
            dgvDSSP.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDSSP.ColumnHeadersDefaultCellStyle.Font = new Font("Times New Roman", 11, FontStyle.Bold);
            dgvDSSP.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgvDSSP.DefaultCellStyle.Font = new Font("Times New Roman", 11, FontStyle.Regular);
            dgvDSSP.DefaultCellStyle.ForeColor = Color.Black;
            dgvDSSP.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvDSSP.Columns["SoLuong"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvDSSP.Columns["DonGia"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvDSSP.Columns["ThanhTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvDSSP.Columns["ChietKhau"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvDSSP.Columns["Ten_Sp"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvDSSP.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvDSSP.Columns["DonGia"].DefaultCellStyle.Format = "N0";    // ví dụ: 25.000
            dgvDSSP.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
            dgvDSSP.Columns["Ten_Sp"].FillWeight = 330;
            dgvDSSP.Columns["SoLuong"].FillWeight = 110;
            dgvDSSP.Columns["ThanhTien"].FillWeight = 120;
            dgvDSSP.Columns["ChietKhau"].FillWeight = 120;
            dgvDSSP.Columns["DonGia"].FillWeight = 110;
            dgvDSSP.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
            dgvDSSP.DefaultCellStyle.SelectionBackColor = Color.LightSkyBlue;
            dgvDSSP.DefaultCellStyle.SelectionForeColor = Color.Black;

        }
        private void LoadCTKhuyenMai()
        {
            try
            {
                // Chỉ lấy những CTKM còn hiệu lực
                string sql = "SELECT Ten_CT FROM CTKhuyenMai WHERE TinhTrang = 1";
                DataTable dt = kn.LayDuLieu(sql);

                cboCTKM.Items.Clear();
                foreach (DataRow row in dt.Rows)
                {
                    cboCTKM.Items.Add(row["Ten_CT"].ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load CTKM: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadKhachHang()
        {
            try
            {
                string sql = "SELECT Sdt_Kh FROM KhachHang";
                DataTable dt = kn.LayDuLieu(sql);

                txtSDT.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                txtSDT.AutoCompleteSource = AutoCompleteSource.CustomSource;
                AutoCompleteStringCollection colSDT = new AutoCompleteStringCollection();
                foreach (DataRow row in dt.Rows)
                {
                    colSDT.Add(row["Sdt_Kh"].ToString());
                }
                txtSDT.AutoCompleteCustomSource = colSDT;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load khách hàng: " + ex.Message);
            }
        }
        private void LoadSanPham()
        {
            try
            {
                string sql = "SELECT Ma_Sp, Ten_Sp FROM SanPham";
                DataTable dt = kn.LayDuLieu(sql);

                // Gợi ý mã sản phẩm
                txtMaSP.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                txtMaSP.AutoCompleteSource = AutoCompleteSource.CustomSource;
                AutoCompleteStringCollection colMaSP = new AutoCompleteStringCollection();
                foreach (DataRow row in dt.Rows)
                {
                    colMaSP.Add(row["Ma_Sp"].ToString());
                }
                txtMaSP.AutoCompleteCustomSource = colMaSP;

                // Gợi ý tên sản phẩm
                txtTenSP.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                txtTenSP.AutoCompleteSource = AutoCompleteSource.CustomSource;
                AutoCompleteStringCollection colTenSP = new AutoCompleteStringCollection();
                foreach (DataRow row in dt.Rows)
                {
                    colTenSP.Add(row["Ten_Sp"].ToString());
                }
                txtTenSP.AutoCompleteCustomSource = colTenSP;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load sản phẩm: " + ex.Message);
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void txtMaSP_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void txtTenSP_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try { string maSP = txtMaSP.Text.Trim(); string tenSP = txtTenSP.Text.Trim(); int soLuong = (int)nudSL.Value; if (string.IsNullOrEmpty(maSP) || string.IsNullOrEmpty(tenSP)) { MessageBox.Show("Vui lòng nhập Mã SP và Tên SP."); return; } if (soLuong <= 0) { MessageBox.Show("Số lượng phải > 0."); return; } string sqlTon = "SELECT SlTon_Sp, Giaban_Sp FROM SanPham WHERE Ma_Sp=@Ma"; DataTable dtTon = kn.LayBang(sqlTon, new SqlParameter[] { new SqlParameter("@Ma", maSP) }); if (dtTon.Rows.Count == 0) { MessageBox.Show("Sản phẩm không tồn tại."); return; } int slTon = Convert.ToInt32(dtTon.Rows[0]["SlTon_Sp"]); decimal donGia = Convert.ToDecimal(dtTon.Rows[0]["Giaban_Sp"]); int tongSLTrongDS = dgvDSSP.Rows.Cast<DataGridViewRow>().Where(r => r.Cells["Ma_Sp"].Value?.ToString() == maSP).Sum(r => Convert.ToInt32(r.Cells["SoLuong"].Value)); if (soLuong + tongSLTrongDS > slTon) { MessageBox.Show($"Số lượng vượt tồn kho ({slTon - tongSLTrongDS})"); return; } dgvDSSP.Rows.Add(maSP, tenSP, soLuong, donGia, soLuong * donGia); CapNhatTongTien(); txtMaSP.Clear(); txtTenSP.Clear(); nudSL.Value = 1; txtMaSP.Focus(); } catch (Exception ex) { MessageBox.Show("Lỗi thêm SP: " + ex.Message); }
        }

        private void txtMaSP_Leave(object sender, EventArgs e)
        {
            string ma = txtMaSP.Text.Trim();
            if (string.IsNullOrEmpty(ma)) return;

            string sql = "SELECT Ten_Sp FROM SanPham WHERE Ma_Sp = @Ma";
            DataTable dt = kn.LayBang(sql, new SqlParameter[] { new SqlParameter("@Ma", ma) });
            if (dt.Rows.Count > 0)
            {
                txtTenSP.Text = dt.Rows[0]["Ten_Sp"].ToString();
            }
        }

        private void txtTenSP_Leave(object sender, EventArgs e)
        {
            string ten = txtTenSP.Text.Trim();
            if (string.IsNullOrEmpty(ten)) return;

            string sql = "SELECT Ma_Sp FROM SanPham WHERE Ten_Sp = @Ten";
            DataTable dt = kn.LayBang(sql, new SqlParameter[] { new SqlParameter("@Ten", ten) });
            if (dt.Rows.Count > 0)
            {
                txtMaSP.Text = dt.Rows[0]["Ma_Sp"].ToString();
            }
        }

        private void txtSDT_Leave(object sender, EventArgs e)
        {
            string sdt = txtSDT.Text.Trim();
            if (string.IsNullOrEmpty(sdt))
            {
                txtTenKH.Clear();
                txtChietKhau.Clear();
                CapNhatTongTien();
                return;
            }

            string sql = "SELECT Ten_Kh, Diem FROM KhachHang WHERE Sdt_Kh = @SDT";
            DataTable dt = kn.LayBang(sql, new SqlParameter[] { new SqlParameter("@SDT", sdt) });

            if (dt.Rows.Count > 0)
            {
                txtTenKH.Text = dt.Rows[0]["Ten_Kh"].ToString();

                // Kiểm tra điểm
                decimal diem = dt.Rows[0]["Diem"] != DBNull.Value ? Convert.ToDecimal(dt.Rows[0]["Diem"]) : 0;

                if (diem == 10) // nếu điểm = 10
                {
                    txtChietKhau.Text = "0.1"; // 10%
                }
                else
                {
                    txtChietKhau.Text = "0"; // giữ nguyên chiết khấu mặc định
                }

                CapNhatTongTien(); // cập nhật tổng tiền
            }
            else
            {
                txtTenKH.Clear(); // nếu không tìm thấy
                txtChietKhau.Clear();
                CapNhatTongTien();
            }
        }

        private void cboCTKM_SelectedIndexChanged(object sender, EventArgs e)
        {
            string tenCT = cboCTKM.Text.Trim();
            if (string.IsNullOrEmpty(tenCT))
            {
                txtChietKhau.Clear();
                return;
            }

            try
            {
                // Lấy chiết khấu dựa vào tên chương trình
                string sql = "SELECT ChietKhau_CT FROM CTKhuyenMai WHERE Ten_CT = @TenCT AND TinhTrang = 1";
                DataTable dt = kn.LayBang(sql, new SqlParameter[] { new SqlParameter("@TenCT", tenCT) });

                if (dt.Rows.Count > 0)
                {
                    txtChietKhau.Text = dt.Rows[0]["ChietKhau_CT"].ToString();
                    CapNhatTongTien();
                }
                else
                {
                    txtChietKhau.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy chiết khấu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvDSSP_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDSSP.CurrentRow != null)
            {
                // Lấy dữ liệu từ dòng hiện tại
                DataGridViewRow row = dgvDSSP.CurrentRow;

                txtMaSP.Text = row.Cells["Ma_Sp"].Value?.ToString();
                txtTenSP.Text = row.Cells["Ten_Sp"].Value?.ToString();

                if (int.TryParse(row.Cells["SoLuong"].Value?.ToString(), out int sl))
                {
                    nudSL.Value = sl;
                }
                else
                {
                    nudSL.Value = 1;
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvDSSP.CurrentRow != null)
            {
                DialogResult dr = MessageBox.Show(
                    "Bạn có chắc muốn xóa sản phẩm này khỏi danh sách?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (dr == DialogResult.Yes)
                {
                    dgvDSSP.Rows.Remove(dgvDSSP.CurrentRow);
                    CapNhatTongTien();
                    txtMaSP.Clear();
                    txtTenSP.Clear();
                    nudSL.Value = 1;
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void CapNhatTongTien()
        {
            CapNhatThanhTienTheoCTKM();

            decimal tong = dgvDSSP.Rows.Cast<DataGridViewRow>()
                          .Sum(r => Convert.ToDecimal(r.Cells["ThanhTien"].Value));

            decimal giamKH = 0;

            // Giảm giá khách hàng theo điểm
            if (!string.IsNullOrEmpty(txtSDT.Text))
            {
                string sqlKh = "SELECT Diem FROM KhachHang WHERE Sdt_Kh=@SDT";
                DataTable dtKh = kn.LayBang(sqlKh, new SqlParameter[] { new SqlParameter("@SDT", txtSDT.Text.Trim()) });
                if (dtKh.Rows.Count > 0)
                {
                    decimal diem = dtKh.Rows[0]["Diem"] != DBNull.Value ? Convert.ToDecimal(dtKh.Rows[0]["Diem"]) : 0;
                    if (diem >= 10)
                        giamKH = tong * 0.1m;
                }
            }

            decimal tongGiam = giamKH;
            txtTongTien.Text = (tong - tongGiam).ToString("N0");
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvDSSP.CurrentRow != null)
            {
                int soLuongMoi = (int)nudSL.Value;
                DataGridViewRow row = dgvDSSP.CurrentRow;
                string maSP = row.Cells["Ma_Sp"].Value.ToString();
                string sqlTon = "SELECT SlTon_Sp FROM SanPham WHERE Ma_Sp = @Ma";
                DataTable dtTon = kn.LayBang(sqlTon, new SqlParameter[] { new SqlParameter("@Ma", maSP) });

                if (dtTon.Rows.Count == 0)
                {
                    MessageBox.Show("Sản phẩm không tồn tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int slTon = Convert.ToInt32(dtTon.Rows[0]["SlTon_Sp"]);
                int tongSLKhac = 0;
                foreach (DataGridViewRow r in dgvDSSP.Rows)
                {
                    if (r != row && r.Cells["Ma_Sp"].Value?.ToString() == maSP)
                        tongSLKhac += Convert.ToInt32(r.Cells["SoLuong"].Value);
                }

                if (soLuongMoi + tongSLKhac > slTon)
                {
                    MessageBox.Show($"Số lượng vượt quá tồn kho. Tồn kho hiện tại: {slTon - tongSLKhac}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (soLuongMoi <= 0)
                {
                    DialogResult dr = MessageBox.Show(
                        "Số lượng = 0, bạn có muốn xóa sản phẩm này khỏi danh sách?",
                        "Xác nhận xóa",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (dr == DialogResult.Yes)
                    {
                        dgvDSSP.Rows.Remove(row);
                        txtMaSP.Clear();
                        txtTenSP.Clear();
                        nudSL.Value = 1;
                    }
                }
                else
                {
                    row.Cells["SoLuong"].Value = soLuongMoi;

                    if (decimal.TryParse(row.Cells["DonGia"].Value?.ToString(), out decimal donGia))
                    {
                        row.Cells["ThanhTien"].Value = soLuongMoi * donGia;
                        CapNhatTongTien();
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void TinhTienThoi()
        {
            if (decimal.TryParse(txtTongTien.Text.Replace(",", ""), out decimal tongTien) &&
                decimal.TryParse(txtKhachDua.Text.Replace(",", ""), out decimal khachDua))
            {
                if (khachDua < tongTien)
                {
                    MessageBox.Show("Số tiền khách đưa nhỏ hơn tổng tiền!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtThoi.Clear();
                    return;
                }

                decimal thoi = khachDua - tongTien;
                txtThoi.Text = thoi.ToString("N0");
            }
            else
            {
                txtThoi.Clear();
            }
        }
        private void rdoHinhThuc_CheckedChanged(object sender, EventArgs e)
        {
            bool isTienMat = rdoTienMat.Checked;
            txtKhachDua.Enabled = isTienMat;
            txtThoi.Enabled = isTienMat;

            if (!isTienMat)
            {
                txtKhachDua.Clear();
                txtThoi.Clear();
            }
        }

        private void rdoTienMat_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void txtKhachDua_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                TinhTienThoi();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void btnThoi_Click(object sender, EventArgs e)
        {
            TinhTienThoi();
        }

        private void CapNhatThanhTienTheoCTKM()
        {
            // Lấy % chiết khấu CTKM nếu có
            decimal chietKhauCT = 0;
            string tenCT = cboCTKM.Text.Trim();
            HashSet<string> danhMucGiam = new HashSet<string>();

            if (!string.IsNullOrEmpty(tenCT))
            {
                string sqlCT = "SELECT Ma_CT, ChietKhau_CT, BatDau, KetThuc FROM CTKhuyenMai WHERE Ten_CT=@TenCT AND TinhTrang=1";
                DataTable dtCT = kn.LayBang(sqlCT, new SqlParameter[] { new SqlParameter("@TenCT", tenCT) });

                if (dtCT.Rows.Count > 0)
                {
                    DateTime now = DateTime.Now;
                    DateTime batDau = Convert.ToDateTime(dtCT.Rows[0]["BatDau"]);
                    DateTime ketThuc = Convert.ToDateTime(dtCT.Rows[0]["KetThuc"]);

                    if (now >= batDau && now <= ketThuc)
                    {
                        chietKhauCT = Convert.ToDecimal(dtCT.Rows[0]["ChietKhau_CT"]);
                        string maCT = dtCT.Rows[0]["Ma_CT"].ToString();

                        // Lấy danh sách danh mục được giảm
                        string sqlDK = "SELECT dk.Ten_DK FROM CTKM_DK cdk JOIN DieuKien dk ON cdk.Ma_DK = dk.Ma_DK WHERE cdk.Ma_CT=@MaCT";
                        DataTable dtDK = kn.LayBang(sqlDK, new SqlParameter[] { new SqlParameter("@MaCT", maCT) });

                        foreach (DataRow dk in dtDK.Rows)
                        {
                            string tenDK = dk["Ten_DK"].ToString();
                            if (tenDK.StartsWith("Thuộc danh mục"))
                                danhMucGiam.Add(tenDK.Replace("Thuộc danh mục", "").Trim().ToUpper());
                        }
                    }
                }
            }

            // Cập nhật từng sản phẩm
            foreach (DataGridViewRow row in dgvDSSP.Rows)
            {
                decimal donGia = Convert.ToDecimal(row.Cells["DonGia"].Value);
                int soLuong = Convert.ToInt32(row.Cells["SoLuong"].Value);
                decimal thanhTien = donGia * soLuong;

                string maSp = row.Cells["Ma_Sp"].Value.ToString();
                string sqlDm = "SELECT dm.Ten_Dm FROM SanPham sp JOIN DMSanPham dm ON sp.Ma_Dm = dm.Ma_Dm WHERE sp.Ma_Sp=@MaSp";
                object tenDmObj = kn.ThucThiCoTraVe(sqlDm, new SqlParameter[] { new SqlParameter("@MaSp", maSp) });
                string tenDm = tenDmObj?.ToString() ?? "";

                decimal chietKhauSp = danhMucGiam.Contains(tenDm.ToUpper()) ? chietKhauCT : 0;
                decimal thanhTienSauCK = thanhTien * (1 - chietKhauSp);

                row.Cells["ChietKhau"].Value = chietKhauSp;
                row.Cells["ThanhTien"].Value = thanhTienSauCK;
            }
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvDSSP.Rows.Count == 0)
                {
                    MessageBox.Show("Danh sách sản phẩm trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!rdoTienMat.Checked && !rdoChuyenKhoan.Checked && !rdoTheTinDung.Checked && !rdoMoMo.Checked)
                {
                    MessageBox.Show("Vui lòng chọn hình thức thanh toán!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                // Lấy hình thức thanh toán
                string pttt = rdoTienMat.Checked ? "Tiền mặt" :
                  rdoChuyenKhoan.Checked ? "Chuyển khoản" :
                  rdoTheTinDung.Checked ? "Thẻ" : "MoMo";
                decimal dua = 0;
                decimal thoi = 0;

                if (pttt == "Tiền mặt")
                {
                    decimal.TryParse(txtKhachDua.Text.Replace(",", ""), out dua);
                    decimal.TryParse(txtThoi.Text.Replace(",", ""), out thoi);
                }
                // Lấy Ma_Ca hiện tại
                string sql = @"SELECT TOP 1 Ma_Ca FROM Ca WHERE Tg_KetThuc IS NULL ORDER BY Ma_Ca DESC";
                DataTable dt = kn.LayDuLieu(sql);
                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Chưa có ca nào đang mở. Vui lòng mở ca trước khi lập hóa đơn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string maCa = dt.Rows[0]["Ma_Ca"].ToString();

                // Lấy Ma_Nv từ TenDN
                string sqlNv = @"SELECT t.Ma_Nv, n.Ten_Nv FROM TaiKhoan t INNER JOIN NhanVien n ON t.Ma_Nv = n.Ma_Nv WHERE t.TenDn = @TenDn";
                DataTable dtNv = kn.LayBang(sqlNv, new SqlParameter[] { new SqlParameter("@TenDn", nguoiDangNhap) });
                if (dtNv.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy nhân viên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                string maNv = dtNv.Rows[0]["Ma_Nv"].ToString();
                string tenNv = dtNv.Rows[0]["Ten_Nv"].ToString();

                // Tạo Ma_Hd mới
                string sqlLastHd = "SELECT TOP 1 Ma_Hd FROM HoaDon ORDER BY Ma_Hd DESC";
                DataTable dtLastHd = kn.LayBang(sqlLastHd, null);
                string maHd = dtLastHd.Rows.Count > 0 ? dtLastHd.Rows[0]["Ma_Hd"].ToString() : "HD0000000";
                int nextHdInt = int.Parse(maHd.Substring(2)) + 1;
                maHd = "HD" + nextHdInt.ToString("D7");

                // Lấy thông tin khách hàng và chiết khấu
                string sdtKh = string.IsNullOrWhiteSpace(txtSDT.Text) ? null : txtSDT.Text.Trim();
                string khachHang = string.IsNullOrWhiteSpace(txtSDT.Text) ? "Khách vãng lai" : txtTenKH.Text.Trim();
                decimal chietKhauHd = string.IsNullOrEmpty(txtChietKhau.Text) ? 0 : decimal.Parse(txtChietKhau.Text);
                string maCt = null;
                if (!string.IsNullOrEmpty(cboCTKM.Text))
                {
                    string sqlCt = "SELECT Ma_CT FROM CTKhuyenMai WHERE Ten_CT = @TenCT";
                    DataTable dtCt = kn.LayBang(sqlCt, new SqlParameter[] { new SqlParameter("@TenCT", cboCTKM.Text.Trim()) });
                    if (dtCt.Rows.Count > 0)
                        maCt = dtCt.Rows[0]["Ma_CT"].ToString();
                }
                bool suDungDiem = false;
                int diemKH = 0;
                if (!string.IsNullOrWhiteSpace(sdtKh))
                {
                    string sqlDiem = "SELECT ISNULL(Diem, 0) FROM KhachHang WHERE Sdt_Kh = @sdt";
                    object diemObj = kn.ThucThiCoTraVe(sqlDiem, new SqlParameter[] {
        new SqlParameter("@sdt", sdtKh)
    });
                    diemKH = diemObj != null ? Convert.ToInt32(diemObj) : 0;

                    if (diemKH >= 10)
                    {
                        string sqlReset = "UPDATE KhachHang SET Diem = 0 WHERE Sdt_Kh = @Sdt";
                        kn.ThucThi(sqlReset, new SqlParameter[] {
        new SqlParameter("@Sdt", sdtKh)
    });

                        suDungDiem = true;

                        LogHelper.WriteLog($"Khách {sdtKh} có 10 điểm dùng ưu đãi, reset điểm về 0.");
                    }

                }

                // Tính chiết khấu từng sản phẩm và tổng tiền
                decimal tongTien = 0;
                foreach (DataGridViewRow row in dgvDSSP.Rows)
                {
                    decimal donGia = decimal.Parse(row.Cells["DonGia"].Value.ToString());
                    int sl = int.Parse(row.Cells["SoLuong"].Value.ToString());
                    decimal thanhTien = donGia * sl;

                    // Lấy % chiết khấu từ CTKM
                    decimal chietKhauSp = 0;
                    if (!string.IsNullOrEmpty(cboCTKM.Text))
                    {
                        string sqlCK = "SELECT ChietKhau_CT FROM CTKhuyenMai WHERE Ten_CT=@TenCT AND TinhTrang=1";
                        object ckObj = kn.ThucThiCoTraVe(sqlCK, new SqlParameter[] { new SqlParameter("@TenCT", cboCTKM.Text.Trim()) });
                        if (ckObj != null)
                            chietKhauSp = Convert.ToDecimal(ckObj);
                    }

                    decimal thanhTienSauCK = thanhTien * (1 - chietKhauSp);
                    row.Cells["ThanhTien"].Value = thanhTienSauCK;
                    row.Cells["ChietKhau"].Value = chietKhauSp;

                    tongTien += thanhTienSauCK;
                }
                if (chietKhauHd > 0)
                    tongTien -= chietKhauHd;
                // Giảm thêm 10% nếu khách dùng điểm thưởng
                if (suDungDiem)
                {
                    tongTien = tongTien * 0.9m;
                }

                // Lưu HoaDon
                string sqlInsertHd = @"

INSERT INTO HoaDon(Ma_Hd, Ma_Nv, Ma_Ca, Sdt_Kh, Ngay_Hd, Pttt_Hd, Tongtien_Hd, Chietkhau_Hd, Ma_CT)
VALUES(@MaHd, @MaNv, @MaCa, @SdtKh, @NgayHd, @Pttt, @TongTien, @ChietKhau, @MaCt)";
                kn.ThucThi(sqlInsertHd, new SqlParameter[]
                {
new SqlParameter("@MaHd", maHd),
new SqlParameter("@MaNv", maNv),
new SqlParameter("@MaCa", maCa),
new SqlParameter("@SdtKh", (object)sdtKh ?? DBNull.Value),
new SqlParameter("@NgayHd", DateTime.Now),
new SqlParameter("@Pttt", pttt),
new SqlParameter("@TongTien", tongTien),
new SqlParameter("@ChietKhau", chietKhauHd),
new SqlParameter("@MaCt", (object)maCt ?? DBNull.Value)
                });

                // Lưu CTHD
                foreach (DataGridViewRow row in dgvDSSP.Rows)
                {
                    string maSp = row.Cells["Ma_Sp"].Value.ToString();
                    int sl = int.Parse(row.Cells["SoLuong"].Value.ToString());
                    decimal donGia = decimal.Parse(row.Cells["DonGia"].Value.ToString());
                    decimal chietKhauSp = Convert.ToDecimal(row.Cells["ChietKhau"].Value); // phần trăm

                    string sqlInsertCt = @"

INSERT INTO CTHD(Ma_Sp, Ma_Hd, Soluong_Sp, Dongia_Sp, Chietkhau_Sp)
VALUES(@MaSp, @MaHd, @SoLuong, @DonGia, @ChietKhauSp)";
                    kn.ThucThi(sqlInsertCt, new SqlParameter[]
                    {
new SqlParameter("@MaSp", maSp),
new SqlParameter("@MaHd", maHd),
new SqlParameter("@SoLuong", sl),
new SqlParameter("@DonGia", donGia),
new SqlParameter("@ChietKhauSp", chietKhauSp) 
                    });

                    // Cập nhật tồn kho
                    string sqlUpdateTon = "UPDATE SanPham SET SlTon_Sp = SlTon_Sp - @SL WHERE Ma_Sp = @MaSp";
                    kn.ThucThi(sqlUpdateTon, new SqlParameter[]
                    {
            new SqlParameter("@SL", sl),
            new SqlParameter("@MaSp", maSp)
                    });
                }
                // Lưu GiaoDich
                string sqlLastGd = "SELECT TOP 1 Ma_Gd FROM GiaoDich ORDER BY Ma_Gd DESC";
                DataTable dtLastGd = kn.LayBang(sqlLastGd, null);
                int nextGd = dtLastGd.Rows.Count > 0 ? Convert.ToInt32(dtLastGd.Rows[0]["Ma_Gd"]) + 1 : 1;
                string sqlInsertGd = @"

INSERT INTO GiaoDich(Ma_Gd, Ma_Hd, Sotien, Pttt_Gd, Ngay_Gd)
VALUES(@MaGd, @MaHd, @SoTien, @Pttt, @NgayGd)";
                kn.ThucThi(sqlInsertGd, new SqlParameter[]
                {
new SqlParameter("@MaGd", nextGd),
new SqlParameter("@MaHd", maHd),
new SqlParameter("@SoTien", tongTien),
new SqlParameter("@Pttt", pttt),
new SqlParameter("@NgayGd", DateTime.Now)
                });
                if (!string.IsNullOrWhiteSpace(sdtKh) && tongTien >= 200000)
                {
                    string sqlTangDiem =
                        "UPDATE KhachHang SET Diem = ISNULL(Diem,0) + 1 WHERE Sdt_Kh = @SdtKh";

                    kn.ThucThi(sqlTangDiem, new SqlParameter[] {
        new SqlParameter("@SdtKh", sdtKh)
    });

                    LogHelper.WriteLog($"Khách {sdtKh} được cộng 1 điểm vì hóa đơn >= 200000 đồng.");
                }


                // Chuẩn bị DataTable cho báo cáo
                DataTable dtReport = new DataTable();
                dtReport.Columns.Add("Ma_Sp", typeof(string));
                dtReport.Columns.Add("Ten_Sp", typeof(string));
                dtReport.Columns.Add("Soluong_Sp", typeof(int));
                dtReport.Columns.Add("Dongia_Sp", typeof(decimal));
                dtReport.Columns.Add("ThanhTien", typeof(decimal));

                foreach (DataGridViewRow row in dgvDSSP.Rows)
                {
                    dtReport.Rows.Add(
                        row.Cells["Ma_Sp"].Value,
                        row.Cells["Ten_Sp"].Value,
                        row.Cells["SoLuong"].Value,
                        row.Cells["DonGia"].Value,
                        row.Cells["ThanhTien"].Value
                    );
                }

                // Mở form HoaDon và truyền dữ liệu + tham số
                HoaDon frmHoaDon = new HoaDon(
    nguoiDangNhap, dtReport, maHd, khachHang, maCa,
    tenNv, chietKhauHd, tongTien, dua, thoi
);
                frmHoaDon.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lập hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtKhachDua_Leave(object sender, EventArgs e)
        {
                TinhTienThoi();
        }
    }
}
