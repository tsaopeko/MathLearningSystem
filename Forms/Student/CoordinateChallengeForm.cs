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
    public partial class CoordinateChallengeForm : Form
    {
        private readonly Action<Form> _openChildForm;   // 用來切換主畫面右側內容的委派
        private Point _selectedCoordinate;  // 儲存學生目前選取的座標
        private bool _hasSelectedCoordinate = false;    // 判斷學生目前是否已選取座標
        private Point _targetCoordinate;    // 儲存目前題目要求學生標記的座標
        private readonly Random _random = new Random(); // 隨機產生座標題目使用的亂數產生器
        private bool _isQuestionCompleted = false;  // 紀錄目前題目是否已經答對
        private int _attemptCount = 0; // 記錄學生累積的作答次數
        private int _correctCount = 0;  // 記錄學生答對的題目數量

        /// <summary>
        /// 初始化座標挑戰頁面
        /// </summary>
        /// <param name="openChildForm">切換主畫面內容的委派</param>
        public CoordinateChallengeForm(Action<Form> openChildForm)
        {
            InitializeComponent();

            _openChildForm = openChildForm;

            GenerateNewQuestion();
        }

        /// <summary>
        /// 返回學生學習中心
        /// </summary>
        private void btnBack_Click(object sender, EventArgs e)
        {
            _openChildForm(new StudentHomeForm(_openChildForm));
        }

        /// <summary>
        /// 繪製座標平面的格線、座標軸、箭頭及刻度數字
        /// </summary>
        private void pnlCoordinatePlane_Paint(object sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;

            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            // 座標平面的設定
            int gridSpacing = 22;
            int centerX = pnlCoordinatePlane.ClientSize.Width / 2;
            int centerY = pnlCoordinatePlane.ClientSize.Height / 2;

            int axisLength = gridSpacing * 10;

            // 畫筆設定
            using (Pen gridPen = new Pen(Color.FromArgb(190, 200, 215), 1))
            using (Pen axisPen = new Pen(Color.FromArgb(40, 50, 65), 2))
            using (Font numberFont = new Font("Microsoft JhengHei", 10))
            using (Brush numberBrush = new SolidBrush(Color.FromArgb(80, 90, 105)))
            using (Brush axisBrush = new SolidBrush(Color.FromArgb(52, 64, 84)))
            {
                // 繪製垂直格線
                for (int i = -10; i <= 10; i++)
                {
                    int x = centerX + i * gridSpacing;

                    graphics.DrawLine(gridPen, x, centerY - axisLength, x, centerY + axisLength);
                }

                // 繪製水平格線
                for (int i = -10; i <= 10; i++)
                {
                    int y = centerY - i * gridSpacing;

                    graphics.DrawLine(gridPen, centerX - axisLength, y, centerX + axisLength, y);
                }

                graphics.DrawLine(axisPen, centerX - axisLength, centerY, centerX + axisLength, centerY);   // 繪製X軸
                graphics.DrawLine(axisPen, centerX, centerY + axisLength, centerX, centerY - axisLength);   // 繪製Y軸

                // 繪製X軸刻度數字
                for (int i = -10; i <= 10; i++)
                {
                    if (i == 0)
                    {
                        continue;
                    }

                    int x = centerX + i * gridSpacing;

                    graphics.DrawString(i.ToString(), numberFont, numberBrush, x - 8, centerY + 5);
                }

                // 繪製Y軸刻度數字
                for (int i = -10; i <= 10; i++)
                {
                    if (i == 0)
                    {
                        continue;
                    }

                    int y = centerY - i * gridSpacing;

                    graphics.DrawString(i.ToString(), numberFont, numberBrush, centerX - 25, y - 8);
                }

                graphics.DrawString("X", numberFont, axisBrush, centerX + axisLength + 8, centerY - 8); // 繪製X軸標示
                graphics.DrawString("Y", numberFont, axisBrush, centerX + 8, centerY - axisLength - 18);    // 繪製Y軸標示

                graphics.DrawString("O", numberFont, axisBrush, centerX - 14, centerY + 5); // 繪製原點標示
            }

            // 繪製學生選取的座標點
            if (_hasSelectedCoordinate)
            {
                int pointX = centerX + _selectedCoordinate.X * gridSpacing;
                int pointY = centerY - _selectedCoordinate.Y * gridSpacing;

                using (Brush pointBrush = new SolidBrush(Color.FromArgb(230, 145, 55)))
                {
                    graphics.FillEllipse(pointBrush, pointX - 6, pointY - 6, 12, 12);
                }
            }
        }

        /// <summary>
        /// 處理學生點擊座標畫布的事件
        /// </summary>
        private void pnlCoordinatePlane_MouseClick(object sender, MouseEventArgs e)
        {
            if (_isQuestionCompleted)
            {
                return;
            }

            _selectedCoordinate = ConvertToCoordinate(e.X, e.Y);
            _hasSelectedCoordinate = true;

            pnlCoordinatePlane.Invalidate();

            CheckAnswer();
        }

        /// <summary>
        /// 將畫布上的滑鼠位置轉換成數學座標
        /// </summary>
        /// <param name="mouseX">滑鼠在畫布上的 X 像素位置</param>
        /// <param name="mouseY">滑鼠在畫布上的 Y 像素位置</param>
        /// <returns>轉換後的數學座標</returns>
        private Point ConvertToCoordinate(int mouseX, int mouseY)
        {
            int gridSpacing = 22;

            int centerX = pnlCoordinatePlane.ClientSize.Width / 2;
            int centerY = pnlCoordinatePlane.ClientSize.Height / 2;

            int x = (int)Math.Round((double)(mouseX - centerX) / gridSpacing);
            int y = (int)Math.Round((double)(centerY - mouseY) / gridSpacing);

            return new Point(x, y);
        }

        /// <summary>
        /// 隨機產生一組座標題目, 並更新題目顯示內容
        /// </summary>
        private void GenerateNewQuestion()
        {
            int x = _random.Next(-10, 11);
            int y = _random.Next(-10, 11);

            _targetCoordinate = new Point(x, y);

            lbTargetCoordinate.Text = $"A ({_targetCoordinate.X}, {_targetCoordinate.Y})";

            lbAnswerResultDescription.Text = "請在左側座標畫布標記指定位置";
            lbAnswerResultDescription.ForeColor = Color.FromArgb(175, 185, 200);

            _hasSelectedCoordinate = false;
            _isQuestionCompleted = false;

            pnlCoordinatePlane.Invalidate();
        }

        /// <summary>
        /// 比較學生選取的座標與目前題目要求的座標
        /// </summary>
        private void CheckAnswer()
        {
            bool isCorrect = _selectedCoordinate.X == _targetCoordinate.X && _selectedCoordinate.Y == _targetCoordinate.Y;
            _attemptCount++;    // 每次點擊都算一次作答

            // 建立並儲存本次座標挑戰的作答紀錄
            CoordinateAnswerService.AddRecord(new CoordinateAnswerRecord
            {
                AttemptNumber = _attemptCount,
                ActivityType = "CoordinateChallenge",

                QuestionX = _targetCoordinate.X,
                QuestionY = _targetCoordinate.Y,

                SelectedX = _selectedCoordinate.X,
                SelectedY = _selectedCoordinate.Y,

                IsCorrect = isCorrect,
                ErrorType = GetCoordinateErrorType(_targetCoordinate.X, _targetCoordinate.Y, _selectedCoordinate.X, _selectedCoordinate.Y),
                AnsweredAt = DateTime.Now
            });
            if (isCorrect)
            {
                _correctCount++;

                lbAnswerResultDescription.Text = "答對了!座標位置正確";
                _isQuestionCompleted = true;
                lbAnswerResultDescription.ForeColor = Color.FromArgb(100, 210, 140);
            }
            else
            {
                string errorType = GetCoordinateErrorType(_targetCoordinate.X, _targetCoordinate.Y, _selectedCoordinate.X, _selectedCoordinate.Y);

                switch(errorType)
                {
                    case "XDirectionError":
                        lbAnswerResultDescription.Text = $"答錯了!你選擇的是({_selectedCoordinate.X}, {_selectedCoordinate.Y})\nX座標方向錯誤, 請重新確認左右方向";
                        break;
                    case "YDirectionError":
                        lbAnswerResultDescription.Text = $"答錯了!你選擇的是({_selectedCoordinate.X}, {_selectedCoordinate.Y})\nY座標方向錯誤, 請重新確認上下方向";
                        break;
                    case "BothDirectionError":
                        lbAnswerResultDescription.Text = $"答錯了!你選擇的是({_selectedCoordinate.X}, {_selectedCoordinate.Y})\nX,Y座標方向都錯誤, 請重新觀察座標平面";
                        break;
                    case "CoordinateValueError":
                        lbAnswerResultDescription.Text = $"答錯了!你選擇的是({_selectedCoordinate.X}, {_selectedCoordinate.Y})\n座標方向正確, 但數值不正確,請再確認座標位置";
                        break;
                }

                lbAnswerResultDescription.ForeColor = Color.FromArgb(255, 170, 100);
            }
            UpdateChallengeStatistics();    //更新統計資訊
        }

        /// <summary>
        /// 產生下一題座標挑戰題目
        /// </summary>
        private void btnNextQuestion_Click(object sender, EventArgs e)
        {
            if(_isQuestionCompleted == false)
            {
                MessageBox.Show("請先答對目前題目, 才能進入下一題", "尚未完成題目", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            GenerateNewQuestion();
        }

        /// <summary>
        /// 更新座標挑戰的作答次數, 答對次數及答題正確率
        /// </summary>
        private void UpdateChallengeStatistics()
        {
            double accuracy = _attemptCount == 0 ? 0 : (double)_correctCount / _attemptCount * 100;

            lbChallengeAttemptCount.Text = $"作答次數 : {_attemptCount}";
            lbChallengeCorrectCount.Text = $"答對次數 : {_correctCount}";
            lbChallengeAccuracy.Text = $"答題正確率 : {accuracy:F1}%";
        }

        /// <summary>
        /// 根據題目座標與學生選取的座標, 判斷作答錯誤類型
        /// </summary>
        /// <param name="questionX">題目要求的X座標</param>
        /// <param name="questionY">題目要求的Y座標</param>
        /// <param name="selectedX">學生選取的X座標</param>
        /// <param name="selectedY">學生選取的Y座標</param>
        /// <returns>作答錯誤類型</returns>
        private string GetCoordinateErrorType(int questionX, int questionY, int selectedX, int selectedY)
        {
            bool xDirectionCorrect = Math.Sign(questionX) == Math.Sign(selectedX);
            bool yDirectionCorrect = Math.Sign(questionY) == Math.Sign(selectedY);

            if(questionX == selectedX && questionY == selectedY)
            {
                return "None";
            }

            if(xDirectionCorrect == false && yDirectionCorrect == false)
            {
                return "BothDirectionError";
            }

            if(xDirectionCorrect == false)
            {
                return "XDirectionError";
            }

            if(yDirectionCorrect == false)
            {
                return "YDirectionError";
            }

            return "CoordinateValueError";
        }
    }
}
