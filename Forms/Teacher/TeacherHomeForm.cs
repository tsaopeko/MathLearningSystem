using MathLearningSystem.Models;
using MathLearningSystem.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MathLearningSystem.Forms.Teacher
{
    public partial class TeacherHomeForm : Form
    {
        private readonly Action<Form> _openChildForm;   // 用來切換主畫面右側內容的委派

        /// <summary>
        /// 初始化教師管理首頁
        /// </summary>
        /// <param name="openChildForm">切換主畫面內容的委派</param>
        public TeacherHomeForm(Action<Form> openChildForm)
        {
            InitializeComponent();

            _openChildForm = openChildForm;

            UpdateAnswerRecordCount();
            UpdateTeachingAnalysisStatus();
        }

        /// <summary>
        /// 開啟學生學習紀錄頁面
        /// </summary>
        private void OpenStudentRecordsForm()
        {
            _openChildForm(new StudentRecordsForm(_openChildForm));
        }

        /// <summary>
        /// 點擊學生學習紀錄區塊時開啟詳細頁面
        /// </summary>
        private void pnlStudentRecords_Click(object sender, EventArgs e)
        {
            OpenStudentRecordsForm();
        }

        /// <summary>
        /// 更新教師端顯示的作答紀錄總數
        /// </summary>
        private void UpdateAnswerRecordCount()
        {
            int recordCount = CoordinateAnswerService.Records.Count;

            lbAnswerRecordCount.Text = $"目前累積作答紀錄 : {recordCount}筆";
        }

        /// <summary>
        /// 更新教師端的整體作答分析結果
        /// </summary>
        private void UpdateTeachingAnalysisStatus()
        {
            IReadOnlyList<CoordinateAnswerRecord> records = CoordinateAnswerService.Records;

            int totalCount = records.Count;
            int correctCount = 0;

            foreach (var record in records)
            {
                if (record.IsCorrect)
                {
                    correctCount++;
                }
            }

            double accuracy = totalCount == 0 ? 0 : (double)correctCount / totalCount * 100;

            if (totalCount == 0)
            {
                lbTeachingAnalysisStatus.Text = "目前尚無作答資料, 等待學生開始練習";
                return;
            }

            lbTeachingAnalysisStatus.Text = $"累積作答 : {totalCount}筆\n整體答題正確率 : {accuracy:F1}";
        }

        /// <summary>
        /// 點擊教學分析面板時，開啟教學分析中心
        /// </summary>
        private void pnlTeachingAnalysis_Click(object sender, EventArgs e)
        {
            OpenTeachingAnalysisForm();
        }

        /// <summary>
        /// 開啟教師端的教學分析中心
        /// </summary>
        private void OpenTeachingAnalysisForm()
        {
            _openChildForm(new TeachingAnalysisForm(_openChildForm));
        }
    }
}
