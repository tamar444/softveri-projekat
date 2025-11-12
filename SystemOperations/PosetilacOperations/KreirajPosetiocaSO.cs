using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemOperations.PosetilacOperations
{
    public class KreirajPosetiocaSO : SystemOperationBase
    {
        //za kreiraj sk vraca id
        public long Result { get; set; }

        protected override void Execute(IEntity entity)
        {
            Result = repository.Create(entity);
        }
    }
}
