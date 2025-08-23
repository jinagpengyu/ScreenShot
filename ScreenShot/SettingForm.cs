using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;

namespace ScreenShot
{
    public partial class SettingForm : Form
    {
        private readonly string _appName = Application.ProductName ?? "ScreenShot";
        private const string RegistryPath = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";

        public SettingForm()
        {
            InitializeComponent();
            this.Text = "设置";
            InitializeAutoStartCheckBox();


        }

        private void InitializeAutoStartCheckBox()
        {
            try
            {
                using (RegistryKey rk = Registry.CurrentUser.OpenSubKey(RegistryPath, false))
                {
                    if (rk == null)
                    {
                        AutoStartCheckBox.Checked = false;
                        return;
                    }
                    var value = rk.GetValue(_appName);
                    AutoStartCheckBox.Checked = (value != null && value.ToString().Equals(Application.ExecutablePath, StringComparison.OrdinalIgnoreCase));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"检查自启动状态时出错: {ex.Message}",
                    "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                AutoStartCheckBox.Checked = false;
            }
        }
        private void SetAutoStart(bool enable)
        {
            try
            {
                using (RegistryKey rk = Registry.CurrentUser.OpenSubKey(RegistryPath, true))
                {
                    if (rk == null)
                    {
                        MessageBox.Show("无法访问注册表以设置自启动。", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (enable)
                    {
                        // 将本程序设置为开机自启
                        rk.SetValue(_appName, Application.ExecutablePath);
                    }
                    else
                    {
                        // 从开机自启中移除本程序
                        rk.DeleteValue(_appName, false);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"设置自启动时出错: {ex.Message}",
                    "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveBtn_Click(object sender, EventArgs e)
        {
            SetAutoStart(this.AutoStartCheckBox.Checked);
        }
    }
}
