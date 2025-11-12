namespace View.UserControls
{
    partial class UCEvidencije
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            cbKustosi = new ComboBox();
            cbPosetioci = new ComboBox();
            btnPretrazi = new Button();
            btnResetuj = new Button();
            dgvEvidencije = new DataGridView();
            btnPrikazi = new Button();
            label2 = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvEvidencije).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(34, 19);
            label1.Name = "label1";
            label1.Size = new Size(178, 28);
            label1.TabIndex = 0;
            label1.Text = "Kriterijum pretrage";
            // 
            // cbKustosi
            // 
            cbKustosi.DropDownStyle = ComboBoxStyle.DropDownList;
            cbKustosi.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            cbKustosi.FormattingEnabled = true;
            cbKustosi.Location = new Point(93, 69);
            cbKustosi.Name = "cbKustosi";
            cbKustosi.Size = new Size(151, 28);
            cbKustosi.TabIndex = 1;
            // 
            // cbPosetioci
            // 
            cbPosetioci.DropDownStyle = ComboBoxStyle.DropDownList;
            cbPosetioci.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            cbPosetioci.FormattingEnabled = true;
            cbPosetioci.Location = new Point(93, 108);
            cbPosetioci.Name = "cbPosetioci";
            cbPosetioci.Size = new Size(151, 28);
            cbPosetioci.TabIndex = 2;
            // 
            // btnPretrazi
            // 
            btnPretrazi.Location = new Point(281, 72);
            btnPretrazi.Name = "btnPretrazi";
            btnPretrazi.Size = new Size(94, 29);
            btnPretrazi.TabIndex = 3;
            btnPretrazi.Text = "Pretrazi";
            btnPretrazi.UseVisualStyleBackColor = true;
            btnPretrazi.Click += btnPretrazi_Click;
            // 
            // btnResetuj
            // 
            btnResetuj.Location = new Point(281, 107);
            btnResetuj.Name = "btnResetuj";
            btnResetuj.Size = new Size(94, 29);
            btnResetuj.TabIndex = 4;
            btnResetuj.Text = "Resetuj";
            btnResetuj.UseVisualStyleBackColor = true;
            btnResetuj.Click += btnResetuj_Click;
            // 
            // dgvEvidencije
            // 
            dgvEvidencije.AllowUserToAddRows = false;
            dgvEvidencije.AllowUserToDeleteRows = false;
            dgvEvidencije.AllowUserToResizeRows = false;
            dgvEvidencije.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEvidencije.Location = new Point(35, 165);
            dgvEvidencije.Name = "dgvEvidencije";
            dgvEvidencije.RowHeadersWidth = 51;
            dgvEvidencije.Size = new Size(623, 292);
            dgvEvidencije.TabIndex = 5;
            // 
            // btnPrikazi
            // 
            btnPrikazi.Location = new Point(474, 130);
            btnPrikazi.Name = "btnPrikazi";
            btnPrikazi.Size = new Size(184, 29);
            btnPrikazi.TabIndex = 6;
            btnPrikazi.Text = "Prikazi evidenciju";
            btnPrikazi.UseVisualStyleBackColor = true;
            btnPrikazi.Click += btnPrikazi_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(35, 72);
            label2.Name = "label2";
            label2.Size = new Size(52, 20);
            label2.TabIndex = 7;
            label2.Text = "Kustos";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 111);
            label3.Name = "label3";
            label3.Size = new Size(67, 20);
            label3.TabIndex = 8;
            label3.Text = "Posetilac";
            // 
            // UCEvidencije
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnPrikazi);
            Controls.Add(dgvEvidencije);
            Controls.Add(btnResetuj);
            Controls.Add(btnPretrazi);
            Controls.Add(cbPosetioci);
            Controls.Add(cbKustosi);
            Controls.Add(label1);
            Name = "UCEvidencije";
            Size = new Size(941, 483);
            ((System.ComponentModel.ISupportInitialize)dgvEvidencije).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        public Label label1;
        public ComboBox cbKustosi;
        public ComboBox cbPosetioci;
        public Button btnPretrazi;
        public Button btnResetuj;
        public DataGridView dgvEvidencije;
        private Button btnPrikazi;
        private Label label2;
        private Label label3;
    }
}
