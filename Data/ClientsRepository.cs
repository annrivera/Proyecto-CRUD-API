using Dapper;
using MySql.Data.MySqlClient;
using System.Data;
using TestClientsAPI.Models;

namespace TestClientsAPI.Data
{
    public class ClientsRepository
    {
        private readonly string _connectionString;

        public ClientsRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        private IDbConnection Connection()
            => new MySqlConnection(_connectionString);

        public IEnumerable<Clients> GetAll()
        {
            using var db = Connection();
            return db.Query<Clients>("SELECT * FROM clientes");
        }

        public Clients GetById(int id)
        {
            using var db = Connection();
            return db.QueryFirstOrDefault<Clients>(
                "SELECT * FROM clientes WHERE id = @Id",
                new { Id = id });
        }

        public void Create(Clients cliente)
        {
            using var db = Connection();
            string sql = @"INSERT INTO clientes 
                       (nombre, cedula, nacionalidad, genero, estado_civil)
                       VALUES (@Nombre, @Cedula, @Nacionalidad, @Genero, @Estado_Civil)";
            db.Execute(sql, cliente);
        }

        public void Update(int id, Clients cliente)
        {
            using var db = Connection();
            string sql = @"UPDATE clientes SET
                       nombre=@Nombre,
                       cedula=@Cedula,
                       nacionalidad=@Nacionalidad,
                       genero=@Genero,
                       estado_civil=@Estado_Civil
                       WHERE id=@Id";
            db.Execute(sql, new
            {
                cliente.Nombre,
                cliente.Cedula,
                cliente.Nacionalidad,
                cliente.Genero,
                cliente.Estado_Civil,
                Id = id
            });
        }

        public void Delete(int id)
        {
            using var db = Connection();
            db.Execute("DELETE FROM clientes WHERE id=@Id", new { Id = id });
        }
    }
}
