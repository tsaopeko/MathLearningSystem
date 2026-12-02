namespace MathLearningSystem.Forms.Student
{
    partial class FunctionExploreForm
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
            lbFunctionExplorePageTitle = new Label();
            lbFunctionExplorePageDescription = new Label();
            btnBack = new Button();
            pnlFunctionGraph = new Panel();
            pnlFunctionOperation = new Panel();
            lbFunctionDescription = new Label();
            pnlFunctionResult = new Panel();
            lbFunctionResultValue = new Label();
            lbFunctionResultTitle = new Label();
            btnCalculate = new Button();
            txtInputX = new TextBox();
            lbInputXTitle = new Label();
            cboFunctionSelect = new ComboBox();
            lbFunctionSelectTitle = new Label();
            lbFunctionOperationDescription = new Label();
            lbFunctionOperationTitle = new Label();
            pnlFunctionOperation.SuspendLayout();
            pnlFunctionResult.SuspendLayout();
            SuspendLayout();
            // 
            // lbFunctionExplorePageTitle
            // 
            lbFunctionExplorePageTitle.AutoSize = true;
            lbFunctionExplorePageTitle.Font = new Font("Microsoft JhengHei UI", 22F, FontStyle.Bold);
            lbFunctionExplorePageTitle.ForeColor = Color.FromArgb(240, 243, 248);
            lbFunctionExplorePageTitle.Location = new Point(40, 50);
            lbFunctionExplorePageTitle.Name = "lbFunctionExplorePageTitle";
            lbFunctionExplorePageTitle.Size = new Size(137, 38);
            lbFunctionExplorePageTitle.TabIndex = 0;
            lbFunctionExplorePageTitle.Text = "函數探索";
            // 
            // lbFunctionExplorePageDescription
            // 
            lbFunctionExplorePageDescription.AutoSize = true;
            lbFunctionExplorePageDescription.Font = new Font("Microsoft JhengHei UI", 11F);
            lbFunctionExplorePageDescription.ForeColor = Color.FromArgb(175, 185, 200);
            lbFunctionExplorePageDescription.Location = new Point(42, 105);
            lbFunctionExplorePageDescription.Name = "lbFunctionExplorePageDescription";
            lbFunctionExplorePageDescription.Size = new Size(355, 19);
            lbFunctionExplorePageDescription.TabIndex = 1;
            lbFunctionExplorePageDescription.Text = "透過數值與圖形的互動，探索 x 與 y 之間的對應關係";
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
            btnBack.TabIndex = 2;
            btnBack.Text = "← 返回學生學習中心";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // pnlFunctionGraph
            // 
            pnlFunctionGraph.BackColor = Color.FromArgb(245, 247, 250);
            pnlFunctionGraph.BorderStyle = BorderStyle.FixedSingle;
            pnlFunctionGraph.Location = new Point(40, 170);
            pnlFunctionGraph.Margin = new Padding(0);
            pnlFunctionGraph.Name = "pnlFunctionGraph";
            pnlFunctionGraph.Padding = new Padding(10);
            pnlFunctionGraph.Size = new Size(650, 500);
            pnlFunctionGraph.TabIndex = 3;
            pnlFunctionGraph.Paint += pnlFunctionGraph_Paint;
            // 
            // pnlFunctionOperation
            // 
            pnlFunctionOperation.BackColor = Color.FromArgb(42, 55, 75);
            pnlFunctionOperation.Controls.Add(lbFunctionDescription);
            pnlFunctionOperation.Controls.Add(pnlFunctionResult);
            pnlFunctionOperation.Controls.Add(btnCalculate);
            pnlFunctionOperation.Controls.Add(txtInputX);
            pnlFunctionOperation.Controls.Add(lbInputXTitle);
            pnlFunctionOperation.Controls.Add(cboFunctionSelect);
            pnlFunctionOperation.Controls.Add(lbFunctionSelectTitle);
            pnlFunctionOperation.Controls.Add(lbFunctionOperationDescription);
            pnlFunctionOperation.Controls.Add(lbFunctionOperationTitle);
            pnlFunctionOperation.Location = new Point(720, 170);
            pnlFunctionOperation.Margin = new Padding(0);
            pnlFunctionOperation.Name = "pnlFunctionOperation";
            pnlFunctionOperation.Padding = new Padding(15);
            pnlFunctionOperation.Size = new Size(300, 500);
            pnlFunctionOperation.TabIndex = 4;
            // 
            // lbFunctionDescription
            // 
            lbFunctionDescription.BackColor = Color.Transparent;
            lbFunctionDescription.ForeColor = Color.FromArgb(175, 185, 200);
            lbFunctionDescription.Location = new Point(15, 170);
            lbFunctionDescription.Name = "lbFunctionDescription";
            lbFunctionDescription.Size = new Size(260, 45);
            lbFunctionDescription.TabIndex = 8;
            lbFunctionDescription.Text = "此函數的圖形會通過原點";
            lbFunctionDescription.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlFunctionResult
            // 
            pnlFunctionResult.BackColor = Color.FromArgb(55, 68, 88);
            pnlFunctionResult.Controls.Add(lbFunctionResultValue);
            pnlFunctionResult.Controls.Add(lbFunctionResultTitle);
            pnlFunctionResult.Location = new Point(5, 345);
            pnlFunctionResult.Margin = new Padding(0);
            pnlFunctionResult.Name = "pnlFunctionResult";
            pnlFunctionResult.Padding = new Padding(10);
            pnlFunctionResult.Size = new Size(270, 105);
            pnlFunctionResult.TabIndex = 7;
            // 
            // lbFunctionResultValue
            // 
            lbFunctionResultValue.Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Bold);
            lbFunctionResultValue.ForeColor = Color.FromArgb(240, 243, 248);
            lbFunctionResultValue.Location = new Point(10, 42);
            lbFunctionResultValue.Name = "lbFunctionResultValue";
            lbFunctionResultValue.Size = new Size(240, 40);
            lbFunctionResultValue.TabIndex = 1;
            lbFunctionResultValue.Text = "等待計算...";
            lbFunctionResultValue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbFunctionResultTitle
            // 
            lbFunctionResultTitle.AutoSize = true;
            lbFunctionResultTitle.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lbFunctionResultTitle.ForeColor = Color.FromArgb(140, 190, 255);
            lbFunctionResultTitle.Location = new Point(10, 10);
            lbFunctionResultTitle.Name = "lbFunctionResultTitle";
            lbFunctionResultTitle.Size = new Size(64, 18);
            lbFunctionResultTitle.TabIndex = 0;
            lbFunctionResultTitle.Text = "計算結果";
            // 
            // btnCalculate
            // 
            btnCalculate.BackColor = Color.FromArgb(42, 91, 145);
            btnCalculate.Cursor = Cursors.Hand;
            btnCalculate.FlatAppearance.BorderSize = 0;
            btnCalculate.FlatAppearance.MouseDownBackColor = Color.FromArgb(32, 73, 120);
            btnCalculate.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 112, 175);
            btnCalculate.FlatStyle = FlatStyle.Flat;
            btnCalculate.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            btnCalculate.ForeColor = Color.FromArgb(230, 235, 245);
            btnCalculate.Location = new Point(15, 295);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(250, 42);
            btnCalculate.TabIndex = 6;
            btnCalculate.Text = "計算函數值";
            btnCalculate.UseVisualStyleBackColor = false;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // txtInputX
            // 
            txtInputX.BackColor = Color.FromArgb(55, 68, 88);
            txtInputX.BorderStyle = BorderStyle.FixedSingle;
            txtInputX.Font = new Font("Microsoft JhengHei UI", 11F);
            txtInputX.ForeColor = Color.FromArgb(240, 243, 248);
            txtInputX.Location = new Point(15, 250);
            txtInputX.Name = "txtInputX";
            txtInputX.Size = new Size(250, 26);
            txtInputX.TabIndex = 5;
            txtInputX.Text = "0";
            txtInputX.TextAlign = HorizontalAlignment.Center;
            txtInputX.KeyDown += txtInputX_KeyDown;
            // 
            // lbInputXTitle
            // 
            lbInputXTitle.AutoSize = true;
            lbInputXTitle.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lbInputXTitle.ForeColor = Color.FromArgb(230, 235, 245);
            lbInputXTitle.Location = new Point(15, 220);
            lbInputXTitle.Name = "lbInputXTitle";
            lbInputXTitle.Size = new Size(67, 18);
            lbInputXTitle.TabIndex = 4;
            lbInputXTitle.Text = "輸入 X 值";
            // 
            // cboFunctionSelect
            // 
            cboFunctionSelect.BackColor = Color.FromArgb(55, 68, 88);
            cboFunctionSelect.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFunctionSelect.FlatStyle = FlatStyle.Flat;
            cboFunctionSelect.Font = new Font("Microsoft JhengHei UI", 10F);
            cboFunctionSelect.ForeColor = Color.FromArgb(240, 243, 248);
            cboFunctionSelect.FormattingEnabled = true;
            cboFunctionSelect.Items.AddRange(new object[] { "正比例函數：y = 2x", "一次函數：y = 2x + 1", "一次函數：y = -x + 3", "常數函數：y = 3" });
            cboFunctionSelect.Location = new Point(15, 130);
            cboFunctionSelect.Name = "cboFunctionSelect";
            cboFunctionSelect.Size = new Size(250, 25);
            cboFunctionSelect.TabIndex = 3;
            cboFunctionSelect.SelectedIndexChanged += cboFunctionSelect_SelectedIndexChanged;
            // 
            // lbFunctionSelectTitle
            // 
            lbFunctionSelectTitle.AutoSize = true;
            lbFunctionSelectTitle.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lbFunctionSelectTitle.ForeColor = Color.FromArgb(230, 235, 245);
            lbFunctionSelectTitle.Location = new Point(15, 100);
            lbFunctionSelectTitle.Name = "lbFunctionSelectTitle";
            lbFunctionSelectTitle.Size = new Size(64, 18);
            lbFunctionSelectTitle.TabIndex = 2;
            lbFunctionSelectTitle.Text = "選擇函數";
            // 
            // lbFunctionOperationDescription
            // 
            lbFunctionOperationDescription.AutoSize = true;
            lbFunctionOperationDescription.ForeColor = Color.FromArgb(175, 185, 200);
            lbFunctionOperationDescription.Location = new Point(15, 45);
            lbFunctionOperationDescription.Name = "lbFunctionOperationDescription";
            lbFunctionOperationDescription.Size = new Size(223, 15);
            lbFunctionOperationDescription.TabIndex = 1;
            lbFunctionOperationDescription.Text = "選擇一個函數，輸入 x 值，觀察 y 的變化";
            // 
            // lbFunctionOperationTitle
            // 
            lbFunctionOperationTitle.AutoSize = true;
            lbFunctionOperationTitle.Font = new Font("Microsoft JhengHei UI", 14F, FontStyle.Bold);
            lbFunctionOperationTitle.ForeColor = Color.FromArgb(140, 190, 255);
            lbFunctionOperationTitle.Location = new Point(15, 15);
            lbFunctionOperationTitle.Name = "lbFunctionOperationTitle";
            lbFunctionOperationTitle.Size = new Size(86, 24);
            lbFunctionOperationTitle.TabIndex = 0;
            lbFunctionOperationTitle.Text = "函數操作";
            // 
            // FunctionExploreForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 34, 45);
            ClientSize = new Size(1060, 740);
            Controls.Add(pnlFunctionOperation);
            Controls.Add(pnlFunctionGraph);
            Controls.Add(btnBack);
            Controls.Add(lbFunctionExplorePageDescription);
            Controls.Add(lbFunctionExplorePageTitle);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FunctionExploreForm";
            StartPosition = FormStartPosition.Manual;
            Text = "函數探索";
            pnlFunctionOperation.ResumeLayout(false);
            pnlFunctionOperation.PerformLayout();
            pnlFunctionResult.ResumeLayout(false);
            pnlFunctionResult.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbFunctionExplorePageTitle;
        private Label lbFunctionExplorePageDescription;
        private Button btnBack;
        private Panel pnlFunctionGraph;
        private Panel pnlFunctionOperation;
        private Label lbFunctionOperationTitle;
        private ComboBox cboFunctionSelect;
        private Label lbFunctionSelectTitle;
        private Label lbFunctionOperationDescription;
        private Label lbInputXTitle;
        private Button btnCalculate;
        private TextBox txtInputX;
        private Panel pnlFunctionResult;
        private Label lbFunctionResultValue;
        private Label lbFunctionResultTitle;
        private Label lbFunctionDescription;
    }
}