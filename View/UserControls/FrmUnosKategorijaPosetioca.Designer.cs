namespace View.UserControls
{
    partial class FrmUnosKategorijaPosetioca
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
            label1 = new Label();
            label2 = new Label();
            txtNaziv = new TextBox();
            btnSacuvaj = new Button();
            btnOtkazi = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(60, 24);
            label1.Name = "label1";
            label1.Size = new Size(310, 28);
            label1.TabIndex = 0;
            label1.Text = "Unos nove kategorije posetioca";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(60, 90);
            label2.Name = "label2";
            label2.Size = new Size(53, 23);
            label2.TabIndex = 1;
            label2.Text = "Naziv";
            // 
            // txtNaziv
            // 
            txtNaziv.Location = new Point(133, 89);
            txtNaziv.Name = "txtNaziv";
            txtNaziv.Size = new Size(176, 27);
            txtNaziv.TabIndex = 2;
            // 
            // btnSacuvaj
            // 
            btnSacuvaj.BackColor = Color.LightCoral;
            btnSacuvaj.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSacuvaj.Location = new Point(133, 147);
            btnSacuvaj.Name = "btnSacuvaj";
            btnSacuvaj.Size = new Size(127, 47);
            btnSacuvaj.TabIndex = 3;
            btnSacuvaj.Text = "Sacuvaj";
            btnSacuvaj.UseVisualStyleBackColor = false;
            btnSacuvaj.Click += btnSacuvaj_Click;
            // 
            // btnOtkazi
            // 
            btnOtkazi.Location = new Point(148, 200);
            btnOtkazi.Name = "btnOtkazi";
            btnOtkazi.Size = new Size(94, 29);
            btnOtkazi.TabIndex = 4;
            btnOtkazi.Text = "Otkazi";
            btnOtkazi.UseVisualStyleBackColor = true;
            btnOtkazi.Click += btnOtkazi_Click;
            // 
            // FrmUnosKategorijaPosetioca
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MistyRose;
            ClientSize = new Size(458, 287);
            Controls.Add(btnOtkazi);
            Controls.Add(btnSacuvaj);
            Controls.Add(txtNaziv);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmUnosKategorijaPosetioca";
            Text = "FrmUnosSpecijalizacije";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        public TextBox txtNaziv;
        private Button btnSacuvaj;
        private Button btnOtkazi;
    }
}