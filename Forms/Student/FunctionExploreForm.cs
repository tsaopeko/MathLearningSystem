using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace MathLearningSystem.Forms.Student
{
    public partial class FunctionExploreForm : Form
    {
        private readonly Action<Form> _openChildForm;   // 切換主畫面內容的委派
        private double _resultX;    // 儲存目前計算結果的X座標
        private double _resultY;    // 儲存目前計算結果的Y座標
        private bool _hasFunctionResult;    // 表示目前是否已有計算結果可以標示在圖形上
        /// <summary>
        /// 初始化函數探索頁面
        /// </summary>
        /// <param name="openChildForm">切換主畫面內容的委派</param>
        public FunctionExploreForm(Action<Form> openChildForm)
        {
            InitializeComponent();

            _openChildForm = openChildForm;

            cboFunctionSelect.SelectedIndex = 0;

            UpdateFunctionDescription();
        }

        /// <summary>
        /// 返回學生學習中心
        /// </summary>
        private void btnBack_Click(object sender, EventArgs e)
        {
            _openChildForm(new StudentHomeForm(_openChildForm));
        }

        /// <summary>
        /// 根據目前選擇的函數計算對應的Y值
        /// </summary>
        /// <param name="x">學生輸入的X值</param>
        /// <returns>計算後的Y值</returns>
        private double CalculateFunctionValue(double x)
        {
            switch (cboFunctionSelect.SelectedIndex)
            {
                case 0:
                    return 2 * x;
                case 1:
                    return 2 * x + 1;
                case 2:
                    return -x + 3;
                case 3:
                    return 3;
                default:
                    return 0;
            }
        }

        /// <summary>
        /// 計算學生輸入的X值所對應的Y值
        /// </summary>
        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // 確認x值是否為有效數字
            if (double.TryParse(txtInputX.Text, out double x) == false)
            {
                lbFunctionResultValue.Text = "請輸入有效的數字";
                lbFunctionResultValue.ForeColor = Color.FromArgb(255, 170, 100);
                return;
            }

            double y = CalculateFunctionValue(x);   // 計算對應的y值

            // 儲存目前計算結果
            _resultX = x;
            _resultY = y;
            _hasFunctionResult = true;

            // 顯示計算結果
            lbFunctionResultValue.Text = $"當x = {x}時, y = {y}";
            lbFunctionResultValue.ForeColor = Color.FromArgb(100, 210, 140);

            pnlFunctionGraph.Invalidate();  // 通知座標平面重新繪製
        }

        /// <summary>
        /// 繪製函數探索區域的座標平面
        /// </summary>
        private void pnlFunctionGraph_Paint(object sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;

            int width = pnlFunctionGraph.ClientSize.Width;
            int height = pnlFunctionGraph.ClientSize.Height;

            int centerX = width / 2;
            int centerY = height / 2;
            int gridSpacing = 40;

            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (Pen gridPen = new Pen(Color.FromArgb(220, 225, 232), 1))
            using (Pen axisPen = new Pen(Color.FromArgb(55, 65, 85), 2))
            using (Font numberFont = new Font("Arial", 8))
            using (Brush numberBrush = new SolidBrush(Color.FromArgb(75, 85, 105)))
            {
                // 繪製垂直網格線
                for (int x = centerX; x < width; x += gridSpacing)
                {
                    graphics.DrawLine(gridPen, x, 0, x, height);
                }

                for (int x = centerX - gridSpacing; x >= 0; x -= gridSpacing)
                {
                    graphics.DrawLine(gridPen, x, 0, x, height);
                }

                // 繪製水平網格線
                for (int y = centerY; y < height; y += gridSpacing)
                {
                    graphics.DrawLine(gridPen, 0, y, width, y);
                }

                for (int y = centerY - gridSpacing; y >= 0; y -= gridSpacing)
                {
                    graphics.DrawLine(gridPen, 0, y, width, y);
                }

                graphics.DrawLine(axisPen, 0, centerY, width, centerY); // 繪製X軸
                graphics.DrawLine(axisPen, centerX, 0, centerX, height);    // 繪製Y軸

                // 繪製X軸刻度與數字
                for (int x = centerX + gridSpacing; x < width; x += gridSpacing)
                {
                    int value = (x - centerX) / gridSpacing;

                    graphics.DrawLine(axisPen, x, centerY - 4, x, centerY + 4);
                    graphics.DrawString(value.ToString(), numberFont, numberBrush, x - 5, centerY + 7);
                }

                for (int x = centerX - gridSpacing; x >= 0; x -= gridSpacing)
                {
                    int value = (x - centerX) / gridSpacing;

                    graphics.DrawLine(axisPen, x, centerY - 4, x, centerY + 4);
                    graphics.DrawString(value.ToString(), numberFont, numberBrush, x - 8, centerY + 7);
                }

                // 繪製Y軸刻度與數字
                for (int y = centerY - gridSpacing; y >= 0; y -= gridSpacing)
                {
                    int value = (centerY - y) / gridSpacing;

                    graphics.DrawLine(axisPen, centerX - 4, y, centerX + 4, y);
                    graphics.DrawString(value.ToString(), numberFont, numberBrush, centerX + 7, y - 8);
                }

                for (int y = centerY + gridSpacing; y < height; y += gridSpacing)
                {
                    int value = (centerY - y) / gridSpacing;

                    graphics.DrawLine(axisPen, centerX - 4, y, centerX + 4, y);
                    graphics.DrawString(value.ToString(), numberFont, numberBrush, centerX + 7, y - 8);
                }

                using (Font axisFont = new Font("Arial", 10, FontStyle.Bold))
                using (Brush axisBrush = new SolidBrush(Color.FromArgb(55, 65, 85)))
                {
                    graphics.DrawString("X", axisFont, axisBrush, width - 18, centerY + 20); // X軸名稱放在水平軸右側
                    graphics.DrawString("Y", axisFont, axisBrush, centerX - 22, 5);  // Y軸名稱放在垂直軸上方
                }

                graphics.DrawString("0", numberFont, numberBrush, centerX + 7, centerY + 7);    // 原點標示

                // 繪製目前選擇的函數圖形
                using (Pen functionPen = new Pen(Color.FromArgb(42, 120, 210), 3))
                {
                    PointF? previousPoint = null;

                    for (int pixelX = 0; pixelX < pnlFunctionGraph.ClientSize.Width; pixelX++)
                    {
                        double x = (pixelX - centerX) / (double)gridSpacing;    // 將畫面上的X像素位置轉換成數學座標
                        double y = CalculateFunctionValue(x);   // 計算目前X對應的Y值

                        float pixelY = (float)(centerY - y * gridSpacing);  // 將數學座標轉換成畫面上的像素位置

                        PointF currentPoint = new PointF(pixelX, pixelY);

                        // 從上一個點連接到目前的點
                        if (previousPoint.HasValue)
                        {
                            graphics.DrawLine(functionPen, previousPoint.Value, currentPoint);
                        }

                        previousPoint = currentPoint;
                    }
                }

                // 如果目前有計算結果, 就在函數圖形上標示座標點
                if (_hasFunctionResult)
                {
                    // 將數學座標轉換成畫面上的像素位置
                    float pointX = (float)(centerX + _resultX * gridSpacing);
                    float pointY = (float)(centerY - _resultY * gridSpacing);

                    // 繪製座標輔助虛線
                    using (Pen guidePen = new Pen(Color.FromArgb(230, 130, 130), 1))
                    {
                        guidePen.DashStyle = DashStyle.Dash;

                        graphics.DrawLine(guidePen, pointX, pointY, pointX, centerY);   // 從結果點垂直連接到X軸
                        graphics.DrawLine(guidePen, pointX, pointY, centerX, pointY);   // 從結果點水平連接到Y軸
                    }

                    // 繪製紅色座標點
                    using (Brush pointBrush = new SolidBrush(Color.FromArgb(230, 80, 80)))
                    {
                        graphics.FillEllipse(pointBrush, pointX - 6, pointY - 6, 12, 12);
                    }

                    // 顯示座標文字
                    using (Font pointFont = new Font("Arial", 9, FontStyle.Bold))
                    using (Brush textBrush = new SolidBrush(Color.FromArgb(190, 45, 45)))
                    {
                        graphics.DrawString($"({_resultX}, {_resultY})", pointFont, textBrush, pointX + 10, pointY - 20);
                    }
                }
            }
        }

        /// <summary>
        /// 當學生切換函數時, 重新繪製函數圖形
        /// </summary>
        private void cboFunctionSelect_SelectedIndexChanged(object sender, EventArgs e)
        {
            _hasFunctionResult = false;

            lbFunctionResultValue.Text = "等待計算...";
            lbFunctionResultValue.ForeColor = Color.FromArgb(240, 243, 248);

            UpdateFunctionDescription();

            pnlFunctionGraph.Invalidate();
        }

        /// <summary>
        /// 當學生在X值輸入框按下Enter時執行函數計算
        /// </summary>
        private void txtInputX_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                btnCalculate.PerformClick();

                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        /// <summary>
        /// 根據目前選擇的函數更新函數特性說明
        /// </summary>
        private void UpdateFunctionDescription()
        {
            switch(cboFunctionSelect.SelectedIndex)
            {
                case 0:
                    lbFunctionDescription.Text = "正比例函數 : y隨著x等比例變化, 圖形會通過原點";
                    break;
                case 1:
                    lbFunctionDescription.Text = "一次函數 : 斜率為正, 圖形由左下往右上延伸";
                    break;
                case 2:
                    lbFunctionDescription.Text = "一次函數 : 斜率為負, 圖形由左上往右下延伸";
                    break;
                case 3:
                    lbFunctionDescription.Text = "常數函數 : 不論x如何變化, y都固定為3";
                    break;
                default:
                    lbFunctionDescription.Text = "請選擇一個函數";
                    break;
            }
        }
    }
}
