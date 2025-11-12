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
    public class KategorijaPosetioca : IEntity
    {
        public long IdKategorijaPosetioca { get; set; }
        public string Naziv { get; set; }

        public string TableName => "KategorijaPosetioca";
        public object SelectValues => "*";
        public string SearchKeyword { get; set; }

        public string IDColumn => "idKategorija";

        public Dictionary<string, object> GetInsertParameters() => new()
        {
            ["@Naziv"] = Naziv
        };

        public Dictionary<string, object> GetUpdateParameters() => new()
        {
            ["@IdKategorija"] = IdKategorijaPosetioca,
            ["@Naziv"] = Naziv
        };

        public string GetUpdateQuery() =>
            "SET Naziv = @Naziv WHERE idKategorija = @IdKategorija";

        public Dictionary<string, object> GetDeleteParameters() => new()
        {
            ["@IdKategorija"] = IdKategorijaPosetioca
        };

        public string GetDeleteCondition() => "idKategorija = @IdKategorija";

        public string GetFindCondition() => "idKategorija = @IdKategorija";

        public Dictionary<string, object> GetFindParameters() =>
            new() { ["@IdKategorija"] = IdKategorijaPosetioca };

        public string GetSearchCondition() => "naziv LIKE @kw";

        public Dictionary<string, object> GetSearchParameters() =>
            new() { ["@kw"] = $"%{SearchKeyword}%" };

        public IEntity ReadObjectRow(SqlDataReader reader)
        {
            KategorijaPosetioca k = new()
            {
                IdKategorijaPosetioca = reader.GetInt64("idKategorija"),
                Naziv = reader.GetString("naziv")
            };
            return k;
        }

        public override string ToString()
        {
            return Naziv;
        }
    }
}
