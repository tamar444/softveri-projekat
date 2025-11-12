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
    internal class EvidencijeController
    {
        public UCEvidencije uc;
        private BindingList<EvidencijaPosete> evidencije;
        private BindingList<Kustos> kustosi;
        private BindingList<Posetilac> posetioci;

        private BindingList<EvidencijaPosete> evidencijeKustosFilter;
        private BindingList<EvidencijaPosete> evidencijePosetilacFilter;

        public EvidencijeController(UCEvidencije uc)
        {
            this.uc = uc;
            this.kustosi = VratiKustose();
            this.posetioci = VratiPosetioce();

            
            uc.cbPosetioci.DataSource = posetioci;
            uc.cbKustosi.DataSource = kustosi;
            uc.cbKustosi.SelectedItem = null;
            uc.cbPosetioci.SelectedItem = null;
            uc.cbKustosi.Text = "Kustosi";
            uc.cbPosetioci.Text = "Posetioci";

            UcitajEvidencije();

        }

        internal void UcitajEvidencije()
        {
            try
            {
                evidencije = VratiEvidencije();

                if (evidencije == null || evidencije.Count == 0)
                {
                    MessageBox.Show("Trenutno nema unetih evidencija.");
                    uc.dgvEvidencije.DataSource = null;
                    return;
                }

                uc.dgvEvidencije.DataSource = evidencije;
                uc.dgvEvidencije.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                LoadDgvSettings();
            }
            catch (NullReferenceException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sistem ne može da učita evidencije.\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        internal void PrikaziEvidenciju()
        {
            if (uc.dgvEvidencije.SelectedRows.Count == 0)
            {
                MessageBox.Show("Odaberite evidenciju za prikaz!");
                return;
            }
            try
            {
                DataGridViewRow red = uc.dgvEvidencije.SelectedRows[0];
                EvidencijaPosete evidencija = (EvidencijaPosete)red.DataBoundItem;
                EvidencijaPosete evidencijaPreuzeta = Communication.Instance.PretraziEvidenciju(evidencija);
                evidencijaPreuzeta.Posetilac = evidencija.Posetilac;
                evidencijaPreuzeta.Kustos = evidencija.Kustos;

                FrmPrikazEvidencije frmPrikazEvidencije = new FrmPrikazEvidencije(evidencijaPreuzeta);
                DialogResult result = frmPrikazEvidencije.ShowDialog();
                frmPrikazEvidencije.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sistem ne moze da nadje evidenciju.\n", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        internal void Pretrazi()
        {
            if (uc.cbKustosi.SelectedItem == null && uc.cbPosetioci.SelectedItem == null)
            {
                return;
            }

            try
            {
                EvidencijaPosete evidencijaKustos = new EvidencijaPosete();
                EvidencijaPosete evidencijaPosetilac = new EvidencijaPosete();


                //filtrirnje po odabranom kustosu i posetiocu
                if (uc.cbKustosi.SelectedItem != null && uc.cbPosetioci.SelectedItem != null)
                {
                    Kustos kustos = (Kustos)uc.cbKustosi.SelectedItem;
                    evidencijaKustos.WhereClause = "k.idKustos = @id";
                    evidencijaKustos.JoinParameters = new Dictionary<string, object>
                    {
                        ["@id"] = kustos.IdKustos
                    };

                    evidencijeKustosFilter = new BindingList<EvidencijaPosete>(
                        Communication.Instance.UcitajEvidencijeSaZahtevom(evidencijaKustos));

                    Posetilac posetilac = (Posetilac)uc.cbPosetioci.SelectedItem;


                    evidencijaPosetilac.WhereClause = "p.idPosetilac = @id";
                    
                    evidencijaPosetilac.JoinParameters = new Dictionary<string, object>
                    {
                        ["@id"] = posetilac.IdPosetilac
                    };
                    evidencijePosetilacFilter = new BindingList<EvidencijaPosete>(
                        Communication.Instance.UcitajEvidencijeSaZahtevom(evidencijaPosetilac));

                    var filteredEvidencije = new BindingList<EvidencijaPosete>(evidencijeKustosFilter
                        .Where(ek => evidencijePosetilacFilter.Any(ep => ep.IdEvidencijaPosete == ek.IdEvidencijaPosete))
                        .ToList());

                    uc.dgvEvidencije.DataSource = filteredEvidencije;

                    //filtriranje po kustosu
                }
                else if (uc.cbKustosi.SelectedItem != null && uc.cbPosetioci.SelectedItem == null)
                {
                    Kustos kustos = (Kustos)uc.cbKustosi.SelectedItem;
                    evidencijaKustos.WhereClause = "k.idKustos = @id";
                    evidencijaKustos.JoinParameters = new Dictionary<string, object>
                    {
                        ["@id"] = kustos.IdKustos
                    };

                    var filteredEvidencije = new BindingList<EvidencijaPosete>(
                        Communication.Instance.UcitajEvidencijeSaZahtevom(evidencijaKustos));
                    uc.dgvEvidencije.DataSource = filteredEvidencije;
                }
                //filtriranje po posetiocuu
                else
                {
                    Posetilac posetilac = (Posetilac)uc.cbPosetioci.SelectedItem;
                    evidencijaPosetilac.WhereClause = "p.idPosetilac = @id";
                    evidencijaPosetilac.JoinParameters = new Dictionary<string, object>
                    {
                        ["@id"] = posetilac.IdPosetilac
                    };
                    var filteredEvidencije = new BindingList<EvidencijaPosete>(
                        Communication.Instance.UcitajEvidencijeSaZahtevom(evidencijaPosetilac));
                    uc.dgvEvidencije.DataSource = filteredEvidencije;
                }
            }
            catch (NullReferenceException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sistem ne može da pretraži evidencije po zadatim kriterijumima.\n", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        internal void ResetFilter()
        {
            uc.cbKustosi.SelectedItem = null;
            uc.cbPosetioci.SelectedItem = null;
            uc.cbKustosi.Text = "Kustosi";
            uc.cbPosetioci.Text = "Posetioci";
            UcitajEvidencije();
        }

        private void LoadDgvSettings()
        {
            HideColumn("TableName");
            HideColumn("TableAlias");
            HideColumn("SelectValues");
            HideColumn("SearchKeyword");
            HideColumn("JoinClause");
            HideColumn("WhereClause");
            HideColumn("JoinParameters");
            HideColumn("UkupnoVreme");
            HideColumn("IDColumn");


            HideColumn("IdKustos");
            HideColumn("IdPosetilac");
            HideColumn("IdEvidencijaPosete");

            SetColumnHeader("DatumPosete", "Datum posete");
            SetColumnHeader("UkupnoVremeFormatted", "Ukupno vreme");
            SetColumnHeader("ProsecnaOcena", "Prosečna ocena");

        }

        private void HideColumn(string columnName)
        {
            try
            {
                if (uc.dgvEvidencije.Columns.Contains(columnName))
                    uc.dgvEvidencije.Columns[columnName].Visible = false;
            }
            catch { }
        }

        private void SetColumnHeader(string columnName, string headerText)
        {
            try
            {
                if (uc.dgvEvidencije.Columns.Contains(columnName))
                    uc.dgvEvidencije.Columns[columnName].HeaderText = headerText;
            }
            catch { }
        }

        private BindingList<Kustos> VratiKustose()
        {
            BindingList<Kustos> kustosi = new BindingList<Kustos>(Communication.Instance.GetAllKustosi());
            return kustosi;
        }

        private BindingList<Posetilac> VratiPosetioce()
        {
            BindingList<Posetilac> posetioci = new BindingList<Posetilac>(Communication.Instance.GetAllPosetioci());
            return posetioci;
        }

        private BindingList<EvidencijaPosete> VratiEvidencije()
        {
            BindingList<EvidencijaPosete> evidencije = new BindingList<EvidencijaPosete>(
                Communication.Instance.GetAllEvidencije());
            return evidencije;
        }

    }
}