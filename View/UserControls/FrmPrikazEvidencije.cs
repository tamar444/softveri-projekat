using Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using View.UCControllers;

namespace View
{
    public partial class FrmPrikazEvidencije : Form
    {
        PrikazEvidencijeController controller;


        public FrmPrikazEvidencije(EvidencijaPosete evidencija)
        {
            InitializeComponent();
            controller = new PrikazEvidencijeController(this, evidencija);
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            controller.DodajStavku();
        }

        private void btnIzmeni_Click(object sender, EventArgs e)
        {
            controller.IzmeniStavku();
        }

        private void btnObrisi_Click(object sender, EventArgs e)
        {
            controller.UkloniStavku();
        }

        private void btnOtkaziPromene_Click(object sender, EventArgs e)
        {
            controller.Otkazi();
        }

        private void btnSacuvajSve_Click(object sender, EventArgs e)
        {
            controller.SacuvajPromene();
        }
    }
}
