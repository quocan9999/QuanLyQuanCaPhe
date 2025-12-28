using System;
using System.IO;
using System.Windows.Forms;
using QuanLyQuanCaPhe.Class;

namespace QuanLyQuanCaPhe.Forms
{
    public partial class fConfigAI : Form
    {
        public fConfigAI()
        {
            InitializeComponent();
            LoadCurrentApiKey();
        }

        private void LoadCurrentApiKey()
        {
            try
            {
                string envPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ".env");
                if (!File.Exists(envPath))
                {
                    envPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", ".env");
                }

                if (File.Exists(envPath))
                {
                    string[] lines = File.ReadAllLines(envPath);
                    foreach (string line in lines)
                    {
                        if (line.StartsWith("GEMINI_API_KEY="))
                        {
                            txtApiKey.Text = line.Replace("GEMINI_API_KEY=", "").Trim();
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải API Key: " + ex.Message);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string newKey = txtApiKey.Text.Trim();
            if (string.IsNullOrEmpty(newKey))
            {
                MessageBox.Show("Vui lòng nhập API Key!");
                return;
            }

            try
            {
                string envPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ".env");
                string projectEnvPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", ".env");
                
                string finalPath = envPath;
                if (File.Exists(projectEnvPath))
                {
                    finalPath = projectEnvPath;
                }

                File.WriteAllText(finalPath, "GEMINI_API_KEY=" + newKey);
                
                if (finalPath != envPath)
                {
                    File.WriteAllText(envPath, "GEMINI_API_KEY=" + newKey);
                }

                MessageBox.Show("Đã lưu API Key thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu API Key: " + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnTest_Click(object sender, EventArgs e)
        {
            btnTest.Enabled = false;
            btnTest.Text = "Đang thử...";

            string oldPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ".env");
            string backup = "";
            if (File.Exists(oldPath)) backup = File.ReadAllText(oldPath);

            try
            {
                File.WriteAllText(oldPath, "GEMINI_API_KEY=" + txtApiKey.Text.Trim());
                bool isValid = AIService.TestAPIKey();
                
                if (isValid)
                    MessageBox.Show("API Key hợp lệ và hoạt động tốt!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("API Key không hợp lệ hoặc không có kết nối!", "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!string.IsNullOrEmpty(backup)) File.WriteAllText(oldPath, backup);
                btnTest.Enabled = true;
                btnTest.Text = "Kiểm tra";
            }
        }
    }
}
