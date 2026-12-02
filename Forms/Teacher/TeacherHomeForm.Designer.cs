namespace MathLearningSystem.Forms.Teacher
{
    partial class TeacherHomeForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lbTeacherTitle = new Label();
            lbTeacherDescription = new Label();
            pnlStudentRecords = new Panel();
            lbStudentRecordsDescription = new Label();
            lbAnswerRecordCount = new Label();
            lbStudentRecordsTitle = new Label();
            pnlTeachingAnalysis = new Panel();
            lbTeachingAnalysisStatus = new Label();
            lbTeachingAnalysisDescription = new Label();
            lbTeachingAnalysisTitle = new Label();
            pnlStudentRecords.SuspendLayout();
            pnlTeachingAnalysis.SuspendLayout();
            SuspendLayout();
            // 
            // lbTeacherTitle
            // 
            lbTeacherTitle.AutoSize = true;
            lbTeacherTitle.BackColor = Color.Transparent;
            lbTeacherTitle.Font = new Font("Microsoft JhengHei UI", 22F, FontStyle.Bold);
            lbTeacherTitle.ForeColor = Color.FromArgb(230, 235, 245);
            lbTeacherTitle.Location = new Point(40, 50);
            lbTeacherTitle.Name = "lbTeacherTitle";
            lbTeacherTitle.Size = new Size(197, 38);
            lbTeacherTitle.TabIndex = 0;
            lbTeacherTitle.Text = "教師管理中心";
            // 
            // lbTeacherDescription
            // 
            lbTeacherDescription.AutoSize = true;
            lbTeacherDescription.BackColor = Color.Transparent;
            lbTeacherDescription.Font = new Font("Microsoft JhengHei UI", 11F);
            lbTeacherDescription.ForeColor = Color.FromArgb(160, 170, 190);
            lbTeacherDescription.Location = new Point(42, 105);
            lbTeacherDescription.Name = "lbTeacherDescription";
            lbTeacherDescription.Size = new Size(354, 19);
            lbTeacherDescription.TabIndex = 1;
            lbTeacherDescription.Text = "\t掌握學生學習歷程，分析學習困難，調整教學策略。";
            // 
            // pnlStudentRecords
            // 
            pnlStudentRecords.BackColor = Color.FromArgb(42, 55, 75);
            pnlStudentRecords.Controls.Add(lbStudentRecordsDescription);
            pnlStudentRecords.Controls.Add(lbAnswerRecordCount);
            pnlStudentRecords.Controls.Add(lbStudentRecordsTitle);
            pnlStudentRecords.Location = new Point(40, 200);
            pnlStudentRecords.Margin = new Padding(10);
            pnlStudentRecords.Name = "pnlStudentRecords";
            pnlStudentRecords.Padding = new Padding(15);
            pnlStudentRecords.Size = new Size(400, 220);
            pnlStudentRecords.TabIndex = 2;
            pnlStudentRecords.Click += pnlStudentRecords_Click;
            // 
            // lbStudentRecordsDescription
            // 
            lbStudentRecordsDescription.BackColor = Color.Transparent;
            lbStudentRecordsDescription.Font = new Font("Microsoft JhengHei UI", 10F);
            lbStudentRecordsDescription.ForeColor = Color.FromArgb(175, 185, 200);
            lbStudentRecordsDescription.Location = new Point(20, 125);
            lbStudentRecordsDescription.Name = "lbStudentRecordsDescription";
            lbStudentRecordsDescription.Size = new Size(350, 60);
            lbStudentRecordsDescription.TabIndex = 2;
            lbStudentRecordsDescription.Text = "查看學生每次座標練習的作答內容、正確性及作答時間";
            lbStudentRecordsDescription.Click += pnlStudentRecords_Click;
            // 
            // lbAnswerRecordCount
            // 
            lbAnswerRecordCount.BackColor = Color.Transparent;
            lbAnswerRecordCount.Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Bold);
            lbAnswerRecordCount.ForeColor = Color.FromArgb(140, 190, 255);
            lbAnswerRecordCount.Location = new Point(20, 75);
            lbAnswerRecordCount.Name = "lbAnswerRecordCount";
            lbAnswerRecordCount.Size = new Size(350, 35);
            lbAnswerRecordCount.TabIndex = 1;
            lbAnswerRecordCount.Text = "目前累積作答紀錄：0 筆";
            lbAnswerRecordCount.TextAlign = ContentAlignment.MiddleLeft;
            lbAnswerRecordCount.Click += pnlStudentRecords_Click;
            // 
            // lbStudentRecordsTitle
            // 
            lbStudentRecordsTitle.BackColor = Color.Transparent;
            lbStudentRecordsTitle.Font = new Font("Microsoft JhengHei UI", 15F, FontStyle.Bold);
            lbStudentRecordsTitle.ForeColor = Color.FromArgb(230, 235, 245);
            lbStudentRecordsTitle.Location = new Point(20, 20);
            lbStudentRecordsTitle.Margin = new Padding(0);
            lbStudentRecordsTitle.Name = "lbStudentRecordsTitle";
            lbStudentRecordsTitle.Size = new Size(350, 40);
            lbStudentRecordsTitle.TabIndex = 0;
            lbStudentRecordsTitle.Text = "學生學習紀錄";
            lbStudentRecordsTitle.TextAlign = ContentAlignment.MiddleLeft;
            lbStudentRecordsTitle.Click += pnlStudentRecords_Click;
            // 
            // pnlTeachingAnalysis
            // 
            pnlTeachingAnalysis.BackColor = Color.FromArgb(42, 55, 75);
            pnlTeachingAnalysis.Controls.Add(lbTeachingAnalysisStatus);
            pnlTeachingAnalysis.Controls.Add(lbTeachingAnalysisDescription);
            pnlTeachingAnalysis.Controls.Add(lbTeachingAnalysisTitle);
            pnlTeachingAnalysis.Location = new Point(480, 200);
            pnlTeachingAnalysis.Margin = new Padding(10);
            pnlTeachingAnalysis.Name = "pnlTeachingAnalysis";
            pnlTeachingAnalysis.Padding = new Padding(15);
            pnlTeachingAnalysis.Size = new Size(400, 220);
            pnlTeachingAnalysis.TabIndex = 3;
            pnlTeachingAnalysis.Click += pnlTeachingAnalysis_Click;
            // 
            // lbTeachingAnalysisStatus
            // 
            lbTeachingAnalysisStatus.BackColor = Color.Transparent;
            lbTeachingAnalysisStatus.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lbTeachingAnalysisStatus.ForeColor = Color.FromArgb(140, 190, 255);
            lbTeachingAnalysisStatus.Location = new Point(20, 145);
            lbTeachingAnalysisStatus.Name = "lbTeachingAnalysisStatus";
            lbTeachingAnalysisStatus.Size = new Size(350, 35);
            lbTeachingAnalysisStatus.TabIndex = 2;
            lbTeachingAnalysisStatus.Text = "等待累積作答資料後進行分析";
            lbTeachingAnalysisStatus.TextAlign = ContentAlignment.MiddleLeft;
            lbTeachingAnalysisStatus.Click += pnlTeachingAnalysis_Click;
            // 
            // lbTeachingAnalysisDescription
            // 
            lbTeachingAnalysisDescription.BackColor = Color.Transparent;
            lbTeachingAnalysisDescription.Font = new Font("Microsoft JhengHei UI", 10F);
            lbTeachingAnalysisDescription.ForeColor = Color.FromArgb(175, 185, 200);
            lbTeachingAnalysisDescription.Location = new Point(20, 75);
            lbTeachingAnalysisDescription.Name = "lbTeachingAnalysisDescription";
            lbTeachingAnalysisDescription.Size = new Size(350, 60);
            lbTeachingAnalysisDescription.TabIndex = 1;
            lbTeachingAnalysisDescription.Text = "分析學生的座標判斷情況，找出容易混淆的正負方向與象限概念";
            lbTeachingAnalysisDescription.Click += pnlTeachingAnalysis_Click;
            // 
            // lbTeachingAnalysisTitle
            // 
            lbTeachingAnalysisTitle.BackColor = Color.Transparent;
            lbTeachingAnalysisTitle.Font = new Font("Microsoft JhengHei UI", 15F, FontStyle.Bold);
            lbTeachingAnalysisTitle.ForeColor = Color.FromArgb(230, 235, 245);
            lbTeachingAnalysisTitle.Location = new Point(20, 20);
            lbTeachingAnalysisTitle.Name = "lbTeachingAnalysisTitle";
            lbTeachingAnalysisTitle.Size = new Size(350, 40);
            lbTeachingAnalysisTitle.TabIndex = 0;
            lbTeachingAnalysisTitle.Text = "教學分析";
            lbTeachingAnalysisTitle.TextAlign = ContentAlignment.MiddleLeft;
            lbTeachingAnalysisTitle.Click += pnlTeachingAnalysis_Click;
            // 
            // TeacherHomeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 34, 45);
            ClientSize = new Size(1060, 740);
            Controls.Add(pnlTeachingAnalysis);
            Controls.Add(pnlStudentRecords);
            Controls.Add(lbTeacherDescription);
            Controls.Add(lbTeacherTitle);
            FormBorderStyle = FormBorderStyle.None;
            Name = "TeacherHomeForm";
            StartPosition = FormStartPosition.Manual;
            Text = "教師管理首頁";
            pnlStudentRecords.ResumeLayout(false);
            pnlTeachingAnalysis.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbTeacherTitle;
        private Label lbTeacherDescription;
        private Panel pnlStudentRecords;
        private Panel pnlTeachingAnalysis;
        private Label lbAnswerRecordCount;
        private Label lbStudentRecordsTitle;
        private Label lbStudentRecordsDescription;
        private Label lbTeachingAnalysisTitle;
        private Label lbTeachingAnalysisStatus;
        private Label lbTeachingAnalysisDescription;
    }
}