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
    public partial class TraCuuCa : Form
    {
        KetNoi kn = new KetNoi();
        private string nguoiDangNhap;
        public TraCuuCa(string tenDN)
        {
            InitializeComponent();
            nguoiDangNhap = tenDN;
        }
        private void LoadDSCa()
        {
            try
            {
                string sql = "SELECT Ma_Ca AS [Mã Ca], Ma_Nv AS [Mã NV], Tg_BatDau AS [Bắt đầu], Tg_KetThuc AS [Kết thúc], DoanhThu AS [Doanh thu] FROM Ca";

                DataTable dt = kn.LayBang(sql, null);
                dgvDSCa.DataSource = dt;
                dgvDSCa.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvDSCa.MultiSelect = false;
                dgvDSCa.ReadOnly = true;
                dgvDSCa.AllowUserToAddRows = false;
                dgvDSCa.RowHeadersVisible = false;
                dgvDSCa.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;


                dgvDSCa.Columns["Mã Ca"].Width = 80;
                dgvDSCa.Columns["Mã NV"].Width = 80;
                dgvDSCa.Columns["Bắt đầu"].Width = 150;
                dgvDSCa.Columns["Kết thúc"].Width = 150;
                dgvDSCa.Columns["Doanh thu"].Width = 120;

                dgvDSCa.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDSCa.ColumnHeadersDefaultCellStyle.Font = new Font("Times New Roman", 11, FontStyle.Bold);
                dgvDSCa.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;


                dgvDSCa.DefaultCellStyle.Font = new Font("Times New Roman", 11, FontStyle.Regular);
                dgvDSCa.DefaultCellStyle.ForeColor = Color.Black;
                dgvDSCa.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

                dgvDSCa.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;

                dgvDSCa.DefaultCellStyle.SelectionBackColor = Color.LightSkyBlue;
                dgvDSCa.DefaultCellStyle.SelectionForeColor = Color.Black;

                dgvDSCa.Columns["Doanh thu"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvDSCa.Columns["Doanh thu"].DefaultCellStyle.Format = "N0"; // 1,000,000

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách ca: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TraCuuCa_Load(object sender, EventArgs e)
        {
            LoadDSCa();
            dgvDSCa.CellClick += dgvDSCa_CellClick;
            try
            {
                // Load gợi ý Ma_Ca vào txtMaCa
                DataTable dtMaCa = kn.LayDuLieu("SELECT Ma_Ca FROM Ca");
                AutoCompleteStringCollection colMaCa = new AutoCompleteStringCollection();
                foreach (DataRow row in dtMaCa.Rows)
                {
                    colMaCa.Add(row["Ma_Ca"].ToString());
                }
                txtTKMaCa.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                txtTKMaCa.AutoCompleteSource = AutoCompleteSource.CustomSource;
                txtTKMaCa.AutoCompleteCustomSource = colMaCa;

                // Load gợi ý Ma_Nv (Người mở ca) vào txtTKNguoiMoCa
                DataTable dtMaNv = kn.LayDuLieu("SELECT Ma_Nv FROM NhanVien");
                AutoCompleteStringCollection colMaNv = new AutoCompleteStringCollection();
                foreach (DataRow row in dtMaNv.Rows)
                {
                    colMaNv.Add(row["Ma_Nv"].ToString());
                }
                txtTKNguoiMoCa.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                txtTKNguoiMoCa.AutoCompleteSource = AutoCompleteSource.CustomSource;
                txtTKNguoiMoCa.AutoCompleteCustomSource = colMaNv;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi load gợi ý: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LogHelper.WriteLog("Lỗi load gợi ý XemCa: " + ex.Message);
            }
            dtpTKNgayCa.Format = DateTimePickerFormat.Custom;
            dtpTKNgayCa.CustomFormat = "dd/MM/yyyy";
            dtpTKNgayCa.ShowCheckBox = true;
            dtpTKNgayCa.Checked = false;

        }

        private void dgvDSCa_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvDSCa.Rows[e.RowIndex];

            txtMaCa.Text = row.Cells["Mã Ca"].Value.ToString();
            txtMaNV.Text = row.Cells["Mã NV"].Value.ToString();

            DateTime batDau, ketThuc;

            if (DateTime.TryParse(row.Cells["Bắt đầu"].Value.ToString(), out batDau))
            {
                dtpBatDau.Value = batDau;
                dtpBatDau.CustomFormat = "dd/MM/yyyy HH:mm:ss";
                dtpBatDau.Format = DateTimePickerFormat.Custom;
            }

            if (DateTime.TryParse(row.Cells["Kết thúc"].Value.ToString(), out ketThuc))
            {
                dtpKetThuc.Value = ketThuc;
                dtpKetThuc.CustomFormat = "dd/MM/yyyy HH:mm:ss";
                dtpKetThuc.Format = DateTimePickerFormat.Custom;
            }
            txtDoanhThu.Text = string.Format("{0:N0}", row.Cells["Doanh thu"].Value);
        }

        private void btnTim_Click(object sender, EventArgs e)
        {

        }

        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            try
            {
                txtTKMaCa.Clear();
                txtTKNguoiMoCa.Clear();
                dtpTKNgayCa.Value = DateTime.Now;
                dtpTKNgayCa.Checked = false;
                LoadDSCa();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải lại dữ liệu: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LogHelper.WriteLog("Lỗi btnTaiLai XemCa: " + ex.Message);
            }
        }
    }
}
