using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemOperations.PosetilacOperations
{
    public class UcitajSvePosetioceSO : SystemOperationBase
    {
        public List<Posetilac> Result { get; private set; }

        protected override void Execute(IEntity entity)
        {
            Posetilac posetilac = new Posetilac
            {
                WhereClause = "1=1", //ucitava sve
                JoinClause = "JOIN KategorijaPosetioca kp ON pos.idKategorija = kp.idKategorija ",
                JoinParameters = new Dictionary<string, object>()
            };

            Result = repository.GetWithCondition(posetilac)
                               .OfType<Posetilac>()
                               .ToList();
        }
    }
}
