using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    using Microsoft.Data.SqlClient;
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    namespace Domain
    {
        [Serializable]
        public class Specijalizacija : IEntity
        {
            public long IdSpecijalizacija { get; set; }
            public string Naziv { get; set; }

            public string TableName => "Specijalizacija";
            public object SelectValues => "*";
            public string SearchKeyword { get; set; }

            public string IDColumn => "idSpecijalizacija";

            public Dictionary<string, object> GetInsertParameters() => new()
            {
                ["@Naziv"] = Naziv
            };

            public Dictionary<string, object> GetUpdateParameters() => new()
            {
                ["@Id"] = IdSpecijalizacija,
                ["@Naziv"] = Naziv
            };

            public string GetUpdateQuery() =>
                "SET naziv = @Naziv WHERE idSpecijalizacija = @Id";

            public Dictionary<string, object> GetDeleteParameters() => new() { ["@Id"] = IdSpecijalizacija };
            public string GetDeleteCondition() => "idSpecijalizacija = @Id";

            public string GetFindCondition() => "idSpecijalizacija = @Id";
            public Dictionary<string, object> GetFindParameters() =>
                new() { ["@Id"] = IdSpecijalizacija };

            public string GetSearchCondition() => "idSpecijalizacija = @kw OR naziv LIKE '%' + @kw + '%'";
            public Dictionary<string, object> GetSearchParameters() =>
                new() { ["@kw"] = SearchKeyword };

            public IEntity ReadObjectRow(SqlDataReader reader)
            {
                Specijalizacija s = new Specijalizacija()
                {
                    IdSpecijalizacija = reader.GetInt64("idSpecijalizacija"),
                    Naziv = reader.GetString("naziv"),
                };
                return s;
            }
        }
    }

}
