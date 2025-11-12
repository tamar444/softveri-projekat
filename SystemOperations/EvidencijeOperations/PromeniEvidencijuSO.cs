using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemOperations.EvidencijeOperations
{
    public class PromeniEvidencijuPoseteSO : SystemOperationBase
    {
        public EvidencijaPosete Result { get; private set; }

        protected override void Execute(IEntity entity)
        {
            EvidencijaPosete evidencija = (EvidencijaPosete)entity;

            //brise sve stare stavke za ovu evidenciju
            repository.DeleteByCondition(
                "StavkaEvidencije",
                "idEvidencije = @idEvidencije",
                new Dictionary<string, object>
                {
                    ["@idEvidencije"] = evidencija.IdEvidencijaPosete
                }
            );

            //dodaje nove stavke
            if (evidencija.Stavke != null && evidencija.Stavke.Count > 0)
            {
                foreach (var stavka in evidencija.Stavke)
                {
                    stavka.IdEvidencije = evidencija.IdEvidencijaPosete;
                    repository.Save(stavka);
                }
            }

            repository.Update(evidencija);

            Result = evidencija;
        }
    }
}