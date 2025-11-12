using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;


namespace Domain
{
    public interface IEntity
    {
        public string TableName { get; }
        object SelectValues { get; }
        string SearchKeyword { get; set; }

        string IDColumn { get; }

        Dictionary<string, object> GetInsertParameters();

        Dictionary<string, object> GetUpdateParameters();
        string GetUpdateQuery();

        Dictionary<string, object> GetDeleteParameters();
        string GetDeleteCondition();

        //vraca jedan objekat
        string GetFindCondition();
        Dictionary<string, object> GetFindParameters();

        //za kompleksene operacije - vraca listu objekata
        string GetSearchCondition();
        Dictionary<string, object> GetSearchParameters();

        IEntity ReadObjectRow(SqlDataReader reader);
    }
}
