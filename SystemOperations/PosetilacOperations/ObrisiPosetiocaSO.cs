using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemOperations.PosetilacOperations
{
    public class ObrisiPosetiocaSO : SystemOperationBase
    {
        protected override void Execute(IEntity entity)
        {
            Posetilac posetilac = (Posetilac) entity;
            Dictionary<string, object> parameters = new() { ["@Id"] = posetilac.IdPosetilac };

            //brisem sve zavisne stavke evdiencije
            string stavkaWhereClause =
                "idEvidencije IN (SELECT idEvidencija FROM EvidencijaPosete WHERE idPosetilac = @Id)";

            repository.DeleteByCondition("StavkaEvidencije", stavkaWhereClause, parameters);


            //brisem sve ev posete
            string evidencijaTableName = "EvidencijaPosete";
            string evidencijaWhereClause = "idPosetilac = @Id";

            repository.DeleteByCondition(evidencijaTableName, evidencijaWhereClause, parameters);

            //brisemo samog posetioca (moglo i sa cascade)
            repository.Delete(entity);
        }
    }
}
