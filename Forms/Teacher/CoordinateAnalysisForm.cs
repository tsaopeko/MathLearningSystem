using MathLearningSystem.Models;
using MathLearningSystem.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace MathLearningSystem.Forms.Teacher
{
    public partial class CoordinateAnalysisForm : Form
    {
        public CoordinateAnalysisForm()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 儲存單一象限答對與答錯次數
        /// </summary>
        private class QuadrantStatistics
        {
            public int CorrectCount { get; set; }   // 答對次數
            public int IncorrectCount { get; set; } // 答錯次數
        }

        /// <summary>
        /// 儲存單一錯誤類型的統計結果
        /// </summary>
        private class ErrorStatistics
        {
            public string ErrorName { get; set; } = string.Empty;   // 錯誤類型名稱
            public int ErrorCount { get; set; } // 錯誤發生次數
        }

        /// <summary>
        /// 儲存四象限的統計結果
        /// </summary>
        private readonly Dictionary<int, QuadrantStatistics> _quadrantStatistics = new()
        {
            [1] = new QuadrantStatistics(),
            [2] = new QuadrantStatistics(),
            [3] = new QuadrantStatistics(),
            [4] = new QuadrantStatistics()
        };

        /// <summary>
        /// 統計座標探索中各象限的答對與答錯次數
        /// </summary>
        private void CalculateQuadrantStatistics()
        {
            // 重置各象限統計資料
            foreach (QuadrantStatistics statistics in _quadrantStatistics.Values)
            {
                statistics.CorrectCount = 0;
                statistics.IncorrectCount = 0;
            }

            IReadOnlyList<CoordinateAnswerRecord> records = CoordinateAnswerService.GetRecordsByActivity("CoordinateExplore");  // 取得座標探索的作答紀錄

            // 逐筆統計學生作答紀錄
            foreach (CoordinateAnswerRecord record in records)
            {
                // 確認作答紀錄所屬象限存在於統計集合
                if (_quadrantStatistics.TryGetValue(record.QuestionQuadrant, out QuadrantStatistics statistics) == false)
                {
                    continue;
                }

                // 依據作答結果累加次數
                if (record.IsCorrect)
                {
                    statistics.CorrectCount++;
                }
                else
                {
                    statistics.IncorrectCount++;
                }
            }
        }

        /// <summary>
        /// 將各象限的答對與答錯統計資料呈現於圖表
        /// </summary>
        private void UpdateQuadrantChart()
        {
            // 設定資照資料點索引排列X軸
            chartQuadrantDistribution.Series["Correct"].IsXValueIndexed = true;
            chartQuadrantDistribution.Series["Incorrect"].IsXValueIndexed = true;
            // 清除原有圖表資料
            chartQuadrantDistribution.Series["Correct"].Points.Clear();
            chartQuadrantDistribution.Series["Incorrect"].Points.Clear();

            // 沒有作答紀錄時, 不繪製圖表
            if(_quadrantStatistics.Values.All(statistics => statistics.CorrectCount == 0 && statistics.IncorrectCount == 0))
            {
                chartQuadrantDistribution.Titles.Clear();

                Title emptyTitle = new Title
                {
                    Text = "尚無作答資料",
                    ForeColor = Color.FromArgb(220, 225, 235),
                    Font = new Font("Microsoft JhengHei UI", 10, FontStyle.Regular),
                    Docking = Docking.Top,
                    Alignment = ContentAlignment.MiddleCenter
                };
                chartQuadrantDistribution.Titles.Add(emptyTitle);
                return;
            }

            chartQuadrantDistribution.Titles.Clear(); // 有資料時, 清除空資料提示
            // 象限名稱對應
            string[] quadrantNames =
            {
                "第一象限",
                "第二象限",
                "第三象限",
                "第四象限"
            };

            // 逐一填入各象限統計資料
            for (int i = 1; i <= 4; i++)
            {
                QuadrantStatistics statistics = _quadrantStatistics[i];

                chartQuadrantDistribution.Series["Correct"].Points.AddXY(quadrantNames[i - 1], statistics.CorrectCount);
                chartQuadrantDistribution.Series["Incorrect"].Points.AddXY(quadrantNames[i - 1], statistics.IncorrectCount);
            }
        }

        /// <summary>
        /// 表單載入時, 初始化各象限統計資料與圖表
        /// </summary>
        private void CoordinateAnalysisForm_Load(object sender, EventArgs e)
        {
            RefreshAnalysis();
        }

        /// <summary>
        /// 統計座標探索中各種錯誤類型的發生錯誤
        /// </summary>
        private List<ErrorStatistics> CalculateErrorStatistics()
        {
            // 建立錯誤類型統計集合
            List<ErrorStatistics> errorStatistics = new()
            {
                new ErrorStatistics { ErrorName = "X軸方向錯誤"},
                new ErrorStatistics { ErrorName = "Y軸方向錯誤"},
                new ErrorStatistics { ErrorName = "X軸與Y軸方向都錯誤"}
            };

            IReadOnlyList<CoordinateAnswerRecord> records = CoordinateAnswerService.GetRecordsByActivity("CoordinateExplore");  // 取得座標探索的作答紀錄

            // 逐筆統計錯誤類型
            foreach(CoordinateAnswerRecord record in records)
            {
                switch(record.ErrorType)
                {
                    case "XDirectionError":
                        errorStatistics[0].ErrorCount++;
                        break;
                    case "YDirectionError":
                        errorStatistics[1].ErrorCount++;
                        break;
                    case "BothDirectionError":
                        errorStatistics[2].ErrorCount++;
                        break;
                }
            }
            return errorStatistics;
        }

        /// <summary>
        /// 將各種錯誤類型的統計資料呈現於圓餅圖
        /// </summary>
        private void UpdateErrorChart()
        {
            List<ErrorStatistics> errorStatistics = CalculateErrorStatistics(); // 取得錯誤類型統計資料

            chartErrorDistribution.Series["ErrorCount"].Points.Clear(); // 清除原有圖表資料

            // 沒有錯誤紀錄時, 不繪製圓餅圖
            if(errorStatistics.All(statistics => statistics.ErrorCount == 0))
            {
                chartErrorDistribution.Titles.Clear();

                Title emptyTitle = new Title
                {
                    Text = "尚無作答資料",
                    ForeColor = Color.FromArgb(220, 225, 235),
                    Font = new Font("Microsoft JhengHei UI", 10, FontStyle.Regular),
                    Docking = Docking.Top,
                    Alignment = ContentAlignment.MiddleCenter
                };
                chartErrorDistribution.Titles.Add(emptyTitle);
                return;
            }

            chartErrorDistribution.Titles.Clear(); // 有資料時, 清除空資料提示
            // 設定圓餅圖顏色
            Color[] errorColors =
            {
                Color.FromArgb(229, 166, 75),
                Color.FromArgb(80, 155, 220),
                Color.FromArgb(205, 105, 125)
            };

            // 將錯誤統計資料加入圓餅圖
            foreach (ErrorStatistics statistics in errorStatistics)
            {
                // 沒有發生的錯誤不顯示
                if(statistics.ErrorCount == 0)
                {
                    continue;
                }

                int pointIndex = chartErrorDistribution.Series["ErrorCount"].Points.AddXY(statistics.ErrorName, statistics.ErrorCount);

                chartErrorDistribution.Series["ErrorCount"].Points[pointIndex].LegendText = statistics.ErrorName;
                // 設定各錯誤類型的顏色
                chartErrorDistribution.Series["ErrorCount"].Points[pointIndex].Color = errorColors[errorStatistics.IndexOf(statistics)];
            }
        }

        /// <summary>
        /// 計算座標探索的總作答次數, 答對次數與答對率
        /// </summary>
        private void UpdateSummaryStatistics()
        {
            IReadOnlyList<CoordinateAnswerRecord> records = CoordinateAnswerService.GetRecordsByActivity("CoordinateExplore");  // 取得座標探索的所有作答紀錄

            int totalAttempts = records.Count;  // 計算總作答次數
                
            int correctCount = records.Count(record => record.IsCorrect);   // 計算答對次數

            double accuracy = totalAttempts == 0 ? 0 : (double)correctCount / totalAttempts * 100;  // 計算答對率避免除以零

            // 更新統計卡片
            lbAttemptsValue.Text = totalAttempts.ToString();
            lbCorrectValue.Text = correctCount.ToString();
            lbAccuracyValue.Text = $"{accuracy:0.0}%";
        }

        /// <summary>
        /// 重新計算統計資料並更新所有分析圖表
        /// </summary>
        private void RefreshAnalysis()
        {
            UpdateSummaryStatistics();
            CalculateQuadrantStatistics();
            UpdateQuadrantChart();
            UpdateErrorChart();
            UpdateTeachingObservation();
        }

        /// <summary>
        /// 根據學生的錯誤類型統計結果, 產生教師教學觀察建議
        /// </summary>
        private void UpdateTeachingObservation()
        {
            IReadOnlyList<CoordinateAnswerRecord> records = CoordinateAnswerService.GetRecordsByActivity("CoordinateExplore");

            if(records.Count == 0)
            {
                lbTeachingObservationContent.Text = "目前尚無學生作答紀錄, 暫時無法提供教學觀察建議";
                return;
            }

            List<ErrorStatistics> errorStatistics = CalculateErrorStatistics();

            int maxIncorrectCount = _quadrantStatistics.Values.Max(statistics => statistics.IncorrectCount);    // 找出錯誤次數最高的象限

            var highestQuadrants = _quadrantStatistics.Where(item => item.Value.IncorrectCount == maxIncorrectCount).ToList(); // 找出錯誤次數最高的象限

            List<string> observations = new();
            List<string> errorObservations = new(); // 錯誤類型觀察

            if (errorStatistics[0].ErrorCount > 0)
            {
                errorObservations.Add("X軸方向錯誤 : 建議加強學生對左右方向及X軸正負號的辨識");
            }

            if (errorStatistics[1].ErrorCount > 0)
            {
                errorObservations.Add("Y軸方向錯誤 : 建議加強學生對上下方向及Y軸正負號的辨識");
            }

            if (errorStatistics[2].ErrorCount > 0)
            {
                errorObservations.Add("X, Y軸方向都錯誤 : 建議重新引導學生理解兩個座標軸的方向與位置關係");
            }

            // 加入錯誤類型觀察
            if(errorObservations.Count > 0)
            {
                observations.Add("[錯誤類型觀察]");
                observations.AddRange(errorObservations);
            }

            // 象限觀察
            if (maxIncorrectCount > 0 && highestQuadrants.Count == 1)
            {
                int quadrant = highestQuadrants[0].Key;

                observations.Add("[象限觀察]");
                observations.Add($"第{quadrant}象限錯誤次數較多 : 建議教師進一步了解學生對該象限座標方向的理解情形");
            }

            // 沒有觀察到明顯錯誤
            if (observations.Count == 0)
            {
                lbTeachingObservationContent.Text = "目前學生作答皆正確, 尚未觀察到明顯的方向辨識問題";
                return;
            }

            lbTeachingObservationContent.Text = string.Join(Environment.NewLine, observations);
        }
    }
}
