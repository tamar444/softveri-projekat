using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemOperations.EvidencijeOperations
{
    public class UcitajEvidencijeSaZahtevomSO : SystemOperationBase
    {

        //vraca listu evidencija po zadatim kriterijumima
        public List<EvidencijaPosete> Result { get; private set; }


        protected override void Execute(IEntity entity)
        {

            if (entity is EvidencijaPosete evidencija)
            {
                evidencija.JoinClause =
                    "JOIN Kustos k ON ep.idKustos = k.idKustos " +
                    "JOIN Posetilac p ON ep.idPosetilac = p.idPosetilac";

                Result = repository
                            .GetWithCondition(evidencija)
                            .OfType<EvidencijaPosete>()
                            .ToList();
            }
        }
    }
}
