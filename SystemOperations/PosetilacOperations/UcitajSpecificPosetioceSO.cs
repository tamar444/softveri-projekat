using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemOperations.PosetilacOperations
{
    public class UcitajSpecificPosetioceSO : SystemOperationBase
    {
        public List<Posetilac> Result { get; private set; }
        protected override void Execute(IEntity entity)
        {
            Result = repository.GetSpecific(entity).OfType<Posetilac>().ToList();
        }
    }
}
