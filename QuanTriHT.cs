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
    public partial class QuanTriHT : Form
    {
        KetNoi kn = new KetNoi();
        private string nguoiDangNhap;
        private string configFile = Path.Combine(Application.StartupPath, "BackupConfig.txt");
        public QuanTriHT(string tenDN)
        {
            InitializeComponent();
            nguoiDangNhap = tenDN;
        }
        private FileSystemWatcher watcher;
        private void QuanTriHT_Load(object sender, EventArgs e)
        {
            LoadTanSuat();
            LoadCauHinhBackup();
            watcher = new FileSystemWatcher();
            watcher.Path = @"C:\Users\ADMIN\AppData\Roaming\BCorner\Logs";
            watcher.Filter = "NhatKyHeThong.txt";    
            watcher.NotifyFilter = NotifyFilters.LastWrite;
            watcher.Changed += Watcher_Changed;
            watcher.EnableRaisingEvents = true;
            cboTanSuat.SelectedIndexChanged += cboTanSuat_SelectedIndexChanged;
            
            dtpGio.Format = DateTimePickerFormat.Custom;
            dtpGio.CustomFormat = "HH:mm:ss"; 
            dtpGio.ShowUpDown = true;
        }
        private void LoadCauHinhBackup()
        {
            if (File.Exists(configFile))
            {
                try
                {
                    string[] lines = File.ReadAllLines(configFile);
                    if (lines.Length >= 2)
                    {
                        string tanSuat = lines[0];
                        string thuMucBackup = lines[1];

                        cboTanSuat.SelectedItem = tanSuat;

                        if (lines.Length >= 3 && DateTime.TryParse(lines[2], out DateTime gio))
                        {
                            dtpGio.Value = gio;
                        }
                    }
                }
                catch { }
            }
        }
        private void Watcher_Changed(object sender, FileSystemEventArgs e)
        {
            Task.Delay(200).Wait();

            if (dgvNhatKy.InvokeRequired)
            {
                dgvNhatKy.Invoke(new Action(LoadNhatKy));
            }
            else
            {
                LoadNhatKy();
            }
        }
        private void LoadNhatKy()
        {
            try
            {
                dgvNhatKy.Rows.Clear();
                dgvNhatKy.Columns.Clear();

                dgvNhatKy.Columns.Add("ThoiGian", "Thời gian");
                dgvNhatKy.Columns.Add("NoiDung", "Nội dung hoạt động");

                string logText = LogHelper.ReadAllLog();

                if (string.IsNullOrWhiteSpace(logText))
                    return;

                string[] lines = logText.Split(new[] { Environment.NewLine },
                                               StringSplitOptions.RemoveEmptyEntries);

                foreach (string line in lines)
                {
                    int indexDash = line.IndexOf(" - ");
                    if (indexDash > 0)
                    {
                        string time = line.Substring(0, indexDash).Trim();
                        string content = line.Substring(indexDash + 3).Trim();
                        dgvNhatKy.Rows.Add(time, content);
                    }
                }

                dgvNhatKy.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvNhatKy.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvNhatKy.MultiSelect = false;
                dgvNhatKy.ReadOnly = true;
                dgvNhatKy.AllowUserToAddRows = false;
                dgvNhatKy.AllowUserToResizeRows = false;
                dgvNhatKy.RowHeadersVisible = false;

                dgvNhatKy.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvNhatKy.ColumnHeadersDefaultCellStyle.Font = new Font("Times New Roman", 11, FontStyle.Bold);

                dgvNhatKy.DefaultCellStyle.Font = new Font("Times New Roman", 11, FontStyle.Regular);
                dgvNhatKy.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

                dgvNhatKy.Columns["ThoiGian"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvNhatKy.Columns["NoiDung"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

                dgvNhatKy.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
                dgvNhatKy.DefaultCellStyle.SelectionBackColor = Color.LightSkyBlue;
                dgvNhatKy.DefaultCellStyle.SelectionForeColor = Color.Black;
            }
            catch { }
        }
        private void LoadTanSuat()
        {
            cboTanSuat.Items.Clear();

            cboTanSuat.Items.Add("Hằng ngày");
            cboTanSuat.Items.Add("Hằng giờ");
            cboTanSuat.Items.Add("Hằng tháng");
        }
        private void btnFile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn file backup để phục hồi";
                ofd.Filter = "Backup files (*.bak)|*.bak|All files (*.*)|*.*";
                ofd.RestoreDirectory = true; 

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtFile.Text = ofd.FileName; 
                }
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void btnSaoLuu_Click(object sender, EventArgs e)
        {
            try
            {
                using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                {
                    saveFileDialog.Title = "Chọn vị trí lưu file sao lưu";
                    saveFileDialog.Filter = "Backup files (*.bak)|*.bak|All files (*.*)|*.*";
                    saveFileDialog.FileName = $"BCorner_{DateTime.Now:yyyyMMdd_HHmmss}.bak";

                    if (saveFileDialog.ShowDialog() != DialogResult.OK)
                    {
                        return;
                    }

                    string duongDan = saveFileDialog.FileName;

                    string sqlBackup = $"BACKUP DATABASE [09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner] TO DISK = '{duongDan}' WITH INIT, NAME = 'BCorner-Full Database Backup'";

                    kn.ThucThi(sqlBackup);

                    LogHelper.WriteLog($"Người dùng '{nguoiDangNhap}' đã sao lưu dữ liệu vào file: {duongDan}");
                    MessageBox.Show("Sao lưu dữ liệu thành công!\n" + duongDan,
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                LogHelper.WriteLog($"Lỗi sao lưu dữ liệu bởi '{nguoiDangNhap}': {ex.Message}");
                MessageBox.Show("Sao lưu thất bại: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPhucHoi_Click(object sender, EventArgs e)
        {
            string filePhucHoi = txtFile.Text.Trim();

            if (string.IsNullOrEmpty(filePhucHoi))
            {
                MessageBox.Show("Vui lòng chọn file backup (.bak) để phục hồi!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn phục hồi dữ liệu từ file backup này?\nHành động này sẽ ghi đè toàn bộ dữ liệu hiện tại!",
                "Xác nhận phục hồi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection conn = kn.KetNoiMaster())
                {
                    conn.Open();

                    string sqlSingleUser = @"ALTER DATABASE [09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner] SET SINGLE_USER WITH ROLLBACK IMMEDIATE";
                    using (SqlCommand cmd = new SqlCommand(sqlSingleUser, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    string sqlRestore = $@"
RESTORE DATABASE [09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner]
FROM DISK = '{filePhucHoi}' 
WITH REPLACE";
                    using (SqlCommand cmd = new SqlCommand(sqlRestore, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    string sqlMultiUser = @"ALTER DATABASE [09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner] SET MULTI_USER";
                    using (SqlCommand cmd = new SqlCommand(sqlMultiUser, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                LogHelper.WriteLog($"User '{nguoiDangNhap}' đã PHỤC HỒI dữ liệu từ file: {filePhucHoi}");
                MessageBox.Show("Phục hồi dữ liệu thành công từ file:\n" + filePhucHoi,
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                LogHelper.WriteLog($"PHỤC HỒI thất bại bởi '{nguoiDangNhap}': {ex.Message}");
                MessageBox.Show("Phục hồi thất bại: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThietLap_Click(object sender, EventArgs e)
        {
            if (cboTanSuat.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn tần suất sao lưu!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tanSuat = cboTanSuat.SelectedItem.ToString();
            string jobName = "JobBackup";
            string scheduleName = "ScheduleBackup";

            string thuMucBackup = "";
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                fbd.Description = "Chọn thư mục để lưu file backup";
                if (fbd.ShowDialog() != DialogResult.OK)
                    return;
                thuMucBackup = fbd.SelectedPath;
            }


            try
            {
                using (SqlConnection conn = kn.KetNoiMaster())
                {
                    conn.Open();

                    string sqlDeleteJob = $@"IF EXISTS (SELECT * FROM msdb.dbo.sysjobs WHERE name = '{jobName}')
                                           EXEC msdb.dbo.sp_delete_job @job_name = '{jobName}';";
                    new SqlCommand(sqlDeleteJob, conn).ExecuteNonQuery();

                    string sqlCreateJob = $@"EXEC msdb.dbo.sp_add_job @job_name = N'{jobName}';";
                    new SqlCommand(sqlCreateJob, conn).ExecuteNonQuery();

                    string sqlStep = $@"

EXEC msdb.dbo.sp_add_jobstep
@job_name = N'{jobName}',
@step_name = N'StepBackup',
@subsystem = N'TSQL',
@command = N'
DECLARE @BackupFile NVARCHAR(255)
SET @BackupFile = N''{thuMucBackup}\BCorner_'' + REPLACE(CONVERT(VARCHAR, GETDATE(), 120), '','' , '''') + ''.bak''
BACKUP DATABASE [09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner] TO DISK = @BackupFile WITH INIT, NAME = ''BCorner-Full Database Backup''';";
                    new SqlCommand(sqlStep, conn).ExecuteNonQuery();

                    string sqlDeleteSchedule = $@"IF EXISTS (SELECT * FROM msdb.dbo.sysschedules WHERE name = '{scheduleName}')
                                              EXEC msdb.dbo.sp_delete_schedule @schedule_name = N'{scheduleName}';";
                    new SqlCommand(sqlDeleteSchedule, conn).ExecuteNonQuery();

                    int hour = dtpGio.Value.Hour;
                    int minute = dtpGio.Value.Minute;
                    int second = dtpGio.Value.Second;
                    int activeStartTime = hour * 10000 + minute * 100 + second;
                    int today = int.Parse(DateTime.Now.ToString("yyyyMMdd"));

                    string sqlSchedule = "";
                    if (tanSuat == "Hằng giờ")
                    {
                        sqlSchedule = $@"

EXEC msdb.dbo.sp_add_schedule
@schedule_name = N'{scheduleName}',
@enabled = 1,
@freq_type = 8,
@freq_interval = 1,
@freq_subday_type = 4,
@freq_subday_interval = 1,
@freq_recurrence_factor = 1,
@active_start_date = {today},
@active_start_time = {activeStartTime};";
                    }
                    else if (tanSuat == "Hằng ngày")
                    {
                        sqlSchedule = $@"
EXEC msdb.dbo.sp_add_schedule
@schedule_name = N'{scheduleName}',
@enabled = 1,
@freq_type = 4,
@freq_interval = 1,
@freq_recurrence_factor = 1,
@active_start_date = {today},
@active_start_time = {activeStartTime};";
                    }
                    else if (tanSuat == "Hằng tháng")
                    {
                        sqlSchedule = $@"
EXEC msdb.dbo.sp_add_schedule
@schedule_name = N'{scheduleName}',
@enabled = 1,
@freq_type = 16,
@freq_interval = 1,
@freq_recurrence_factor = 1,
@active_start_date = {today},
@active_start_time = {activeStartTime};";
                    }

                    new SqlCommand(sqlSchedule, conn).ExecuteNonQuery();

                    string sqlAttach = $@"

EXEC msdb.dbo.sp_attach_schedule
@job_name = N'{jobName}',
@schedule_name = N'{scheduleName}';";
                    new SqlCommand(sqlAttach, conn).ExecuteNonQuery();

                    string sqlAddServer = $@"EXEC msdb.dbo.sp_add_jobserver @job_name = N'{jobName}';";
                    new SqlCommand(sqlAddServer, conn).ExecuteNonQuery();
                }

                try
                {
                    string gio = dtpGio.Value.ToString("HH:mm:ss");
                    File.WriteAllLines(configFile, new string[] { tanSuat, thuMucBackup, gio });
                }
                catch { }

                LogHelper.WriteLog($"Người dùng '{nguoiDangNhap}' đã THIẾT LẬP lịch sao lưu ({tanSuat}) lúc {dtpGio.Value:HH:mm:ss}");
                MessageBox.Show($"Đã thiết lập sao lưu tự động theo tần suất: {tanSuat}\nFile sao lưu sẽ lưu tại: {thuMucBackup}\\BCorner_yyyyMMdd_HHmmss.bak",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                LogHelper.WriteLog($"THIẾT LẬP lịch sao lưu thất bại bởi '{nguoiDangNhap}': {ex.Message}");
                MessageBox.Show("Thiết lập sao lưu tự động thất bại: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void cboTanSuat_SelectedIndexChanged(object sender, EventArgs e)
        {
            dtpGio.Enabled = cboTanSuat.SelectedItem.ToString() != "Hằng giờ";
        }

        private void btnNhatKy_Click(object sender, EventArgs e)
        {
            try
            {
                dgvNhatKy.Rows.Clear();
                dgvNhatKy.Columns.Clear();

                dgvNhatKy.Columns.Add("ThoiGian", "Thời gian");
                dgvNhatKy.Columns.Add("NoiDung", "Nội dung hoạt động");

                string logText = LogHelper.ReadAllLog();

                if (string.IsNullOrWhiteSpace(logText))
                {
                    MessageBox.Show("Không có dữ liệu nhật ký!", "Thông báo",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string[] lines = logText.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);

                foreach (string line in lines)
                {
                    int indexDash = line.IndexOf(" - ");
                    if (indexDash > 0)
                    {
                        string time = line.Substring(0, indexDash).Trim();
                        string content = line.Substring(indexDash + 3).Trim();
                        dgvNhatKy.Rows.Add(time, content);
                    }
                }

                dgvNhatKy.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                dgvNhatKy.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
                dgvNhatKy.Columns["ThoiGian"].Width = 180;
                dgvNhatKy.Columns["NoiDung"].Width = 1145;
                dgvNhatKy.MultiSelect = false;
                dgvNhatKy.ReadOnly = true;
                dgvNhatKy.AllowUserToAddRows = false;
                dgvNhatKy.AllowUserToResizeRows = false;
                dgvNhatKy.RowHeadersVisible = false;
                dgvNhatKy.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvNhatKy.ColumnHeadersDefaultCellStyle.Font = new Font("Times New Roman", 11, FontStyle.Bold);
                dgvNhatKy.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
                dgvNhatKy.DefaultCellStyle.Font = new Font("Times New Roman", 11, FontStyle.Regular);
                dgvNhatKy.DefaultCellStyle.ForeColor = Color.Black;
                dgvNhatKy.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dgvNhatKy.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
                dgvNhatKy.DefaultCellStyle.SelectionBackColor = Color.LightSkyBlue;
                dgvNhatKy.DefaultCellStyle.SelectionForeColor = Color.Black;
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị nhật ký: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            txtFile.Clear();
            LoadTanSuat();
            LoadCauHinhBackup();
            dgvNhatKy.Rows.Clear();
            dgvNhatKy.Columns.Clear();
            watcher.EnableRaisingEvents = false;
            watcher.EnableRaisingEvents = true;
        }
    }
}
