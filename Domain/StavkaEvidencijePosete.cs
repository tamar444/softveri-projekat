using Microsoft.Data.SqlClient;
using System.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class StavkaEvidencije : IEntity
    {
        public long IdStavke { get; set; }
        public long IdEvidencije { get; set; }

        public string DodatniMaterijal { get; set; }
        public TimeOnly VremeDolaska { get; set; }
        public TimeOnly VremeOdlaska { get; set; }
        public int? OcenaPostavke { get; set; }
        public long IdPostavka { get; set; }
        public TimeSpan? TrajanjeObilaska { get; set; }

        public Postavka Postavka { get; set; }
        public string TableName => "StavkaEvidencije";
        public string TableAlias => "se";
        public object SelectValues => "*";
        public string SearchKeyword { get; set; }

        public string IDColumn => "";

        public Dictionary<string, object> GetInsertParameters() => new()
        {
            ["@idEvidencije"] = IdEvidencije,
            ["@dodatniMaterijal"] = DodatniMaterijal,
            ["@vremeDolaska"] = VremeDolaska.ToTimeSpan(),
            ["@vremeOdlaska"] = VremeOdlaska.ToTimeSpan(),
            ["@ocenaPostavke"] = OcenaPostavke ?? (object)DBNull.Value,
            ["@idPostavka"] = IdPostavka,
        };

        public Dictionary<string, object> GetUpdateParameters() => new()
        {
            ["@idStavke"] = IdStavke,
            ["@idEvidencije"] = IdEvidencije,
            ["@dodatniMaterijal"] = DodatniMaterijal,
            ["@vremeDolaska"] = VremeDolaska,
            ["@vremeOdlaska"] = VremeOdlaska,
            ["@ocenaPostavke"] = OcenaPostavke ?? (object)DBNull.Value,
            ["@idPostavka"] = IdPostavka,
        };

        public string GetUpdateQuery() =>
                "SET idEvidencije = @idEvidencije, dodatniMaterijal = @dodatniMaterijal, " +
                "vremeDolaska = @vremeDolaska, vremeOdlaska = @vremeOdlaska, " +
                "ocenaPostavke = @ocenaPostavke, idPostavka = @idPostavka " +
                "WHERE idStavke = @idStavke";

        public Dictionary<string, object> GetDeleteParameters() =>
            new() { ["@idStavke"] = IdStavke };
        public string GetDeleteCondition() => "idStavke = @idStavke";

        public string GetFindCondition() => "idStavke = @idStavke";
        public Dictionary<string, object> GetFindParameters() =>
            new() { ["@idStavke"] = IdStavke };

        public string GetSearchCondition() =>
            "dodatniMaterijal LIKE @kw OR CAST(idStavke AS NVARCHAR) LIKE @kw";
        public Dictionary<string, object> GetSearchParameters() =>
            new() { ["@kw"] = $"%{SearchKeyword}%" };

        public IEntity ReadObjectRow(SqlDataReader reader)
        {
            StavkaEvidencije se = new()
            {
                IdStavke = reader.GetInt64(reader.GetOrdinal("idStavke")),
                IdEvidencije = reader.GetInt64(reader.GetOrdinal("idEvidencije")),
                DodatniMaterijal = reader.GetString(reader.GetOrdinal("dodatniMaterijal")),
                VremeDolaska = TimeOnly.FromTimeSpan(reader.GetTimeSpan(reader.GetOrdinal("vremeDolaska"))),
                VremeOdlaska = TimeOnly.FromTimeSpan(reader.GetTimeSpan(reader.GetOrdinal("vremeOdlaska"))),
                OcenaPostavke = reader.IsDBNull(reader.GetOrdinal("ocenaPostavke"))
                    ? null
                    : reader.GetInt32(reader.GetOrdinal("ocenaPostavke")),
                IdPostavka = reader.GetInt64(reader.GetOrdinal("idPostavka")),
                TrajanjeObilaska = reader.IsDBNull(reader.GetOrdinal("trajanjeObilaska"))
                    ? null
                    : reader.GetTimeSpan(reader.GetOrdinal("trajanjeObilaska"))
            };
            return se;
        }

        public List<IEntity> ReadAll(SqlDataReader reader)
        {
            List<IEntity> stavke = new();
            while (reader.Read())
            {
                stavke.Add(ReadObjectRow(reader));
            }
            return stavke;
        }
    }
}
