using Microsoft.Data.SqlClient;
using System.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class SpecKustos : IEntity
    {
        public long IdKustos { get; set; }
        public long IdSpecijalizacija { get; set; }
        public DateTime DatumDobijanja { get; set; }

        public string TableName => "SpecKustos";
        public object SelectValues => "*";

        public string SearchKeyword { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public string IDColumn => "";

        public Dictionary<string, object> GetInsertParameters() => new()
        {
            ["@idKustos"] = IdKustos,
            ["@idSpecijalizacija"] = IdSpecijalizacija,
            ["@datumDobijanja"] = DatumDobijanja
        };

        
        public Dictionary<string, object> GetUpdateParameters() => new()
        {
            ["@idKustos"] = IdKustos,
            ["@idSpecijalizacija"] = IdSpecijalizacija,
            ["@datumDobijanja"] = DatumDobijanja
        };

        public string GetUpdateQuery() =>
            "SET datumDobijanja = @datumDobijanja WHERE idKustos = @idKustos AND idSpecijalizacija = @idSpecijalizacija";

        public Dictionary<string, object> GetDeleteParameters() => new()
        {
            ["@idKustos"] = IdKustos,
            ["@idSpecijalizacija"] = IdSpecijalizacija
        };

        public string GetDeleteCondition() => "idKustos = @idKustos AND idSpecijalizacija = @idSpecijalizacija";

        public IEntity ReadObjectRow(SqlDataReader reader)
        {
            SpecKustos s = new SpecKustos()
            {
                IdKustos = reader.GetInt64("idKustos"),
                IdSpecijalizacija = reader.GetInt64("idSpecijalizacija"),
                DatumDobijanja = reader.GetDateTime("datumDobijanja")
            };
            return s;
        }

        public string GetSearchCondition() => throw new NotImplementedException();
        public Dictionary<string, object> GetSearchParameters() => throw new NotImplementedException();
        public string GetFindCondition() => throw new NotImplementedException();
        public Dictionary<string, object> GetFindParameters() => throw new NotImplementedException();
    }
}
