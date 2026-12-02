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
    public partial class OverallAnalysisForm : Form
    {
        /// <summary>
        /// 初始化整體學習分析畫面, 並載入整體統計資料
        /// </summary>
        public OverallAnalysisForm()
        {
            InitializeComponent();

            LoadOverallStatistics();
            LoadCoordinateExploreStatistics();
            LoadCoordinateChallengeStatistics();
        }

        /// <summary>
        /// 更新整體學習概況的統計資料, 包含作答次數、答對次數與整體正確率
        /// </summary>
        private void LoadOverallStatistics()
        {
            IReadOnlyList<CoordinateAnswerRecord> records = CoordinateAnswerService.Records;

            int totalAttempts = records.Count;
            int totalCorrect = records.Count(record => record.IsCorrect);

            double accuracy = totalAttempts == 0 ? 0 : (double)totalCorrect / totalAttempts * 100;

            lbTotalAttemptsValue.Text = totalAttempts.ToString();
            lbTotalCorrectValue.Text = totalCorrect.ToString();
            lbOverallAccuracyValue.Text = $"{accuracy:0.0}%";
        }

        /// <summary>
        /// 更新座標探索活動的作答次數、答對次數與正確率
        /// </summary>
        private void LoadCoordinateExploreStatistics()
        {
            IReadOnlyList<CoordinateAnswerRecord> records = CoordinateAnswerService.GetRecordsByActivity("CoordinateExplore");

            int totalAttempts = records.Count;
            int totalCorrect = records.Count(record => record.IsCorrect);

            double accuracy = totalAttempts == 0 ? 0 : (double)totalCorrect / totalAttempts * 100;

            lbCoordinateExploreAttempts.Text = $"作答次數 : {totalAttempts}";
            lbCoordinateExploreCorrect.Text = $"答對次數 : {totalCorrect}";
            lbCoordinateExploreAccuracy.Text = $"正確率 : {accuracy:0.0}%";
        }

        /// <summary>
        /// 更新座標挑戰活動的作答次數、答對次數與正確率
        /// </summary>
        private void LoadCoordinateChallengeStatistics()
        {
            IReadOnlyList<CoordinateAnswerRecord> records = CoordinateAnswerService.GetRecordsByActivity("CoordinateChallenge");

            int totalAttempts = records.Count;
            int totalCorrect = records.Count(record => record.IsCorrect);

            double accuracy = totalAttempts == 0 ? 0 : (double)totalCorrect / totalAttempts * 100;

            lbCoordinateChallengeAttempts.Text = $"作答次數 : {totalAttempts}";
            lbCoordinateChallengeCorrect.Text = $"答對次數 : {totalCorrect}";
            lbCoordinateChallengeAccuracy.Text = $"正確率 : {accuracy:0.0}%";
        }
    }
}
