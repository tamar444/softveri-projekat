using Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemOperations.EvidencijeOperations
{
    public class PretraziEvidencijaPoseteSO : SystemOperationBase
    {
        //vraca jednu konkretnu evidenciju
        public EvidencijaPosete Result { get; private set; }
        protected override void Execute(IEntity entity)
        {
            EvidencijaPosete evidencija = (EvidencijaPosete)repository.Find(entity);
            List<StavkaEvidencije> stavke = repository.GetAll(new StavkaEvidencije()).Cast<StavkaEvidencije>().ToList();

            BindingList<StavkaEvidencije> stavkeFiltered = new BindingList<StavkaEvidencije>();
            foreach (var stavka in stavke)
            {
                if (stavka.IdEvidencije == evidencija.IdEvidencijaPosete)
                {
                    stavkeFiltered.Add(stavka);
                }
            }
            evidencija.Stavke = stavkeFiltered;

            Result = evidencija;
        }
    }
}
