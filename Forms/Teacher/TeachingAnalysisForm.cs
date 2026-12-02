using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MathLearningSystem.Forms.Teacher
{
    public partial class TeachingAnalysisForm : Form
    {
        private readonly Action<Form> _openChildForm;   // 用來切換主畫面右側內容的委派
        private Form _currentAnalysisForm;  // 儲存目前顯示在分析內容區域的表單

        /// <summary>
        /// 初始化教師端教學分析中心
        /// </summary>
        /// <param name="openChildForm">切換主畫面內容的委派</param>
        public TeachingAnalysisForm(Action<Form> openChildForm)
        {
            InitializeComponent();

            _openChildForm = openChildForm;

            OpenAnalysisForm(new OverallAnalysisForm());
        }

        /// <summary>
        /// 選取整體學習分析項目
        /// </summary>
        private void btnOverallAnalysis_Click(object sender, EventArgs e)
        {
            OpenAnalysisForm(new OverallAnalysisForm());
            UpdateAnalysisButtonState(btnOverallAnalysis);
        }

        /// <summary>
        /// 選取座標探索分析項目
        /// </summary>
        private void btnCoordinateAnalysis_Click(object sender, EventArgs e)
        {
            OpenAnalysisForm(new CoordinateAnalysisForm());
            UpdateAnalysisButtonState(btnCoordinateAnalysis);
        }

        /// <summary>
        /// 選取座標挑戰分析項目
        /// </summary>
        private void btnCoordinateChallengeAnalysis_Click(object sender, EventArgs e)
        {
            OpenAnalysisForm(new CoordinateChallengeAnalysisForm());
            UpdateAnalysisButtonState(btnCoordinateChallengeAnalysis);
        }

        /// <summary>
        /// 更新左側分析選項按鈕的選取狀態
        /// </summary>
        /// <param name="selectedButton">目前選取的分析按鈕</param>
        private void UpdateAnalysisButtonState(Button selectedButton)
        {
            Button[] analysisButtons =
            {
                btnOverallAnalysis,
                btnCoordinateAnalysis,
                btnCoordinateChallengeAnalysis
            };

            foreach (Button button in analysisButtons)
            {
                button.BackColor = Color.FromArgb(24, 31, 45);
                button.ForeColor = Color.FromArgb(190, 200, 215);
            }

            selectedButton.BackColor = Color.FromArgb(42, 91, 145);
            selectedButton.ForeColor = Color.FromArgb(230, 235, 245);
        }

        /// <summary>
        /// 返回教師管理首頁
        /// </summary>
        private void btnBack_Click(object sender, EventArgs e)
        {
            _openChildForm(new TeacherHomeForm(_openChildForm));
        }

        private void OpenAnalysisForm(Form form)
        {
            if (_currentAnalysisForm != null)
            {
                _currentAnalysisForm.Close();
                _currentAnalysisForm.Dispose();
            }

            _currentAnalysisForm = form;

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;

            pnlAnalysisContent.Controls.Clear();
            pnlAnalysisContent.Controls.Add(form);

            form.Show();
        }
    }
}
