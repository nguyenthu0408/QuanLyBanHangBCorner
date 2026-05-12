using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner
{
    public partial class TimKiemSP : Form
    {
        KetNoi kn = new KetNoi();
        public TimKiemSP()
        {
            InitializeComponent();
        }

        private void TimKiemSP_Load(object sender, EventArgs e)
        {
            // Load các giá trị Tình trạng sản phẩm 
            cboTinhTrangSP.Items.Clear();
            cboTinhTrangSP.Items.Add("Còn hàng");
            cboTinhTrangSP.Items.Add("Hết hàng");
            cboTinhTrangSP.Items.Add("Đang kinh doanh");
            cboTinhTrangSP.Items.Add("Ngừng kinh doanh");
            cboTinhTrangSP.SelectedIndex = -1; // Không chọn mặc định
            // Lấy danh sách tất cả SP
            DataTable dt = kn.LayDuLieu("SELECT Ma_Sp, Ten_Sp FROM SanPham");
            // Gợi ý cho Mã SP
            AutoCompleteStringCollection maList = new AutoCompleteStringCollection();
            foreach (DataRow r in dt.Rows)
                maList.Add(r["Ma_Sp"].ToString());
            txtTKMaSP.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtTKMaSP.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtTKMaSP.AutoCompleteCustomSource = maList;
            // Gợi ý cho Ten SP
            AutoCompleteStringCollection tenList = new AutoCompleteStringCollection();
            foreach (DataRow r in dt.Rows)
                tenList.Add(r["Ten_Sp"].ToString());
            txtTKTenSP.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtTKTenSP.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtTKTenSP.AutoCompleteCustomSource = tenList;
            try
            {
                string sqlDM = "SELECT Ma_Dm, Ten_Dm FROM DMSanPham";
                DataTable dtDM = kn.LayDuLieu(sqlDM);
                cboTKDMSP.DataSource = dtDM.Copy();
                cboTKDMSP.DisplayMember = "Ten_Dm";
                cboTKDMSP.ValueMember = "Ma_Dm";
                cboTKDMSP.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh mục sản phẩm: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            HienThiDanhSachSP();
        }
        private void HienThiDanhSachSP()
        {
            try
            {
                string sql = "SELECT Ma_Sp AS [Mã sản phẩm], Ten_Sp AS [Tên sản phẩm], Mausac_Sp AS [Màu sắc], Slton_Sp AS [SL tồn], Giaban_Sp AS [Giá bán] FROM SanPham";

                DataTable dt = kn.LayDuLieu(sql);
                dgvDSSP.DataSource = dt;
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

                dgvDSSP.Columns["Mã sản phẩm"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDSSP.Columns["Tên sản phẩm"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDSSP.Columns["Màu sắc"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDSSP.Columns["SL tồn"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDSSP.Columns["Giá bán"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                dgvDSSP.Columns["Giá bán"].DefaultCellStyle.Format = "N0";  

                dgvDSSP.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
                dgvDSSP.DefaultCellStyle.SelectionBackColor = Color.LightSkyBlue;
                dgvDSSP.DefaultCellStyle.SelectionForeColor = Color.Black;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách sản phẩm: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTimNCC_Click(object sender, EventArgs e)
        {
            try
            {
                bool coDieuKien =
                    !string.IsNullOrWhiteSpace(txtTKMaSP.Text) ||
                    !string.IsNullOrWhiteSpace(txtTKTenSP.Text) ||
                    cboTKDMSP.SelectedIndex != -1 ||
                    cboTinhTrangSP.SelectedIndex != -1;

                if (!coDieuKien)
                {
                    MessageBox.Show("Vui lòng nhập ít nhất một tiêu chí tìm kiếm!",
                                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return; 
                }

                string sql = @"SELECT Ma_Sp AS [Mã sản phẩm], Ten_Sp AS [Tên sản phẩm], Mausac_Sp AS [Màu sắc],
                       Slton_Sp AS [SL tồn], Giaban_Sp AS [Giá bán]
                       FROM SanPham WHERE 1=1";

                if (!string.IsNullOrWhiteSpace(txtTKMaSP.Text))
                    sql += $" AND Ma_Sp LIKE N'%{txtTKMaSP.Text.Trim()}%'";

                if (!string.IsNullOrWhiteSpace(txtTKTenSP.Text))
                    sql += $" AND Ten_Sp LIKE N'%{txtTKTenSP.Text.Trim()}%'";

                if (cboTKDMSP.SelectedIndex != -1)
                    sql += $" AND Ma_Dm = '{cboTKDMSP.SelectedValue}'";

                if (cboTinhTrangSP.SelectedIndex != -1)
                {
                    string tinhTrang = cboTinhTrangSP.SelectedItem.ToString();

                    if (tinhTrang == "Còn hàng")
                        sql += " AND Slton_Sp > 0";
                    else if (tinhTrang == "Hết hàng")
                        sql += " AND Slton_Sp = 0";
                    else if (tinhTrang == "Đang kinh doanh")
                        sql += " AND TinhTrangKD = N'Đang kinh doanh'";
                    else if (tinhTrang == "Ngừng kinh doanh")
                        sql += " AND TinhTrangKD = N'Ngừng kinh doanh'";
                }

                DataTable dt = kn.LayDuLieu(sql);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy sản phẩm phù hợp!",
                                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                dgvDSSP.DataSource = dt;
                dgvDSSP.Columns["Giá bán"].DefaultCellStyle.Format = "N0"; 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm sản phẩm: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
