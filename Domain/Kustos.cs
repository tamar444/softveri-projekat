using Microsoft.Data.SqlClient;
using System.Data;

namespace Domain
{
    public class Kustos : IEntity, IJoinEntity
    {

        public long IdKustos { get; set; }
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public string Email { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }

        public string TableName => "Kustos";

        public object SelectValues => "*";

        public string SearchKeyword { get; set; }

        public string TableAlias => "k";

        public string JoinClause { get; set; }
        public string WhereClause { get; set; }

        public Dictionary<string, object> JoinParameters { get; set; } = new();

        public string IDColumn => "idKustos";

        public Dictionary<string, object> GetInsertParameters() => new()
        {
            ["@ime"] = Ime,
            ["@prezime"] = Prezime,
            ["@email"] = Email,
            ["@username"] = Username,
            ["@password"] = Password
        };

        public Dictionary<string, object> GetUpdateParameters() => new()
        {
            ["@IdKustos"] = IdKustos,
            ["@ime"] = Ime,
            ["@prezime"] = Prezime,
            ["@email"] = Email,
            ["@username"] = Username,
            ["@password"] = Password
        };

        public string GetUpdateQuery() =>
            "SET ime = @ime, prezime = @prezime, email = @email, username = @username, password = @password" +
            "WHERE idKustos = @IdKustos";

        public Dictionary<string, object> GetDeleteParameters() => new() { ["@Id"] = IdKustos };
        public Dictionary<string, object> GetFindParameters() => new() { ["@Id"] = IdKustos };
        public string GetDeleteCondition() => "idKustos = @Id";

        public string GetFindCondition() => "idKustos = @Id";


        public string GetSearchCondition() =>
            "Ime + ' ' + Prezime LIKE @kw";
        public Dictionary<string, object> GetSearchParameters() =>
            new() { ["@kw"] = SearchKeyword + "%" };

        public IEntity ReadObjectRow(SqlDataReader reader)
        {
            Kustos k = new Kustos()
            {
                IdKustos = reader.GetInt64("idKustos"),
                Ime = reader.GetString("ime"),
                Prezime = reader.GetString("prezime"),
                Email = reader.GetString("email"),
                Username = reader.GetString("username"),
                Password = reader.GetString("password"),
            };

            return k;
        }

        public List<IEntity> ReadAll(SqlDataReader reader)
        {
            List<IEntity> kustosi = new();
            while (reader.Read())
            {
                kustosi.Add(ReadObjectRow(reader));
            }
            return kustosi;
        }

        public override string ToString()
        {
            return Ime + " " + Prezime;
        }

    }
}
