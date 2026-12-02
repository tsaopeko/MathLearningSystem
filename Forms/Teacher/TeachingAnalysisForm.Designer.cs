namespace MathLearningSystem.Forms.Teacher
{
    partial class TeachingAnalysisForm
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
            lbTeachingAnalysisTitle = new Label();
            pnlAnalysisMenu = new Panel();
            btnCoordinateChallengeAnalysis = new Button();
            btnCoordinateAnalysis = new Button();
            btnOverallAnalysis = new Button();
            lbAnalysisMenuTitle = new Label();
            pnlAnalysisContent = new Panel();
            btnBack = new Button();
            pnlAnalysisMenu.SuspendLayout();
            SuspendLayout();
            // 
            // lbTeachingAnalysisTitle
            // 
            lbTeachingAnalysisTitle.AutoSize = true;
            lbTeachingAnalysisTitle.BackColor = Color.Transparent;
            lbTeachingAnalysisTitle.Font = new Font("Microsoft JhengHei UI", 22F, FontStyle.Bold);
            lbTeachingAnalysisTitle.ForeColor = Color.FromArgb(230, 235, 245);
            lbTeachingAnalysisTitle.Location = new Point(40, 30);
            lbTeachingAnalysisTitle.Margin = new Padding(0);
            lbTeachingAnalysisTitle.Name = "lbTeachingAnalysisTitle";
            lbTeachingAnalysisTitle.Size = new Size(197, 38);
            lbTeachingAnalysisTitle.TabIndex = 0;
            lbTeachingAnalysisTitle.Text = "教學分析中心";
            // 
            // pnlAnalysisMenu
            // 
            pnlAnalysisMenu.BackColor = Color.FromArgb(24, 31, 45);
            pnlAnalysisMenu.Controls.Add(btnCoordinateChallengeAnalysis);
            pnlAnalysisMenu.Controls.Add(btnCoordinateAnalysis);
            pnlAnalysisMenu.Controls.Add(btnOverallAnalysis);
            pnlAnalysisMenu.Controls.Add(lbAnalysisMenuTitle);
            pnlAnalysisMenu.Location = new Point(40, 100);
            pnlAnalysisMenu.Margin = new Padding(0);
            pnlAnalysisMenu.Name = "pnlAnalysisMenu";
            pnlAnalysisMenu.Padding = new Padding(10);
            pnlAnalysisMenu.Size = new Size(240, 620);
            pnlAnalysisMenu.TabIndex = 1;
            // 
            // btnCoordinateChallengeAnalysis
            // 
            btnCoordinateChallengeAnalysis.BackColor = Color.FromArgb(24, 31, 45);
            btnCoordinateChallengeAnalysis.Cursor = Cursors.Hand;
            btnCoordinateChallengeAnalysis.FlatAppearance.BorderSize = 0;
            btnCoordinateChallengeAnalysis.FlatAppearance.MouseDownBackColor = Color.FromArgb(32, 73, 120);
            btnCoordinateChallengeAnalysis.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 112, 175);
            btnCoordinateChallengeAnalysis.FlatStyle = FlatStyle.Flat;
            btnCoordinateChallengeAnalysis.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            btnCoordinateChallengeAnalysis.ForeColor = Color.FromArgb(230, 235, 245);
            btnCoordinateChallengeAnalysis.Location = new Point(15, 195);
            btnCoordinateChallengeAnalysis.Margin = new Padding(0, 5, 0, 5);
            btnCoordinateChallengeAnalysis.Name = "btnCoordinateChallengeAnalysis";
            btnCoordinateChallengeAnalysis.Padding = new Padding(15, 0, 0, 0);
            btnCoordinateChallengeAnalysis.Size = new Size(210, 50);
            btnCoordinateChallengeAnalysis.TabIndex = 3;
            btnCoordinateChallengeAnalysis.Text = "座標挑戰分析";
            btnCoordinateChallengeAnalysis.UseVisualStyleBackColor = false;
            btnCoordinateChallengeAnalysis.Click += btnCoordinateChallengeAnalysis_Click;
            // 
            // btnCoordinateAnalysis
            // 
            btnCoordinateAnalysis.BackColor = Color.FromArgb(24, 31, 45);
            btnCoordinateAnalysis.Cursor = Cursors.Hand;
            btnCoordinateAnalysis.FlatAppearance.BorderSize = 0;
            btnCoordinateAnalysis.FlatAppearance.MouseDownBackColor = Color.FromArgb(32, 73, 120);
            btnCoordinateAnalysis.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 112, 175);
            btnCoordinateAnalysis.FlatStyle = FlatStyle.Flat;
            btnCoordinateAnalysis.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            btnCoordinateAnalysis.ForeColor = Color.FromArgb(230, 235, 245);
            btnCoordinateAnalysis.Location = new Point(15, 135);
            btnCoordinateAnalysis.Margin = new Padding(0, 5, 0, 5);
            btnCoordinateAnalysis.Name = "btnCoordinateAnalysis";
            btnCoordinateAnalysis.Padding = new Padding(15, 0, 0, 0);
            btnCoordinateAnalysis.Size = new Size(210, 50);
            btnCoordinateAnalysis.TabIndex = 2;
            btnCoordinateAnalysis.Text = "座標探索分析";
            btnCoordinateAnalysis.UseVisualStyleBackColor = false;
            btnCoordinateAnalysis.Click += btnCoordinateAnalysis_Click;
            // 
            // btnOverallAnalysis
            // 
            btnOverallAnalysis.BackColor = Color.FromArgb(42, 91, 145);
            btnOverallAnalysis.Cursor = Cursors.Hand;
            btnOverallAnalysis.FlatAppearance.BorderSize = 0;
            btnOverallAnalysis.FlatAppearance.MouseDownBackColor = Color.FromArgb(32, 73, 120);
            btnOverallAnalysis.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 112, 175);
            btnOverallAnalysis.FlatStyle = FlatStyle.Flat;
            btnOverallAnalysis.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            btnOverallAnalysis.ForeColor = Color.FromArgb(230, 235, 245);
            btnOverallAnalysis.Location = new Point(15, 75);
            btnOverallAnalysis.Margin = new Padding(0, 5, 0, 5);
            btnOverallAnalysis.Name = "btnOverallAnalysis";
            btnOverallAnalysis.Padding = new Padding(15, 0, 0, 0);
            btnOverallAnalysis.Size = new Size(210, 50);
            btnOverallAnalysis.TabIndex = 1;
            btnOverallAnalysis.Text = "整體學習分析";
            btnOverallAnalysis.UseVisualStyleBackColor = false;
            btnOverallAnalysis.Click += btnOverallAnalysis_Click;
            // 
            // lbAnalysisMenuTitle
            // 
            lbAnalysisMenuTitle.BackColor = Color.Transparent;
            lbAnalysisMenuTitle.Font = new Font("Microsoft JhengHei UI", 13F, FontStyle.Bold);
            lbAnalysisMenuTitle.ForeColor = Color.FromArgb(230, 235, 245);
            lbAnalysisMenuTitle.Location = new Point(15, 15);
            lbAnalysisMenuTitle.Margin = new Padding(0);
            lbAnalysisMenuTitle.Name = "lbAnalysisMenuTitle";
            lbAnalysisMenuTitle.Size = new Size(200, 40);
            lbAnalysisMenuTitle.TabIndex = 0;
            lbAnalysisMenuTitle.Text = "分析項目";
            lbAnalysisMenuTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlAnalysisContent
            // 
            pnlAnalysisContent.BackColor = Color.FromArgb(37, 45, 62);
            pnlAnalysisContent.Location = new Point(300, 100);
            pnlAnalysisContent.Margin = new Padding(0);
            pnlAnalysisContent.Name = "pnlAnalysisContent";
            pnlAnalysisContent.Padding = new Padding(10);
            pnlAnalysisContent.Size = new Size(700, 620);
            pnlAnalysisContent.TabIndex = 2;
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
            btnBack.Location = new Point(800, 30);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(210, 42);
            btnBack.TabIndex = 3;
            btnBack.Text = "← 返回教師管理中心";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // TeachingAnalysisForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 34, 45);
            ClientSize = new Size(1060, 740);
            Controls.Add(btnBack);
            Controls.Add(pnlAnalysisContent);
            Controls.Add(pnlAnalysisMenu);
            Controls.Add(lbTeachingAnalysisTitle);
            FormBorderStyle = FormBorderStyle.None;
            Name = "TeachingAnalysisForm";
            StartPosition = FormStartPosition.Manual;
            Text = "教學分析中心";
            pnlAnalysisMenu.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbTeachingAnalysisTitle;
        private Panel pnlAnalysisMenu;
        private Panel pnlAnalysisContent;
        private Label lbAnalysisMenuTitle;
        private Button btnOverallAnalysis;
        private Button btnCoordinateChallengeAnalysis;
        private Button btnCoordinateAnalysis;
        private Button btnBack;
    }
}