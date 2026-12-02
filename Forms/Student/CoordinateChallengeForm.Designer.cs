namespace MathLearningSystem.Forms.Student
{
    partial class CoordinateChallengeForm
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
            btnBack = new Button();
            pnlQuestion = new Panel();
            lbTargetCoordinate = new Label();
            lbQuestionDescription = new Label();
            lbQuestionTitle = new Label();
            lbCoordinateChallengePageTitle = new Label();
            lbCoordinateChallengePageDescription = new Label();
            pnlCoordinatePlane = new Panel();
            pnlChallengeInfo = new Panel();
            pnlChallengeStatistics = new Panel();
            lbChallengeAccuracy = new Label();
            lbChallengeCorrectCount = new Label();
            lbChallengeAttemptCount = new Label();
            lbChallengeStatisticsTitle = new Label();
            btnNextQuestion = new Button();
            pnlAnswerResult = new Panel();
            lbAnswerResultDescription = new Label();
            lbAnswerResultTitle = new Label();
            pnlQuestion.SuspendLayout();
            pnlChallengeInfo.SuspendLayout();
            pnlChallengeStatistics.SuspendLayout();
            pnlAnswerResult.SuspendLayout();
            SuspendLayout();
            // 
            // btnBack
            // 
            btnBack.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBack.BackColor = Color.FromArgb(42, 91, 145);
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatAppearance.MouseDownBackColor = Color.FromArgb(32, 73, 120);
            btnBack.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 112, 175);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            btnBack.ForeColor = Color.FromArgb(230, 235, 245);
            btnBack.Location = new Point(800, 50);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(210, 42);
            btnBack.TabIndex = 0;
            btnBack.Text = "← 返回學生學習中心";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // pnlQuestion
            // 
            pnlQuestion.BackColor = Color.FromArgb(42, 55, 75);
            pnlQuestion.Controls.Add(lbTargetCoordinate);
            pnlQuestion.Controls.Add(lbQuestionDescription);
            pnlQuestion.Controls.Add(lbQuestionTitle);
            pnlQuestion.Location = new Point(0, 0);
            pnlQuestion.Margin = new Padding(0);
            pnlQuestion.Name = "pnlQuestion";
            pnlQuestion.Padding = new Padding(15, 10, 15, 10);
            pnlQuestion.Size = new Size(280, 130);
            pnlQuestion.TabIndex = 1;
            // 
            // lbTargetCoordinate
            // 
            lbTargetCoordinate.AutoSize = true;
            lbTargetCoordinate.BackColor = Color.Transparent;
            lbTargetCoordinate.Font = new Font("Microsoft JhengHei UI", 16F, FontStyle.Bold);
            lbTargetCoordinate.ForeColor = Color.FromArgb(255, 210, 120);
            lbTargetCoordinate.Location = new Point(15, 85);
            lbTargetCoordinate.Name = "lbTargetCoordinate";
            lbTargetCoordinate.Size = new Size(160, 28);
            lbTargetCoordinate.TabIndex = 2;
            lbTargetCoordinate.Text = "A（尚未出題）";
            // 
            // lbQuestionDescription
            // 
            lbQuestionDescription.AutoSize = true;
            lbQuestionDescription.BackColor = Color.Transparent;
            lbQuestionDescription.Font = new Font("Microsoft JhengHei UI", 11F);
            lbQuestionDescription.ForeColor = Color.FromArgb(230, 235, 245);
            lbQuestionDescription.Location = new Point(15, 50);
            lbQuestionDescription.Margin = new Padding(0);
            lbQuestionDescription.Name = "lbQuestionDescription";
            lbQuestionDescription.Size = new Size(204, 19);
            lbQuestionDescription.TabIndex = 1;
            lbQuestionDescription.Text = "請在座標平面上標記指定的點";
            // 
            // lbQuestionTitle
            // 
            lbQuestionTitle.AutoSize = true;
            lbQuestionTitle.BackColor = Color.Transparent;
            lbQuestionTitle.Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Bold);
            lbQuestionTitle.ForeColor = Color.FromArgb(140, 190, 255);
            lbQuestionTitle.Location = new Point(15, 12);
            lbQuestionTitle.Margin = new Padding(0);
            lbQuestionTitle.Name = "lbQuestionTitle";
            lbQuestionTitle.Size = new Size(73, 20);
            lbQuestionTitle.TabIndex = 0;
            lbQuestionTitle.Text = "本題挑戰";
            // 
            // lbCoordinateChallengePageTitle
            // 
            lbCoordinateChallengePageTitle.AutoSize = true;
            lbCoordinateChallengePageTitle.BackColor = Color.Transparent;
            lbCoordinateChallengePageTitle.Font = new Font("Microsoft JhengHei UI", 22F, FontStyle.Bold);
            lbCoordinateChallengePageTitle.ForeColor = Color.FromArgb(230, 235, 245);
            lbCoordinateChallengePageTitle.Location = new Point(40, 50);
            lbCoordinateChallengePageTitle.Margin = new Padding(0);
            lbCoordinateChallengePageTitle.Name = "lbCoordinateChallengePageTitle";
            lbCoordinateChallengePageTitle.Size = new Size(137, 38);
            lbCoordinateChallengePageTitle.TabIndex = 2;
            lbCoordinateChallengePageTitle.Text = "座標挑戰";
            // 
            // lbCoordinateChallengePageDescription
            // 
            lbCoordinateChallengePageDescription.AutoSize = true;
            lbCoordinateChallengePageDescription.Font = new Font("Microsoft JhengHei UI", 11F);
            lbCoordinateChallengePageDescription.ForeColor = Color.FromArgb(160, 170, 190);
            lbCoordinateChallengePageDescription.Location = new Point(42, 105);
            lbCoordinateChallengePageDescription.Margin = new Padding(0);
            lbCoordinateChallengePageDescription.Name = "lbCoordinateChallengePageDescription";
            lbCoordinateChallengePageDescription.Size = new Size(384, 19);
            lbCoordinateChallengePageDescription.TabIndex = 3;
            lbCoordinateChallengePageDescription.Text = "根據題目提供的有序數對，在座標平面上標記正確的位置";
            // 
            // pnlCoordinatePlane
            // 
            pnlCoordinatePlane.BackColor = Color.FromArgb(245, 247, 250);
            pnlCoordinatePlane.BorderStyle = BorderStyle.FixedSingle;
            pnlCoordinatePlane.Cursor = Cursors.Cross;
            pnlCoordinatePlane.Location = new Point(40, 170);
            pnlCoordinatePlane.Margin = new Padding(0);
            pnlCoordinatePlane.Name = "pnlCoordinatePlane";
            pnlCoordinatePlane.Padding = new Padding(10);
            pnlCoordinatePlane.Size = new Size(650, 500);
            pnlCoordinatePlane.TabIndex = 4;
            pnlCoordinatePlane.Paint += pnlCoordinatePlane_Paint;
            pnlCoordinatePlane.MouseClick += pnlCoordinatePlane_MouseClick;
            // 
            // pnlChallengeInfo
            // 
            pnlChallengeInfo.Controls.Add(pnlChallengeStatistics);
            pnlChallengeInfo.Controls.Add(btnNextQuestion);
            pnlChallengeInfo.Controls.Add(pnlAnswerResult);
            pnlChallengeInfo.Controls.Add(pnlQuestion);
            pnlChallengeInfo.Location = new Point(720, 170);
            pnlChallengeInfo.Margin = new Padding(0);
            pnlChallengeInfo.Name = "pnlChallengeInfo";
            pnlChallengeInfo.Size = new Size(280, 500);
            pnlChallengeInfo.TabIndex = 5;
            // 
            // pnlChallengeStatistics
            // 
            pnlChallengeStatistics.BackColor = Color.FromArgb(42, 55, 75);
            pnlChallengeStatistics.Controls.Add(lbChallengeAccuracy);
            pnlChallengeStatistics.Controls.Add(lbChallengeCorrectCount);
            pnlChallengeStatistics.Controls.Add(lbChallengeAttemptCount);
            pnlChallengeStatistics.Controls.Add(lbChallengeStatisticsTitle);
            pnlChallengeStatistics.Location = new Point(0, 315);
            pnlChallengeStatistics.Margin = new Padding(0);
            pnlChallengeStatistics.Name = "pnlChallengeStatistics";
            pnlChallengeStatistics.Padding = new Padding(15, 10, 15, 10);
            pnlChallengeStatistics.Size = new Size(280, 150);
            pnlChallengeStatistics.TabIndex = 4;
            // 
            // lbChallengeAccuracy
            // 
            lbChallengeAccuracy.AutoSize = true;
            lbChallengeAccuracy.BackColor = Color.Transparent;
            lbChallengeAccuracy.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lbChallengeAccuracy.ForeColor = Color.FromArgb(140, 190, 255);
            lbChallengeAccuracy.Location = new Point(15, 110);
            lbChallengeAccuracy.Name = "lbChallengeAccuracy";
            lbChallengeAccuracy.Size = new Size(125, 18);
            lbChallengeAccuracy.TabIndex = 3;
            lbChallengeAccuracy.Text = "答題正確率：0.0%";
            // 
            // lbChallengeCorrectCount
            // 
            lbChallengeCorrectCount.AutoSize = true;
            lbChallengeCorrectCount.BackColor = Color.Transparent;
            lbChallengeCorrectCount.Font = new Font("Microsoft JhengHei UI", 10F);
            lbChallengeCorrectCount.ForeColor = Color.FromArgb(230, 235, 245);
            lbChallengeCorrectCount.Location = new Point(15, 80);
            lbChallengeCorrectCount.Name = "lbChallengeCorrectCount";
            lbChallengeCorrectCount.Size = new Size(86, 18);
            lbChallengeCorrectCount.TabIndex = 2;
            lbChallengeCorrectCount.Text = "答對次數：0";
            // 
            // lbChallengeAttemptCount
            // 
            lbChallengeAttemptCount.AutoSize = true;
            lbChallengeAttemptCount.BackColor = Color.Transparent;
            lbChallengeAttemptCount.Font = new Font("Microsoft JhengHei UI", 10F);
            lbChallengeAttemptCount.ForeColor = Color.FromArgb(230, 235, 245);
            lbChallengeAttemptCount.Location = new Point(15, 50);
            lbChallengeAttemptCount.Name = "lbChallengeAttemptCount";
            lbChallengeAttemptCount.Size = new Size(86, 18);
            lbChallengeAttemptCount.TabIndex = 1;
            lbChallengeAttemptCount.Text = "作答次數：0";
            // 
            // lbChallengeStatisticsTitle
            // 
            lbChallengeStatisticsTitle.AutoSize = true;
            lbChallengeStatisticsTitle.BackColor = Color.Transparent;
            lbChallengeStatisticsTitle.Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Bold);
            lbChallengeStatisticsTitle.ForeColor = Color.FromArgb(140, 190, 255);
            lbChallengeStatisticsTitle.Location = new Point(15, 12);
            lbChallengeStatisticsTitle.Name = "lbChallengeStatisticsTitle";
            lbChallengeStatisticsTitle.Size = new Size(105, 20);
            lbChallengeStatisticsTitle.TabIndex = 0;
            lbChallengeStatisticsTitle.Text = "本次挑戰統計";
            // 
            // btnNextQuestion
            // 
            btnNextQuestion.BackColor = Color.FromArgb(42, 91, 145);
            btnNextQuestion.Cursor = Cursors.Hand;
            btnNextQuestion.FlatAppearance.BorderSize = 0;
            btnNextQuestion.FlatAppearance.MouseDownBackColor = Color.FromArgb(32, 73, 120);
            btnNextQuestion.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 112, 175);
            btnNextQuestion.FlatStyle = FlatStyle.Flat;
            btnNextQuestion.Font = new Font("Microsoft JhengHei UI", 11F, FontStyle.Bold);
            btnNextQuestion.ForeColor = Color.FromArgb(230, 235, 245);
            btnNextQuestion.Location = new Point(0, 255);
            btnNextQuestion.Margin = new Padding(0);
            btnNextQuestion.Name = "btnNextQuestion";
            btnNextQuestion.Size = new Size(280, 45);
            btnNextQuestion.TabIndex = 3;
            btnNextQuestion.Text = "下一題";
            btnNextQuestion.UseVisualStyleBackColor = false;
            btnNextQuestion.Click += btnNextQuestion_Click;
            // 
            // pnlAnswerResult
            // 
            pnlAnswerResult.BackColor = Color.FromArgb(42, 55, 75);
            pnlAnswerResult.Controls.Add(lbAnswerResultDescription);
            pnlAnswerResult.Controls.Add(lbAnswerResultTitle);
            pnlAnswerResult.Location = new Point(0, 140);
            pnlAnswerResult.Margin = new Padding(0);
            pnlAnswerResult.Name = "pnlAnswerResult";
            pnlAnswerResult.Padding = new Padding(15, 10, 15, 10);
            pnlAnswerResult.Size = new Size(280, 100);
            pnlAnswerResult.TabIndex = 2;
            // 
            // lbAnswerResultDescription
            // 
            lbAnswerResultDescription.BackColor = Color.Transparent;
            lbAnswerResultDescription.Font = new Font("Microsoft JhengHei UI", 10F);
            lbAnswerResultDescription.ForeColor = Color.FromArgb(175, 185, 200);
            lbAnswerResultDescription.Location = new Point(15, 48);
            lbAnswerResultDescription.Name = "lbAnswerResultDescription";
            lbAnswerResultDescription.Size = new Size(250, 45);
            lbAnswerResultDescription.TabIndex = 1;
            lbAnswerResultDescription.Text = "等待作答⋯";
            // 
            // lbAnswerResultTitle
            // 
            lbAnswerResultTitle.AutoSize = true;
            lbAnswerResultTitle.BackColor = Color.Transparent;
            lbAnswerResultTitle.Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Bold);
            lbAnswerResultTitle.ForeColor = Color.FromArgb(140, 190, 255);
            lbAnswerResultTitle.Location = new Point(15, 12);
            lbAnswerResultTitle.Name = "lbAnswerResultTitle";
            lbAnswerResultTitle.Size = new Size(73, 20);
            lbAnswerResultTitle.TabIndex = 0;
            lbAnswerResultTitle.Text = "作答結果";
            // 
            // CoordinateChallengeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 34, 45);
            ClientSize = new Size(1060, 740);
            Controls.Add(pnlChallengeInfo);
            Controls.Add(pnlCoordinatePlane);
            Controls.Add(lbCoordinateChallengePageDescription);
            Controls.Add(lbCoordinateChallengePageTitle);
            Controls.Add(btnBack);
            FormBorderStyle = FormBorderStyle.None;
            Name = "CoordinateChallengeForm";
            StartPosition = FormStartPosition.Manual;
            Text = "座標挑戰";
            pnlQuestion.ResumeLayout(false);
            pnlQuestion.PerformLayout();
            pnlChallengeInfo.ResumeLayout(false);
            pnlChallengeStatistics.ResumeLayout(false);
            pnlChallengeStatistics.PerformLayout();
            pnlAnswerResult.ResumeLayout(false);
            pnlAnswerResult.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnBack;
        private Panel pnlQuestion;
        private Label lbQuestionTitle;
        private Label lbQuestionDescription;
        private Label lbCoordinateChallengePageTitle;
        private Label lbCoordinateChallengePageDescription;
        private Label lbTargetCoordinate;
        private Panel pnlCoordinatePlane;
        private Panel pnlChallengeInfo;
        private Panel pnlAnswerResult;
        private Label lbAnswerResultDescription;
        private Label lbAnswerResultTitle;
        private Button btnNextQuestion;
        private Panel pnlChallengeStatistics;
        private Label lbChallengeStatisticsTitle;
        private Label lbChallengeAccuracy;
        private Label lbChallengeCorrectCount;
        private Label lbChallengeAttemptCount;
    }
}