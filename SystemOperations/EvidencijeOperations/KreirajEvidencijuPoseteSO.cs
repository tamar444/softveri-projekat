using Domain;

namespace SystemOperations.EvidencijeOperations
{
    public class KreirajEvidencijuPoseteSO : SystemOperationBase
    {
        public long Result { get; private set; }

        protected override void Execute(IEntity entity)
        {
            EvidencijaPosete evidencija = (EvidencijaPosete)entity;

            long idEvidencije = repository.Create(evidencija);

            Result = idEvidencije;
        }
    }
}