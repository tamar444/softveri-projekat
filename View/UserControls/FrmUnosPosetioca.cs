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
    public partial class FrmUnosPosetioca : Form
    {
        UnosPosetiocaController controller;
        public FrmUnosPosetioca()
        {
            InitializeComponent();
            controller = new UnosPosetiocaController(this);
        }

        private void btnSacuvaj_Click(object sender, EventArgs e)
        {
            controller.SavePosetilac();
        }

        private void btnOtkazi_Click(object sender, EventArgs e)
        {
            controller.HandleOtkaziButton();
        }
    }
}
