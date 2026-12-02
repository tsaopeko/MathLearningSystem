namespace MathLearningSystem.Forms
{
    partial class HomeForm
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
            lbHomeTitle = new Label();
            lbHomeDescription = new Label();
            SuspendLayout();
            // 
            // lbHomeTitle
            // 
            lbHomeTitle.AutoSize = true;
            lbHomeTitle.BackColor = Color.Transparent;
            lbHomeTitle.Font = new Font("Microsoft JhengHei UI", 22F, FontStyle.Bold);
            lbHomeTitle.ForeColor = Color.FromArgb(230, 235, 245);
            lbHomeTitle.Location = new Point(40, 50);
            lbHomeTitle.Margin = new Padding(0);
            lbHomeTitle.Name = "lbHomeTitle";
            lbHomeTitle.Size = new Size(497, 38);
            lbHomeTitle.TabIndex = 0;
            lbHomeTitle.Text = "歡迎使用互動式函數與座標學習系統";
            // 
            // lbHomeDescription
            // 
            lbHomeDescription.AutoSize = true;
            lbHomeDescription.BackColor = Color.Transparent;
            lbHomeDescription.Font = new Font("Microsoft JhengHei UI", 11F);
            lbHomeDescription.ForeColor = Color.FromArgb(160, 170, 190);
            lbHomeDescription.Location = new Point(42, 105);
            lbHomeDescription.Margin = new Padding(0);
            lbHomeDescription.Name = "lbHomeDescription";
            lbHomeDescription.Size = new Size(354, 19);
            lbHomeDescription.TabIndex = 1;
            lbHomeDescription.Text = "透過互動探索，理解數學概念，培養獨立思考能力。";
            // 
            // HomeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 34, 45);
            ClientSize = new Size(1060, 740);
            Controls.Add(lbHomeDescription);
            Controls.Add(lbHomeTitle);
            FormBorderStyle = FormBorderStyle.None;
            MinimumSize = new Size(800, 600);
            Name = "HomeForm";
            StartPosition = FormStartPosition.Manual;
            Text = "首頁";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbHomeTitle;
        private Label lbHomeDescription;
    }
}