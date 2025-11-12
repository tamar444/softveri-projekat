namespace View
{
    partial class FrmMain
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
            panelBoard = new Panel();
            panel1 = new Panel();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            panelMain = new Panel();
            panelHeader = new Panel();
            btnExit = new Button();
            lblKategorija = new Label();
            lblEvidencija = new Label();
            lblPosetilac = new Label();
            panelBoard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panelHeader.SuspendLayout();
            SuspendLayout();
            // 
            // panelBoard
            // 
            panelBoard.BackColor = Color.White;
            panelBoard.Controls.Add(panel1);
            panelBoard.Controls.Add(label3);
            panelBoard.Controls.Add(label2);
            panelBoard.Controls.Add(label1);
            panelBoard.Controls.Add(pictureBox1);
            panelBoard.Dock = DockStyle.Left;
            panelBoard.Location = new Point(0, 0);
            panelBoard.Name = "panelBoard";
            panelBoard.Size = new Size(217, 574);
            panelBoard.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.Location = new Point(219, 66);
            panel1.Name = "panel1";
            panel1.Size = new Size(848, 508);
            panel1.TabIndex = 1;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Maroon;
            label3.Location = new Point(12, 243);
            label3.Name = "label3";
            label3.Size = new Size(185, 42);
            label3.TabIndex = 4;
            label3.Text = "label3";
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Maroon;
            label2.Location = new Point(12, 194);
            label2.Name = "label2";
            label2.Size = new Size(199, 49);
            label2.TabIndex = 3;
            label2.Text = "label2";
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Maroon;
            label1.Location = new Point(13, 147);
            label1.Name = "label1";
            label1.Size = new Size(204, 38);
            label1.TabIndex = 2;
            label1.Text = "label1";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.museum_logo;
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(216, 121);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // panelMain
            // 
            panelMain.BackColor = SystemColors.Control;
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(217, 60);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(888, 514);
            panelMain.TabIndex = 2;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.Maroon;
            panelHeader.Controls.Add(btnExit);
            panelHeader.Controls.Add(lblKategorija);
            panelHeader.Controls.Add(lblEvidencija);
            panelHeader.Controls.Add(lblPosetilac);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(217, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(888, 60);
            panelHeader.TabIndex = 1;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.White;
            btnExit.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.ForeColor = Color.Maroon;
            btnExit.Location = new Point(761, 6);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(115, 45);
            btnExit.TabIndex = 0;
            btnExit.Text = "Logout";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // lblKategorija
            // 
            lblKategorija.Cursor = Cursors.Hand;
            lblKategorija.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblKategorija.ForeColor = Color.White;
            lblKategorija.Location = new Point(333, 12);
            lblKategorija.Name = "lblKategorija";
            lblKategorija.Size = new Size(199, 37);
            lblKategorija.TabIndex = 5;
            lblKategorija.Text = "Kategorija posetioca";
            // 
            // lblEvidencija
            // 
            lblEvidencija.Cursor = Cursors.Hand;
            lblEvidencija.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEvidencija.ForeColor = Color.White;
            lblEvidencija.Location = new Point(137, 12);
            lblEvidencija.Name = "lblEvidencija";
            lblEvidencija.Size = new Size(190, 37);
            lblEvidencija.TabIndex = 4;
            lblEvidencija.Text = "Evidencija posete";
            // 
            // lblPosetilac
            // 
            lblPosetilac.Cursor = Cursors.Hand;
            lblPosetilac.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPosetilac.ForeColor = Color.White;
            lblPosetilac.Location = new Point(15, 12);
            lblPosetilac.Name = "lblPosetilac";
            lblPosetilac.Size = new Size(116, 37);
            lblPosetilac.TabIndex = 3;
            lblPosetilac.Text = "Posetilac";
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1105, 574);
            Controls.Add(panelMain);
            Controls.Add(panelHeader);
            Controls.Add(panelBoard);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FrmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Muzej";
            panelBoard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panelHeader.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        public Panel panelBoard;
        public PictureBox pictureBox1;
        public Label label3;
        public Label label2;
        public Label label1;
        public Panel panel1;
        public Panel panelMain;
        public Panel panelHeader;
        public Label lblKategorija;
        public Label lblEvidencija;
        public Label lblPosetilac;
        public Button btnExit;

    }
}