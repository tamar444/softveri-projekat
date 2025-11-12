using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using View.Exceptions;

namespace View.FormControllers
{
    internal class LoginController
    {
        internal void Login(FrmLogin frmLogin)
        {
            string username = frmLogin.TxtUsername.Text;
            string password = frmLogin.TxtPassword.Text;

            if (HighlightInvalidFields(frmLogin, username, password))
                return;

            try
            {
                var kustos = new Kustos { Username = username, Password = password };
                var ulogovani = Communication.Instance.Login(kustos);

                if (ulogovani != null)
                {
                    frmLogin.DialogResult = DialogResult.OK;
                    frmLogin.Close();
                }
                else
                    MessageBox.Show("Try again!", "Wrong credentials!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (SocketException)
            {
                MessageBox.Show("Server error!");
            }
            catch (SystemOperationException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private bool HighlightInvalidFields(FrmLogin frm, string user, string pass)
        {
            bool invalid = string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass);
            frm.TxtUsername.BackColor = string.IsNullOrEmpty(user) ? Color.Salmon : default;
            frm.TxtPassword.BackColor = string.IsNullOrEmpty(pass) ? Color.Salmon : default;
            return invalid;
        }
    }
}
