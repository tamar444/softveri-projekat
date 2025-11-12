using Domain;
using System.Collections.Generic;
using System.Linq;

namespace SystemOperations.EvidencijeOperations
{
    public class UcitajSveEvidencijeSO : SystemOperationBase
    {
        //vraca sve evidencije
        public List<EvidencijaPosete> Result { get; private set; }

        protected override void Execute(IEntity entity)
        {
            EvidencijaPosete evidencija = new EvidencijaPosete
            {
                WhereClause = "1=1", //ucitava sve
                JoinClause  = "JOIN Kustos k ON ep.IdKustos = k.idKustos " +
                               "JOIN Posetilac p ON ep.IdPosetilac = p.idPosetilac"
            };

            Result = repository.GetWithCondition(evidencija)
                               .OfType<EvidencijaPosete>()
                               .ToList();
        }
    }
}
