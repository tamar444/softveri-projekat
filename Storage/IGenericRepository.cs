using System.Security.Principal;
using Domain;

namespace Storage
{
    public interface IGenericRepository
    {
        void OpenConnection();
        void CloseConnection();
        void BeginTransaction();
        void Commit();
        void Rollback();

        long Create(IEntity entity); //za kreiraj sk - (vraca id (output))
        void Save(IEntity entity);
        void Update(IEntity entity);
        IEntity Find(IEntity entity); //za pretrazi sk - klasicna pretraga po id-u (vraca jedan objekat)
        List<IEntity> GetAll(IEntity entity);
        List<IEntity> GetSpecific(IEntity entity); //pretrazi sa where klauzulom(nije samo po idu)
        List<IEntity> GetWithCondition(IJoinEntity entity); //ima join
        void Delete(IEntity entity);
        void DeleteByCondition(string tableName, string whereClause, Dictionary<string, object> parameters);

    }
}
