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
    public partial class CoordinateChallengeAnalysisForm : Form
    {
        private int[] _quadrantCorrectCounts = new int[6];
        private int[] _quadrantIncorrectCounts = new int[6];
        private int _xDirectionErrorCount;
        private int _yDirectionErrorCount;
        private int _bothDirectionErrorCount;
        private int _coordinateValueErrorCount;

        public CoordinateChallengeAnalysisForm()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 載入時更新座標挑戰的統計資料
        /// </summary>
        private void CoordinateChallengeAnalysisForm_Load(object sender, EventArgs e)
        {
            RefreshAnalysis();
        }

        /// <summary>
        /// 計算座標挑戰的作答統計, 並更新統計卡片
        /// </summary>
        private void UpdateSummaryStatistics()
        {
            IReadOnlyList<CoordinateAnswerRecord> records = CoordinateAnswerService.GetRecordsByActivity("CoordinateChallenge");

            int totalAttempts = records.Count;
            int correctAttempts = records.Count(record => record.IsCorrect);

            double accuracy = totalAttempts == 0 ? 0 : (double)correctAttempts / totalAttempts * 100;

            lbAttemptsValue.Text = totalAttempts.ToString();
            lbCorrectValue.Text = correctAttempts.ToString();
            lbAccuracyValue.Text = $"{accuracy:0.0}%";
        }

        /// <summary>
        /// 根據X, Y座標判斷所在象限
        /// </summary>
        /// <param name="x">X 軸座標</param>
        /// <param name="y">Y 軸座標</param>
        /// <returns>第一至第四象限回傳1至4, 位於座標軸上則回傳</returns>
        private int GetQuadrant(int x, int y)
        {
            if(x > 0 && y > 0)
            {
                return 1;
            }
            else if (x < 0 && y > 0)
            {
                return 2;
            }
            else if(x < 0 && y < 0)
            {
                return 3;
            }
            else if(x > 0 && y < 0)
            {
                return 4;
            }
            else
            {
                return 0;
            }
        }

        /// <summary>
        /// 統計座標挑戰中各象限的答對與答錯次數
        /// </summary>
        private void CalculateQuadrantStatistics()
        {
            IReadOnlyList<CoordinateAnswerRecord> records = CoordinateAnswerService.GetRecordsByActivity("CoordinateChallenge");

            Array.Clear(_quadrantCorrectCounts, 0, _quadrantCorrectCounts.Length);
            Array.Clear(_quadrantIncorrectCounts, 0, _quadrantIncorrectCounts.Length);

            foreach(CoordinateAnswerRecord record in records)
            {
                int quadrant = GetQuadrant(record.QuestionX, record.QuestionY);
                int index;  // 判斷題目位於哪個象限或座標軸
                if(record.QuestionX == 0 && record.QuestionY != 0)
                {
                    index = 5;  // Y軸
                }
                else if(record.QuestionY == 0 && record.QuestionX != 0)
                {
                    index = 4;  // X軸

                }
                else if(quadrant >= 1 && quadrant <= 4)
                {
                    index = quadrant - 1;
                }
                else
                {
                    continue;
                }

                if (record.IsCorrect)
                {
                    _quadrantCorrectCounts[index]++;
                }
                else
                {
                    _quadrantIncorrectCounts[index]++;
                }
            }
        }

        /// <summary>
        /// 更新座標挑戰的象限答題分析圖表
        /// </summary>
        private void UpdateQuadrantChart()
        {
            chartQuadrantDistribution.Series["Correct"].Points.Clear();
            chartQuadrantDistribution.Series["Incorrect"].Points.Clear();

            if(_quadrantCorrectCounts.All(count => count == 0) && _quadrantIncorrectCounts.All(count => count == 0))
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
            string[] categoryNames =
            {
                "第一象限",
                "第二象限",
                "第三象限",
                "第四象限",
                "X軸",
                "Y軸"
            };

            for(int i = 0; i < categoryNames.Length; i++)
            {
                chartQuadrantDistribution.Series["Correct"].Points.AddXY(categoryNames[i], _quadrantCorrectCounts[i]);
                chartQuadrantDistribution.Series["Incorrect"].Points.AddXY(categoryNames[i], _quadrantIncorrectCounts[i]);
            }

            chartQuadrantDistribution.Series["Correct"].IsXValueIndexed = true;
            chartQuadrantDistribution.Series["Incorrect"].IsXValueIndexed = true;
        }

        /// <summary>
        /// 重新計算座標挑戰統計資料並更新分析畫面
        /// </summary>
        private void RefreshAnalysis()
        {
            UpdateSummaryStatistics();

            CalculateQuadrantStatistics();
            UpdateQuadrantChart();

            CalculateErrorStatistics();
            UpdateErrorChart();

            UpdateTeachingObservation();
        }

        /// <summary>
        /// 統計座標挑戰中各種錯誤類型的次數
        /// </summary>
        private void CalculateErrorStatistics()
        {
            IReadOnlyList<CoordinateAnswerRecord> records = CoordinateAnswerService.GetRecordsByActivity("CoordinateChallenge");

            _xDirectionErrorCount = 0;
            _yDirectionErrorCount = 0;
            _bothDirectionErrorCount = 0;
            _coordinateValueErrorCount = 0;

            foreach (CoordinateAnswerRecord record in records)
            { 
                switch(record.ErrorType)
                {
                    case "XDirectionError":
                        _xDirectionErrorCount++;
                        break;
                    case "YDirectionError":
                        _yDirectionErrorCount++;
                        break;
                    case "BothDirectionError":
                        _bothDirectionErrorCount++;
                        break;
                    case "CoordinateValueError":
                        _coordinateValueErrorCount++;
                        break;
                }
            }
        }

        /// <summary>
        /// 更新座標挑戰的錯誤類型圓餅圖
        /// </summary>
        private void UpdateErrorChart()
        {
            if(_xDirectionErrorCount == 0 && _yDirectionErrorCount == 0 && _bothDirectionErrorCount == 0 && _coordinateValueErrorCount == 0)
            {
                chartErrorDistribution.Series["ErrorCount"].Points.Clear();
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
            var errorStatistics = new[]
            {
                new { ErrorName = "X軸方向錯誤", Count = _xDirectionErrorCount },
                new { ErrorName = "Y軸方向錯誤", Count = _yDirectionErrorCount },
                new { ErrorName = "兩軸方向錯誤", Count = _bothDirectionErrorCount },
                new { ErrorName = "座標數值錯誤", Count = _coordinateValueErrorCount }
            };

            foreach(var statistics in errorStatistics)
            {
                if(statistics.Count <= 0)
                {
                    continue;
                }

                int pointIndex = chartErrorDistribution.Series["ErrorCount"].Points.AddXY(statistics.ErrorName, statistics.Count);

                chartErrorDistribution.Series["ErrorCount"].Points[pointIndex].LegendText = statistics.ErrorName;
            }
        }

        /// <summary>
        /// 根據座標挑戰的錯誤類型及象限統計結果, 產生教師教學觀察建議
        /// </summary>
        private void UpdateTeachingObservation()
        {
            IReadOnlyList<CoordinateAnswerRecord> records = CoordinateAnswerService.GetRecordsByActivity("CoordinateChallenge");

            if(records.Count == 0)
            {
                lbTeachingObservationContent.Text = "目前尚無學生作答資料, 暫時無法提供教學觀察建議";
                return;
            }

            List<string> observations = new();
            List<string> errorObservations = new();

            if(_xDirectionErrorCount > 0)
            {
                errorObservations.Add("X軸方向錯誤 : 建議加強學生對左右方向及X軸正負號的辨識");
            }

            if(_yDirectionErrorCount > 0)
            {
                errorObservations.Add("Y軸方向錯誤 : 建議加強學生對上下方向及Y軸正負號的辨識");
            }

            if(_bothDirectionErrorCount > 0)
            {
                errorObservations.Add("X, Y軸方向都錯誤 : 建議重新引導學生理解兩個座標軸的方向與位置關係");
            }

            if(_coordinateValueErrorCount > 0)
            {
                errorObservations.Add("座標數值錯誤 : 學生方向判斷正確, 但座標數值有誤, 建議加強座標數值與點的位置對應練習");
            }

            if(errorObservations.Count > 0)
            {
                observations.Add("[錯誤類型觀察]");
                observations.AddRange(errorObservations);
            }

            int maxIncorrectCount = _quadrantIncorrectCounts.Take(4).Max(); // 找出錯誤次數最高的象限
            var highestQuadrants = Enumerable.Range(0, 4).Where(index => _quadrantIncorrectCounts[index] == maxIncorrectCount).ToList();

            if(maxIncorrectCount > 0 && highestQuadrants.Count == 1)
            {
                int quadrant = highestQuadrants[0] + 1;
                observations.Add("[象限觀察]");
                observations.Add($"第{quadrant}象限錯誤次數較多 : 建議教師進一步了解學生對該象限座標方向的理解情形");
            }

            if(observations.Count == 0)
            {
                lbTeachingObservationContent.Text = "目前學生作答皆正確, 尚未觀察到明顯的座標辨識問題";
                return;
            }
            lbTeachingObservationContent.Text = string.Join(Environment.NewLine, observations);
        }
    }
}
