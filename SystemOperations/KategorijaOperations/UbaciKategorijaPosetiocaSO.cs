using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemOperations.KategorijaOperations
{
    public class UbaciKategorijaPosetiocaSO : SystemOperationBase
    {
        protected override void Execute(IEntity entity)
        {
            repository.Save(entity);
        }
    }
}
