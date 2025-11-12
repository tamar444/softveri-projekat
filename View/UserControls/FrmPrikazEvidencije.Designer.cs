namespace View
{
    partial class FrmPrikazEvidencije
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
            gbEvidencija = new GroupBox();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            textBox4 = new TextBox();
            textBox3 = new TextBox();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            gbStavke = new GroupBox();
            label13 = new Label();
            label12 = new Label();
            label11 = new Label();
            numericOcena = new NumericUpDown();
            btnObrisi = new Button();
            btnIzmeni = new Button();
            btnDodaj = new Button();
            label10 = new Label();
            label9 = new Label();
            cbDodatniMaterijal = new ComboBox();
            cbPostavka = new ComboBox();
            dateTimePicker1 = new DateTimePicker();
            dateTimePicker2 = new DateTimePicker();
            dataGridView1 = new DataGridView();
            btnSacuvajSve = new Button();
            btnOtkaziPromene = new Button();
            gbEvidencija.SuspendLayout();
            gbStavke.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericOcena).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // gbEvidencija
            // 
            gbEvidencija.BackColor = Color.MistyRose;
            gbEvidencija.Controls.Add(label8);
            gbEvidencija.Controls.Add(label7);
            gbEvidencija.Controls.Add(label6);
            gbEvidencija.Controls.Add(label5);
            gbEvidencija.Controls.Add(textBox4);
            gbEvidencija.Controls.Add(textBox3);
            gbEvidencija.Controls.Add(textBox2);
            gbEvidencija.Controls.Add(textBox1);
            gbEvidencija.Controls.Add(label4);
            gbEvidencija.Controls.Add(label3);
            gbEvidencija.Controls.Add(label2);
            gbEvidencija.Controls.Add(label1);
            gbEvidencija.Location = new Point(49, 48);
            gbEvidencija.Name = "gbEvidencija";
            gbEvidencija.Size = new Size(354, 416);
            gbEvidencija.TabIndex = 0;
            gbEvidencija.TabStop = false;
            gbEvidencija.Text = "Evidencija posete";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(142, 262);
            label8.Name = "label8";
            label8.Size = new Size(50, 20);
            label8.TabIndex = 11;
            label8.Text = "label8";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(142, 221);
            label7.Name = "label7";
            label7.Size = new Size(50, 20);
            label7.TabIndex = 10;
            label7.Text = "label7";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label6.Location = new Point(35, 262);
            label6.Name = "label6";
            label6.Size = new Size(68, 20);
            label6.TabIndex = 9;
            label6.Text = "Posetilac";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label5.Location = new Point(35, 221);
            label5.Name = "label5";
            label5.Size = new Size(53, 20);
            label5.TabIndex = 8;
            label5.Text = "Kustos";
            // 
            // textBox4
            // 
            textBox4.Location = new Point(172, 168);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(125, 27);
            textBox4.TabIndex = 7;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(172, 124);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(125, 27);
            textBox3.TabIndex = 6;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(172, 77);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(125, 27);
            textBox2.TabIndex = 5;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(172, 34);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label4.Location = new Point(19, 168);
            label4.Name = "label4";
            label4.Size = new Size(116, 20);
            label4.TabIndex = 3;
            label4.Text = "Prosecna ocena";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label3.Location = new Point(19, 124);
            label3.Name = "label3";
            label3.Size = new Size(120, 20);
            label3.TabIndex = 2;
            label3.Text = "Ukupno trajanje";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label2.Location = new Point(19, 80);
            label2.Name = "label2";
            label2.Size = new Size(104, 20);
            label2.TabIndex = 1;
            label2.Text = "Datum posete";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label1.Location = new Point(19, 37);
            label1.Name = "label1";
            label1.Size = new Size(97, 20);
            label1.TabIndex = 0;
            label1.Text = "ID Evidencije";
            // 
            // gbStavke
            // 
            gbStavke.BackColor = Color.MistyRose;
            gbStavke.Controls.Add(label13);
            gbStavke.Controls.Add(label12);
            gbStavke.Controls.Add(label11);
            gbStavke.Controls.Add(numericOcena);
            gbStavke.Controls.Add(btnObrisi);
            gbStavke.Controls.Add(btnIzmeni);
            gbStavke.Controls.Add(btnDodaj);
            gbStavke.Controls.Add(label10);
            gbStavke.Controls.Add(label9);
            gbStavke.Controls.Add(cbDodatniMaterijal);
            gbStavke.Controls.Add(cbPostavka);
            gbStavke.Controls.Add(dateTimePicker1);
            gbStavke.Controls.Add(dateTimePicker2);
            gbStavke.Controls.Add(dataGridView1);
            gbStavke.Location = new Point(435, 48);
            gbStavke.Name = "gbStavke";
            gbStavke.Size = new Size(480, 494);
            gbStavke.TabIndex = 1;
            gbStavke.TabStop = false;
            gbStavke.Text = "Stavke evidencije";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(301, 326);
            label13.Name = "label13";
            label13.Size = new Size(126, 20);
            label13.TabIndex = 38;
            label13.Text = "Dodatni materijal";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(301, 272);
            label12.Name = "label12";
            label12.Size = new Size(66, 20);
            label12.TabIndex = 37;
            label12.Text = "Postavka";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(65, 345);
            label11.Name = "label11";
            label11.Size = new Size(51, 20);
            label11.TabIndex = 22;
            label11.Text = "Ocena";
            // 
            // numericOcena
            // 
            numericOcena.Location = new Point(128, 343);
            numericOcena.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            numericOcena.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericOcena.Name = "numericOcena";
            numericOcena.Size = new Size(150, 27);
            numericOcena.TabIndex = 21;
            numericOcena.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnObrisi
            // 
            btnObrisi.Location = new Point(301, 409);
            btnObrisi.Name = "btnObrisi";
            btnObrisi.Size = new Size(131, 34);
            btnObrisi.TabIndex = 20;
            btnObrisi.Text = "Obrisi stavku";
            btnObrisi.UseVisualStyleBackColor = true;
            btnObrisi.Click += btnObrisi_Click;
            // 
            // btnIzmeni
            // 
            btnIzmeni.Location = new Point(169, 409);
            btnIzmeni.Name = "btnIzmeni";
            btnIzmeni.Size = new Size(126, 34);
            btnIzmeni.TabIndex = 19;
            btnIzmeni.Text = "Izmeni stavku";
            btnIzmeni.UseVisualStyleBackColor = true;
            btnIzmeni.Click += btnIzmeni_Click;
            // 
            // btnDodaj
            // 
            btnDodaj.Location = new Point(30, 409);
            btnDodaj.Name = "btnDodaj";
            btnDodaj.Size = new Size(133, 34);
            btnDodaj.TabIndex = 18;
            btnDodaj.Text = "Dodaj stavku";
            btnDodaj.UseVisualStyleBackColor = true;
            btnDodaj.Click += btnDodaj_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(10, 283);
            label10.Name = "label10";
            label10.Size = new Size(106, 20);
            label10.TabIndex = 17;
            label10.Text = "Vreme dolaska";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(10, 315);
            label9.Name = "label9";
            label9.Size = new Size(106, 20);
            label9.TabIndex = 16;
            label9.Text = "Vreme odlaska";
            // 
            // cbDodatniMaterijal
            // 
            cbDodatniMaterijal.DropDownStyle = ComboBoxStyle.DropDownList;
            cbDodatniMaterijal.FormattingEnabled = true;
            cbDodatniMaterijal.Items.AddRange(new object[] { "da", "ne" });
            cbDodatniMaterijal.Location = new Point(301, 349);
            cbDodatniMaterijal.Name = "cbDodatniMaterijal";
            cbDodatniMaterijal.Size = new Size(151, 28);
            cbDodatniMaterijal.TabIndex = 15;
            // 
            // cbPostavka
            // 
            cbPostavka.DropDownStyle = ComboBoxStyle.DropDownList;
            cbPostavka.FormattingEnabled = true;
            cbPostavka.Location = new Point(301, 295);
            cbPostavka.Name = "cbPostavka";
            cbPostavka.Size = new Size(151, 28);
            cbPostavka.TabIndex = 14;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Format = DateTimePickerFormat.Time;
            dateTimePicker1.Location = new Point(128, 276);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.ShowUpDown = true;
            dateTimePicker1.Size = new Size(150, 27);
            dateTimePicker1.TabIndex = 12;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Format = DateTimePickerFormat.Time;
            dateTimePicker2.Location = new Point(128, 310);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.ShowUpDown = true;
            dateTimePicker2.Size = new Size(150, 27);
            dateTimePicker2.TabIndex = 13;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(10, 31);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(464, 232);
            dataGridView1.TabIndex = 0;
            // 
            // btnSacuvajSve
            // 
            btnSacuvajSve.Location = new Point(49, 484);
            btnSacuvajSve.Name = "btnSacuvajSve";
            btnSacuvajSve.Size = new Size(150, 58);
            btnSacuvajSve.TabIndex = 2;
            btnSacuvajSve.Text = "Sacuvaj promene";
            btnSacuvajSve.UseVisualStyleBackColor = true;
            btnSacuvajSve.Click += btnSacuvajSve_Click;
            // 
            // btnOtkaziPromene
            // 
            btnOtkaziPromene.Location = new Point(221, 484);
            btnOtkaziPromene.Name = "btnOtkaziPromene";
            btnOtkaziPromene.Size = new Size(150, 58);
            btnOtkaziPromene.TabIndex = 3;
            btnOtkaziPromene.Text = "Otkazi";
            btnOtkaziPromene.UseVisualStyleBackColor = true;
            btnOtkaziPromene.Click += btnOtkaziPromene_Click;
            // 
            // FrmPrikazEvidencije
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(953, 645);
            Controls.Add(btnOtkaziPromene);
            Controls.Add(btnSacuvajSve);
            Controls.Add(gbStavke);
            Controls.Add(gbEvidencija);
            Name = "FrmPrikazEvidencije";
            Text = "FrmPrikazEvidencije";
            gbEvidencija.ResumeLayout(false);
            gbEvidencija.PerformLayout();
            gbStavke.ResumeLayout(false);
            gbStavke.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericOcena).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        public GroupBox gbEvidencija;
        public Label label4;
        public Label label3;
        public Label label2;
        public Label label1;
        public TextBox textBox4;
        public TextBox textBox3;
        public TextBox textBox2;
        public TextBox textBox1;
        public GroupBox gbStavke;
        public DataGridView dataGridView1;
        public Label label6;
        public Label label5;
        public Label label8;
        public Label label7;
        public DateTimePicker dateTimePicker1;
        public DateTimePicker dateTimePicker2;
        public Label label10;
        public Label label9;
        public ComboBox cbDodatniMaterijal;
        public ComboBox cbPostavka;
        public Button btnObrisi;
        public Button btnIzmeni;
        public Button btnDodaj;
        public Button btnSacuvajSve;
        public Button btnOtkaziPromene;
        public Label label11;
        public NumericUpDown numericOcena;
        private Label label12;
        private Label label13;
    }
}