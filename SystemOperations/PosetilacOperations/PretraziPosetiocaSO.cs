using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemOperations.PosetilacOperations
{
    public class PretraziPosetiocaSO : SystemOperationBase
    {
        public Posetilac Result { get; private set; }
        protected override void Execute(IEntity entity)
        {
            Result = (Posetilac)repository.Find(entity);
        }
    }
}
