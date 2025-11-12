using Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using View.UserControls;

namespace View.UCControllers
{
    internal class UnosEvidencijeController
    {
        private FrmUnosEvidencije form;

        private BindingList<Kustos> kustosi;
        private BindingList<Posetilac> posetioci;
        private BindingList<Postavka> postavke;

        private EvidencijaPosete evidencija;
        private BindingList<StavkaEvidencije> stavkeEvidencije = new BindingList<StavkaEvidencije>();

        public UnosEvidencijeController(FrmUnosEvidencije form)
        {
            try
            {
                this.form = form;

                kustosi = new BindingList<Kustos>(Communication.Instance.GetAllKustosi());
                posetioci = new BindingList<Posetilac>(Communication.Instance.GetAllPosetioci());
                postavke = new BindingList<Postavka>(Communication.Instance.UcitajPostavke());

                form.cbKustos.DataSource = kustosi;
                form.cbKustos.SelectedItem = null;

                form.cbPosetilac.DataSource = posetioci;
                form.cbPosetilac.SelectedItem = null;

                form.cbPostavka.DataSource = postavke;
                form.cbPostavka.SelectedItem = null;

                form.cbDodatniMaterijal.SelectedIndex = 1;

                form.dataGridView1.DataSource = stavkeEvidencije;
                LoadDgvSettings();

                form.dateTimePicker1.Value = DateTime.Today.AddHours(9);
                form.dateTimePicker2.Value = DateTime.Today.AddHours(10);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Nije moguće inicijalizovati formu!\n{ex.Message}", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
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
            HideColumn("TrajanjeObilaska");

            SetColumnHeader("VremeDolaska", "Vreme dolaska");
            SetColumnHeader("VremeOdlaska", "Vreme odlaska");
            SetColumnHeader("DodatniMaterijal", "Dodatni materijal");
            SetColumnHeader("OcenaPostavke", "Ocena");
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

        internal void DodajStavku()
        {
            if (!ValidateStavkaInputs())
            {
                return;
            }

            if (stavkeEvidencije.Count == 0)
            {
                form.cbKustos.Enabled = false;
                form.cbPosetilac.Enabled = false;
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

            string dodatniMaterijal = form.cbDodatniMaterijal.SelectedItem?.ToString() ?? "ne";

            int? ocenaPostavke = null;
            if (form.numericOcena.Value > 0)
            {
                ocenaPostavke = (int)form.numericOcena.Value;
            }

            StavkaEvidencije novaStavka = new StavkaEvidencije
            {
                Postavka = selectedPostavka,
                IdPostavka = selectedPostavka.IdPostavke,
                VremeDolaska = vremeDolaska,
                VremeOdlaska = vremeOdlaska,
                DodatniMaterijal = dodatniMaterijal,
                OcenaPostavke = ocenaPostavke,
            };

            foreach (var stavka in stavkeEvidencije)
            {
                if (stavka.IdPostavka == novaStavka.IdPostavka)
                {
                    MessageBox.Show("Ova postavka je već dodata!");
                    return;
                }
            }

            stavkeEvidencije.Add(novaStavka);
            form.dataGridView1.Refresh();
        }

        internal void UkloniStavku()
        {
            if (form.dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Morate odabrati stavku za uklanjanje.");
                return;
            }

            StavkaEvidencije selectedStavka = (StavkaEvidencije)form.dataGridView1.CurrentRow.DataBoundItem;
            stavkeEvidencije.Remove(selectedStavka);

            if (stavkeEvidencije.Count == 0)
            {
                form.cbKustos.Enabled = true;
                form.cbPosetilac.Enabled = true;
            }

            form.dataGridView1.Refresh();
        }

        internal void SacuvajEvidenciju()
        {
            if (!ValidateEvidencijaInputs())
            {
                MessageBox.Show("Popunite sva obavezna polja!", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (stavkeEvidencije == null || stavkeEvidencije.Count == 0)
            {
                form.Success = false;
                MessageBox.Show("Mora postojati makar jedna stavka evidencije!", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                evidencija = new EvidencijaPosete()
                {
                    DatumPosete = DateOnly.FromDateTime(DateTime.Today),
                    IdKustos = kustosi.FirstOrDefault()?.IdKustos ?? 0, 
                    IdPosetilac = posetioci.FirstOrDefault()?.IdPosetilac ?? 0, 
                    // ukupnoVreme i prosecnaOcena ce biti NULL u bazi
                };

                try
                {
                    evidencija.IdEvidencijaPosete = Communication.Instance.KreirajEvidenciju(evidencija);
                }
                catch
                {
                    MessageBox.Show($"Evidenciju nije moguće kreirati!", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }

                foreach (var stavka in stavkeEvidencije)
                {
                    stavka.IdEvidencije = evidencija.IdEvidencijaPosete;
                }

                evidencija.DatumPosete = DateOnly.FromDateTime(DateTime.Today);
                evidencija.IdKustos = ((Kustos)form.cbKustos.SelectedItem).IdKustos;
                evidencija.IdPosetilac = ((Posetilac)form.cbPosetilac.SelectedItem).IdPosetilac;
                evidencija.Stavke = stavkeEvidencije;

                Communication.Instance.PromeniEvidenciju(evidencija);

                MessageBox.Show($"Evidencija #{evidencija.IdEvidencijaPosete} uspešno sačuvana!", "Uspeh", MessageBoxButtons.OK, MessageBoxIcon.Information);

                form.Success = true;
                form.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Evidenciju nije moguće sačuvati!", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        internal void Otkazi()
        {
            form.Success = false;
            form.Close();
        }

        private bool ValidateEvidencijaInputs()
        {
            bool valid = true;

            if (form.cbKustos.SelectedItem == null)
            {
                form.cbKustos.BackColor = Color.Salmon;
                valid = false;
            }
            else
            {
                form.cbKustos.BackColor = Color.White;
            }

            if (form.cbPosetilac.SelectedItem == null)
            {
                form.cbPosetilac.BackColor = Color.Salmon;
                valid = false;
            }
            else
            {
                form.cbPosetilac.BackColor = Color.White;
            }

            return valid;
        }

        private bool ValidateStavkaInputs()
        {
            bool valid = true;

            if (form.cbPostavka.SelectedItem == null)
            {
                form.cbPostavka.BackColor = Color.Salmon;
                valid = false;
            }
            else
            {
                form.cbPostavka.BackColor = Color.White;
            }

            if (form.cbDodatniMaterijal.SelectedItem == null)
            {
                form.cbDodatniMaterijal.BackColor = Color.Salmon;
                valid = false;
            }
            else
            {
                form.cbDodatniMaterijal.BackColor = Color.White;
            }

            return valid;
        }
    }
}