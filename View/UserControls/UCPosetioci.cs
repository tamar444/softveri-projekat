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

namespace View.UserControls
{
    public partial class UCPosetioci : UserControl
    {
        private PosetiociController controller;

        public UCPosetioci()
        {
            InitializeComponent();
            controller = new PosetiociController(this);
            controller.UcitajPosetioce();
        }

        private void btnIzmeni_Click(object sender, EventArgs e)
        {
            controller.PrikaziPodatkePosetioca();
        }

        private void btnSacuvajIzmene_Click(object sender, EventArgs e)
        {
            controller.SacuvajIzmene();
        }

        private void btnObrisi_Click(object sender, EventArgs e)
        {
            controller.ObrisiPosetioca();
        }

        private void btnPretrazi_Click(object sender, EventArgs e)
        {
            controller.Pretrazi();
        }

        private void btnResetuj_Click(object sender, EventArgs e)
        {
            controller.Resetuj();
        }
    }
}
