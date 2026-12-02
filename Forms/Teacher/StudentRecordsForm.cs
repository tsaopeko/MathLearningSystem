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
    public partial class StudentRecordsForm : Form
    {
        private readonly Action<Form> _openChildForm;   // 用來切換主畫面右側內容的委派

        /// <summary>
        /// 初始化學生學習紀錄頁面
        /// </summary>
        /// <param name="openChildForm">切換主畫面內容的委派</param>
        public StudentRecordsForm(Action<Form> openChildForm)
        {
            InitializeComponent();
            dgvStudentRecords.AutoGenerateColumns = false;

            _openChildForm = openChildForm;

            cboActivityFilter.SelectedIndex = 0;

            LoadStudentRecords();
        }

        /// <summary>
        /// 返回教師管理首頁
        /// </summary>
        private void btnBack_Click(object sender, EventArgs e)
        {
            _openChildForm(new TeacherHomeForm(_openChildForm));
        }

        /// <summary>
        /// 載入目前記憶體中所有學生座標練習作答紀錄
        /// </summary>
        private void LoadStudentRecords()
        {
            DataTable table = new DataTable();

            table.Columns.Add("ActivityType", typeof(string));
            table.Columns.Add("Question", typeof(string));
            table.Columns.Add("SelectedCoordinate", typeof(string));
            table.Columns.Add("IsCorrect", typeof(string));
            table.Columns.Add("ErrorType", typeof(string));
            table.Columns.Add("AttemptNumber", typeof(int));
            table.Columns.Add("AnsweredAt", typeof(string));

            IEnumerable<CoordinateAnswerRecord> records = CoordinateAnswerService.Records;

            if(cboActivityFilter.SelectedIndex == 1)
            {
                records = records.Where(record => record.ActivityType == "CoordinateExplore");
            }
            else if(cboActivityFilter.SelectedIndex == 2)
            {
                records = records.Where(record => record.ActivityType == "CoordinateChallenge");
            }

            foreach (CoordinateAnswerRecord record in records.OrderByDescending(record => record.AnsweredAt))
            {
                string question;
                string activityName;

                if (record.ActivityType == "CoordinateExplore")
                {
                    activityName = "座標探索";
                    question = $"第{record.QuestionQuadrant}象限";
                }
                else
                {
                    activityName = "座標挑戰";
                    question = $"({record.QuestionX}, {record.QuestionY})";
                }

                string errorType = record.ErrorType switch
                {
                    "None" => "無錯誤",
                    "XDirectionError" => "X方向錯誤",
                    "YDirectionError" => "Y方向錯誤",
                    "BothDirectionError" => "X, Y方向錯誤",
                    "CoordinateValueError" => "座標數值錯誤",
                    _ => "未知"
                };

                table.Rows.Add(activityName, question, $"({record.SelectedX}, {record.SelectedY})", record.IsCorrect ? "正確" : "錯誤", errorType, record.AttemptNumber, record.AnsweredAt.ToString("yyyy/MM/dd HH:mm:ss"));
            }

            dgvStudentRecords.DataSource = table;
            dgvStudentRecords.ClearSelection();

            lbNoRecords.Visible = table.Rows.Count == 0;
        }

        /// <summary>
        /// 重新載入目前所有學生座標練習作答紀錄
        /// </summary>
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadStudentRecords();
        }

        /// <summary>
        /// 清除目前所有座標練習作答紀錄
        /// </summary>
        private void btnClearRecords_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("確定要清除所有學生作答紀錄嗎?\n清除後將無法復原",
                "初始化作答紀錄", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
            {
                return;
            }

            CoordinateAnswerService.ClearRecords();

            LoadStudentRecords();

            MessageBox.Show("所有作答紀錄已清除", "初始化成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// 根據作答結果設定表格儲存格的顯示顏色
        /// </summary>
        private void dgvStudentRecords_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvStudentRecords.Columns[e.ColumnIndex].Name != "colIsCorrect")
            {
                return;
            }

            if (e.Value == null)
            {
                return;
            }

            if (e.Value.ToString() == "正確")
            {
                e.CellStyle.ForeColor = Color.FromArgb(80, 200, 120);
            }
            else if (e.Value.ToString() == "錯誤")
            {
                e.CellStyle.ForeColor = Color.FromArgb(255, 165, 80);
            }
        }

        /// <summary>
        /// 當教師切換活動篩選選項時, 重新載入符合條件的作答紀錄
        /// </summary>
        private void cboActivityFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadStudentRecords();
        }
    }
}
