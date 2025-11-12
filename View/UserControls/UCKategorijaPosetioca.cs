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
    public partial class UCKategorijaPosetioca : UserControl
    {
        KategorijaPosetiocaController controller;
        public UCKategorijaPosetioca()
        {
            InitializeComponent();
            controller = new KategorijaPosetiocaController(this);
        }

        private void btnPrikazi_Click(object sender, EventArgs e)
        {
            controller.Prikazi();
        }
    }
}
