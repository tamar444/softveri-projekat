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
using View.FormControllers;

namespace View
{
    public partial class FrmMain : Form
    {
        private MainController mainController;

        public FrmMain()
        {
            InitializeComponent();
            mainController = new MainController(this);
            Init();
        }

        private void Init() => mainController.Init();


        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
            mainController.Close();
        }

    }
}
