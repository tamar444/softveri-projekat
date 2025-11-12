using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemOperations.KustosOperations
{
    public class UcitajSveKustoseSO : SystemOperationBase
    {
        public List<Kustos> Result { get; private set; }

        protected override void Execute(IEntity entity)
        {
            Result = repository.GetAll(new Kustos()).OfType<Kustos>().ToList();
        }
    }
}
