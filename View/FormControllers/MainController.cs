using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using View.UserControls;

namespace View.FormControllers
{
    public class MainController
    {
        private FrmMain form;

        private readonly Color HoverColor = Color.FromArgb(192, 57, 43);  
        private readonly Color ActiveTextColor = Color.Yellow;            
        private readonly Color NormalTextColor = Color.White;
        private readonly Color BoardLabelColor = Color.White;

        public bool IsPosetilacActive { get; private set; }
        public bool IsEvidencijaActive { get; private set; }
        public bool IsKategorijaActive { get; private set; }

        public MainController(FrmMain frmMain)
        {
            this.form = frmMain;
            AttachEventHandlers();
        }

        internal void Close()
        {
            Communication.Instance.Close();
        }

        public void Init()
        {
            form.label1.Visible = false;
            form.label2.Visible = false;
            form.label3.Visible = false;

            ResetActiveStates();
        }

        private void ResetActiveStates()
        {
            IsPosetilacActive = false;
            IsEvidencijaActive = false;
            IsKategorijaActive = false;
        }

        private void AttachEventHandlers()
        {
            AttachHoverEvents(form.lblPosetilac);
            AttachHoverEvents(form.lblEvidencija);
            AttachHoverEvents(form.lblKategorija);

            AttachHoverEvents(form.label1);
            AttachHoverEvents(form.label2);
            AttachHoverEvents(form.label3);

            form.lblPosetilac.Click += (s, e) => HandleHeaderLabelClick("Posetilac");
            form.lblEvidencija.Click += (s, e) => HandleHeaderLabelClick("Evidencija");
            form.lblKategorija.Click += (s, e) => HandleHeaderLabelClick("Kategorija posetioca");

            form.label1.Click += (s, e) => HandleBoardLabelClick(1);
            form.label2.Click += (s, e) => HandleBoardLabelClick(2);
            form.label3.Click += (s, e) => HandleBoardLabelClick(3);

            form.btnExit.Click += (s, e) => form.Close();
        }


        private void AttachHoverEvents(Label label)
        {
            label.MouseEnter += (s, e) => label.BackColor = HoverColor;
            label.MouseLeave += (s, e) =>
            {
                if (label.Parent == form.panelHeader)
                {
                    label.BackColor = Color.Transparent;
                    if (!IsActiveHeaderLabel(label))
                        label.ForeColor = NormalTextColor;
                }
                else
                {
                    label.BackColor = BoardLabelColor;
                }
            };
        }

        private bool IsActiveHeaderLabel(Label label)
        {
            return (label == form.lblPosetilac && IsPosetilacActive)
                || (label == form.lblEvidencija && IsEvidencijaActive)
                || (label == form.lblKategorija && IsKategorijaActive);
        }

        private void ResetHeaderLabelsAppearance()
        {
            form.lblPosetilac.ForeColor = NormalTextColor;
            form.lblEvidencija.ForeColor = NormalTextColor;
            form.lblKategorija.ForeColor = NormalTextColor;

            form.lblPosetilac.BackColor = Color.Transparent;
            form.lblEvidencija.BackColor = Color.Transparent;
            form.lblKategorija.BackColor = Color.Transparent;
        }

        private void HandleHeaderLabelClick(string section)
        {
            ResetActiveStates();
            ResetBoardLabels();
            ResetHeaderLabelsAppearance();

            switch (section)
            {
                case "Posetilac":
                    IsPosetilacActive = true;
                    form.lblPosetilac.ForeColor = ActiveTextColor;
                    UpdateBoardLabelsForPosetilac();
                    break;

                case "Evidencija":
                    IsEvidencijaActive = true;
                    form.lblEvidencija.ForeColor = ActiveTextColor;
                    UpdateBoardLabelsForEvidencija();
                    break;

                case "Kategorija posetioca":
                    IsKategorijaActive = true;
                    form.lblKategorija.ForeColor = ActiveTextColor;
                    UpdateBoardLabelsForKategorija();
                    break;
            }

            form.label1.Visible = GetActiveState(form.label1);
            form.label2.Visible = GetActiveState(form.label2);
            form.label3.Visible = GetActiveState(form.label3);
        }

        private void ResetBoardLabels()
        {
            form.label1.Text = "label1";
            form.label2.Text = "label2";
            form.label3.Text = "label3";
        }

        private bool GetActiveState(Label label)
        {
            return (IsPosetilacActive || IsEvidencijaActive || IsKategorijaActive)
                   && !(label.Text == "label1" || label.Text == "label2" || label.Text == "label3");
        }

        private void UpdateBoardLabelsForPosetilac()
        {
            form.label1.Text = "Svi posetioci";
            form.label2.Text = "Dodaj posetioca";
        }

        private void UpdateBoardLabelsForEvidencija()
        {
            form.label1.Text = "Sve evidencije";
            form.label2.Text = "Dodaj evidenciju";
        }

        private void UpdateBoardLabelsForKategorija()
        {
            form.label1.Text = "Sve kategorije posetioca";
            form.label2.Text = "Dodaj kategoriju";
        }

        private void HandleBoardLabelClick(int labelNumber)
        {
            if (IsPosetilacActive)
                HandlePosetilacOperation(labelNumber);
            else if (IsEvidencijaActive)
                HandleEvidencijaOperation(labelNumber);
            else if (IsKategorijaActive)
                HandleKategorijaOperation(labelNumber);
        }

        private void HandlePosetilacOperation(int labelNumber)
        {
            switch (labelNumber)
            {
                case 1:
                    SetPanel(new UCPosetioci());
                    break;
                case 2:
                    FrmUnosPosetioca frmUnos = new FrmUnosPosetioca();
                    frmUnos.ShowDialog();
                    break;
            }
        }

        private void HandleEvidencijaOperation(int labelNumber)
        {
            switch (labelNumber)
            {
                case 1:
                    SetPanel(new UCEvidencije());
                    break;
                case 2:
                    FrmUnosEvidencije frmEvidencija = new FrmUnosEvidencije();
                    frmEvidencija.ShowDialog();
                    break;
            }
        }

        private void HandleKategorijaOperation(int labelNumber)
        {
            switch (labelNumber)
            {
                case 1:
                    SetPanel(new UCKategorijaPosetioca());
                    break;
                case 2:
                    FrmUnosKategorijaPosetioca frmSpec = new FrmUnosKategorijaPosetioca();
                    frmSpec.ShowDialog();
                    break;
            }
        }

        private void SetPanel(UserControl control)
        {
            form.panelMain.Controls.Clear();
            control.Dock = DockStyle.Fill;
            form.panelMain.Controls.Add(control);
        }
    }
}
