namespace MathLearningSystem.Forms.Teacher
{
    partial class OverallAnalysisForm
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
            lbOverallAnalysisTitle = new Label();
            lbOverallAnalysisDescription = new Label();
            pnlTotalAttempts = new Panel();
            lbTotalAttemptsValue = new Label();
            lbTotalAttemptsTitle = new Label();
            pnlTotalCorrect = new Panel();
            lbTotalCorrectValue = new Label();
            lbTotalCorrectTitle = new Label();
            pnlOverallAccuracy = new Panel();
            lbOverallAccuracyValue = new Label();
            lbOverallAccuracyTitle = new Label();
            lbLearningFunctionStatisticsTitle = new Label();
            pnlCoordinateExploreStatistics = new Panel();
            lbCoordinateExploreAccuracy = new Label();
            lbCoordinateExploreCorrect = new Label();
            lbCoordinateExploreAttempts = new Label();
            lbCoordinateExploreStatisticsTitle = new Label();
            pnlCoordinateChallengeStatistics = new Panel();
            lbCoordinateChallengeAccuracy = new Label();
            lbCoordinateChallengeCorrect = new Label();
            lbCoordinateChallengeAttempts = new Label();
            lbCoordinateChallengeStatisticsTitle = new Label();
            pnlTotalAttempts.SuspendLayout();
            pnlTotalCorrect.SuspendLayout();
            pnlOverallAccuracy.SuspendLayout();
            pnlCoordinateExploreStatistics.SuspendLayout();
            pnlCoordinateChallengeStatistics.SuspendLayout();
            SuspendLayout();
            // 
            // lbOverallAnalysisTitle
            // 
            lbOverallAnalysisTitle.AutoSize = true;
            lbOverallAnalysisTitle.BackColor = Color.Transparent;
            lbOverallAnalysisTitle.Font = new Font("Microsoft JhengHei UI", 18F, FontStyle.Bold);
            lbOverallAnalysisTitle.ForeColor = Color.FromArgb(230, 235, 245);
            lbOverallAnalysisTitle.Location = new Point(20, 20);
            lbOverallAnalysisTitle.Margin = new Padding(0);
            lbOverallAnalysisTitle.Name = "lbOverallAnalysisTitle";
            lbOverallAnalysisTitle.Size = new Size(157, 30);
            lbOverallAnalysisTitle.TabIndex = 0;
            lbOverallAnalysisTitle.Text = "整體學習概況";
            // 
            // lbOverallAnalysisDescription
            // 
            lbOverallAnalysisDescription.AutoSize = true;
            lbOverallAnalysisDescription.BackColor = Color.Transparent;
            lbOverallAnalysisDescription.Font = new Font("Microsoft JhengHei UI", 10F);
            lbOverallAnalysisDescription.ForeColor = Color.FromArgb(160, 170, 190);
            lbOverallAnalysisDescription.Location = new Point(22, 65);
            lbOverallAnalysisDescription.Margin = new Padding(0);
            lbOverallAnalysisDescription.Name = "lbOverallAnalysisDescription";
            lbOverallAnalysisDescription.Size = new Size(260, 18);
            lbOverallAnalysisDescription.TabIndex = 1;
            lbOverallAnalysisDescription.Text = "統整目前系統已累積的學生學習作答資料";
            // 
            // pnlTotalAttempts
            // 
            pnlTotalAttempts.BackColor = Color.FromArgb(42, 55, 75);
            pnlTotalAttempts.Controls.Add(lbTotalAttemptsValue);
            pnlTotalAttempts.Controls.Add(lbTotalAttemptsTitle);
            pnlTotalAttempts.Location = new Point(20, 120);
            pnlTotalAttempts.Margin = new Padding(10);
            pnlTotalAttempts.Name = "pnlTotalAttempts";
            pnlTotalAttempts.Padding = new Padding(15);
            pnlTotalAttempts.Size = new Size(190, 130);
            pnlTotalAttempts.TabIndex = 2;
            // 
            // lbTotalAttemptsValue
            // 
            lbTotalAttemptsValue.BackColor = Color.Transparent;
            lbTotalAttemptsValue.Font = new Font("Microsoft JhengHei UI", 24F, FontStyle.Bold);
            lbTotalAttemptsValue.ForeColor = Color.FromArgb(140, 190, 255);
            lbTotalAttemptsValue.Location = new Point(15, 50);
            lbTotalAttemptsValue.Margin = new Padding(0);
            lbTotalAttemptsValue.Name = "lbTotalAttemptsValue";
            lbTotalAttemptsValue.Size = new Size(160, 55);
            lbTotalAttemptsValue.TabIndex = 1;
            lbTotalAttemptsValue.Text = "0";
            lbTotalAttemptsValue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbTotalAttemptsTitle
            // 
            lbTotalAttemptsTitle.BackColor = Color.Transparent;
            lbTotalAttemptsTitle.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lbTotalAttemptsTitle.ForeColor = Color.FromArgb(175, 185, 200);
            lbTotalAttemptsTitle.Location = new Point(15, 15);
            lbTotalAttemptsTitle.Name = "lbTotalAttemptsTitle";
            lbTotalAttemptsTitle.Size = new Size(160, 30);
            lbTotalAttemptsTitle.TabIndex = 0;
            lbTotalAttemptsTitle.Text = "累積作答次數";
            lbTotalAttemptsTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlTotalCorrect
            // 
            pnlTotalCorrect.BackColor = Color.FromArgb(42, 55, 75);
            pnlTotalCorrect.Controls.Add(lbTotalCorrectValue);
            pnlTotalCorrect.Controls.Add(lbTotalCorrectTitle);
            pnlTotalCorrect.Location = new Point(230, 120);
            pnlTotalCorrect.Margin = new Padding(10);
            pnlTotalCorrect.Name = "pnlTotalCorrect";
            pnlTotalCorrect.Padding = new Padding(15);
            pnlTotalCorrect.Size = new Size(190, 130);
            pnlTotalCorrect.TabIndex = 3;
            // 
            // lbTotalCorrectValue
            // 
            lbTotalCorrectValue.BackColor = Color.Transparent;
            lbTotalCorrectValue.Font = new Font("Microsoft JhengHei UI", 24F, FontStyle.Bold);
            lbTotalCorrectValue.ForeColor = Color.FromArgb(140, 190, 255);
            lbTotalCorrectValue.Location = new Point(15, 50);
            lbTotalCorrectValue.Margin = new Padding(0);
            lbTotalCorrectValue.Name = "lbTotalCorrectValue";
            lbTotalCorrectValue.Size = new Size(160, 55);
            lbTotalCorrectValue.TabIndex = 1;
            lbTotalCorrectValue.Text = "0";
            lbTotalCorrectValue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbTotalCorrectTitle
            // 
            lbTotalCorrectTitle.BackColor = Color.Transparent;
            lbTotalCorrectTitle.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lbTotalCorrectTitle.ForeColor = Color.FromArgb(175, 185, 200);
            lbTotalCorrectTitle.Location = new Point(15, 15);
            lbTotalCorrectTitle.Name = "lbTotalCorrectTitle";
            lbTotalCorrectTitle.Size = new Size(160, 30);
            lbTotalCorrectTitle.TabIndex = 0;
            lbTotalCorrectTitle.Text = "總答對次數";
            lbTotalCorrectTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlOverallAccuracy
            // 
            pnlOverallAccuracy.BackColor = Color.FromArgb(42, 55, 75);
            pnlOverallAccuracy.Controls.Add(lbOverallAccuracyValue);
            pnlOverallAccuracy.Controls.Add(lbOverallAccuracyTitle);
            pnlOverallAccuracy.Location = new Point(440, 120);
            pnlOverallAccuracy.Margin = new Padding(10);
            pnlOverallAccuracy.Name = "pnlOverallAccuracy";
            pnlOverallAccuracy.Padding = new Padding(15);
            pnlOverallAccuracy.Size = new Size(190, 130);
            pnlOverallAccuracy.TabIndex = 4;
            // 
            // lbOverallAccuracyValue
            // 
            lbOverallAccuracyValue.BackColor = Color.Transparent;
            lbOverallAccuracyValue.Font = new Font("Microsoft JhengHei UI", 24F, FontStyle.Bold);
            lbOverallAccuracyValue.ForeColor = Color.FromArgb(140, 190, 255);
            lbOverallAccuracyValue.Location = new Point(15, 50);
            lbOverallAccuracyValue.Margin = new Padding(0);
            lbOverallAccuracyValue.Name = "lbOverallAccuracyValue";
            lbOverallAccuracyValue.Size = new Size(160, 55);
            lbOverallAccuracyValue.TabIndex = 1;
            lbOverallAccuracyValue.Text = "0%";
            lbOverallAccuracyValue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbOverallAccuracyTitle
            // 
            lbOverallAccuracyTitle.BackColor = Color.Transparent;
            lbOverallAccuracyTitle.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lbOverallAccuracyTitle.ForeColor = Color.FromArgb(175, 185, 200);
            lbOverallAccuracyTitle.Location = new Point(15, 15);
            lbOverallAccuracyTitle.Name = "lbOverallAccuracyTitle";
            lbOverallAccuracyTitle.Size = new Size(160, 30);
            lbOverallAccuracyTitle.TabIndex = 0;
            lbOverallAccuracyTitle.Text = "整體正確率";
            lbOverallAccuracyTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbLearningFunctionStatisticsTitle
            // 
            lbLearningFunctionStatisticsTitle.AutoSize = true;
            lbLearningFunctionStatisticsTitle.BackColor = Color.Transparent;
            lbLearningFunctionStatisticsTitle.Font = new Font("Microsoft JhengHei UI", 14F, FontStyle.Bold);
            lbLearningFunctionStatisticsTitle.ForeColor = Color.FromArgb(230, 235, 245);
            lbLearningFunctionStatisticsTitle.Location = new Point(20, 290);
            lbLearningFunctionStatisticsTitle.Margin = new Padding(0);
            lbLearningFunctionStatisticsTitle.Name = "lbLearningFunctionStatisticsTitle";
            lbLearningFunctionStatisticsTitle.Size = new Size(143, 24);
            lbLearningFunctionStatisticsTitle.TabIndex = 5;
            lbLearningFunctionStatisticsTitle.Text = "各學習功能統計";
            // 
            // pnlCoordinateExploreStatistics
            // 
            pnlCoordinateExploreStatistics.BackColor = Color.FromArgb(42, 55, 75);
            pnlCoordinateExploreStatistics.Controls.Add(lbCoordinateExploreAccuracy);
            pnlCoordinateExploreStatistics.Controls.Add(lbCoordinateExploreCorrect);
            pnlCoordinateExploreStatistics.Controls.Add(lbCoordinateExploreAttempts);
            pnlCoordinateExploreStatistics.Controls.Add(lbCoordinateExploreStatisticsTitle);
            pnlCoordinateExploreStatistics.Location = new Point(20, 330);
            pnlCoordinateExploreStatistics.Margin = new Padding(10);
            pnlCoordinateExploreStatistics.Name = "pnlCoordinateExploreStatistics";
            pnlCoordinateExploreStatistics.Padding = new Padding(15);
            pnlCoordinateExploreStatistics.Size = new Size(290, 170);
            pnlCoordinateExploreStatistics.TabIndex = 6;
            // 
            // lbCoordinateExploreAccuracy
            // 
            lbCoordinateExploreAccuracy.BackColor = Color.Transparent;
            lbCoordinateExploreAccuracy.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lbCoordinateExploreAccuracy.ForeColor = Color.FromArgb(140, 190, 255);
            lbCoordinateExploreAccuracy.Location = new Point(15, 125);
            lbCoordinateExploreAccuracy.Margin = new Padding(0);
            lbCoordinateExploreAccuracy.Name = "lbCoordinateExploreAccuracy";
            lbCoordinateExploreAccuracy.Size = new Size(160, 30);
            lbCoordinateExploreAccuracy.TabIndex = 3;
            lbCoordinateExploreAccuracy.Text = "正確率：0%";
            lbCoordinateExploreAccuracy.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbCoordinateExploreCorrect
            // 
            lbCoordinateExploreCorrect.BackColor = Color.Transparent;
            lbCoordinateExploreCorrect.Font = new Font("Microsoft JhengHei UI", 10F);
            lbCoordinateExploreCorrect.ForeColor = Color.FromArgb(175, 185, 200);
            lbCoordinateExploreCorrect.Location = new Point(15, 90);
            lbCoordinateExploreCorrect.Margin = new Padding(0);
            lbCoordinateExploreCorrect.Name = "lbCoordinateExploreCorrect";
            lbCoordinateExploreCorrect.Size = new Size(160, 30);
            lbCoordinateExploreCorrect.TabIndex = 2;
            lbCoordinateExploreCorrect.Text = "答對次數：0";
            lbCoordinateExploreCorrect.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbCoordinateExploreAttempts
            // 
            lbCoordinateExploreAttempts.BackColor = Color.Transparent;
            lbCoordinateExploreAttempts.Font = new Font("Microsoft JhengHei UI", 10F);
            lbCoordinateExploreAttempts.ForeColor = Color.FromArgb(175, 185, 200);
            lbCoordinateExploreAttempts.Location = new Point(15, 55);
            lbCoordinateExploreAttempts.Margin = new Padding(0);
            lbCoordinateExploreAttempts.Name = "lbCoordinateExploreAttempts";
            lbCoordinateExploreAttempts.Size = new Size(160, 30);
            lbCoordinateExploreAttempts.TabIndex = 1;
            lbCoordinateExploreAttempts.Text = "作答次數：0";
            lbCoordinateExploreAttempts.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbCoordinateExploreStatisticsTitle
            // 
            lbCoordinateExploreStatisticsTitle.BackColor = Color.Transparent;
            lbCoordinateExploreStatisticsTitle.Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Bold);
            lbCoordinateExploreStatisticsTitle.ForeColor = Color.FromArgb(230, 235, 245);
            lbCoordinateExploreStatisticsTitle.Location = new Point(15, 15);
            lbCoordinateExploreStatisticsTitle.Margin = new Padding(0);
            lbCoordinateExploreStatisticsTitle.Name = "lbCoordinateExploreStatisticsTitle";
            lbCoordinateExploreStatisticsTitle.Size = new Size(160, 30);
            lbCoordinateExploreStatisticsTitle.TabIndex = 0;
            lbCoordinateExploreStatisticsTitle.Text = "座標探索";
            lbCoordinateExploreStatisticsTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlCoordinateChallengeStatistics
            // 
            pnlCoordinateChallengeStatistics.BackColor = Color.FromArgb(42, 55, 75);
            pnlCoordinateChallengeStatistics.Controls.Add(lbCoordinateChallengeAccuracy);
            pnlCoordinateChallengeStatistics.Controls.Add(lbCoordinateChallengeCorrect);
            pnlCoordinateChallengeStatistics.Controls.Add(lbCoordinateChallengeAttempts);
            pnlCoordinateChallengeStatistics.Controls.Add(lbCoordinateChallengeStatisticsTitle);
            pnlCoordinateChallengeStatistics.Location = new Point(330, 330);
            pnlCoordinateChallengeStatistics.Margin = new Padding(10);
            pnlCoordinateChallengeStatistics.Name = "pnlCoordinateChallengeStatistics";
            pnlCoordinateChallengeStatistics.Padding = new Padding(15);
            pnlCoordinateChallengeStatistics.Size = new Size(290, 170);
            pnlCoordinateChallengeStatistics.TabIndex = 7;
            // 
            // lbCoordinateChallengeAccuracy
            // 
            lbCoordinateChallengeAccuracy.BackColor = Color.Transparent;
            lbCoordinateChallengeAccuracy.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lbCoordinateChallengeAccuracy.ForeColor = Color.FromArgb(140, 190, 255);
            lbCoordinateChallengeAccuracy.Location = new Point(15, 125);
            lbCoordinateChallengeAccuracy.Margin = new Padding(0);
            lbCoordinateChallengeAccuracy.Name = "lbCoordinateChallengeAccuracy";
            lbCoordinateChallengeAccuracy.Size = new Size(160, 30);
            lbCoordinateChallengeAccuracy.TabIndex = 3;
            lbCoordinateChallengeAccuracy.Text = "正確率：尚無資料";
            lbCoordinateChallengeAccuracy.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbCoordinateChallengeCorrect
            // 
            lbCoordinateChallengeCorrect.BackColor = Color.Transparent;
            lbCoordinateChallengeCorrect.Font = new Font("Microsoft JhengHei UI", 10F);
            lbCoordinateChallengeCorrect.ForeColor = Color.FromArgb(175, 185, 200);
            lbCoordinateChallengeCorrect.Location = new Point(15, 90);
            lbCoordinateChallengeCorrect.Margin = new Padding(0);
            lbCoordinateChallengeCorrect.Name = "lbCoordinateChallengeCorrect";
            lbCoordinateChallengeCorrect.Size = new Size(160, 30);
            lbCoordinateChallengeCorrect.TabIndex = 2;
            lbCoordinateChallengeCorrect.Text = "答對次數：尚無資料";
            lbCoordinateChallengeCorrect.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbCoordinateChallengeAttempts
            // 
            lbCoordinateChallengeAttempts.BackColor = Color.Transparent;
            lbCoordinateChallengeAttempts.Font = new Font("Microsoft JhengHei UI", 10F);
            lbCoordinateChallengeAttempts.ForeColor = Color.FromArgb(175, 185, 200);
            lbCoordinateChallengeAttempts.Location = new Point(15, 55);
            lbCoordinateChallengeAttempts.Margin = new Padding(0);
            lbCoordinateChallengeAttempts.Name = "lbCoordinateChallengeAttempts";
            lbCoordinateChallengeAttempts.Size = new Size(160, 30);
            lbCoordinateChallengeAttempts.TabIndex = 1;
            lbCoordinateChallengeAttempts.Text = "作答次數：尚無資料";
            lbCoordinateChallengeAttempts.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbCoordinateChallengeStatisticsTitle
            // 
            lbCoordinateChallengeStatisticsTitle.BackColor = Color.Transparent;
            lbCoordinateChallengeStatisticsTitle.Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Bold);
            lbCoordinateChallengeStatisticsTitle.ForeColor = Color.FromArgb(230, 235, 245);
            lbCoordinateChallengeStatisticsTitle.Location = new Point(15, 15);
            lbCoordinateChallengeStatisticsTitle.Margin = new Padding(0);
            lbCoordinateChallengeStatisticsTitle.Name = "lbCoordinateChallengeStatisticsTitle";
            lbCoordinateChallengeStatisticsTitle.Size = new Size(160, 30);
            lbCoordinateChallengeStatisticsTitle.TabIndex = 0;
            lbCoordinateChallengeStatisticsTitle.Text = "座標挑戰";
            lbCoordinateChallengeStatisticsTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // OverallAnalysisForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(37, 45, 62);
            ClientSize = new Size(660, 580);
            Controls.Add(pnlCoordinateChallengeStatistics);
            Controls.Add(pnlCoordinateExploreStatistics);
            Controls.Add(lbLearningFunctionStatisticsTitle);
            Controls.Add(pnlOverallAccuracy);
            Controls.Add(pnlTotalCorrect);
            Controls.Add(pnlTotalAttempts);
            Controls.Add(lbOverallAnalysisDescription);
            Controls.Add(lbOverallAnalysisTitle);
            FormBorderStyle = FormBorderStyle.None;
            Name = "OverallAnalysisForm";
            StartPosition = FormStartPosition.Manual;
            Text = "整體學習分析";
            pnlTotalAttempts.ResumeLayout(false);
            pnlTotalCorrect.ResumeLayout(false);
            pnlOverallAccuracy.ResumeLayout(false);
            pnlCoordinateExploreStatistics.ResumeLayout(false);
            pnlCoordinateChallengeStatistics.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbOverallAnalysisTitle;
        private Label lbOverallAnalysisDescription;
        private Panel pnlTotalAttempts;
        private Label lbTotalAttemptsTitle;
        private Label lbTotalAttemptsValue;
        private Panel pnlTotalCorrect;
        private Label lbTotalCorrectValue;
        private Label lbTotalCorrectTitle;
        private Panel pnlOverallAccuracy;
        private Label lbOverallAccuracyValue;
        private Label lbOverallAccuracyTitle;
        private Label lbLearningFunctionStatisticsTitle;
        private Panel pnlCoordinateExploreStatistics;
        private Label lbCoordinateExploreStatisticsTitle;
        private Label lbCoordinateExploreAttempts;
        private Label lbCoordinateExploreAccuracy;
        private Label lbCoordinateExploreCorrect;
        private Panel pnlCoordinateChallengeStatistics;
        private Label lbCoordinateChallengeAccuracy;
        private Label lbCoordinateChallengeCorrect;
        private Label lbCoordinateChallengeAttempts;
        private Label lbCoordinateChallengeStatisticsTitle;
    }
}