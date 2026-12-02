namespace MathLearningSystem.Forms.Student
{
    partial class StudentHomeForm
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
            lbStudentTitle = new Label();
            lbStudentDescription = new Label();
            pnlCoordinateExplore = new Panel();
            lbCoordinateExploreDescription = new Label();
            lbCoordinateExploreTitle = new Label();
            pnlCoordinateChallenge = new Panel();
            lbCoordinateChallengeDescription = new Label();
            lbCoordinateChallengeTitle = new Label();
            pnlFunctionExplore = new Panel();
            lbFunctionExploreDescription = new Label();
            lbFunctionExploreTitle = new Label();
            pnlCoordinateExplore.SuspendLayout();
            pnlCoordinateChallenge.SuspendLayout();
            pnlFunctionExplore.SuspendLayout();
            SuspendLayout();
            // 
            // lbStudentTitle
            // 
            lbStudentTitle.AutoSize = true;
            lbStudentTitle.BackColor = Color.Transparent;
            lbStudentTitle.Font = new Font("Microsoft JhengHei UI", 22F, FontStyle.Bold);
            lbStudentTitle.ForeColor = Color.FromArgb(230, 235, 245);
            lbStudentTitle.Location = new Point(40, 50);
            lbStudentTitle.Name = "lbStudentTitle";
            lbStudentTitle.Size = new Size(197, 38);
            lbStudentTitle.TabIndex = 0;
            lbStudentTitle.Text = "學生學習中心";
            // 
            // lbStudentDescription
            // 
            lbStudentDescription.AutoSize = true;
            lbStudentDescription.BackColor = Color.Transparent;
            lbStudentDescription.Font = new Font("Microsoft JhengHei UI", 11F);
            lbStudentDescription.ForeColor = Color.FromArgb(160, 170, 190);
            lbStudentDescription.Location = new Point(42, 105);
            lbStudentDescription.Name = "lbStudentDescription";
            lbStudentDescription.Size = new Size(369, 19);
            lbStudentDescription.TabIndex = 1;
            lbStudentDescription.Text = "透過互動操作，探索數學概念並挑戰自己的思考能力。";
            // 
            // pnlCoordinateExplore
            // 
            pnlCoordinateExplore.BackColor = Color.FromArgb(42, 55, 75);
            pnlCoordinateExplore.Controls.Add(lbCoordinateExploreDescription);
            pnlCoordinateExplore.Controls.Add(lbCoordinateExploreTitle);
            pnlCoordinateExplore.Cursor = Cursors.Hand;
            pnlCoordinateExplore.Location = new Point(40, 200);
            pnlCoordinateExplore.Margin = new Padding(10);
            pnlCoordinateExplore.Name = "pnlCoordinateExplore";
            pnlCoordinateExplore.Padding = new Padding(15);
            pnlCoordinateExplore.Size = new Size(280, 200);
            pnlCoordinateExplore.TabIndex = 2;
            pnlCoordinateExplore.Click += pnlCoordinateExplore_Click;
            pnlCoordinateExplore.MouseEnter += pnlCoordinateExplore_MouseEnter;
            pnlCoordinateExplore.MouseLeave += pnlCoordinateExplore_MouseLeave;
            // 
            // lbCoordinateExploreDescription
            // 
            lbCoordinateExploreDescription.BackColor = Color.Transparent;
            lbCoordinateExploreDescription.Font = new Font("Microsoft JhengHei UI", 10F);
            lbCoordinateExploreDescription.ForeColor = Color.FromArgb(175, 185, 200);
            lbCoordinateExploreDescription.Location = new Point(15, 65);
            lbCoordinateExploreDescription.Name = "lbCoordinateExploreDescription";
            lbCoordinateExploreDescription.Size = new Size(250, 65);
            lbCoordinateExploreDescription.TabIndex = 1;
            lbCoordinateExploreDescription.Text = "認識平面直角坐標、四個象限與正負方向。";
            lbCoordinateExploreDescription.Click += pnlCoordinateExplore_Click;
            // 
            // lbCoordinateExploreTitle
            // 
            lbCoordinateExploreTitle.BackColor = Color.Transparent;
            lbCoordinateExploreTitle.Font = new Font("Microsoft JhengHei UI", 14F, FontStyle.Bold);
            lbCoordinateExploreTitle.ForeColor = Color.FromArgb(230, 235, 245);
            lbCoordinateExploreTitle.Location = new Point(15, 20);
            lbCoordinateExploreTitle.Name = "lbCoordinateExploreTitle";
            lbCoordinateExploreTitle.Size = new Size(250, 35);
            lbCoordinateExploreTitle.TabIndex = 0;
            lbCoordinateExploreTitle.Text = "座標探索";
            lbCoordinateExploreTitle.TextAlign = ContentAlignment.MiddleLeft;
            lbCoordinateExploreTitle.Click += pnlCoordinateExplore_Click;
            // 
            // pnlCoordinateChallenge
            // 
            pnlCoordinateChallenge.BackColor = Color.FromArgb(42, 55, 75);
            pnlCoordinateChallenge.Controls.Add(lbCoordinateChallengeDescription);
            pnlCoordinateChallenge.Controls.Add(lbCoordinateChallengeTitle);
            pnlCoordinateChallenge.Cursor = Cursors.Hand;
            pnlCoordinateChallenge.Location = new Point(350, 200);
            pnlCoordinateChallenge.Margin = new Padding(10);
            pnlCoordinateChallenge.Name = "pnlCoordinateChallenge";
            pnlCoordinateChallenge.Padding = new Padding(15);
            pnlCoordinateChallenge.Size = new Size(280, 200);
            pnlCoordinateChallenge.TabIndex = 3;
            pnlCoordinateChallenge.Click += pnlCoordinateChallenge_Click;
            pnlCoordinateChallenge.MouseEnter += pnlCoordinateChallenge_MouseEnter;
            pnlCoordinateChallenge.MouseLeave += pnlCoordinateChallenge_MouseLeave;
            // 
            // lbCoordinateChallengeDescription
            // 
            lbCoordinateChallengeDescription.BackColor = Color.Transparent;
            lbCoordinateChallengeDescription.Font = new Font("Microsoft JhengHei UI", 10F);
            lbCoordinateChallengeDescription.ForeColor = Color.FromArgb(175, 185, 200);
            lbCoordinateChallengeDescription.Location = new Point(15, 65);
            lbCoordinateChallengeDescription.Name = "lbCoordinateChallengeDescription";
            lbCoordinateChallengeDescription.Size = new Size(250, 65);
            lbCoordinateChallengeDescription.TabIndex = 1;
            lbCoordinateChallengeDescription.Text = "透過互動題目練習有序數對與點的位置。";
            lbCoordinateChallengeDescription.Click += pnlCoordinateChallenge_Click;
            // 
            // lbCoordinateChallengeTitle
            // 
            lbCoordinateChallengeTitle.BackColor = Color.Transparent;
            lbCoordinateChallengeTitle.Font = new Font("Microsoft JhengHei UI", 14F, FontStyle.Bold);
            lbCoordinateChallengeTitle.ForeColor = Color.FromArgb(230, 235, 245);
            lbCoordinateChallengeTitle.Location = new Point(15, 20);
            lbCoordinateChallengeTitle.Name = "lbCoordinateChallengeTitle";
            lbCoordinateChallengeTitle.Size = new Size(250, 35);
            lbCoordinateChallengeTitle.TabIndex = 0;
            lbCoordinateChallengeTitle.Text = "座標挑戰";
            lbCoordinateChallengeTitle.TextAlign = ContentAlignment.MiddleLeft;
            lbCoordinateChallengeTitle.Click += pnlCoordinateChallenge_Click;
            // 
            // pnlFunctionExplore
            // 
            pnlFunctionExplore.BackColor = Color.FromArgb(42, 55, 75);
            pnlFunctionExplore.Controls.Add(lbFunctionExploreDescription);
            pnlFunctionExplore.Controls.Add(lbFunctionExploreTitle);
            pnlFunctionExplore.Cursor = Cursors.Hand;
            pnlFunctionExplore.Location = new Point(660, 200);
            pnlFunctionExplore.Margin = new Padding(10);
            pnlFunctionExplore.Name = "pnlFunctionExplore";
            pnlFunctionExplore.Padding = new Padding(15);
            pnlFunctionExplore.Size = new Size(280, 200);
            pnlFunctionExplore.TabIndex = 4;
            pnlFunctionExplore.Click += pnlFunctionExplore_Click;
            pnlFunctionExplore.MouseEnter += pnlFunctionExplore_MouseEnter;
            pnlFunctionExplore.MouseLeave += pnlFunctionExplore_MouseLeave;
            // 
            // lbFunctionExploreDescription
            // 
            lbFunctionExploreDescription.BackColor = Color.Transparent;
            lbFunctionExploreDescription.Font = new Font("Microsoft JhengHei UI", 10F);
            lbFunctionExploreDescription.ForeColor = Color.FromArgb(175, 185, 200);
            lbFunctionExploreDescription.Location = new Point(15, 65);
            lbFunctionExploreDescription.Name = "lbFunctionExploreDescription";
            lbFunctionExploreDescription.Size = new Size(250, 65);
            lbFunctionExploreDescription.TabIndex = 1;
            lbFunctionExploreDescription.Text = "從生活情境理解變數關係與線性函數。";
            lbFunctionExploreDescription.Click += pnlFunctionExplore_Click;
            // 
            // lbFunctionExploreTitle
            // 
            lbFunctionExploreTitle.BackColor = Color.Transparent;
            lbFunctionExploreTitle.Font = new Font("Microsoft JhengHei UI", 14F, FontStyle.Bold);
            lbFunctionExploreTitle.ForeColor = Color.FromArgb(230, 235, 245);
            lbFunctionExploreTitle.Location = new Point(15, 20);
            lbFunctionExploreTitle.Name = "lbFunctionExploreTitle";
            lbFunctionExploreTitle.Size = new Size(250, 35);
            lbFunctionExploreTitle.TabIndex = 0;
            lbFunctionExploreTitle.Text = "函數探索";
            lbFunctionExploreTitle.TextAlign = ContentAlignment.MiddleLeft;
            lbFunctionExploreTitle.Click += pnlFunctionExplore_Click;
            // 
            // StudentHomeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 34, 45);
            ClientSize = new Size(1060, 740);
            Controls.Add(pnlFunctionExplore);
            Controls.Add(pnlCoordinateChallenge);
            Controls.Add(pnlCoordinateExplore);
            Controls.Add(lbStudentDescription);
            Controls.Add(lbStudentTitle);
            FormBorderStyle = FormBorderStyle.None;
            Name = "StudentHomeForm";
            StartPosition = FormStartPosition.Manual;
            Text = "學生學習首頁";
            pnlCoordinateExplore.ResumeLayout(false);
            pnlCoordinateChallenge.ResumeLayout(false);
            pnlFunctionExplore.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbStudentTitle;
        private Label lbStudentDescription;
        private Panel pnlCoordinateExplore;
        private Panel pnlCoordinateChallenge;
        private Panel pnlFunctionExplore;
        private Label lbCoordinateExploreDescription;
        private Label lbCoordinateExploreTitle;
        private Label lbCoordinateChallengeDescription;
        private Label lbCoordinateChallengeTitle;
        private Label lbFunctionExploreDescription;
        private Label lbFunctionExploreTitle;
    }
}