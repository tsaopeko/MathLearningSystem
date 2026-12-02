namespace MathLearningSystem.Forms.Teacher
{
    partial class StudentRecordsForm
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
            lbStudentRecordsPageTitle = new Label();
            lbStudentRecordsPageDescription = new Label();
            btnBack = new Button();
            dgvStudentRecords = new DataGridView();
            colActivityType = new DataGridViewTextBoxColumn();
            colQuestion = new DataGridViewTextBoxColumn();
            colSelectedCoordinate = new DataGridViewTextBoxColumn();
            colIsCorrect = new DataGridViewTextBoxColumn();
            colErrorType = new DataGridViewTextBoxColumn();
            colAttemptNumber = new DataGridViewTextBoxColumn();
            colAnsweredAt = new DataGridViewTextBoxColumn();
            btnRefresh = new Button();
            btnClearRecords = new Button();
            lbNoRecords = new Label();
            cboActivityFilter = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvStudentRecords).BeginInit();
            SuspendLayout();
            // 
            // lbStudentRecordsPageTitle
            // 
            lbStudentRecordsPageTitle.AutoSize = true;
            lbStudentRecordsPageTitle.BackColor = Color.Transparent;
            lbStudentRecordsPageTitle.Font = new Font("Microsoft JhengHei UI", 22F, FontStyle.Bold);
            lbStudentRecordsPageTitle.ForeColor = Color.FromArgb(230, 235, 245);
            lbStudentRecordsPageTitle.Location = new Point(40, 50);
            lbStudentRecordsPageTitle.Margin = new Padding(0);
            lbStudentRecordsPageTitle.Name = "lbStudentRecordsPageTitle";
            lbStudentRecordsPageTitle.Size = new Size(197, 38);
            lbStudentRecordsPageTitle.TabIndex = 0;
            lbStudentRecordsPageTitle.Text = "學生學習紀錄";
            // 
            // lbStudentRecordsPageDescription
            // 
            lbStudentRecordsPageDescription.AutoSize = true;
            lbStudentRecordsPageDescription.BackColor = Color.Transparent;
            lbStudentRecordsPageDescription.Font = new Font("Microsoft JhengHei UI", 11F);
            lbStudentRecordsPageDescription.ForeColor = Color.FromArgb(160, 170, 190);
            lbStudentRecordsPageDescription.Location = new Point(42, 105);
            lbStudentRecordsPageDescription.Margin = new Padding(0);
            lbStudentRecordsPageDescription.Name = "lbStudentRecordsPageDescription";
            lbStudentRecordsPageDescription.Size = new Size(354, 19);
            lbStudentRecordsPageDescription.TabIndex = 1;
            lbStudentRecordsPageDescription.Text = "查看學生的座標練習紀錄，了解作答情況與學習歷程";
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
            btnBack.TabIndex = 2;
            btnBack.Text = "← 返回教師管理中心";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // dgvStudentRecords
            // 
            dgvStudentRecords.AllowUserToAddRows = false;
            dgvStudentRecords.AllowUserToDeleteRows = false;
            dgvStudentRecords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudentRecords.BackgroundColor = Color.FromArgb(30, 34, 45);
            dgvStudentRecords.BorderStyle = BorderStyle.None;
            dgvStudentRecords.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudentRecords.Columns.AddRange(new DataGridViewColumn[] { colActivityType, colQuestion, colSelectedCoordinate, colIsCorrect, colErrorType, colAttemptNumber, colAnsweredAt });
            dgvStudentRecords.EnableHeadersVisualStyles = false;
            dgvStudentRecords.Location = new Point(40, 170);
            dgvStudentRecords.MultiSelect = false;
            dgvStudentRecords.Name = "dgvStudentRecords";
            dgvStudentRecords.ReadOnly = true;
            dgvStudentRecords.RowHeadersVisible = false;
            dgvStudentRecords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudentRecords.Size = new Size(980, 480);
            dgvStudentRecords.TabIndex = 3;
            dgvStudentRecords.CellFormatting += dgvStudentRecords_CellFormatting;
            // 
            // colActivityType
            // 
            colActivityType.DataPropertyName = "ActivityType";
            colActivityType.FillWeight = 110F;
            colActivityType.HeaderText = "學習活動";
            colActivityType.Name = "colActivityType";
            colActivityType.ReadOnly = true;
            colActivityType.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colQuestion
            // 
            colQuestion.DataPropertyName = "Question";
            colQuestion.FillWeight = 130F;
            colQuestion.HeaderText = "題目";
            colQuestion.Name = "colQuestion";
            colQuestion.ReadOnly = true;
            colQuestion.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colSelectedCoordinate
            // 
            colSelectedCoordinate.DataPropertyName = "SelectedCoordinate";
            colSelectedCoordinate.FillWeight = 130F;
            colSelectedCoordinate.HeaderText = "學生選取座標";
            colSelectedCoordinate.Name = "colSelectedCoordinate";
            colSelectedCoordinate.ReadOnly = true;
            colSelectedCoordinate.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colIsCorrect
            // 
            colIsCorrect.DataPropertyName = "IsCorrect";
            colIsCorrect.FillWeight = 80F;
            colIsCorrect.HeaderText = "作答結果";
            colIsCorrect.Name = "colIsCorrect";
            colIsCorrect.ReadOnly = true;
            colIsCorrect.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colErrorType
            // 
            colErrorType.DataPropertyName = "ErrorType";
            colErrorType.FillWeight = 130F;
            colErrorType.HeaderText = "錯誤類型";
            colErrorType.Name = "colErrorType";
            colErrorType.ReadOnly = true;
            colErrorType.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colAttemptNumber
            // 
            colAttemptNumber.DataPropertyName = "AttemptNumber";
            colAttemptNumber.FillWeight = 80F;
            colAttemptNumber.HeaderText = "作答次數";
            colAttemptNumber.Name = "colAttemptNumber";
            colAttemptNumber.ReadOnly = true;
            colAttemptNumber.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colAnsweredAt
            // 
            colAnsweredAt.DataPropertyName = "AnsweredAt";
            colAnsweredAt.FillWeight = 140F;
            colAnsweredAt.HeaderText = "作答時間";
            colAnsweredAt.Name = "colAnsweredAt";
            colAnsweredAt.ReadOnly = true;
            colAnsweredAt.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(42, 91, 145);
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatAppearance.MouseDownBackColor = Color.FromArgb(32, 73, 120);
            btnRefresh.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 112, 175);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.FromArgb(240, 243, 248);
            btnRefresh.Location = new Point(870, 115);
            btnRefresh.Margin = new Padding(0);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(150, 40);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "重新整理紀錄";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnClearRecords
            // 
            btnClearRecords.BackColor = Color.FromArgb(170, 65, 65);
            btnClearRecords.FlatAppearance.BorderSize = 0;
            btnClearRecords.FlatAppearance.MouseDownBackColor = Color.FromArgb(140, 50, 50);
            btnClearRecords.FlatAppearance.MouseOverBackColor = Color.FromArgb(190, 80, 80);
            btnClearRecords.FlatStyle = FlatStyle.Flat;
            btnClearRecords.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            btnClearRecords.ForeColor = Color.FromArgb(240, 243, 248);
            btnClearRecords.Location = new Point(700, 115);
            btnClearRecords.Name = "btnClearRecords";
            btnClearRecords.Size = new Size(150, 40);
            btnClearRecords.TabIndex = 5;
            btnClearRecords.Text = "初始化作答紀錄";
            btnClearRecords.UseVisualStyleBackColor = false;
            btnClearRecords.Click += btnClearRecords_Click;
            // 
            // lbNoRecords
            // 
            lbNoRecords.Font = new Font("Microsoft JhengHei UI", 14F, FontStyle.Bold);
            lbNoRecords.ForeColor = Color.FromArgb(175, 185, 200);
            lbNoRecords.Location = new Point(330, 360);
            lbNoRecords.Name = "lbNoRecords";
            lbNoRecords.Size = new Size(400, 50);
            lbNoRecords.TabIndex = 6;
            lbNoRecords.Text = "目前尚無學生作答紀錄";
            lbNoRecords.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cboActivityFilter
            // 
            cboActivityFilter.BackColor = Color.FromArgb(55, 68, 88);
            cboActivityFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboActivityFilter.FlatStyle = FlatStyle.Flat;
            cboActivityFilter.Font = new Font("Microsoft JhengHei UI", 10F);
            cboActivityFilter.ForeColor = Color.FromArgb(240, 243, 248);
            cboActivityFilter.FormattingEnabled = true;
            cboActivityFilter.Items.AddRange(new object[] { "全部活動", "座標探索", "座標挑戰" });
            cboActivityFilter.Location = new Point(450, 125);
            cboActivityFilter.Name = "cboActivityFilter";
            cboActivityFilter.Size = new Size(200, 25);
            cboActivityFilter.TabIndex = 7;
            cboActivityFilter.SelectedIndexChanged += cboActivityFilter_SelectedIndexChanged;
            // 
            // StudentRecordsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 34, 45);
            ClientSize = new Size(1060, 740);
            Controls.Add(cboActivityFilter);
            Controls.Add(lbNoRecords);
            Controls.Add(btnClearRecords);
            Controls.Add(btnRefresh);
            Controls.Add(dgvStudentRecords);
            Controls.Add(btnBack);
            Controls.Add(lbStudentRecordsPageDescription);
            Controls.Add(lbStudentRecordsPageTitle);
            ForeColor = SystemColors.ControlText;
            FormBorderStyle = FormBorderStyle.None;
            Name = "StudentRecordsForm";
            StartPosition = FormStartPosition.Manual;
            Text = "學生學習紀錄";
            ((System.ComponentModel.ISupportInitialize)dgvStudentRecords).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbStudentRecordsPageTitle;
        private Label lbStudentRecordsPageDescription;
        private Button btnBack;
        private DataGridView dgvStudentRecords;
        private DataGridViewTextBoxColumn colActivityType;
        private DataGridViewTextBoxColumn colQuestion;
        private DataGridViewTextBoxColumn colSelectedCoordinate;
        private DataGridViewTextBoxColumn colIsCorrect;
        private DataGridViewTextBoxColumn colErrorType;
        private DataGridViewTextBoxColumn colAttemptNumber;
        private DataGridViewTextBoxColumn colAnsweredAt;
        private Button btnRefresh;
        private Button btnClearRecords;
        private Label lbNoRecords;
        private ComboBox cboActivityFilter;
    }
}