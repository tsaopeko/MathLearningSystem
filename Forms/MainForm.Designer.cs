namespace MathLearningSystem.Forms
{
    partial class MainForm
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
            pnlHeader = new Panel();
            btnMinimize = new Button();
            btnMaximize = new Button();
            btnClose = new Button();
            lbSystemTitle = new Label();
            pnlSidebar = new Panel();
            btnTeacher = new Button();
            btnStudent = new Button();
            btnHome = new Button();
            lbSidebarTitle = new Label();
            pnlContent = new Panel();
            pnlHeader.SuspendLayout();
            pnlSidebar.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(37, 45, 62);
            pnlHeader.Controls.Add(btnMinimize);
            pnlHeader.Controls.Add(btnMaximize);
            pnlHeader.Controls.Add(btnClose);
            pnlHeader.Controls.Add(lbSystemTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(15, 0, 10, 0);
            pnlHeader.Size = new Size(1280, 55);
            pnlHeader.TabIndex = 0;
            pnlHeader.MouseDown += pnlHeader_MouseDown;
            // 
            // btnMinimize
            // 
            btnMinimize.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMinimize.Cursor = Cursors.Hand;
            btnMinimize.FlatAppearance.BorderSize = 0;
            btnMinimize.FlatAppearance.MouseDownBackColor = Color.FromArgb(70, 85, 110);
            btnMinimize.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 68, 90);
            btnMinimize.FlatStyle = FlatStyle.Flat;
            btnMinimize.Font = new Font("Microsoft JhengHei UI", 12F);
            btnMinimize.ForeColor = Color.White;
            btnMinimize.Location = new Point(1130, 9);
            btnMinimize.Margin = new Padding(0);
            btnMinimize.Name = "btnMinimize";
            btnMinimize.Size = new Size(40, 36);
            btnMinimize.TabIndex = 3;
            btnMinimize.Text = "─";
            btnMinimize.UseVisualStyleBackColor = true;
            btnMinimize.Click += btnMinimize_Click;
            // 
            // btnMaximize
            // 
            btnMaximize.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMaximize.Cursor = Cursors.Hand;
            btnMaximize.FlatAppearance.BorderSize = 0;
            btnMaximize.FlatAppearance.MouseDownBackColor = Color.FromArgb(70, 85, 110);
            btnMaximize.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 68, 90);
            btnMaximize.FlatStyle = FlatStyle.Flat;
            btnMaximize.Font = new Font("Microsoft JhengHei UI", 12F);
            btnMaximize.ForeColor = Color.White;
            btnMaximize.Location = new Point(1170, 9);
            btnMaximize.Margin = new Padding(0);
            btnMaximize.Name = "btnMaximize";
            btnMaximize.Size = new Size(40, 36);
            btnMaximize.TabIndex = 2;
            btnMaximize.Text = "□";
            btnMaximize.UseVisualStyleBackColor = true;
            btnMaximize.Click += btnMaximize_Click;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.BackColor = Color.FromArgb(37, 45, 62);
            btnClose.Cursor = Cursors.Hand;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatAppearance.MouseDownBackColor = Color.FromArgb(170, 40, 50);
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 55, 65);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Microsoft JhengHei UI", 12F);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(1210, 9);
            btnClose.Margin = new Padding(0);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(40, 36);
            btnClose.TabIndex = 1;
            btnClose.Text = "×";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // lbSystemTitle
            // 
            lbSystemTitle.AutoSize = true;
            lbSystemTitle.Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Bold);
            lbSystemTitle.ForeColor = Color.White;
            lbSystemTitle.Location = new Point(20, 17);
            lbSystemTitle.Margin = new Padding(0);
            lbSystemTitle.Name = "lbSystemTitle";
            lbSystemTitle.Size = new Size(201, 20);
            lbSystemTitle.TabIndex = 0;
            lbSystemTitle.Text = "互動式函數與座標學習系統";
            lbSystemTitle.MouseDown += pnlHeader_MouseDown;
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(24, 31, 45);
            pnlSidebar.Controls.Add(btnTeacher);
            pnlSidebar.Controls.Add(btnStudent);
            pnlSidebar.Controls.Add(btnHome);
            pnlSidebar.Controls.Add(lbSidebarTitle);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 55);
            pnlSidebar.Margin = new Padding(0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Padding = new Padding(10, 15, 10, 10);
            pnlSidebar.Size = new Size(220, 795);
            pnlSidebar.TabIndex = 1;
            // 
            // btnTeacher
            // 
            btnTeacher.BackColor = Color.FromArgb(24, 31, 45);
            btnTeacher.Cursor = Cursors.Hand;
            btnTeacher.Dock = DockStyle.Top;
            btnTeacher.FlatAppearance.BorderSize = 0;
            btnTeacher.FlatAppearance.MouseDownBackColor = Color.FromArgb(32, 73, 120);
            btnTeacher.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 55, 75);
            btnTeacher.FlatStyle = FlatStyle.Flat;
            btnTeacher.Font = new Font("Microsoft JhengHei UI", 11F, FontStyle.Bold);
            btnTeacher.ForeColor = Color.FromArgb(190, 200, 215);
            btnTeacher.Location = new Point(10, 166);
            btnTeacher.Margin = new Padding(0, 5, 0, 5);
            btnTeacher.Name = "btnTeacher";
            btnTeacher.Padding = new Padding(15, 0, 0, 0);
            btnTeacher.Size = new Size(200, 48);
            btnTeacher.TabIndex = 2;
            btnTeacher.Text = "教師管理";
            btnTeacher.TextAlign = ContentAlignment.MiddleLeft;
            btnTeacher.UseVisualStyleBackColor = false;
            btnTeacher.Click += btnTeacher_Click;
            // 
            // btnStudent
            // 
            btnStudent.BackColor = Color.FromArgb(24, 31, 45);
            btnStudent.Cursor = Cursors.Hand;
            btnStudent.Dock = DockStyle.Top;
            btnStudent.FlatAppearance.BorderSize = 0;
            btnStudent.FlatAppearance.MouseDownBackColor = Color.FromArgb(32, 73, 120);
            btnStudent.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 112, 175);
            btnStudent.FlatStyle = FlatStyle.Flat;
            btnStudent.Font = new Font("Microsoft JhengHei UI", 11F, FontStyle.Bold);
            btnStudent.ForeColor = Color.FromArgb(230, 235, 245);
            btnStudent.Location = new Point(10, 118);
            btnStudent.Margin = new Padding(0, 5, 0, 5);
            btnStudent.Name = "btnStudent";
            btnStudent.Padding = new Padding(15, 0, 0, 0);
            btnStudent.Size = new Size(200, 48);
            btnStudent.TabIndex = 1;
            btnStudent.Text = "學生學習";
            btnStudent.TextAlign = ContentAlignment.MiddleLeft;
            btnStudent.UseVisualStyleBackColor = false;
            btnStudent.Click += btnStudent_Click;
            // 
            // btnHome
            // 
            btnHome.BackColor = Color.FromArgb(42, 91, 145);
            btnHome.Cursor = Cursors.Hand;
            btnHome.Dock = DockStyle.Top;
            btnHome.FlatAppearance.BorderSize = 0;
            btnHome.FlatAppearance.MouseDownBackColor = Color.FromArgb(32, 73, 120);
            btnHome.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 112, 175);
            btnHome.FlatStyle = FlatStyle.Flat;
            btnHome.Font = new Font("Microsoft JhengHei UI", 11F, FontStyle.Bold);
            btnHome.ForeColor = Color.FromArgb(230, 235, 245);
            btnHome.Location = new Point(10, 70);
            btnHome.Margin = new Padding(0, 5, 0, 5);
            btnHome.Name = "btnHome";
            btnHome.Padding = new Padding(15, 0, 0, 0);
            btnHome.Size = new Size(200, 48);
            btnHome.TabIndex = 3;
            btnHome.Text = "首頁";
            btnHome.TextAlign = ContentAlignment.MiddleLeft;
            btnHome.UseVisualStyleBackColor = false;
            btnHome.Click += btnHome_Click;
            // 
            // lbSidebarTitle
            // 
            lbSidebarTitle.BackColor = Color.Transparent;
            lbSidebarTitle.Dock = DockStyle.Top;
            lbSidebarTitle.Font = new Font("Microsoft JhengHei UI", 15F, FontStyle.Bold);
            lbSidebarTitle.ForeColor = Color.FromArgb(230, 235, 245);
            lbSidebarTitle.Location = new Point(10, 15);
            lbSidebarTitle.Margin = new Padding(0, 0, 0, 15);
            lbSidebarTitle.Name = "lbSidebarTitle";
            lbSidebarTitle.Padding = new Padding(10, 0, 0, 0);
            lbSidebarTitle.Size = new Size(200, 55);
            lbSidebarTitle.TabIndex = 0;
            lbSidebarTitle.Text = "學習系統";
            lbSidebarTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlContent
            // 
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(220, 55);
            pnlContent.Margin = new Padding(0);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(10);
            pnlContent.Size = new Size(1060, 795);
            pnlContent.TabIndex = 2;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 34, 45);
            ClientSize = new Size(1280, 850);
            Controls.Add(pnlContent);
            Controls.Add(pnlSidebar);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.None;
            MinimumSize = new Size(1100, 750);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "互動式函數與座標學習系統";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlSidebar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lbSystemTitle;
        private Button btnMaximize;
        private Button btnClose;
        private Button btnMinimize;
        private Panel pnlSidebar;
        private Panel pnlContent;
        private Button btnStudent;
        private Label lbSidebarTitle;
        private Button btnTeacher;
        private Button btnHome;
    }
}