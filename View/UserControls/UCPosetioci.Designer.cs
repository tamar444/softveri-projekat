namespace View.UserControls
{
    partial class UCPosetioci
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
            btnIzmeni = new Button();
            dgvPosetioci = new DataGridView();
            btnResetuj = new Button();
            btnPretrazi = new Button();
            cbKriterijum = new ComboBox();
            label1 = new Label();
            txtPretrazi = new TextBox();
            btnObrisi = new Button();
            groupBox1 = new GroupBox();
            cbKategorija = new ComboBox();
            txtEmail = new TextBox();
            txtPrezime = new TextBox();
            txtIme = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            btnSacuvajIzmene = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPosetioci).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // btnIzmeni
            // 
            btnIzmeni.Location = new Point(111, 457);
            btnIzmeni.Name = "btnIzmeni";
            btnIzmeni.Size = new Size(138, 30);
            btnIzmeni.TabIndex = 13;
            btnIzmeni.Text = "Izmeni posetioca";
            btnIzmeni.UseVisualStyleBackColor = true;
            btnIzmeni.Click += btnIzmeni_Click;
            // 
            // dgvPosetioci
            // 
            dgvPosetioci.AllowUserToAddRows = false;
            dgvPosetioci.AllowUserToDeleteRows = false;
            dgvPosetioci.AllowUserToOrderColumns = true;
            dgvPosetioci.AllowUserToResizeRows = false;
            dgvPosetioci.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPosetioci.Location = new Point(22, 159);
            dgvPosetioci.Name = "dgvPosetioci";
            dgvPosetioci.RowHeadersWidth = 51;
            dgvPosetioci.Size = new Size(536, 292);
            dgvPosetioci.TabIndex = 12;
            // 
            // btnResetuj
            // 
            btnResetuj.Location = new Point(357, 100);
            btnResetuj.Name = "btnResetuj";
            btnResetuj.Size = new Size(94, 29);
            btnResetuj.TabIndex = 11;
            btnResetuj.Text = "Resetuj";
            btnResetuj.UseVisualStyleBackColor = true;
            btnResetuj.Click += btnResetuj_Click;
            // 
            // btnPretrazi
            // 
            btnPretrazi.Location = new Point(357, 65);
            btnPretrazi.Name = "btnPretrazi";
            btnPretrazi.Size = new Size(94, 29);
            btnPretrazi.TabIndex = 10;
            btnPretrazi.Text = "Pretrazi";
            btnPretrazi.UseVisualStyleBackColor = true;
            btnPretrazi.Click += btnPretrazi_Click;
            // 
            // cbKriterijum
            // 
            cbKriterijum.DropDownStyle = ComboBoxStyle.DropDownList;
            cbKriterijum.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            cbKriterijum.FormattingEnabled = true;
            cbKriterijum.Items.AddRange(new object[] { "Ime", "Prezime", "Email" });
            cbKriterijum.Location = new Point(21, 66);
            cbKriterijum.Name = "cbKriterijum";
            cbKriterijum.Size = new Size(151, 28);
            cbKriterijum.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(21, 13);
            label1.Name = "label1";
            label1.Size = new Size(178, 28);
            label1.TabIndex = 7;
            label1.Text = "Kriterijum pretrage";
            // 
            // txtPretrazi
            // 
            txtPretrazi.Location = new Point(190, 67);
            txtPretrazi.Name = "txtPretrazi";
            txtPretrazi.Size = new Size(150, 27);
            txtPretrazi.TabIndex = 14;
            // 
            // btnObrisi
            // 
            btnObrisi.Location = new Point(255, 458);
            btnObrisi.Name = "btnObrisi";
            btnObrisi.Size = new Size(138, 29);
            btnObrisi.TabIndex = 15;
            btnObrisi.Text = "Obrisi posetioca";
            btnObrisi.UseVisualStyleBackColor = true;
            btnObrisi.Click += btnObrisi_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cbKategorija);
            groupBox1.Controls.Add(txtEmail);
            groupBox1.Controls.Add(txtPrezime);
            groupBox1.Controls.Add(txtIme);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(btnSacuvajIzmene);
            groupBox1.Location = new Point(578, 65);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(298, 386);
            groupBox1.TabIndex = 16;
            groupBox1.TabStop = false;
            groupBox1.Text = "Podaci o korisniku";
            // 
            // cbKategorija
            // 
            cbKategorija.DropDownStyle = ComboBoxStyle.DropDownList;
            cbKategorija.FormattingEnabled = true;
            cbKategorija.Location = new Point(121, 204);
            cbKategorija.Name = "cbKategorija";
            cbKategorija.Size = new Size(151, 28);
            cbKategorija.TabIndex = 25;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(121, 157);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(151, 27);
            txtEmail.TabIndex = 24;
            // 
            // txtPrezime
            // 
            txtPrezime.Location = new Point(121, 117);
            txtPrezime.Name = "txtPrezime";
            txtPrezime.Size = new Size(151, 27);
            txtPrezime.TabIndex = 23;
            // 
            // txtIme
            // 
            txtIme.Location = new Point(121, 77);
            txtIme.Name = "txtIme";
            txtIme.Size = new Size(151, 27);
            txtIme.TabIndex = 22;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(20, 207);
            label5.Name = "label5";
            label5.Size = new Size(78, 20);
            label5.TabIndex = 21;
            label5.Text = "Kategorija";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(20, 164);
            label4.Name = "label4";
            label4.Size = new Size(46, 20);
            label4.TabIndex = 20;
            label4.Text = "Email";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 120);
            label3.Name = "label3";
            label3.Size = new Size(62, 20);
            label3.TabIndex = 19;
            label3.Text = "Prezime";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 77);
            label2.Name = "label2";
            label2.Size = new Size(34, 20);
            label2.TabIndex = 18;
            label2.Text = "Ime";
            // 
            // btnSacuvajIzmene
            // 
            btnSacuvajIzmene.Location = new Point(77, 340);
            btnSacuvajIzmene.Name = "btnSacuvajIzmene";
            btnSacuvajIzmene.Size = new Size(126, 29);
            btnSacuvajIzmene.TabIndex = 17;
            btnSacuvajIzmene.Text = "Sacuvaj izmene";
            btnSacuvajIzmene.UseVisualStyleBackColor = true;
            btnSacuvajIzmene.Click += btnSacuvajIzmene_Click;
            // 
            // UCPosetioci
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(groupBox1);
            Controls.Add(btnObrisi);
            Controls.Add(txtPretrazi);
            Controls.Add(btnIzmeni);
            Controls.Add(dgvPosetioci);
            Controls.Add(btnResetuj);
            Controls.Add(btnPretrazi);
            Controls.Add(cbKriterijum);
            Controls.Add(label1);
            Name = "UCPosetioci";
            Size = new Size(914, 512);
            ((System.ComponentModel.ISupportInitialize)dgvPosetioci).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        public Button btnIzmeni;
        public DataGridView dgvPosetioci;
        public Button btnResetuj;
        public Button btnPretrazi;
        public ComboBox cbPosetioci;
        public ComboBox cbKriterijum;
        public Label label1;
        public TextBox txtPretrazi;
        public Button btnObrisi;
        public GroupBox groupBox1;
        public Button btnSacuvajIzmene;
        public Label label4;
        public Label label3;
        public Label label2;
        public ComboBox cbKategorija;
        public TextBox txtEmail;
        public TextBox txtPrezime;
        public TextBox txtIme;
        public Label label5;

    }
}
