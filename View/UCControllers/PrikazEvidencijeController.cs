using Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using View;

namespace View.UCControllers
{
    internal class PrikazEvidencijeController
    {
        private FrmPrikazEvidencije form;
        private EvidencijaPosete evidencija;
        private BindingList<Postavka> postavke;
        private double defaultProsecnaOcena;

        public PrikazEvidencijeController(FrmPrikazEvidencije frmPrikazEvidencije, EvidencijaPosete evidencija)
        {
            this.form = frmPrikazEvidencije;
            this.evidencija = evidencija;

            foreach (var stavka in evidencija.Stavke)
            {
                stavka.Postavka = Communication.Instance.PretraziPostavku(new Postavka { IdPostavke = stavka.IdPostavka });
            }

            form.dataGridView1.DataSource = evidencija.Stavke;
            defaultProsecnaOcena = evidencija.ProsecnaOcena ?? 0;

            postavke = new BindingList<Postavka>(Communication.Instance.UcitajPostavke());
            form.cbPostavka.DataSource = postavke;
            form.cbPostavka.SelectedItem = null;

            LoadEvidencijaSettings();
            LoadDgvSettings();
            form.dataGridView1.SelectionChanged += DataGridView1_SelectionChanged;

        }

        internal void DodajStavku()
        {
            if (form.cbPostavka.SelectedItem is not Postavka selectedPostavka)
            {
                MessageBox.Show("Morate odabrati postavku.");
                return;
            }

            if (!TimeOnly.TryParse(form.dateTimePicker1.Value.TimeOfDay.ToString(), out TimeOnly vremeDolaska))
            {
                MessageBox.Show("Unesite validno vreme dolaska.");
                return;
            }

            if (!TimeOnly.TryParse(form.dateTimePicker2.Value.TimeOfDay.ToString(), out TimeOnly vremeOdlaska))
            {
                MessageBox.Show("Unesite validno vreme odlaska.");
                return;
            }

            if (vremeOdlaska <= vremeDolaska)
            {
                MessageBox.Show("Vreme odlaska mora biti posle vremena dolaska!");
                return;
            }

            string dodatniMaterijal = form.cbDodatniMaterijal.SelectedItem?.ToString() ?? "Ne";

          
            int? ocenaPostavke = (int?)form.numericOcena.Value;

            StavkaEvidencije stavka = new StavkaEvidencije
            {
                IdEvidencije = evidencija.IdEvidencijaPosete,
                Postavka = selectedPostavka,
                IdPostavka = selectedPostavka.IdPostavke,
                VremeDolaska = vremeDolaska,
                VremeOdlaska = vremeOdlaska,
                DodatniMaterijal = dodatniMaterijal,
                OcenaPostavke = ocenaPostavke, 
            };

            for (int i = 0; i < evidencija.Stavke.Count; i++)
            {
                if (evidencija.Stavke[i].IdPostavka == stavka.IdPostavka)
                {
                    MessageBox.Show("Ova postavka je već dodata!");
                    return;
                }
            }

            evidencija.Stavke.Add(stavka);
            SrediDgv();
        }

        internal void IzmeniStavku()
        {
            if (form.dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Morate odabrati stavku za izmenu.");
                return;
            }

            if (form.cbPostavka.SelectedItem is not Postavka selectedPostavka)
            {
                MessageBox.Show("Morate odabrati postavku.");
                return;
            }


            if (!TimeOnly.TryParse(form.dateTimePicker1.Value.TimeOfDay.ToString(), out TimeOnly vremeDolaska))
            {
                MessageBox.Show("Unesite validno vreme dolaska.");
                return;
            }


            if (!TimeOnly.TryParse(form.dateTimePicker2.Value.TimeOfDay.ToString(), out TimeOnly vremeOdlaska))
            {
                MessageBox.Show("Unesite validno vreme odlaska.");
                return;
            }

            if (vremeOdlaska <= vremeDolaska)
            {
                MessageBox.Show("Vreme odlaska mora biti posle vremena dolaska!");
                return;
            }

            StavkaEvidencije selectedStavka = (StavkaEvidencije)form.dataGridView1.CurrentRow.DataBoundItem;
            int indexSelectedStavka = form.dataGridView1.CurrentRow.Index;

            string dodatniMaterijal = form.cbDodatniMaterijal.SelectedItem?.ToString() ?? "Ne";

            int? ocenaPostavke = (int?)form.numericOcena.Value;


            selectedStavka.IdPostavka = selectedPostavka.IdPostavke;
            selectedStavka.Postavka = selectedPostavka;
            selectedStavka.VremeDolaska = vremeDolaska;
            selectedStavka.VremeOdlaska = vremeOdlaska;
            selectedStavka.DodatniMaterijal = dodatniMaterijal;
            selectedStavka.OcenaPostavke = ocenaPostavke;
            SrediDgv();
        }
        internal void UkloniStavku()
        {
            if (form.dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Morate odabrati stavku za uklanjanje.");
                return;
            }

            StavkaEvidencije selectedStavka = (StavkaEvidencije)form.dataGridView1.CurrentRow.DataBoundItem;
            evidencija.Stavke.Remove(selectedStavka);
            SrediDgv();
        }

        internal void Otkazi()
        {
            form.Close();
        }

        internal void SacuvajPromene()
        {
            try
            {
                Communication.Instance.PromeniEvidenciju(evidencija);

                //ponovno ucitavanje azuriranih vrendosti
                EvidencijaPosete azuriranaEvidencija = Communication.Instance.PretraziEvidenciju(
                    new EvidencijaPosete { IdEvidencijaPosete = evidencija.IdEvidencijaPosete }
                );

                evidencija.ProsecnaOcena = azuriranaEvidencija.ProsecnaOcena;
                evidencija.UkupnoVreme = azuriranaEvidencija.UkupnoVreme;

                form.textBox3.Text = evidencija.UkupnoVremeFormatted;
                form.textBox4.Text = evidencija.ProsecnaOcena?.ToString("F2") ?? "0.00";

                MessageBox.Show("Izmene sačuvane!", "Operacija uspešno izvršena!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sistem ne može da sačuva promene na evidenciji!\n", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void SrediDgv()
        {
            form.dataGridView1.Refresh();
        }

        private void LoadDgvSettings()
        {
            form.dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            HideColumn("IdStavke");
            HideColumn("IdEvidencije");
            HideColumn("IdPostavka");
            HideColumn("SearchKeyword");
            HideColumn("TableName");
            HideColumn("TableAlias");
            HideColumn("SelectValues");
            HideColumn("IDColumn");

            SetColumnHeader("VremeDolaska", "Vrieme dolaska");
            SetColumnHeader("VremeOdlaska", "Vrieme odlaska");
            SetColumnHeader("DodatniMaterijal", "Dodatni materijal");
            SetColumnHeader("OcenaPostavke", "Ocena");
            SetColumnHeader("TrajanjeObilaska", "Trajanje");
        }

        private void LoadEvidencijaSettings()
        {
            form.textBox1.Text = evidencija.IdEvidencijaPosete.ToString();
            form.textBox2.Text = evidencija.DatumPosete.ToString("dd.MM.yyyy");
            form.textBox3.Text = evidencija.UkupnoVremeFormatted;
            form.textBox4.Text = evidencija.ProsecnaOcena?.ToString("F2") ?? "0.00";
            form.label7.Text = evidencija.Kustos?.ToString() ?? "N/A";
            form.label8.Text = evidencija.Posetilac?.ToString() ?? "N/A";

            form.textBox1.Enabled = false;
            form.textBox2.Enabled = false;
            form.textBox3.Enabled = false;
            form.textBox4.Enabled = false;
            form.label7.Enabled = false;
            form.label8.Enabled = false;
        }

        private void DataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            PopuniPoljaIzSelektovaneStavke();
        }

        private void PopuniPoljaIzSelektovaneStavke()
        {
            if (form.dataGridView1.CurrentRow == null ||
                form.dataGridView1.CurrentRow.DataBoundItem == null)
            {
                return;
            }

            try
            {
                StavkaEvidencije stavka = (StavkaEvidencije)form.dataGridView1.CurrentRow.DataBoundItem;

                form.dateTimePicker1.Value = DateTime.Today.Add(stavka.VremeDolaska.ToTimeSpan());
                form.dateTimePicker2.Value = DateTime.Today.Add(stavka.VremeOdlaska.ToTimeSpan());


                foreach (Postavka p in form.cbPostavka.Items)
                {
                    if (p.IdPostavke == stavka.IdPostavka)
                    {
                        form.cbPostavka.SelectedItem = p;
                        break;
                    }
                }

                form.cbDodatniMaterijal.SelectedItem = stavka.DodatniMaterijal;

                if (stavka.OcenaPostavke.HasValue)
                {
                    form.numericOcena.Value = stavka.OcenaPostavke.Value;
                }
                else
                {
                    form.numericOcena.Value = 0;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Greška pri popunjavanju polja: {ex.Message}");
            }
        }

        private void HideColumn(string columnName)
        {
            try
            {
                if (form.dataGridView1.Columns.Contains(columnName))
                    form.dataGridView1.Columns[columnName].Visible = false;
            }
            catch { }
        }

        private void SetColumnHeader(string columnName, string headerText)
        {
            try
            {
                if (form.dataGridView1.Columns.Contains(columnName))
                    form.dataGridView1.Columns[columnName].HeaderText = headerText;
            }
            catch { }
        }
    }
}