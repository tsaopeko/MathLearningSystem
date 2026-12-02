using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
using MathLearningSystem.Models;
using MathLearningSystem.Services;

namespace MathLearningSystem.Forms.Student
{
    public partial class CoordinateExploreForm : Form
    {
        private readonly Action<Form> _openChildForm;   // 用來切換主畫面右側內容的委派
        private const int GridSpacing = 40; // 設定座標平面每一個單位代表的像素距離
        private int _selectedX; // 紀錄目前選取的X座標
        private int _selectedY; // 紀錄目前選取的Y座標
        private bool _hasSelectedCoordinate;    // 紀錄目前是否已選取座標點
        private int _questionQuadrant;  // 儲存目前練習題目指定的象限
        private bool _isQuestionActive; // 記錄目前是否正在進行座標象限練習
        private int _answerAttemptCount;    // 儲存學生累積的作答次數
        private int _correctAnswerCount;    // 儲存學生累積的答對次數
        
        public CoordinateExploreForm(Action<Form> openChildForm)
        {
            InitializeComponent();

            _openChildForm = openChildForm;

            // 初始化作答統計資訊。
            UpdateQuestionStatistics();
        }

        /// <summary>
        /// 繪製平面直角坐標系的 X 軸、Y 軸與原點
        /// </summary>
        private void pnlCoordinatePlane_Paint(object sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;

            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            // 計算座標平面的中心位置
            int centerX = pnlCoordinatePlane.ClientSize.Width / 2;
            int centerY = pnlCoordinatePlane.ClientSize.Height / 2;

            using Pen gridPen = new Pen(Color.FromArgb(220, 225, 232), 1);  // 建立網格線畫筆

            // 繪製垂直網格線
            for (int x = centerX % GridSpacing; x < pnlCoordinatePlane.ClientSize.Width; x += GridSpacing)
            {
                graphics.DrawLine(gridPen, x, 20, x, pnlCoordinatePlane.ClientSize.Height - 20);
            }

            // 繪製水平網格線
            for (int y = centerY % GridSpacing; y < pnlCoordinatePlane.ClientSize.Height; y += GridSpacing)
            {
                graphics.DrawLine(gridPen, 20, y, pnlCoordinatePlane.ClientSize.Width - 20, y);
            }

            using Pen axisPen = new Pen(Color.FromArgb(45, 55, 72), 2); // 建立坐標軸畫筆

            axisPen.EndCap = LineCap.ArrowAnchor;

            graphics.DrawLine(axisPen, 30, centerY, pnlCoordinatePlane.ClientSize.Width - 30, centerY); // 繪製X軸
            graphics.DrawLine(axisPen, centerX, pnlCoordinatePlane.ClientSize.Height - 30, centerX, 30);    // 繪製Y軸

            // 建立文字畫筆
            using Brush textBrush = new SolidBrush(Color.FromArgb(45, 55, 72));
            using Font axisFont = new Font("Microsoft JhengHei", 11, FontStyle.Bold);

            using Font numberFont = new Font("Microsoft JhengHei", 11, FontStyle.Regular);  // 刻度數字使用的自型

            // 繪製X軸刻度數字
            for (int i = -centerX / GridSpacing; i <= centerX / GridSpacing; i++)
            {
                if (i == 0)
                {
                    continue;
                }
                int x = centerX + i * GridSpacing;

                graphics.DrawString(i.ToString(), numberFont, textBrush, x - 8, centerY + 8);
            }

            // 繪製Y軸刻度數字
            for (int i = -centerY / GridSpacing; i <= centerY / GridSpacing; i++)
            {
                if (i == 0)
                {
                    continue;
                }
                int y = centerY - i * GridSpacing;

                graphics.DrawString(i.ToString(), numberFont, textBrush, centerX + 8, y - 8);
            }

            // 標示X軸, Y軸及原點
            graphics.DrawString("X", axisFont, textBrush, pnlCoordinatePlane.ClientSize.Width - 25, centerY - 25);
            graphics.DrawString("Y", axisFont, textBrush, centerX - 25, 0);
            graphics.DrawString("O", axisFont, textBrush, centerX + 8, centerY + 8);

            // 如果已經選取座標，則繪製紅色標記點
            if (_hasSelectedCoordinate)
            {
                int pointX = centerX + _selectedX * GridSpacing;
                int pointY = centerY - _selectedY * GridSpacing;

                Color pointColor;

                if (_selectedX > 0 && _selectedY > 0)
                {
                    pointColor = Color.Crimson;
                }
                else if (_selectedX < 0 && _selectedY > 0)
                {
                    pointColor = Color.DodgerBlue;
                }
                else if (_selectedX < 0 && _selectedY < 0)
                {
                    pointColor = Color.SeaGreen;
                }
                else if (_selectedX > 0 && _selectedY < 0)
                {
                    pointColor = Color.DarkOrange;
                }
                else
                {
                    pointColor = Color.Gray;
                }

                using Brush pointBrush = new SolidBrush(pointColor);
                using Pen guidePen = new Pen(Color.FromArgb(80, 42, 91, 145), 2);   // 建立虛線畫筆

                guidePen.DashStyle = DashStyle.Dash;

                graphics.DrawLine(guidePen, pointX, pointY, pointX, centerY);   // 繪製垂直輔助線, 連接標記點與X軸
                graphics.DrawLine(guidePen, pointX, pointY, centerX, pointY);   // 繪製水平輔助線, 連接標記點與Y軸

                graphics.FillEllipse(pointBrush, pointX - 6, pointY - 6, 12, 12);   // 繪製紅色標記點
            }
        }

        /// <summary>
        /// 返回學生學習首頁
        /// </summary>
        private void btnBack_Click(object sender, EventArgs e)
        {
            _openChildForm(new StudentHomeForm(_openChildForm));
        }

        /// <summary>
        /// 根據滑鼠點擊位置計算並顯示座標
        /// </summary>
        private void pnlCoordinatePlane_MouseClick(object sender, MouseEventArgs e)
        {
            int centerX = pnlCoordinatePlane.ClientSize.Width / 2;
            int centerY = pnlCoordinatePlane.ClientSize.Height / 2;

            int x = Convert.ToInt32(Math.Round((e.X - centerX) / (double)GridSpacing));
            int y = Convert.ToInt32(Math.Round((centerY - e.Y) / (double)GridSpacing));

            // 計算座標平面可顯示的最大座標
            int maxX = (pnlCoordinatePlane.ClientSize.Width / 2 - 30) / GridSpacing;
            int maxY = (pnlCoordinatePlane.ClientSize.Height / 2 - 30) / GridSpacing;

            // 忽略超出座標範圍的點擊
            if (Math.Abs((long)x) > maxX || Math.Abs((long)y) > maxY)
            {
                return;
            }

            _selectedX = x;
            _selectedY = y;
            _hasSelectedCoordinate = true;

            pnlCoordinatePlane.Invalidate();    // 要求座標平面重新繪製

            lbSelectedCoordinate.Text = $"目前選取座標 : ({x}, {y})";

            if (x > 0 && y > 0)
            {
                lbSelectedQuadrant.Text = "所在位置 : 第一象限";
            }
            else if (x < 0 && y > 0)
            {
                lbSelectedQuadrant.Text = "所在位置 : 第二象限";
            }
            else if (x < 0 && y < 0)
            {
                lbSelectedQuadrant.Text = "所在位置 : 第三象限";
            }
            else if (x > 0 && y < 0)
            {
                lbSelectedQuadrant.Text = "所在位置 : 第四象限";
            }
            else if (x == 0 && y == 0)
            {
                lbSelectedQuadrant.Text = "所在位置 : 原點";
            }
            else if (x == 0)
            {
                lbSelectedQuadrant.Text = "所在位置 : Y軸";
            }
            else
            {
                lbSelectedQuadrant.Text = "所在位置 : X軸";
            }

            if (x > 0)
            {
                lbHorizontalMovement.Text = $"水平移動 : 向右{x}格";
            }
            else if (x < 0)
            {
                lbHorizontalMovement.Text = $"水平移動 : 向左{Math.Abs(x)}格";
            }
            else
            {
                lbHorizontalMovement.Text = "水平移動 : 不需要左右移動";
            }

            if (y > 0)
            {
                lbVerticalMovement.Text = $"垂直移動 : 向上{y}格";
            }
            else if (y < 0)
            {
                lbVerticalMovement.Text = $"垂直移動 : 向下{Math.Abs(y)}格";
            }
            else
            {
                lbVerticalMovement.Text = "垂直移動 : 不須上下移動";
            }

            CheckCoordinateAnswer(x, y);    // 檢查學生選取的座標是否符合題目
        }

        /// <summary>
        /// 讀取輸入的座標，並在座標平面標記指定位置。
        /// </summary>
        private void btnPlotCoordinate_Click(object sender, EventArgs e)
        {
            // 檢查X, Y是否為有效整數
            if (int.TryParse(txtCoordinateX.Text, out int x) == false || int.TryParse(txtCoordinateY.Text, out int y) == false)
            {
                MessageBox.Show("請輸入有效的整數數據", "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 計算座標平面可以顯示的最大範圍
            int maxX = (pnlCoordinatePlane.ClientSize.Width / 2 - 30) / GridSpacing;
            int maxY = (pnlCoordinatePlane.ClientSize.Height / 2 - 30) / GridSpacing;

            // 檢查輸入座標是否超出範圍
            if (Math.Abs((long)x) > maxX || Math.Abs((long)y) > maxY)
            {
                MessageBox.Show($"座標超出範圍!\nX請輸入 -{maxX}到{maxX}\nY請輸入 -{maxY}到{maxY}", "座標超出範圍", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 儲存目前選去的座標
            _selectedX = x;
            _selectedY = y;
            _hasSelectedCoordinate = true;

            lbSelectedCoordinate.Text = $"目前選取座標 : ({x}, {y})"; // 更新座標資訊

            // 判斷所在象限
            if (x > 0 && y > 0)
            {
                lbSelectedQuadrant.Text = "所在位置 : 第一象限";
            }
            else if (x < 0 && y > 0)
            {
                lbSelectedQuadrant.Text = "所在位置 : 第二象限";
            }
            else if (x < 0 && y < 0)
            {
                lbSelectedQuadrant.Text = "所在位置 : 第三象限";
            }
            else if (x > 0 && y < 0)
            {
                lbSelectedQuadrant.Text = "所在位置 : 第四象限";
            }
            else if (x == 0 && y == 0)
            {
                lbSelectedQuadrant.Text = "所在位置 : 原點";
            }
            else if (x == 0)
            {
                lbSelectedQuadrant.Text = "所在位置 : Y軸";
            }
            else
            {
                lbSelectedQuadrant.Text = "所在位置 : X軸";
            }

            pnlCoordinatePlane.Invalidate();    // 重新繪製座標平面

            CheckCoordinateAnswer(x, y);    // 檢查手動輸入的座標是否符合目前題目
        }

        /// <summary>
        /// 清除目前選取的座標點與座標資訊
        /// </summary>
        private void btnClearCoordinate_Click(object sender, EventArgs e)
        {
            ClearSelectedCoordinate();
        }

        /// <summary>
        /// 隨機產生一個座標象限練習題目
        /// </summary>
        private void btnNewCoordinateQuestion_Click(object sender, EventArgs e)
        {
            Random random = new Random();
            _questionQuadrant = random.Next(1, 5);

            _isQuestionActive = true;   // 啟用練習模式

            lbCoordinateQuestion.Text = $"請找出第{_questionQuadrant}象限中的座標點";

            // 重設回饋訊息
            lbQuestionFeedback.Text = "請在左側座標平面點擊作答";
            lbQuestionFeedback.ForeColor = Color.FromArgb(175, 185, 200);

            ClearSelectedCoordinate();  // 清除上一題的座標
        }

        /// <summary>
        /// 檢查學生選取的座標是否符合目前題目指定的象限
        /// </summary>
        /// <param name="x">學生選取的 X 座標</param>
        /// <param name="y">學生選取的 Y 座標</param>
        private void CheckCoordinateAnswer(int x, int y)
        {
            if(_isQuestionActive == false)
            {
                return;
            }

            // 座標軸上的點不屬於任何象限
            if(x == 0 || y == 0)
            {
                lbQuestionFeedback.Text = "這個點位於座標軸上, 不屬於任何象限";

                lbQuestionFeedback.ForeColor = Color.DarkOrange;

                ClearSelectedCoordinate();
                return;
            }

            int selectedQuadrant;

            if(x > 0 && y > 0)
            {
                selectedQuadrant = 1;
            }
            else if(x < 0 && y > 0)
            {
                selectedQuadrant = 2;
            }
            else if (x < 0 && y < 0)
            {
                selectedQuadrant = 3;
            }
            else
            {
                selectedQuadrant = 4;
            }

            bool isCorrect = selectedQuadrant == _questionQuadrant; // 判斷本次作答是否正確

            _answerAttemptCount++;  // 累計有效作答次數

            // 建立本次作答紀錄
            CoordinateAnswerRecord record = new CoordinateAnswerRecord
            {
                AttemptNumber = _answerAttemptCount,
                ActivityType = "CoordinateExplore",
                QuestionQuadrant = _questionQuadrant,
                SelectedX = x,
                SelectedY = y,
                SelectedQuadrant = selectedQuadrant,
                IsCorrect = isCorrect,
                ErrorType = GetCoordinateErrorType(_questionQuadrant, x, y),
                AnsweredAt = DateTime.Now
            };

            CoordinateAnswerService.AddRecord(record); // 將紀錄交給共用服務管理

            // 判斷學生答案
            if(isCorrect)
            {
                lbQuestionFeedback.Text = "答對了! 很棒, 成功找出指定象限";
                lbQuestionFeedback.ForeColor = Color.LightGreen;

                _isQuestionActive = false;
                _correctAnswerCount++;

                lbCoordinateQuestion.Text = "本題完成!請開始下一題";
            }
            else
            {
                string errorType = GetCoordinateErrorType(_questionQuadrant, x, y);

                if(errorType == "XDirectionError")
                {
                    lbQuestionFeedback.Text = "X軸方向錯誤, 請重新確認左右方向";
                }
                else if(errorType == "YDirectionError")
                {
                    lbQuestionFeedback.Text = "Y軸方向錯誤, 請重新確認上下方向";
                }
                else
                {
                    lbQuestionFeedback.Text = "X軸與Y軸方向都錯誤, 請重新觀察座標平面";
                }

                lbQuestionFeedback.ForeColor = Color.DarkOrange;
            }
            UpdateQuestionStatistics(); // 更新統計資訊
        }

        /// <summary>
        /// 清除目前選取的座標點、輔助線及相關資訊
        /// </summary>
        private void ClearSelectedCoordinate()
        {
            // 清除座標選取狀態
            _selectedX = 0;
            _selectedY = 0;
            _hasSelectedCoordinate = false;

            // 重設顯示資訊
            lbSelectedCoordinate.Text = "目前選取座標 : (尚未選取)";
            lbSelectedQuadrant.Text = "所在位置 : 尚未選取";

            lbHorizontalMovement.Text = "水平移動：尚未選取";
            lbVerticalMovement.Text = "垂直移動：尚未選取";

            // 清空輸入欄位
            txtCoordinateX.Clear();
            txtCoordinateY.Clear();

            pnlCoordinatePlane.Invalidate();    // 重新繪製座標平面
        }

        /// <summary>
        /// 更新畫面上的作答次數, 答對次數及答題正確率
        /// </summary>
        private void UpdateQuestionStatistics()
        {
            double accuracy = _answerAttemptCount == 0 ? 0 : (double)_correctAnswerCount / _answerAttemptCount * 100;   // 計算答題正確率

            lbQuestionStatistics.Text = $"作答次數 : {_answerAttemptCount} 答對次數 : {_correctAnswerCount}\n答題正確率 : {accuracy:F1}%";

            lbQuestionStatistics.Refresh();
        }

        /// <summary>
        /// 根據題目指定象限與學生選取的座標, 判斷作答錯誤類型
        /// </summary>
        /// <param name="questionQuadrant">題目指定的象限</param>
        /// <param name="selectedX">學生選取的X座標</param>
        /// <param name="selectedY">學生選取的Y座標</param>
        /// <returns>作答錯誤類型</returns>
        private string GetCoordinateErrorType(int questionQuadrant, int selectedX, int selectedY)
        {
            bool expectedXPositive = questionQuadrant == 1 || questionQuadrant == 4;
            bool expectedYPositive = questionQuadrant == 1 || questionQuadrant == 2;

            bool selectedXPositive = selectedX > 0;
            bool selectedYPositive = selectedY > 0;

            bool xDirectionCorrect = expectedXPositive == selectedXPositive;
            bool yDirectionCorrect = expectedYPositive == selectedYPositive;

            if(xDirectionCorrect && yDirectionCorrect)
            {
                return "None";
            }

            if(xDirectionCorrect == false && yDirectionCorrect)
            {
                return "XDirectionError";
            }

            if(xDirectionCorrect && yDirectionCorrect == false)
            {
                return "YDirectionError";
            }

            return "BothDirectionError";
        }
    }
}
