using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using View.UserControls;
using Domain;

namespace View.UCControllers
{
    public class UnosKategorijePosetiocaController
    {
        FrmUnosKategorijaPosetioca frm;

        public UnosKategorijePosetiocaController(FrmUnosKategorijaPosetioca frm) 
        {
            this.frm = frm;
        }

        internal void UnesiKategoriju()
        {
            if (!ValidateInputs() )
            {
                MessageBox.Show("Polja ne smeju ostati prazna!", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                 KategorijaPosetioca kategorija = new KategorijaPosetioca()
                {
                    Naziv = frm.txtNaziv.Text
                };
                Communication.Instance.UbaciKategoriju(kategorija);
                frm.Close();
            }
            catch (Exception)
            {
                MessageBox.Show("Kategorija nije uspesno ubacena!", "joooj", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
            MessageBox.Show("Kategorija uspesno ubacena!", "tooo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        internal void Otkazi()
        {
            frm.Close();
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(frm.txtNaziv.Text) )
            {
                if (string.IsNullOrEmpty(frm.txtNaziv.Text))
                {
                    frm.txtNaziv.BackColor = Color.Salmon;
                }
                else { frm.txtNaziv.BackColor = default; }

                return false;
            }
            else
            {
                frm.txtNaziv.BackColor = default;
                return true;
            }
        }


    }
}
