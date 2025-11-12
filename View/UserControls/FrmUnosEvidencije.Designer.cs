namespace View.UserControls
{
    partial class FrmUnosEvidencije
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
            gbUnosEvidencije = new GroupBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnObrisi = new Button();
            btnDodaj = new Button();
            label11 = new Label();
            numericOcena = new NumericUpDown();
            label10 = new Label();
            label9 = new Label();
            cbDodatniMaterijal = new ComboBox();
            cbPostavka = new ComboBox();
            dateTimePicker1 = new DateTimePicker();
            dateTimePicker2 = new DateTimePicker();
            dataGridView1 = new DataGridView();
            cbKustos = new ComboBox();
            cbPosetilac = new ComboBox();
            btnSacuvaj = new Button();
            btnOtkazi = new Button();
            gbUnosEvidencije.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericOcena).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // gbUnosEvidencije
            // 
            gbUnosEvidencije.Controls.Add(label4);
            gbUnosEvidencije.Controls.Add(label3);
            gbUnosEvidencije.Controls.Add(label2);
            gbUnosEvidencije.Controls.Add(label1);
            gbUnosEvidencije.Controls.Add(btnObrisi);
            gbUnosEvidencije.Controls.Add(btnDodaj);
            gbUnosEvidencije.Controls.Add(label11);
            gbUnosEvidencije.Controls.Add(numericOcena);
            gbUnosEvidencije.Controls.Add(label10);
            gbUnosEvidencije.Controls.Add(label9);
            gbUnosEvidencije.Controls.Add(cbDodatniMaterijal);
            gbUnosEvidencije.Controls.Add(cbPostavka);
            gbUnosEvidencije.Controls.Add(dateTimePicker1);
            gbUnosEvidencije.Controls.Add(dateTimePicker2);
            gbUnosEvidencije.Controls.Add(dataGridView1);
            gbUnosEvidencije.Controls.Add(cbKustos);
            gbUnosEvidencije.Controls.Add(cbPosetilac);
            gbUnosEvidencije.Location = new Point(12, 23);
            gbUnosEvidencije.Name = "gbUnosEvidencije";
            gbUnosEvidencije.Size = new Size(731, 459);
            gbUnosEvidencije.TabIndex = 0;
            gbUnosEvidencije.TabStop = false;
            gbUnosEvidencije.Text = "Unesi novu evidenciju";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(535, 90);
            label4.Name = "label4";
            label4.Size = new Size(126, 20);
            label4.TabIndex = 37;
            label4.Text = "Dodatni materijal";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(535, 23);
            label3.Name = "label3";
            label3.Size = new Size(66, 20);
            label3.TabIndex = 36;
            label3.Text = "Postavka";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(27, 120);
            label2.Name = "label2";
            label2.Size = new Size(67, 20);
            label2.TabIndex = 35;
            label2.Text = "Posetilac";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(27, 53);
            label1.Name = "label1";
            label1.Size = new Size(52, 20);
            label1.TabIndex = 34;
            label1.Text = "Kustos";
            // 
            // btnObrisi
            // 
            btnObrisi.Location = new Point(594, 159);
            btnObrisi.Name = "btnObrisi";
            btnObrisi.Size = new Size(131, 34);
            btnObrisi.TabIndex = 33;
            btnObrisi.Text = "Obrisi stavku";
            btnObrisi.UseVisualStyleBackColor = true;
            btnObrisi.Click += btnObrisi_Click;
            // 
            // btnDodaj
            // 
            btnDodaj.Location = new Point(455, 159);
            btnDodaj.Name = "btnDodaj";
            btnDodaj.Size = new Size(133, 34);
            btnDodaj.TabIndex = 31;
            btnDodaj.Text = "Dodaj stavku";
            btnDodaj.UseVisualStyleBackColor = true;
            btnDodaj.Click += btnDodaj_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(304, 115);
            label11.Name = "label11";
            label11.Size = new Size(51, 20);
            label11.TabIndex = 30;
            label11.Text = "Ocena";
            // 
            // numericOcena
            // 
            numericOcena.Location = new Point(367, 113);
            numericOcena.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            numericOcena.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericOcena.Name = "numericOcena";
            numericOcena.Size = new Size(150, 27);
            numericOcena.TabIndex = 29;
            numericOcena.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(249, 53);
            label10.Name = "label10";
            label10.Size = new Size(106, 20);
            label10.TabIndex = 28;
            label10.Text = "Vreme dolaska";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(249, 85);
            label9.Name = "label9";
            label9.Size = new Size(106, 20);
            label9.TabIndex = 27;
            label9.Text = "Vreme odlaska";
            // 
            // cbDodatniMaterijal
            // 
            cbDodatniMaterijal.DropDownStyle = ComboBoxStyle.DropDownList;
            cbDodatniMaterijal.FormattingEnabled = true;
            cbDodatniMaterijal.Items.AddRange(new object[] { "da", "ne" });
            cbDodatniMaterijal.Location = new Point(536, 112);
            cbDodatniMaterijal.Name = "cbDodatniMaterijal";
            cbDodatniMaterijal.Size = new Size(151, 28);
            cbDodatniMaterijal.TabIndex = 26;
            // 
            // cbPostavka
            // 
            cbPostavka.DropDownStyle = ComboBoxStyle.DropDownList;
            cbPostavka.FormattingEnabled = true;
            cbPostavka.Location = new Point(535, 45);
            cbPostavka.Name = "cbPostavka";
            cbPostavka.Size = new Size(151, 28);
            cbPostavka.TabIndex = 25;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Format = DateTimePickerFormat.Time;
            dateTimePicker1.Location = new Point(367, 46);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.ShowUpDown = true;
            dateTimePicker1.Size = new Size(150, 27);
            dateTimePicker1.TabIndex = 23;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Format = DateTimePickerFormat.Time;
            dateTimePicker2.Location = new Point(367, 80);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.ShowUpDown = true;
            dateTimePicker2.Size = new Size(150, 27);
            dateTimePicker2.TabIndex = 24;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(6, 199);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(719, 254);
            dataGridView1.TabIndex = 3;
            // 
            // cbKustos
            // 
            cbKustos.DropDownStyle = ComboBoxStyle.DropDownList;
            cbKustos.FormattingEnabled = true;
            cbKustos.Location = new Point(27, 82);
            cbKustos.Name = "cbKustos";
            cbKustos.Size = new Size(194, 28);
            cbKustos.TabIndex = 1;
            // 
            // cbPosetilac
            // 
            cbPosetilac.DropDownStyle = ComboBoxStyle.DropDownList;
            cbPosetilac.FormattingEnabled = true;
            cbPosetilac.Location = new Point(27, 146);
            cbPosetilac.Name = "cbPosetilac";
            cbPosetilac.Size = new Size(194, 28);
            cbPosetilac.TabIndex = 2;
            // 
            // btnSacuvaj
            // 
            btnSacuvaj.Location = new Point(216, 497);
            btnSacuvaj.Name = "btnSacuvaj";
            btnSacuvaj.Size = new Size(125, 56);
            btnSacuvaj.TabIndex = 36;
            btnSacuvaj.Text = "Sacuvaj evidenciju";
            btnSacuvaj.UseVisualStyleBackColor = true;
            btnSacuvaj.Click += btnSacuvaj_Click;
            // 
            // btnOtkazi
            // 
            btnOtkazi.Location = new Point(358, 500);
            btnOtkazi.Name = "btnOtkazi";
            btnOtkazi.Size = new Size(125, 50);
            btnOtkazi.TabIndex = 37;
            btnOtkazi.Text = "Otkazi";
            btnOtkazi.UseVisualStyleBackColor = true;
            btnOtkazi.Click += btnOtkazi_Click;
            // 
            // FrmUnosEvidencije
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(752, 580);
            Controls.Add(btnOtkazi);
            Controls.Add(gbUnosEvidencije);
            Controls.Add(btnSacuvaj);
            Name = "FrmUnosEvidencije";
            Text = "FrmUnosEvidencije";
            gbUnosEvidencije.ResumeLayout(false);
            gbUnosEvidencije.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericOcena).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        public GroupBox gbUnosEvidencije;
        public ComboBox cbKustos;
        public ComboBox cbPosetilac;
        public DataGridView dataGridView1;
        public Label label11;
        public NumericUpDown numericOcena;
        public Label label10;
        public Label label9;
        public ComboBox cbDodatniMaterijal;
        public ComboBox cbPostavka;
        public DateTimePicker dateTimePicker1;
        public DateTimePicker dateTimePicker2;
        public Label label2;
        public Label label1;
        public Button btnObrisi;
        public Button btnDodaj;
        public Button btnSacuvaj;
        public Button btnOtkazi;
        private Label label3;
        private Label label4;
    }
}