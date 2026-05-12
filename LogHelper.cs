using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;

namespace _09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner
{
    internal class LogHelper
    {
        private static readonly string logFolder = @"C:\Users\ADMIN\Downloads\KLTN\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\bin\Debug";
        private static readonly string logFile = Path.Combine(logFolder, "NhatKyHoatDong.txt");
        public static void EnsureLogFileExists()
        {
            try
            {
                if (!Directory.Exists(logFolder))
                    Directory.CreateDirectory(logFolder);

                if (!File.Exists(logFile))
                {
                    File.WriteAllText(logFile, $"--- Nhật ký hệ thống tạo: {DateTime.Now:dd/MM/yyyy HH:mm:ss} ---{Environment.NewLine}", Encoding.UTF8);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tạo thư mục/file nhật ký: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static readonly object _fileLock = new object();

            public static void WriteLog(string message)
            {
                try
                {
                    string line = $"{DateTime.Now:dd/MM/yyyy HH:mm:ss} - {message}{Environment.NewLine}";
                    lock (_fileLock)
                    {
                        File.AppendAllText(logFile, line, Encoding.UTF8);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi ghi nhật ký: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            public static string ReadAllLog()
            {
                try
                {
                    if (!File.Exists(logFile)) return string.Empty;
                    lock (_fileLock)
                    {
                        return File.ReadAllText(logFile, Encoding.UTF8);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi đọc nhật ký: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return string.Empty;
                }
        }
    }
}
