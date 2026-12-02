namespace MathLearningSystem.Forms.Student
{
    partial class CoordinateExploreForm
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
            lbCoordinateExplorePageTitle = new Label();
            lbCoordinateExplorePageDescription = new Label();
            pnlCoordinatePlane = new Panel();
            btnBack = new Button();
            lbSelectedCoordinate = new Label();
            lbSelectedQuadrant = new Label();
            lbCoordinateInputTitle = new Label();
            txtCoordinateX = new TextBox();
            lbInputX = new Label();
            lbInputY = new Label();
            txtCoordinateY = new TextBox();
            btnPlotCoordinate = new Button();
            btnClearCoordinate = new Button();
            lbHorizontalMovement = new Label();
            lbVerticalMovement = new Label();
            pnlCoordinateQuestion = new Panel();
            lbQuestionStatistics = new Label();
            lbQuestionFeedback = new Label();
            btnNewCoordinateQuestion = new Button();
            lbCoordinateQuestion = new Label();
            pnlCoordinateQuestion.SuspendLayout();
            SuspendLayout();
            // 
            // lbCoordinateExplorePageTitle
            // 
            lbCoordinateExplorePageTitle.AutoSize = true;
            lbCoordinateExplorePageTitle.BackColor = Color.Transparent;
            lbCoordinateExplorePageTitle.Font = new Font("Microsoft JhengHei UI", 22F, FontStyle.Bold);
            lbCoordinateExplorePageTitle.ForeColor = Color.FromArgb(230, 235, 245);
            lbCoordinateExplorePageTitle.Location = new Point(40, 50);
            lbCoordinateExplorePageTitle.Name = "lbCoordinateExplorePageTitle";
            lbCoordinateExplorePageTitle.Size = new Size(257, 38);
            lbCoordinateExplorePageTitle.TabIndex = 0;
            lbCoordinateExplorePageTitle.Text = "平面直角坐標探索";
            // 
            // lbCoordinateExplorePageDescription
            // 
            lbCoordinateExplorePageDescription.AutoSize = true;
            lbCoordinateExplorePageDescription.BackColor = Color.Transparent;
            lbCoordinateExplorePageDescription.Font = new Font("Microsoft JhengHei UI", 11F);
            lbCoordinateExplorePageDescription.ForeColor = Color.FromArgb(160, 170, 190);
            lbCoordinateExplorePageDescription.Location = new Point(42, 105);
            lbCoordinateExplorePageDescription.Name = "lbCoordinateExplorePageDescription";
            lbCoordinateExplorePageDescription.Size = new Size(369, 19);
            lbCoordinateExplorePageDescription.TabIndex = 1;
            lbCoordinateExplorePageDescription.Text = "從水平與垂直方向開始，認識平面上的位置表示方式。";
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
            pnlCoordinatePlane.TabIndex = 2;
            pnlCoordinatePlane.Paint += pnlCoordinatePlane_Paint;
            pnlCoordinatePlane.MouseClick += pnlCoordinatePlane_MouseClick;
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
            btnBack.Margin = new Padding(0);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(210, 42);
            btnBack.TabIndex = 3;
            btnBack.Text = "← 返回學生學習中心";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // lbSelectedCoordinate
            // 
            lbSelectedCoordinate.BackColor = Color.Transparent;
            lbSelectedCoordinate.Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Bold);
            lbSelectedCoordinate.ForeColor = Color.FromArgb(230, 235, 245);
            lbSelectedCoordinate.Location = new Point(730, 180);
            lbSelectedCoordinate.Margin = new Padding(0);
            lbSelectedCoordinate.Name = "lbSelectedCoordinate";
            lbSelectedCoordinate.Size = new Size(280, 40);
            lbSelectedCoordinate.TabIndex = 4;
            lbSelectedCoordinate.Text = "目前選取座標：(尚未選取)";
            lbSelectedCoordinate.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbSelectedQuadrant
            // 
            lbSelectedQuadrant.BackColor = Color.Transparent;
            lbSelectedQuadrant.Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Bold);
            lbSelectedQuadrant.ForeColor = Color.FromArgb(230, 235, 245);
            lbSelectedQuadrant.Location = new Point(730, 230);
            lbSelectedQuadrant.Margin = new Padding(0);
            lbSelectedQuadrant.Name = "lbSelectedQuadrant";
            lbSelectedQuadrant.Size = new Size(280, 40);
            lbSelectedQuadrant.TabIndex = 5;
            lbSelectedQuadrant.Text = "所在位置：尚未選取";
            lbSelectedQuadrant.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbCoordinateInputTitle
            // 
            lbCoordinateInputTitle.BackColor = Color.Transparent;
            lbCoordinateInputTitle.Font = new Font("Microsoft JhengHei UI", 14F, FontStyle.Bold);
            lbCoordinateInputTitle.ForeColor = Color.FromArgb(230, 235, 245);
            lbCoordinateInputTitle.Location = new Point(730, 360);
            lbCoordinateInputTitle.Margin = new Padding(0);
            lbCoordinateInputTitle.Name = "lbCoordinateInputTitle";
            lbCoordinateInputTitle.Size = new Size(280, 35);
            lbCoordinateInputTitle.TabIndex = 6;
            lbCoordinateInputTitle.Text = "指定座標位置";
            lbCoordinateInputTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtCoordinateX
            // 
            txtCoordinateX.BorderStyle = BorderStyle.FixedSingle;
            txtCoordinateX.Font = new Font("Microsoft JhengHei UI", 11F);
            txtCoordinateX.Location = new Point(770, 410);
            txtCoordinateX.Name = "txtCoordinateX";
            txtCoordinateX.Size = new Size(80, 26);
            txtCoordinateX.TabIndex = 7;
            // 
            // lbInputX
            // 
            lbInputX.AutoSize = true;
            lbInputX.BackColor = Color.Transparent;
            lbInputX.Font = new Font("Microsoft JhengHei UI", 11F, FontStyle.Bold);
            lbInputX.ForeColor = Color.FromArgb(230, 235, 245);
            lbInputX.Location = new Point(730, 415);
            lbInputX.Name = "lbInputX";
            lbInputX.Size = new Size(34, 19);
            lbInputX.TabIndex = 8;
            lbInputX.Text = "X：";
            // 
            // lbInputY
            // 
            lbInputY.AutoSize = true;
            lbInputY.BackColor = Color.Transparent;
            lbInputY.Font = new Font("Microsoft JhengHei UI", 11F, FontStyle.Bold);
            lbInputY.ForeColor = Color.FromArgb(230, 235, 245);
            lbInputY.Location = new Point(865, 415);
            lbInputY.Name = "lbInputY";
            lbInputY.Size = new Size(33, 19);
            lbInputY.TabIndex = 9;
            lbInputY.Text = "Y：";
            // 
            // txtCoordinateY
            // 
            txtCoordinateY.BorderStyle = BorderStyle.FixedSingle;
            txtCoordinateY.Font = new Font("Microsoft JhengHei UI", 11F);
            txtCoordinateY.Location = new Point(905, 410);
            txtCoordinateY.Name = "txtCoordinateY";
            txtCoordinateY.Size = new Size(80, 26);
            txtCoordinateY.TabIndex = 10;
            // 
            // btnPlotCoordinate
            // 
            btnPlotCoordinate.BackColor = Color.FromArgb(42, 91, 145);
            btnPlotCoordinate.Cursor = Cursors.Hand;
            btnPlotCoordinate.FlatAppearance.BorderSize = 0;
            btnPlotCoordinate.FlatAppearance.MouseDownBackColor = Color.FromArgb(32, 73, 120);
            btnPlotCoordinate.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 112, 175);
            btnPlotCoordinate.FlatStyle = FlatStyle.Flat;
            btnPlotCoordinate.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            btnPlotCoordinate.ForeColor = Color.FromArgb(230, 235, 245);
            btnPlotCoordinate.Location = new Point(730, 460);
            btnPlotCoordinate.Name = "btnPlotCoordinate";
            btnPlotCoordinate.Size = new Size(180, 42);
            btnPlotCoordinate.TabIndex = 11;
            btnPlotCoordinate.Text = "顯示座標點";
            btnPlotCoordinate.UseVisualStyleBackColor = false;
            btnPlotCoordinate.Click += btnPlotCoordinate_Click;
            // 
            // btnClearCoordinate
            // 
            btnClearCoordinate.BackColor = Color.FromArgb(70, 80, 95);
            btnClearCoordinate.FlatAppearance.BorderSize = 0;
            btnClearCoordinate.FlatAppearance.MouseDownBackColor = Color.FromArgb(55, 65, 80);
            btnClearCoordinate.FlatAppearance.MouseOverBackColor = Color.FromArgb(90, 100, 115);
            btnClearCoordinate.FlatStyle = FlatStyle.Flat;
            btnClearCoordinate.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            btnClearCoordinate.ForeColor = Color.FromArgb(230, 235, 245);
            btnClearCoordinate.Location = new Point(915, 460);
            btnClearCoordinate.Margin = new Padding(0);
            btnClearCoordinate.Name = "btnClearCoordinate";
            btnClearCoordinate.Size = new Size(130, 42);
            btnClearCoordinate.TabIndex = 12;
            btnClearCoordinate.Text = "清除座標點";
            btnClearCoordinate.UseVisualStyleBackColor = false;
            btnClearCoordinate.Click += btnClearCoordinate_Click;
            // 
            // lbHorizontalMovement
            // 
            lbHorizontalMovement.BackColor = Color.Transparent;
            lbHorizontalMovement.Font = new Font("Microsoft JhengHei UI", 10F);
            lbHorizontalMovement.ForeColor = Color.FromArgb(175, 185, 200);
            lbHorizontalMovement.Location = new Point(730, 270);
            lbHorizontalMovement.Name = "lbHorizontalMovement";
            lbHorizontalMovement.Size = new Size(280, 35);
            lbHorizontalMovement.TabIndex = 13;
            lbHorizontalMovement.Text = "水平移動：尚未選取";
            lbHorizontalMovement.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbVerticalMovement
            // 
            lbVerticalMovement.BackColor = Color.Transparent;
            lbVerticalMovement.Font = new Font("Microsoft JhengHei UI", 10F);
            lbVerticalMovement.ForeColor = Color.FromArgb(175, 185, 200);
            lbVerticalMovement.Location = new Point(730, 310);
            lbVerticalMovement.Name = "lbVerticalMovement";
            lbVerticalMovement.Size = new Size(280, 35);
            lbVerticalMovement.TabIndex = 14;
            lbVerticalMovement.Text = "垂直移動：尚未選取";
            lbVerticalMovement.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlCoordinateQuestion
            // 
            pnlCoordinateQuestion.BackColor = Color.FromArgb(42, 55, 75);
            pnlCoordinateQuestion.Controls.Add(lbQuestionStatistics);
            pnlCoordinateQuestion.Controls.Add(lbQuestionFeedback);
            pnlCoordinateQuestion.Controls.Add(btnNewCoordinateQuestion);
            pnlCoordinateQuestion.Controls.Add(lbCoordinateQuestion);
            pnlCoordinateQuestion.Location = new Point(730, 520);
            pnlCoordinateQuestion.Margin = new Padding(0);
            pnlCoordinateQuestion.Name = "pnlCoordinateQuestion";
            pnlCoordinateQuestion.Size = new Size(300, 200);
            pnlCoordinateQuestion.TabIndex = 15;
            // 
            // lbQuestionStatistics
            // 
            lbQuestionStatistics.BackColor = Color.Transparent;
            lbQuestionStatistics.Font = new Font("Microsoft JhengHei UI", 9F, FontStyle.Bold);
            lbQuestionStatistics.ForeColor = Color.FromArgb(230, 235, 245);
            lbQuestionStatistics.Location = new Point(15, 140);
            lbQuestionStatistics.Margin = new Padding(0);
            lbQuestionStatistics.Name = "lbQuestionStatistics";
            lbQuestionStatistics.Size = new Size(250, 50);
            lbQuestionStatistics.TabIndex = 3;
            lbQuestionStatistics.Text = "作答次數：0 答對次數：0 答題正確率 : 0";
            // 
            // lbQuestionFeedback
            // 
            lbQuestionFeedback.BackColor = Color.Transparent;
            lbQuestionFeedback.ForeColor = Color.FromArgb(175, 185, 200);
            lbQuestionFeedback.Location = new Point(15, 50);
            lbQuestionFeedback.Margin = new Padding(0);
            lbQuestionFeedback.Name = "lbQuestionFeedback";
            lbQuestionFeedback.Size = new Size(250, 30);
            lbQuestionFeedback.TabIndex = 2;
            lbQuestionFeedback.Text = "請點擊開始練習";
            lbQuestionFeedback.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnNewCoordinateQuestion
            // 
            btnNewCoordinateQuestion.BackColor = Color.FromArgb(42, 91, 145);
            btnNewCoordinateQuestion.FlatAppearance.BorderSize = 0;
            btnNewCoordinateQuestion.FlatStyle = FlatStyle.Flat;
            btnNewCoordinateQuestion.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            btnNewCoordinateQuestion.ForeColor = Color.FromArgb(230, 235, 245);
            btnNewCoordinateQuestion.Location = new Point(15, 95);
            btnNewCoordinateQuestion.Name = "btnNewCoordinateQuestion";
            btnNewCoordinateQuestion.Size = new Size(120, 40);
            btnNewCoordinateQuestion.TabIndex = 1;
            btnNewCoordinateQuestion.Text = "開始練習";
            btnNewCoordinateQuestion.UseVisualStyleBackColor = false;
            btnNewCoordinateQuestion.Click += btnNewCoordinateQuestion_Click;
            // 
            // lbCoordinateQuestion
            // 
            lbCoordinateQuestion.BackColor = Color.Transparent;
            lbCoordinateQuestion.Font = new Font("Microsoft JhengHei UI", 11F, FontStyle.Bold);
            lbCoordinateQuestion.ForeColor = Color.FromArgb(230, 235, 245);
            lbCoordinateQuestion.Location = new Point(15, 5);
            lbCoordinateQuestion.Name = "lbCoordinateQuestion";
            lbCoordinateQuestion.Size = new Size(250, 45);
            lbCoordinateQuestion.TabIndex = 0;
            lbCoordinateQuestion.Text = "請找出第一象限中的座標點";
            lbCoordinateQuestion.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // CoordinateExploreForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 34, 45);
            ClientSize = new Size(1060, 740);
            Controls.Add(pnlCoordinateQuestion);
            Controls.Add(lbVerticalMovement);
            Controls.Add(lbHorizontalMovement);
            Controls.Add(btnClearCoordinate);
            Controls.Add(btnPlotCoordinate);
            Controls.Add(txtCoordinateY);
            Controls.Add(lbInputY);
            Controls.Add(lbInputX);
            Controls.Add(txtCoordinateX);
            Controls.Add(lbCoordinateInputTitle);
            Controls.Add(lbSelectedQuadrant);
            Controls.Add(lbSelectedCoordinate);
            Controls.Add(btnBack);
            Controls.Add(pnlCoordinatePlane);
            Controls.Add(lbCoordinateExplorePageDescription);
            Controls.Add(lbCoordinateExplorePageTitle);
            Cursor = Cursors.Hand;
            FormBorderStyle = FormBorderStyle.None;
            Name = "CoordinateExploreForm";
            StartPosition = FormStartPosition.Manual;
            Text = "座標探索";
            pnlCoordinateQuestion.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbCoordinateExplorePageTitle;
        private Label lbCoordinateExplorePageDescription;
        private Panel pnlCoordinatePlane;
        private Button btnBack;
        private Label lbSelectedCoordinate;
        private Label lbSelectedQuadrant;
        private Label lbCoordinateInputTitle;
        private TextBox txtCoordinateX;
        private Label lbInputX;
        private Label lbInputY;
        private TextBox txtCoordinateY;
        private Button btnPlotCoordinate;
        private Button btnClearCoordinate;
        private Label lbHorizontalMovement;
        private Label lbVerticalMovement;
        private Panel pnlCoordinateQuestion;
        private Button btnNewCoordinateQuestion;
        private Label lbCoordinateQuestion;
        private Label lbQuestionFeedback;
        private Label lbQuestionStatistics;
    }
}