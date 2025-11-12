using Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using View.Exceptions;
using View.UserControls;

namespace View.UCControllers
{
    internal class PosetiociController
    {
        private UCPosetioci uc;
        private BindingList<Posetilac> posetioci;
        private BindingList<KategorijaPosetioca> kategorije;
        private string[] kriterijumi = new string[] { "Ime", "Prezime", "Email" };

        public PosetiociController(UCPosetioci uc)
        {
            this.uc = uc;

            posetioci = new BindingList<Posetilac>(Communication.Instance.GetAllPosetioci());
            kategorije = new BindingList<KategorijaPosetioca>(Communication.Instance.UcitajKategorije());

            uc.cbKriterijum.DataSource = kriterijumi;
            uc.cbKriterijum.SelectedIndex = 0;

            uc.cbKategorija.DataSource = kategorije;
            uc.cbKategorija.DisplayMember = "Naziv";
            uc.cbKategorija.ValueMember = "IdKategorijaPosetioca";
            uc.cbKategorija.SelectedIndex = -1;

            uc.groupBox1.Enabled = false;
        }

        internal void UcitajPosetioce()
        {
            try
            {
                posetioci = new BindingList<Posetilac>(Communication.Instance.GetAllPosetioci());

                if (posetioci == null || posetioci.Count == 0)
                {
                    MessageBox.Show("Trenutno nema unetih posetilaca.");
                    uc.dgvPosetioci.DataSource = null;
                    return;
                }

                uc.dgvPosetioci.DataSource = posetioci;
                uc.dgvPosetioci.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                LoadDgvSettings();
            }
            catch (NullReferenceException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sistem ne može da učita posetioce.\n" + ex.Message);
            }
        }

        internal void PrikaziPodatkePosetioca()
        {
            if (uc.dgvPosetioci.SelectedRows.Count == 0)
            {
                MessageBox.Show("Odaberite posetioca za prikaz!");
                return;
            }

            try
            {
                DataGridViewRow red = uc.dgvPosetioci.SelectedRows[0];
                Posetilac posetilacIzDgv = (Posetilac)red.DataBoundItem;

                //pretrazi posetioca(zbog sk)
                Posetilac posetilac = Communication.Instance.PretraziPosetioca(posetilacIzDgv);

                
                uc.groupBox1.Enabled = true;

                
                uc.txtIme.Text = posetilacIzDgv.Ime;
                uc.txtPrezime.Text = posetilacIzDgv.Prezime;
                uc.txtEmail.Text = posetilacIzDgv.Email;

                foreach (KategorijaPosetioca kategorija in uc.cbKategorija.Items)
                {
                    if (kategorija.IdKategorijaPosetioca == posetilacIzDgv.IdKategorije)
                    {
                        uc.cbKategorija.SelectedItem = kategorija;
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sistem ne može da pronadje posetioca!\n" , "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        internal void SacuvajIzmene()
        {
            if (uc.dgvPosetioci.SelectedRows.Count == 0)
            {
                MessageBox.Show("Niste odabrali posetioca za izmenu!");
                return;
            }

            if (string.IsNullOrEmpty(uc.txtIme.Text) ||
                string.IsNullOrEmpty(uc.txtPrezime.Text) ||
                string.IsNullOrEmpty(uc.txtEmail.Text) ||
                uc.cbKategorija.SelectedItem == null)
            {
                MessageBox.Show("Sva polja moraju biti popunjena!");
                return;
            }

            try
            {
                DataGridViewRow red = uc.dgvPosetioci.SelectedRows[0];
                Posetilac posetilacIzDgv = (Posetilac)red.DataBoundItem;

                //pretrazi posetioca (zbog sk)
                Posetilac posetilac = Communication.Instance.PretraziPosetioca(posetilacIzDgv);

                posetilacIzDgv.Ime = uc.txtIme.Text;
                posetilacIzDgv.Prezime = uc.txtPrezime.Text;
                posetilacIzDgv.Email = uc.txtEmail.Text;
                posetilacIzDgv.IdKategorije = ((KategorijaPosetioca)uc.cbKategorija.SelectedItem).IdKategorijaPosetioca;

                Communication.Instance.PromeniPosetioca(posetilacIzDgv);

                MessageBox.Show("Sistem je promenio odabranog posetioca!", "Operacija uspešno izvršena!", MessageBoxButtons.OK, MessageBoxIcon.Information);

                UcitajPosetioce();

                OcistiPolja();
            }
            catch (SystemOperationException ex)
            {
                MessageBox.Show("Sistem ne može da promeni odabranog posetioca!\n" , "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sistem ne može da promeni odabranog posetioca!\n" , "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        internal void ObrisiPosetioca()
        {
            if (uc.dgvPosetioci.SelectedRows.Count == 0)
            {
                MessageBox.Show("Niste odabrali posetioca za brisanje!");
                return;
            }

            try
            {
                DataGridViewRow red = uc.dgvPosetioci.SelectedRows[0];
                Posetilac posetilacIzDgv = (Posetilac)red.DataBoundItem;

                Posetilac posetilac = Communication.Instance.PretraziPosetioca(posetilacIzDgv);

                Communication.Instance.ObrisiPosetioca(posetilac);

                MessageBox.Show("Sistem je izbrisao odabranog posetioca!", "Operacija uspešno izvršena!", MessageBoxButtons.OK, MessageBoxIcon.Information);

                UcitajPosetioce();

                OcistiPolja();
            }
            catch (SystemOperationException ex)
            {
                MessageBox.Show("Sistem ne može da obriše odabranog posetioca!\n" + ex.Message, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sistem ne može da obriše odabranog posetioca!\n" , "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        internal void Pretrazi()
        {
            if (string.IsNullOrEmpty(uc.txtPretrazi.Text))
            {
                UcitajPosetioce();
                return;
            }

            try
            {
                string kriterijum = uc.cbKriterijum.SelectedItem.ToString();
                string unos = uc.txtPretrazi.Text.Trim();

                Posetilac posetilac = new Posetilac
                {
                    SearchKeyword = unos,
                    SearchCriteria = kriterijum
                };

                
                List<Posetilac> lista = Communication.Instance.UcitajSpecificPosetioce(posetilac);
                posetioci = new BindingList<Posetilac>(lista);


                Dictionary<long, KategorijaPosetioca> kategorijeMap = kategorije.ToDictionary(k => k.IdKategorijaPosetioca, k => k);

                foreach (Posetilac p in lista)
                {
                    if (kategorijeMap.ContainsKey(p.IdKategorije))
                    {
                        p.KategorijaPosetioca = kategorijeMap[p.IdKategorije];
                    }
                }

                if (posetioci == null || posetioci.Count == 0)
                {
                    MessageBox.Show("Sistem ne može da nađe posetioce po zadatoj vrednosti!");
                    uc.txtPretrazi.Text = "";
                }
                else
                {
                    uc.dgvPosetioci.DataSource = new BindingList<Posetilac>(posetioci);
                    uc.dgvPosetioci.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    LoadDgvSettings();
                    uc.txtPretrazi.Text = "";
                }
            }
            catch (NullReferenceException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sistem ne može da pretraži posetioce.\n" + ex.Message);
            }
        }

        internal void Resetuj()
        {
            UcitajPosetioce();
            OcistiPolja();
        }

        private void OcistiPolja()
        {
            uc.txtIme.Text = string.Empty;
            uc.txtPrezime.Text = string.Empty;
            uc.txtEmail.Text = string.Empty;
            uc.cbKategorija.SelectedIndex = -1;
            uc.groupBox1.Enabled = false;
        }

        private void LoadDgvSettings()
        {
            HideColumn("IdPosetilac");
            HideColumn("IdKategorije");
            HideColumn("TableName");
            HideColumn("TableAlias");
            HideColumn("SelectValues");
            HideColumn("SearchKeyword");
            HideColumn("IDColumn");
            HideColumn("JoinClause");
            HideColumn("WhereClause");
            HideColumn("JoinParameters");
            HideColumn("SearchCriteria");

            SetColumnHeader("KategorijaPosetioca", "Kategorija");
        }

        private void HideColumn(string columnName)
        {
            try
            {
                if (uc.dgvPosetioci.Columns.Contains(columnName))
                    uc.dgvPosetioci.Columns[columnName].Visible = false;
            }
            catch { }
        }

        private void SetColumnHeader(string columnName, string headerText)
        {
            try
            {
                if (uc.dgvPosetioci.Columns.Contains(columnName))
                    uc.dgvPosetioci.Columns[columnName].HeaderText = headerText;
            }
            catch { }
        }
    }
}