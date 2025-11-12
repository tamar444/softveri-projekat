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
    internal class KategorijaPosetiocaController
    {
        private UCKategorijaPosetioca uc;
        private BindingList<KategorijaPosetioca> kategorije;

        public KategorijaPosetiocaController(UCKategorijaPosetioca uc) 
        {
            this.uc = uc;
            kategorije = new BindingList<KategorijaPosetioca>(Communication.Instance.UcitajKategorije());
        }

        internal void Prikazi()
        {
            kategorije = new BindingList<KategorijaPosetioca>(Communication.Instance.UcitajKategorije());
            if (kategorije == null || kategorije.Count == 0)
            {
                MessageBox.Show("Trenutno nema unetih kategorija.");
                uc.dataGridView1.DataSource = null;
                return;
            }
            uc.dataGridView1.DataSource = kategorije;
            uc.dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            LoadDgvSettings();
        }

        private void LoadDgvSettings()
        {
            uc.dataGridView1.Columns["TableName"].Visible = false;
            uc.dataGridView1.Columns["SelectValues"].Visible = false;
            uc.dataGridView1.Columns["SearchKeyword"].Visible = false;
            uc.dataGridView1.Columns["IDColumn"].Visible = false;

            uc.dataGridView1.Columns["IdKategorijaPosetioca"].HeaderText = "ID kategorije";
        }
    }
}
