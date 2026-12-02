namespace MathLearningSystem.Forms.Teacher
{
    partial class CoordinateAnalysisForm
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            lbCoordinateAnalysisTitle = new Label();
            pnlAttempts = new Panel();
            lbAttemptsValue = new Label();
            lbAttemptsTitle = new Label();
            pnlCorrect = new Panel();
            lbCorrectValue = new Label();
            lbCorrectTitle = new Label();
            pnlAccuracy = new Panel();
            lbAccuracyValue = new Label();
            lbAccuracyTitle = new Label();
            pnlQuadrantAnalysis = new Panel();
            chartQuadrantDistribution = new System.Windows.Forms.DataVisualization.Charting.Chart();
            lbQuadrantAnalysisTitle = new Label();
            pnlErrorAnalysis = new Panel();
            chartErrorDistribution = new System.Windows.Forms.DataVisualization.Charting.Chart();
            lbErrorAnalysisTitle = new Label();
            pnlTeachingObservation = new Panel();
            lbTeachingObservationContent = new Label();
            lbTeachingObservationTitle = new Label();
            pnlAttempts.SuspendLayout();
            pnlCorrect.SuspendLayout();
            pnlAccuracy.SuspendLayout();
            pnlQuadrantAnalysis.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartQuadrantDistribution).BeginInit();
            pnlErrorAnalysis.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartErrorDistribution).BeginInit();
            pnlTeachingObservation.SuspendLayout();
            SuspendLayout();
            // 
            // lbCoordinateAnalysisTitle
            // 
            lbCoordinateAnalysisTitle.AutoSize = true;
            lbCoordinateAnalysisTitle.BackColor = Color.Transparent;
            lbCoordinateAnalysisTitle.Font = new Font("Microsoft JhengHei UI", 18F, FontStyle.Bold);
            lbCoordinateAnalysisTitle.ForeColor = Color.White;
            lbCoordinateAnalysisTitle.Location = new Point(25, 20);
            lbCoordinateAnalysisTitle.Name = "lbCoordinateAnalysisTitle";
            lbCoordinateAnalysisTitle.Size = new Size(157, 30);
            lbCoordinateAnalysisTitle.TabIndex = 0;
            lbCoordinateAnalysisTitle.Text = "座標探索分析";
            // 
            // pnlAttempts
            // 
            pnlAttempts.BackColor = Color.FromArgb(48, 61, 85);
            pnlAttempts.Controls.Add(lbAttemptsValue);
            pnlAttempts.Controls.Add(lbAttemptsTitle);
            pnlAttempts.ForeColor = Color.White;
            pnlAttempts.Location = new Point(25, 75);
            pnlAttempts.Name = "pnlAttempts";
            pnlAttempts.Padding = new Padding(12, 10, 12, 10);
            pnlAttempts.Size = new Size(190, 105);
            pnlAttempts.TabIndex = 1;
            // 
            // lbAttemptsValue
            // 
            lbAttemptsValue.AutoSize = true;
            lbAttemptsValue.BackColor = Color.Transparent;
            lbAttemptsValue.Font = new Font("Microsoft JhengHei UI", 22F, FontStyle.Bold);
            lbAttemptsValue.ForeColor = Color.White;
            lbAttemptsValue.Location = new Point(12, 42);
            lbAttemptsValue.Name = "lbAttemptsValue";
            lbAttemptsValue.Size = new Size(35, 38);
            lbAttemptsValue.TabIndex = 1;
            lbAttemptsValue.Text = "0";
            // 
            // lbAttemptsTitle
            // 
            lbAttemptsTitle.AutoSize = true;
            lbAttemptsTitle.BackColor = Color.Transparent;
            lbAttemptsTitle.Font = new Font("Microsoft JhengHei UI", 10F);
            lbAttemptsTitle.ForeColor = Color.FromArgb(190, 205, 225);
            lbAttemptsTitle.Location = new Point(12, 12);
            lbAttemptsTitle.Name = "lbAttemptsTitle";
            lbAttemptsTitle.Size = new Size(64, 18);
            lbAttemptsTitle.TabIndex = 0;
            lbAttemptsTitle.Text = "作答次數";
            // 
            // pnlCorrect
            // 
            pnlCorrect.BackColor = Color.FromArgb(48, 61, 85);
            pnlCorrect.Controls.Add(lbCorrectValue);
            pnlCorrect.Controls.Add(lbCorrectTitle);
            pnlCorrect.ForeColor = Color.White;
            pnlCorrect.Location = new Point(235, 75);
            pnlCorrect.Name = "pnlCorrect";
            pnlCorrect.Padding = new Padding(12, 10, 12, 10);
            pnlCorrect.Size = new Size(190, 105);
            pnlCorrect.TabIndex = 2;
            // 
            // lbCorrectValue
            // 
            lbCorrectValue.AutoSize = true;
            lbCorrectValue.BackColor = Color.Transparent;
            lbCorrectValue.Font = new Font("Microsoft JhengHei UI", 22F, FontStyle.Bold);
            lbCorrectValue.ForeColor = Color.FromArgb(55, 185, 154);
            lbCorrectValue.Location = new Point(12, 42);
            lbCorrectValue.Name = "lbCorrectValue";
            lbCorrectValue.Size = new Size(35, 38);
            lbCorrectValue.TabIndex = 2;
            lbCorrectValue.Text = "0";
            // 
            // lbCorrectTitle
            // 
            lbCorrectTitle.AutoSize = true;
            lbCorrectTitle.Font = new Font("Microsoft JhengHei UI", 10F);
            lbCorrectTitle.ForeColor = Color.FromArgb(190, 205, 225);
            lbCorrectTitle.Location = new Point(12, 12);
            lbCorrectTitle.Name = "lbCorrectTitle";
            lbCorrectTitle.Size = new Size(64, 18);
            lbCorrectTitle.TabIndex = 0;
            lbCorrectTitle.Text = "答對次數";
            // 
            // pnlAccuracy
            // 
            pnlAccuracy.BackColor = Color.FromArgb(48, 61, 85);
            pnlAccuracy.Controls.Add(lbAccuracyValue);
            pnlAccuracy.Controls.Add(lbAccuracyTitle);
            pnlAccuracy.ForeColor = Color.White;
            pnlAccuracy.Location = new Point(445, 75);
            pnlAccuracy.Name = "pnlAccuracy";
            pnlAccuracy.Padding = new Padding(12, 10, 12, 10);
            pnlAccuracy.Size = new Size(190, 105);
            pnlAccuracy.TabIndex = 3;
            // 
            // lbAccuracyValue
            // 
            lbAccuracyValue.AutoSize = true;
            lbAccuracyValue.BackColor = Color.Transparent;
            lbAccuracyValue.Font = new Font("Microsoft JhengHei UI", 22F, FontStyle.Bold);
            lbAccuracyValue.ForeColor = Color.FromArgb(140, 190, 255);
            lbAccuracyValue.Location = new Point(12, 42);
            lbAccuracyValue.Name = "lbAccuracyValue";
            lbAccuracyValue.Size = new Size(88, 38);
            lbAccuracyValue.TabIndex = 3;
            lbAccuracyValue.Text = "0.0%";
            // 
            // lbAccuracyTitle
            // 
            lbAccuracyTitle.AutoSize = true;
            lbAccuracyTitle.Font = new Font("Microsoft JhengHei UI", 10F);
            lbAccuracyTitle.ForeColor = Color.FromArgb(190, 205, 225);
            lbAccuracyTitle.Location = new Point(12, 12);
            lbAccuracyTitle.Name = "lbAccuracyTitle";
            lbAccuracyTitle.Size = new Size(50, 18);
            lbAccuracyTitle.TabIndex = 1;
            lbAccuracyTitle.Text = "正確率";
            // 
            // pnlQuadrantAnalysis
            // 
            pnlQuadrantAnalysis.BackColor = Color.FromArgb(48, 61, 85);
            pnlQuadrantAnalysis.Controls.Add(chartQuadrantDistribution);
            pnlQuadrantAnalysis.Controls.Add(lbQuadrantAnalysisTitle);
            pnlQuadrantAnalysis.Location = new Point(25, 185);
            pnlQuadrantAnalysis.Name = "pnlQuadrantAnalysis";
            pnlQuadrantAnalysis.Size = new Size(295, 220);
            pnlQuadrantAnalysis.TabIndex = 4;
            // 
            // chartQuadrantDistribution
            // 
            chartQuadrantDistribution.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            chartQuadrantDistribution.BackColor = Color.FromArgb(48, 61, 85);
            chartQuadrantDistribution.BorderlineColor = Color.Transparent;
            chartQuadrantDistribution.BorderlineWidth = 0;
            chartArea1.AxisX.Interval = 1D;
            chartArea1.AxisX.IsLabelAutoFit = false;
            chartArea1.AxisX.LabelStyle.ForeColor = Color.FromArgb(220, 225, 235);
            chartArea1.AxisX.LineColor = Color.FromArgb(150, 160, 180);
            chartArea1.AxisX.MajorGrid.Enabled = false;
            chartArea1.AxisX.MajorTickMark.Enabled = false;
            chartArea1.AxisY.IsLabelAutoFit = false;
            chartArea1.AxisY.LabelStyle.Font = new Font("Microsoft JhengHei UI", 8F);
            chartArea1.AxisY.LabelStyle.ForeColor = Color.FromArgb(180, 190, 205);
            chartArea1.AxisY.LineColor = Color.FromArgb(48, 61, 85);
            chartArea1.AxisY.MajorGrid.LineColor = Color.FromArgb(75, 88, 110);
            chartArea1.AxisY.MajorGrid.LineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Dash;
            chartArea1.AxisY.MajorTickMark.Enabled = false;
            chartArea1.AxisY.Minimum = 0D;
            chartArea1.BackColor = Color.FromArgb(48, 61, 85);
            chartArea1.BorderWidth = 0;
            chartArea1.Name = "ChartArea1";
            chartQuadrantDistribution.ChartAreas.Add(chartArea1);
            legend1.Alignment = StringAlignment.Center;
            legend1.BackColor = Color.FromArgb(48, 61, 85);
            legend1.Docking = System.Windows.Forms.DataVisualization.Charting.Docking.Top;
            legend1.Font = new Font("Microsoft JhengHei UI", 8F);
            legend1.ForeColor = Color.FromArgb(220, 225, 235);
            legend1.IsTextAutoFit = false;
            legend1.Name = "Legend1";
            chartQuadrantDistribution.Legends.Add(legend1);
            chartQuadrantDistribution.Location = new Point(10, 45);
            chartQuadrantDistribution.Name = "chartQuadrantDistribution";
            series1.ChartArea = "ChartArea1";
            series1.Color = Color.FromArgb(55, 185, 154);
            series1.Font = new Font("Microsoft JhengHei UI", 8F);
            series1.IsValueShownAsLabel = true;
            series1.LabelForeColor = Color.FromArgb(220, 225, 235);
            series1.Legend = "Legend1";
            series1.LegendText = "答對";
            series1.Name = "Correct";
            series2.ChartArea = "ChartArea1";
            series2.Color = Color.FromArgb(229, 166, 75);
            series2.Font = new Font("Microsoft JhengHei UI", 8F);
            series2.IsValueShownAsLabel = true;
            series2.LabelForeColor = Color.FromArgb(220, 225, 235);
            series2.Legend = "Legend1";
            series2.LegendText = "答錯";
            series2.Name = "Incorrect";
            chartQuadrantDistribution.Series.Add(series1);
            chartQuadrantDistribution.Series.Add(series2);
            chartQuadrantDistribution.Size = new Size(275, 160);
            chartQuadrantDistribution.TabIndex = 1;
            chartQuadrantDistribution.Text = "chart1";
            // 
            // lbQuadrantAnalysisTitle
            // 
            lbQuadrantAnalysisTitle.AutoSize = true;
            lbQuadrantAnalysisTitle.Font = new Font("Microsoft JhengHei UI", 11F, FontStyle.Bold);
            lbQuadrantAnalysisTitle.ForeColor = Color.FromArgb(190, 205, 225);
            lbQuadrantAnalysisTitle.Location = new Point(12, 12);
            lbQuadrantAnalysisTitle.Name = "lbQuadrantAnalysisTitle";
            lbQuadrantAnalysisTitle.Size = new Size(114, 19);
            lbQuadrantAnalysisTitle.TabIndex = 0;
            lbQuadrantAnalysisTitle.Text = "各象限作答分布";
            // 
            // pnlErrorAnalysis
            // 
            pnlErrorAnalysis.BackColor = Color.FromArgb(48, 61, 85);
            pnlErrorAnalysis.Controls.Add(chartErrorDistribution);
            pnlErrorAnalysis.Controls.Add(lbErrorAnalysisTitle);
            pnlErrorAnalysis.Location = new Point(330, 185);
            pnlErrorAnalysis.Name = "pnlErrorAnalysis";
            pnlErrorAnalysis.Size = new Size(295, 220);
            pnlErrorAnalysis.TabIndex = 5;
            // 
            // chartErrorDistribution
            // 
            chartErrorDistribution.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            chartErrorDistribution.BackColor = Color.FromArgb(48, 61, 85);
            chartErrorDistribution.BorderlineColor = Color.Transparent;
            chartErrorDistribution.BorderlineWidth = 0;
            chartArea2.BackColor = Color.FromArgb(48, 61, 85);
            chartArea2.BorderWidth = 0;
            chartArea2.Name = "ChartArea1";
            chartErrorDistribution.ChartAreas.Add(chartArea2);
            legend2.Alignment = StringAlignment.Center;
            legend2.BackColor = Color.FromArgb(48, 61, 85);
            legend2.Docking = System.Windows.Forms.DataVisualization.Charting.Docking.Bottom;
            legend2.Font = new Font("Microsoft JhengHei UI", 8F);
            legend2.ForeColor = Color.FromArgb(220, 225, 235);
            legend2.IsDockedInsideChartArea = false;
            legend2.IsTextAutoFit = false;
            legend2.Name = "Legend1";
            chartErrorDistribution.Legends.Add(legend2);
            chartErrorDistribution.Location = new Point(10, 45);
            chartErrorDistribution.Name = "chartErrorDistribution";
            series3.BorderColor = Color.FromArgb(48, 61, 85);
            series3.ChartArea = "ChartArea1";
            series3.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            series3.CustomProperties = "PieLabelStyle=Outside, PieLineColor=48\\, 61\\, 85";
            series3.Font = new Font("Microsoft JhengHei UI", 8F);
            series3.IsValueShownAsLabel = true;
            series3.Label = "#PERCENT{P0}";
            series3.LabelForeColor = Color.FromArgb(220, 225, 235);
            series3.Legend = "Legend1";
            series3.LegendText = "錯誤類型";
            series3.Name = "ErrorCount";
            chartErrorDistribution.Series.Add(series3);
            chartErrorDistribution.Size = new Size(275, 160);
            chartErrorDistribution.TabIndex = 2;
            chartErrorDistribution.Text = "chart1";
            // 
            // lbErrorAnalysisTitle
            // 
            lbErrorAnalysisTitle.AutoSize = true;
            lbErrorAnalysisTitle.Font = new Font("Microsoft JhengHei UI", 11F, FontStyle.Bold);
            lbErrorAnalysisTitle.ForeColor = Color.FromArgb(190, 205, 225);
            lbErrorAnalysisTitle.Location = new Point(12, 12);
            lbErrorAnalysisTitle.Name = "lbErrorAnalysisTitle";
            lbErrorAnalysisTitle.Size = new Size(99, 19);
            lbErrorAnalysisTitle.TabIndex = 1;
            lbErrorAnalysisTitle.Text = "常見錯誤類型";
            // 
            // pnlTeachingObservation
            // 
            pnlTeachingObservation.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlTeachingObservation.BackColor = Color.FromArgb(48, 61, 85);
            pnlTeachingObservation.Controls.Add(lbTeachingObservationContent);
            pnlTeachingObservation.Controls.Add(lbTeachingObservationTitle);
            pnlTeachingObservation.Location = new Point(25, 415);
            pnlTeachingObservation.Name = "pnlTeachingObservation";
            pnlTeachingObservation.Padding = new Padding(12, 10, 12, 10);
            pnlTeachingObservation.Size = new Size(610, 160);
            pnlTeachingObservation.TabIndex = 6;
            // 
            // lbTeachingObservationContent
            // 
            lbTeachingObservationContent.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lbTeachingObservationContent.ForeColor = Color.FromArgb(220, 225, 235);
            lbTeachingObservationContent.Location = new Point(12, 42);
            lbTeachingObservationContent.Name = "lbTeachingObservationContent";
            lbTeachingObservationContent.Size = new Size(570, 110);
            lbTeachingObservationContent.TabIndex = 1;
            lbTeachingObservationContent.Text = "目前尚無足夠的作答資料，無法產生教學觀察。";
            // 
            // lbTeachingObservationTitle
            // 
            lbTeachingObservationTitle.AutoSize = true;
            lbTeachingObservationTitle.BackColor = Color.Transparent;
            lbTeachingObservationTitle.Font = new Font("Microsoft JhengHei UI", 11F, FontStyle.Bold);
            lbTeachingObservationTitle.ForeColor = Color.FromArgb(190, 205, 225);
            lbTeachingObservationTitle.Location = new Point(12, 12);
            lbTeachingObservationTitle.Name = "lbTeachingObservationTitle";
            lbTeachingObservationTitle.Size = new Size(114, 19);
            lbTeachingObservationTitle.TabIndex = 0;
            lbTeachingObservationTitle.Text = "教學觀察與分析";
            // 
            // CoordinateAnalysisForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(37, 45, 62);
            ClientSize = new Size(660, 590);
            Controls.Add(pnlTeachingObservation);
            Controls.Add(pnlErrorAnalysis);
            Controls.Add(pnlQuadrantAnalysis);
            Controls.Add(pnlAccuracy);
            Controls.Add(pnlCorrect);
            Controls.Add(pnlAttempts);
            Controls.Add(lbCoordinateAnalysisTitle);
            FormBorderStyle = FormBorderStyle.None;
            Name = "CoordinateAnalysisForm";
            StartPosition = FormStartPosition.Manual;
            Text = "座標探索分析";
            Load += CoordinateAnalysisForm_Load;
            pnlAttempts.ResumeLayout(false);
            pnlAttempts.PerformLayout();
            pnlCorrect.ResumeLayout(false);
            pnlCorrect.PerformLayout();
            pnlAccuracy.ResumeLayout(false);
            pnlAccuracy.PerformLayout();
            pnlQuadrantAnalysis.ResumeLayout(false);
            pnlQuadrantAnalysis.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartQuadrantDistribution).EndInit();
            pnlErrorAnalysis.ResumeLayout(false);
            pnlErrorAnalysis.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartErrorDistribution).EndInit();
            pnlTeachingObservation.ResumeLayout(false);
            pnlTeachingObservation.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbCoordinateAnalysisTitle;
        private Panel pnlAttempts;
        private Label lbAttemptsTitle;
        private Panel pnlCorrect;
        private Label lbCorrectTitle;
        private Panel pnlAccuracy;
        private Label lbAttemptsValue;
        private Label lbAccuracyTitle;
        private Label lbCorrectValue;
        private Label lbAccuracyValue;
        private Panel pnlQuadrantAnalysis;
        private Label lbQuadrantAnalysisTitle;
        private Panel pnlErrorAnalysis;
        private Label lbErrorAnalysisTitle;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartQuadrantDistribution;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartErrorDistribution;
        private Panel pnlTeachingObservation;
        private Label lbTeachingObservationContent;
        private Label lbTeachingObservationTitle;
    }
}