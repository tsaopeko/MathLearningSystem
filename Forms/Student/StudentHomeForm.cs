using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MathLearningSystem.Forms.Student
{
    public partial class StudentHomeForm : Form
    {
        private readonly Action<Form> _openChildForm;   // 用來切換主畫面右側內容的委派
        public StudentHomeForm(Action<Form> openChildForm)
        {
            InitializeComponent();

            _openChildForm = openChildForm;
        }

        /// <summary>
        /// 開啟座標探索學習頁面
        /// </summary>
        private void pnlCoordinateExplore_Click(object sender, EventArgs e)
        {
            _openChildForm(new CoordinateExploreForm(_openChildForm));
        }

        /// <summary>
        /// 開啟座標挑戰頁面
        /// </summary>
        private void pnlCoordinateChallenge_Click(object sender, EventArgs e)
        {
            _openChildForm(new CoordinateChallengeForm(_openChildForm));
        }

        /// <summary>
        /// 開啟函數探索頁面
        /// </summary>
        private void pnlFunctionExplore_Click(object sender, EventArgs e)
        {
            _openChildForm(new FunctionExploreForm(_openChildForm));
        }

        /// <summary>
        /// 滑鼠移入座標探索卡片時變更背景顏色
        /// </summary>
        private void pnlCoordinateExplore_MouseEnter(object sender, EventArgs e)
        {
            pnlCoordinateExplore.BackColor = Color.FromArgb(55, 72, 98);
        }

        /// <summary>
        /// 滑鼠離開座標探索卡片時恢復背景顏色
        /// </summary>
        private void pnlCoordinateExplore_MouseLeave(object sender, EventArgs e)
        {
            pnlCoordinateExplore.BackColor = Color.FromArgb(42, 55, 75);
        }

        private void pnlCoordinateChallenge_MouseEnter(object sender, EventArgs e)
        {
            pnlCoordinateChallenge.BackColor = Color.FromArgb(55, 72, 98);
        }

        private void pnlCoordinateChallenge_MouseLeave(object sender, EventArgs e)
        {
            pnlCoordinateChallenge.BackColor = Color.FromArgb(42, 55, 75);
        }

        private void pnlFunctionExplore_MouseEnter(object sender, EventArgs e)
        {
            pnlFunctionExplore.BackColor = Color.FromArgb(55, 72, 98);
        }

        private void pnlFunctionExplore_MouseLeave(object sender, EventArgs e)
        {
            pnlFunctionExplore.BackColor = Color.FromArgb(42, 55, 75);
        }
    }
}
