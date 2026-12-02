using MathLearningSystem.Forms.Student;
using MathLearningSystem.Forms.Teacher;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace MathLearningSystem.Forms
{
    public partial class MainForm : Form
    {
        /// <summary>
        /// 提供 Windows 視窗移動所需的 API
        /// </summary>
        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        /// <summary>
        /// 傳送 Windows 視窗訊息
        /// </summary>
        /// <param name="hWnd">接收訊息的視窗 Handle</param>
        /// <param name="Msg">要傳送的訊息編號</param>
        /// <param name="wParam">訊息參數一</param>
        /// <param name="lParam">訊息參數二</param>
        /// <returns>是否成功傳送訊息</returns>
        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        private Form _currentForm;  // 儲存目前顯示在內容區域的表單
        public MainForm()
        {
            InitializeComponent();

            OpenChildForm(new HomeForm());
            UpdateNavigationButton(btnHome);
        }

        /// <summary>
        /// 將主視窗最小化
        /// </summary>
        private void btnMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        /// <summary>
        /// 切換主視窗的最大化與還原狀態
        /// </summary>
        private void btnMaximize_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Normal)
            {
                this.WindowState = FormWindowState.Maximized;
            }
            else
            {
                this.WindowState = FormWindowState.Normal;
            }
        }

        /// <summary>
        /// 關閉主視窗並結束應用程式
        /// </summary>
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// 按住標題列時移動主視窗
        /// </summary>
        private void pnlHeader_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && this.WindowState == FormWindowState.Normal)
            {
                ReleaseCapture();
                SendMessage(this.Handle, 0xA1, 0x2, 0);
            }
        }

        /// <summary>
        /// 將指定表單嵌入主畫面的內容區域
        /// </summary>
        /// <param name="form">準備嵌入的表單</param>
        private void OpenChildForm(Form form)
        {
            if (_currentForm != null)
            {
                _currentForm.Close();
                _currentForm.Dispose();
            }

            _currentForm = form;

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;

            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(form);

            form.Show();
        }

        /// <summary>
        /// 顯示系統首頁
        /// </summary>
        private void btnHome_Click(object sender, EventArgs e)
        {
            OpenChildForm(new HomeForm());
            UpdateNavigationButton(btnHome);
        }

        /// <summary>
        /// 顯示學生端首頁
        /// </summary>
        private void btnStudent_Click(object sender, EventArgs e)
        {
            OpenChildForm(new StudentHomeForm(OpenChildForm));
            UpdateNavigationButton(btnStudent);
        }

        /// <summary>
        /// 顯示教師管理首頁
        /// </summary>
        private void btnTeacher_Click(object sender, EventArgs e)
        {
            OpenChildForm(new TeacherHomeForm(OpenChildForm));
            UpdateNavigationButton(btnTeacher);
        }

        private void UpdateNavigationButton(Button selectedButton)
        {
            Button[] navigationButtons =
            {
                btnHome,
                btnStudent,
                btnTeacher
            };

            foreach (Button button in navigationButtons)
            {
                button.BackColor = Color.FromArgb(24, 31, 45);
                button.ForeColor = Color.FromArgb(190, 200, 215);
            }

            selectedButton.BackColor = Color.FromArgb(42, 91, 145);
            selectedButton.ForeColor = Color.FromArgb(230, 235, 245);
        }
    }
}
