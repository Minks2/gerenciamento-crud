using Dapper;
using Domain;
using MySqlConnector;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Repository
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly string _connectionString;

        public CategoriaRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<IEnumerable<Categoria>> GetAllCategoriasAsync()
        {
            using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            return await connection.QueryAsync<Categoria>("SELECT * FROM categoria");
        }

    }
}