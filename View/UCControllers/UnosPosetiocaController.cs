using Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using View.UserControls;
using View.Exceptions;

namespace View.UCControllers
{
    public class UnosPosetiocaController
    {
        private FrmUnosPosetioca form;
        private List<KategorijaPosetioca> kategorije;
        private long idNewPosetilac;
        private bool isSaved = false;

        public UnosPosetiocaController(FrmUnosPosetioca form)
        {
            try
            {
                this.form = form;

                kategorije = Communication.Instance.UcitajKategorije();
                form.comboBox1.DataSource = kategorije;
                form.comboBox1.DisplayMember = "Naziv";
                form.comboBox1.ValueMember = "IdKategorijaPosetioca";
                form.comboBox1.SelectedIndex = -1;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška prilikom inicijalizacije kontrole za unos posetioca! " + ex.Message, "Greška!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        internal void SavePosetilac()
        {
            if (!ValidateInputs())
            {
                return;
            }

            try
            {
                KategorijaPosetioca izabranaKategorija = (KategorijaPosetioca)form.comboBox1.SelectedItem;

                //kreiranje privremenog posetioca na serveru
                Posetilac p = new Posetilac()
                {
                    Ime = "",
                    Prezime = "",
                    Email = "@",
                    IdKategorije = 1 
                };

                try
                {
                    this.idNewPosetilac = Communication.Instance.KreirajPosetioca(p);
                }catch(Exception ex)
                {
                    MessageBox.Show("Greška prilikom kreiranja posetioca. ", "Greška!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                Posetilac posetilac = new Posetilac
                {
                    IdPosetilac = idNewPosetilac,
                    Ime = form.txtIme.Text.Trim(),
                    Prezime = form.txtPrezime.Text.Trim(),
                    Email = form.txtEmail.Text.Trim(),
                    IdKategorije = izabranaKategorija.IdKategorijaPosetioca
                };

                Communication.Instance.PromeniPosetioca(posetilac);

                isSaved = true;

                MessageBox.Show("Posetilac uspešno sačuvan!", "Uspeh!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                form.DialogResult = DialogResult.OK;
                form.Close();
            }
            catch (SystemOperationException ex)
            {
                MessageBox.Show("Sistem ne može da sačuva posetioca. " + ex.Message, "Greška!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška prilikom čuvanja posetioca. " , "Greška!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        internal void HandleOtkaziButton()
        {
            form.DialogResult = DialogResult.Cancel;
            form.Close();
        }

        private bool ValidateInputs()
        {
            bool isValid = true;

            if (string.IsNullOrWhiteSpace(form.txtIme.Text))
            {
                form.txtIme.BackColor = Color.Salmon;
                isValid = false;
            }
            else { form.txtIme.BackColor = SystemColors.Window; }

            if (string.IsNullOrWhiteSpace(form.txtPrezime.Text))
            {
                form.txtPrezime.BackColor = Color.Salmon;
                isValid = false;
            }
            else { form.txtPrezime.BackColor = SystemColors.Window; }

            if (string.IsNullOrWhiteSpace(form.txtEmail.Text) || !IsValidEmail(form.txtEmail.Text))
            {
                form.txtEmail.BackColor = Color.Salmon;
                if (!isValid) MessageBox.Show("Molimo unesite ispravnu mejl adresu!", "Greška!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                isValid = false;
            }
            else { form.txtEmail.BackColor = SystemColors.Window; }

            if (form.comboBox1.SelectedItem == null)
            {
                form.comboBox1.BackColor = Color.Salmon;
                if (!isValid) MessageBox.Show("Morate izabrati kategoriju posetioca!", "Greška!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                isValid = false;
            }
            else { form.comboBox1.BackColor = SystemColors.Window; }

            return isValid;
        }

        public static bool IsValidEmail(string email)
        {
            if (!email.Contains('@')) return false;
            if (email.Any(char.IsWhiteSpace)) return false;

            int atIndex = email.LastIndexOf('@');
            int lastDotIndex = email.LastIndexOf('.');

            if (lastDotIndex < atIndex || lastDotIndex >= email.Length - 1) return false;

            string afterDot = email.Substring(lastDotIndex + 1);

            if (afterDot.Length < 2 || afterDot.Length > 10 || !afterDot.All(char.IsLetter)) return false;

            return true;
        }

    }
}