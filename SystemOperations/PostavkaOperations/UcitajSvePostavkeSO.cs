using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemOperations.PostavkaOperations
{
    public class UcitajSvePostavkeSO : SystemOperationBase
    {
        public List<Postavka> Result { get; private set; }

        protected override void Execute(IEntity entity)
        {
            Result = repository.GetAll(new Postavka()).OfType<Postavka>().ToList();
        }
    }
}
