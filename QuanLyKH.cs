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
    public partial class QuanLyKH : Form
    {
        KetNoi kn = new KetNoi();
        private string nguoiDangNhap;
        public QuanLyKH(string tenDN)
        {
            InitializeComponent();
            nguoiDangNhap = tenDN;
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void txtTKTenNV_TextChanged(object sender, EventArgs e)
        {

        }
        private void LoadDSKH()
        {
            try
            {
                string sql = "SELECT Sdt_Kh, Ho_Kh, Ten_Kh, Diem FROM KhachHang";
                DataTable dtKH = kn.LayDuLieu(sql);
                dtKH.Columns.Add("HoTen", typeof(string), "Ho_Kh + ' ' + Ten_Kh");
                dgvDSKH.DataSource = dtKH;
                dgvDSKH.Columns["Ho_Kh"].Visible = false;
                dgvDSKH.Columns["Ten_Kh"].Visible = false;
                dgvDSKH.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvDSKH.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvDSKH.MultiSelect = false;
                dgvDSKH.ReadOnly = true;
                dgvDSKH.AllowUserToAddRows = false;
                dgvDSKH.AllowUserToResizeRows = false;
                dgvDSKH.RowHeadersVisible = false;
                dgvDSKH.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDSKH.ColumnHeadersDefaultCellStyle.Font = new Font("Times New Roman", 11, FontStyle.Bold);
                dgvDSKH.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
                dgvDSKH.ColumnHeadersDefaultCellStyle.BackColor = Color.AliceBlue;
                dgvDSKH.EnableHeadersVisualStyles = false;
                dgvDSKH.DefaultCellStyle.Font = new Font("Times New Roman", 11, FontStyle.Regular);
                dgvDSKH.DefaultCellStyle.ForeColor = Color.Black;
                dgvDSKH.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dgvDSKH.Columns["Diem"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvDSKH.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
                dgvDSKH.DefaultCellStyle.SelectionBackColor = Color.LightSkyBlue;
                dgvDSKH.DefaultCellStyle.SelectionForeColor = Color.Black;
                dgvDSKH.Columns["Sdt_Kh"].HeaderText = "SĐT";
                dgvDSKH.Columns["HoTen"].HeaderText = "Họ và Tên";
                dgvDSKH.Columns["Diem"].HeaderText = "Điểm";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi load danh sách khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LogHelper.WriteLog("Lỗi load DSKH: " + ex.Message);
            }
        }
        private void QuanLyKH_Load(object sender, EventArgs e)
        {
            txtDiem.Text = "0";
            LoadDSKH();
            try
            {
                DataTable dtSDT = kn.LayDuLieu("SELECT Sdt_Kh FROM KhachHang");
                AutoCompleteStringCollection colSDT = new AutoCompleteStringCollection();
                foreach (DataRow row in dtSDT.Rows)
                {
                    colSDT.Add(row["Sdt_Kh"].ToString());
                }
                txtTKSDT.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                txtTKSDT.AutoCompleteSource = AutoCompleteSource.CustomSource;
                txtTKSDT.AutoCompleteCustomSource = colSDT;
                DataTable dtTenKh = kn.LayDuLieu("SELECT Ho_Kh, Ten_Kh FROM KhachHang");
                AutoCompleteStringCollection colTenKh = new AutoCompleteStringCollection();
                foreach (DataRow row in dtTenKh.Rows)
                {
                    colTenKh.Add($"{row["Ho_Kh"]} {row["Ten_Kh"]}");
                }
                txtTKTenKH.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                txtTKTenKH.AutoCompleteSource = AutoCompleteSource.CustomSource;
                txtTKTenKH.AutoCompleteCustomSource = colTenKh;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi load gợi ý: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LogHelper.WriteLog("Lỗi gợi ý khách hàng: " + ex.Message);
            }
        }

        private void btnTimNCC_Click(object sender, EventArgs e)
        {
            try
            {
                string sdt = txtTKSDT.Text.Trim();
                string tenKh = txtTKTenKH.Text.Trim();
                if (string.IsNullOrEmpty(sdt) && string.IsNullOrEmpty(tenKh))
                {
                    MessageBox.Show("Vui lòng nhập ít nhất một tiêu chí tìm kiếm (SĐT hoặc Họ và Tên).",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string sql = "SELECT Sdt_Kh, Ho_Kh, Ten_Kh, Diem FROM KhachHang WHERE 1=1";

                List<SqlParameter> parameters = new List<SqlParameter>();

                if (!string.IsNullOrEmpty(sdt))
                {
                    sql += " AND Sdt_Kh LIKE @Sdt";
                    parameters.Add(new SqlParameter("@Sdt", "%" + sdt + "%"));
                }
                if (!string.IsNullOrEmpty(tenKh))
                {
                    sql += " AND (Ho_Kh + ' ' + Ten_Kh) LIKE @TenKh";
                    parameters.Add(new SqlParameter("@TenKh", "%" + tenKh + "%"));
                }

                DataTable dtKH = kn.LayBang(sql, parameters.ToArray());
                if (!dtKH.Columns.Contains("HoTen"))
                    dtKH.Columns.Add("HoTen", typeof(string), "Ho_Kh + ' ' + Ten_Kh");

                dgvDSKH.DataSource = dtKH;
                if (dgvDSKH.Columns.Contains("Ho_Kh")) dgvDSKH.Columns["Ho_Kh"].Visible = false;
                if (dgvDSKH.Columns.Contains("Ten_Kh")) dgvDSKH.Columns["Ten_Kh"].Visible = false;
                dgvDSKH.Columns["Sdt_Kh"].HeaderText = "SĐT";
                dgvDSKH.Columns["HoTen"].HeaderText = "Họ và Tên";
                dgvDSKH.Columns["Diem"].HeaderText = "Điểm";

                dgvDSKH.Columns["Sdt_Kh"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDSKH.Columns["Diem"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LogHelper.WriteLog("Lỗi tìm khách hàng: " + ex.Message);
            }
        }

        private void dgvDSKH_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0) 
                {
                    DataGridViewRow row = dgvDSKH.Rows[e.RowIndex];
                    txtSDT.Text = row.Cells["Sdt_Kh"].Value?.ToString() ?? "";
                    txtTenKH.Text = row.Cells["HoTen"].Value?.ToString() ?? "";
                    txtDiem.Text = row.Cells["Diem"].Value?.ToString() ?? "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi chọn khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LogHelper.WriteLog("Lỗi chọn khách hàng: " + ex.Message);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                string sdt = txtSDT.Text.Trim();
                string hoTen = txtTenKH.Text.Trim();
                string diemText = txtDiem.Text.Trim();

                if (string.IsNullOrEmpty(sdt) || string.IsNullOrEmpty(hoTen))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ SĐT và Họ và Tên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(diemText, out decimal diem))
                {
                    MessageBox.Show("Điểm phải là số hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string[] parts = hoTen.Split(' ');
                if (parts.Length < 2)
                {
                    MessageBox.Show("Tên khách hàng phải bao gồm ít nhất Họ và Tên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string tenKh = parts[parts.Length - 1];
                string hoKh = string.Join(" ", parts.Take(parts.Length - 1));
                string sql = "INSERT INTO KhachHang (Sdt_Kh, Ho_Kh, Ten_Kh, Diem) VALUES (@Sdt, @Ho, @Ten, @Diem)";
                SqlParameter[] parameters = new SqlParameter[]
                {
            new SqlParameter("@Sdt", sdt),
            new SqlParameter("@Ho", hoKh),
            new SqlParameter("@Ten", tenKh),
            new SqlParameter("@Diem", diem)
                };

                int result = kn.ThucThi(sql, parameters); 

                if (result > 0)
                {
                    MessageBox.Show("Thêm khách hàng thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LogHelper.WriteLog($"Người dùng '{nguoiDangNhap}' đã thêm khách hàng: SĐT={sdt}, Họ và Tên={hoKh} {tenKh}, Điểm={diem}");
                    LoadDSKH();
                }
                else
                {
                    MessageBox.Show("Thêm khách hàng thất bại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LogHelper.WriteLog("Lỗi thêm khách hàng: " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvDSKH.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn khách hàng cần sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string sdt = dgvDSKH.CurrentRow.Cells["Sdt_Kh"].Value?.ToString();
                string diemText = txtDiem.Text.Trim();

                if (string.IsNullOrEmpty(sdt))
                {
                    MessageBox.Show("SĐT khách hàng không hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(diemText, out decimal diemMoi))
                {
                    MessageBox.Show("Điểm phải là số hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult confirm = MessageBox.Show("Bạn có chắc chắn muốn cập nhật điểm cho khách hàng này?", "Xác nhận sửa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm != DialogResult.Yes)
                {
                    return;
                }

                string sql = "UPDATE KhachHang SET Diem = @Diem WHERE Sdt_Kh = @Sdt";
                SqlParameter[] parameters = new SqlParameter[]
                {
            new SqlParameter("@Diem", diemMoi),
            new SqlParameter("@Sdt", sdt)
                };

                int result = kn.ThucThi(sql, parameters);

                if (result > 0)
                {
                    MessageBox.Show("Cập nhật điểm khách hàng thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LogHelper.WriteLog($"Người dùng '{nguoiDangNhap}' đã cập nhật điểm khách hàng: SĐT={sdt}, Điểm mới={diemMoi}");
                    LoadDSKH();
                }
                else
                {
                    MessageBox.Show("Cập nhật thất bại. Vui lòng kiểm tra lại dữ liệu.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LogHelper.WriteLog("Lỗi sửa khách hàng: " + ex.Message);
            }
        }

        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            txtTKSDT.Clear();
            txtTKTenKH.Clear();
            txtSDT.Clear();
            txtTenKH.Clear();
            txtDiem.Text = "0";
            LoadDSKH();
            dgvDSKH.ClearSelection();
        }
    }
}
