using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    [Serializable]
    public class Postavka : IEntity
    {
        public long IdPostavke { get; set; }
        public string Naziv { get; set; }
        public string Opis { get; set; }

        public string TableName => "Postavka";

        public object SelectValues => "*";

        public string SearchKeyword { get; set; }

        public string IDColumn => "idPostavka";

        public Dictionary<string, object> GetInsertParameters() => new()
        {
            ["@Naziv"] = Naziv,
            ["@Opis"] = Opis
        };

        public Dictionary<string, object> GetUpdateParameters() => new()
        {
            ["@IdPostavke"] = IdPostavke,
            ["@Naziv"] = Naziv,
            ["@Opis"] = Opis
        };

        public string GetUpdateQuery() =>
            "SET Naziv = @Naziv, Opis = @Opis WHERE idPostavke = @IdPostavke";

        public Dictionary<string, object> GetDeleteParameters() => new()
        {
            ["@IdPostavke"] = IdPostavke
        };

        public string GetDeleteCondition() => "idPostavke = @IdPostavke";

        public string GetFindCondition() => "idPostavke = @IdPostavke";
        public Dictionary<string, object> GetFindParameters() => new()
        {
            ["@IdPostavke"] = IdPostavke
        };

        public string GetSearchCondition() => "naziv LIKE @kw OR opis LIKE @kw";
        public Dictionary<string, object> GetSearchParameters() => new()
        {
            ["@kw"] = $"%{SearchKeyword}%"
        };

        public IEntity ReadObjectRow(SqlDataReader reader)
        {
            Postavka p = new Postavka()
            {
                IdPostavke = reader.GetInt64(reader.GetOrdinal("idPostavke")),
                Naziv = reader.GetString(reader.GetOrdinal("naziv")),
                Opis = reader.GetString(reader.GetOrdinal("opis")),
            };
            return p;
        }

        public override string ToString()
        {
            return Naziv;
        }
    }
}
