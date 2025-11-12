using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;

namespace Domain
{
    [Serializable]
    public class EvidencijaPosete : IEntity, IJoinEntity
    {
        public long IdEvidencijaPosete { get; set; }
        public DateOnly DatumPosete { get; set; }
        public TimeOnly? UkupnoVreme { get; set; }   
        public double? ProsecnaOcena { get; set; }  

        public BindingList<StavkaEvidencije> Stavke { get; set; }


        public long IdKustos { get; set; }
        public long IdPosetilac { get; set; }

        public Kustos Kustos { get; set; }
        public Posetilac Posetilac { get; set; }

        public string UkupnoVremeFormatted =>
            UkupnoVreme?.ToString("hh\\:mm\\:ss") ?? "00:00:00";

        public string TableName => "EvidencijaPosete";
        public string TableAlias => "ep";

        public string IDColumn => "idEvidencija";


        public object SelectValues
        {
            get
            {
                //ako nema join-a, koristim direktan pristup kolonama bez aliasa
                if (string.IsNullOrEmpty(JoinClause))
                {
                    return "idEvidencija, datumPosete, ukupnoVreme, prosecnaOcena, idKustos, idPosetilac";
                }

                //ako ima join-a, koristim aliase
                string baseSelect = "ep.idEvidencija, ep.datumPosete, ep.ukupnoVreme, ep.prosecnaOcena, ep.idKustos, ep.idPosetilac";

                if (JoinClause.ToLower().Contains("kustos"))
                {
                    baseSelect += ", k.idKustos AS KustosId, k.ime AS KustosIme, k.prezime AS KustosPrezime, k.email AS KustosEmail, k.username AS KustosUsername, k.password AS KustosPassword";
                }

                if (JoinClause.ToLower().Contains("posetilac"))
                {
                    baseSelect += ", p.idPosetilac AS PosetilacId, p.ime AS PosetilacIme, p.prezime AS PosetilacPrezime, p.email AS PosetilacEmail, p.idKategorija AS PosetilacIdKategorija";
                }

                return baseSelect;
            }
        }

        public string SearchKeyword { get; set; }
        public string JoinClause { get; set; } = "";
        public string WhereClause { get; set; }
        public Dictionary<string, object> JoinParameters { get; set; } = new();

        public Dictionary<string, object> GetInsertParameters() => new()
        {
            ["@datumPosete"] = DatumPosete,
            ["@ukupnoVreme"] = UkupnoVreme ?? (object)DBNull.Value,
            ["@prosecnaOcena"] = ProsecnaOcena ?? (object)DBNull.Value,
            ["@idKustos"] = IdKustos,
            ["@idPosetilac"] = IdPosetilac
        };

        public Dictionary<string, object> GetUpdateParameters() => new()
        {
            ["@idEvidencija"] = IdEvidencijaPosete,
            ["@datumPosete"] = DatumPosete,
            ["@idKustos"] = IdKustos,
            ["@idPosetilac"] = IdPosetilac
        };

        public string GetUpdateQuery() =>
                    "SET datumPosete = @datumPosete, " +
                    "idKustos = @idKustos, idPosetilac = @idPosetilac " +
                    "WHERE idEvidencija = @idEvidencija";

        public Dictionary<string, object> GetDeleteParameters() => new() { ["@idEvidencija"] = IdEvidencijaPosete };
        public string GetDeleteCondition() => "idEvidencija = @idEvidencija";

        public string GetFindCondition() => "idEvidencija = @idEvidencija";
        public Dictionary<string, object> GetFindParameters() =>
            new() { ["@idEvidencija"] = IdEvidencijaPosete };

        public string GetSearchCondition() =>
            "CAST(ep.idEvidencija AS NVARCHAR) LIKE @kw OR CAST(ep.prosecnaOcena AS NVARCHAR) LIKE @kw";
        public Dictionary<string, object> GetSearchParameters() =>
            new() { ["@kw"] = $"%{SearchKeyword}%" };

        public IEntity ReadObjectRow(SqlDataReader reader)
        {
            EvidencijaPosete ep = new()
            {
                IdEvidencijaPosete = reader.GetInt64(reader.GetOrdinal("idEvidencija")),
                DatumPosete = DateOnly.FromDateTime(reader.GetDateTime(reader.GetOrdinal("datumPosete"))),
                UkupnoVreme = reader.IsDBNull(reader.GetOrdinal("ukupnoVreme"))
                    ? null
                    : TimeOnly.FromTimeSpan(reader.GetTimeSpan(reader.GetOrdinal("ukupnoVreme"))),
                ProsecnaOcena = reader.IsDBNull(reader.GetOrdinal("prosecnaOcena"))
                    ? null
                    : reader.GetDouble(reader.GetOrdinal("prosecnaOcena")),
                IdKustos = reader.GetInt64(reader.GetOrdinal("idKustos")),
                IdPosetilac = reader.GetInt64(reader.GetOrdinal("idPosetilac"))
            };

            try
            {
                if (reader.HasColumn("KustosId"))
                {
                    ep.Kustos = new Kustos
                    {
                        IdKustos = reader.GetInt64(reader.GetOrdinal("KustosId")),
                        Ime = reader.GetString(reader.GetOrdinal("KustosIme")),
                        Prezime = reader.GetString(reader.GetOrdinal("KustosPrezime")),
                        Email = reader.GetString(reader.GetOrdinal("KustosEmail")),
                        Username = reader.GetString(reader.GetOrdinal("KustosUsername")),
                        Password = reader.GetString(reader.GetOrdinal("KustosPassword"))
                    };
                }

                if (reader.HasColumn("PosetilacId"))
                {
                    ep.Posetilac = new Posetilac
                    {
                        IdPosetilac = reader.GetInt64(reader.GetOrdinal("PosetilacId")),
                        Ime = reader.GetString(reader.GetOrdinal("PosetilacIme")),
                        Prezime = reader.GetString(reader.GetOrdinal("PosetilacPrezime")),
                        Email = reader.GetString(reader.GetOrdinal("PosetilacEmail")),
                        IdKategorije = reader.GetInt64(reader.GetOrdinal("PosetilacIdKategorija")),

                    };
                }
            }
            catch { }

            return ep;
        }

        public List<IEntity> ReadAll(SqlDataReader reader)
        {
            List<IEntity> evidencije = new();
            while (reader.Read())
            {
                evidencije.Add(ReadObjectRow(reader));
            }
            return evidencije;
        }
    }

    public static class SqlDataReaderExtensions
    {
        public static bool HasColumn(this SqlDataReader reader, string columnName)
        {
            for (int i = 0; i < reader.FieldCount; i++)
                if (reader.GetName(i).Equals(columnName, StringComparison.OrdinalIgnoreCase))
                    return true;
            return false;
        }
    }
}
