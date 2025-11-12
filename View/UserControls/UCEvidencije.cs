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
    public partial class UCEvidencije : UserControl
    {
        private EvidencijeController controller;
        public UCEvidencije()
        {
            InitializeComponent();
            controller = new EvidencijeController(this);
        }

        private void btnResetuj_Click(object sender, EventArgs e)
        {
            controller.ResetFilter();
        }

        private void btnPretrazi_Click(object sender, EventArgs e)
        {
            controller.Pretrazi();
        }

        private void btnPrikazi_Click(object sender, EventArgs e)
        {
            controller.PrikaziEvidenciju();
        }

    }
}
