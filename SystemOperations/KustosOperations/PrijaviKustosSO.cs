using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemOperations.KustosOperations
{
    public class PrijaviKustosSO : SystemOperationBase
    {
        public Kustos Result { get; private set; }
        protected override void Execute(IEntity entity)
        {
            Kustos trnKustos = (Kustos)entity;

            foreach (Kustos kustos in repository.GetAll(new Kustos()))
            {
                if (kustos.Username == trnKustos.Username && kustos.Password == trnKustos.Password)
                {
                    Result = kustos;
                }
            }
        }
    }
}
