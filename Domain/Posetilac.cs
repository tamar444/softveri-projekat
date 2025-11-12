using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;


namespace Domain
{
    public class Posetilac : IEntity, IJoinEntity
    {
        public long IdPosetilac { get; set; }
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public string Email { get; set; }

        public KategorijaPosetioca KategorijaPosetioca { get; set; }

        public long IdKategorije {  get; set; }

        public string TableName => "Posetilac";

        public object SelectValues
        {
            get
            {
                if (string.IsNullOrEmpty(JoinClause))
                    return "idPosetilac, ime, prezime, email, idKategorija";

                return "pos.idPosetilac, pos.ime, pos.prezime, pos.email, pos.idKategorija, kp.naziv AS NazivKategorije";
            }
        }
        public string SearchKeyword { get ; set ; }
        public string SearchCriteria { get; set; }

        public string TableAlias => "pos";
        public string IDColumn => "idPosetilac";


        public string JoinClause { get; set; }

        public string WhereClause { get; set; }

        public Dictionary<string, object> JoinParameters { get; set; }


        public string GetDeleteCondition() => "idPosetilac = @Id";

        public Dictionary<string, object> GetDeleteParameters() => new() { ["@Id"] = IdPosetilac };

        public string GetFindCondition() => "idPosetilac = @Id";

        public Dictionary<string, object> GetFindParameters() => new() { ["@Id"] = IdPosetilac };

        public Dictionary<string, object> GetInsertParameters() => new()
        {
            ["@ime"] = Ime,
            ["@prezime"] = Prezime,
            ["@email"] = Email,
            ["@idKategorija"] = IdKategorije
        };

        public Dictionary<string, object> GetUpdateParameters() => new()
        {
            ["@Id"] = IdPosetilac,
            ["@ime"] = Ime,
            ["@prezime"] = Prezime,
            ["@email"] = Email,
            ["@idKategorija"] = IdKategorije
        };

        public string GetSearchCondition()
        {
            if (string.IsNullOrEmpty(SearchCriteria))
            {
                return "Ime LIKE @kw OR Prezime LIKE @kw OR Email LIKE @kw";
            }
            switch (SearchCriteria)
            {
                case "Ime":
                    return "Ime LIKE @kw";
                case "Prezime":
                    return "Prezime LIKE @kw";
                case "Email":
                    return "Email LIKE @kw";
                default:
                    return "Ime LIKE @kw OR Prezime LIKE @kw OR Email LIKE @kw";
            }
        }
        public Dictionary<string, object> GetSearchParameters() =>
             new() { ["@kw"] = "%" + SearchKeyword + "%" };

        public string GetUpdateQuery() =>
            "SET ime = @ime, prezime = @prezime, email = @email, idKategorija = @idKategorija WHERE idPosetilac = @Id";

        public List<IEntity> ReadAll(SqlDataReader reader)
        {
            List<IEntity> posetioci = new();
            while (reader.Read())
            {
                posetioci.Add(ReadObjectRow(reader));
            }
            return posetioci;
        }

        public IEntity ReadObjectRow(SqlDataReader reader)
        {
            Posetilac p = new Posetilac()
            {
                IdPosetilac = reader.GetInt64("idPosetilac"),
                Ime = reader.GetString("ime"),
                Prezime = reader.GetString("prezime"),
                Email = reader.GetString("email"),
                IdKategorije = reader.IsDBNull(reader.GetOrdinal("idKategorija"))
                                ? 0
                                : reader.GetInt64(reader.GetOrdinal("idKategorija")),

            };

            if (reader.HasColumn("NazivKategorije"))
            {
                p.KategorijaPosetioca = new KategorijaPosetioca()
                {
                    Naziv = reader.GetString("NazivKategorije")
                };
            }



            return p;
        }


        public override string ToString()
        {
            return Ime + " " + Prezime;
        }

    }
}
