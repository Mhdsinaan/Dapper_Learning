using System.Data;
using System.Data.SqlClient;
using Dapper_Learning.Model;
using Dapper;


namespace Dapper_Learning
{
    public class dapperService : IDapper
    {

      private readonly  IDbConnection _connection;
        private readonly IConfiguration _configuration;
        public dapperService(IConfiguration configuration)
        {
            _configuration = configuration;
            _connection = new SqlConnection(_configuration.GetConnectionString("connection"));
        }

        public async Task<int> Add(Userr user)
        {
            var sql = "INSERT INTO Userr (Name,Email) Values(@Name,@Email)";
            return await _connection.ExecuteAsync(sql, user);
        }

        public async Task<IEnumerable<Userr>> AllUsers()
        {
            var qry = "SELECT * FROM Userr";
            return await _connection.QueryAsync<Userr>(qry);
        }

        public async Task<Userr> UserByID(int Id)
        {
            var qry= "SELECT * FROM Userr WHERE Id = @Id";
            return await _connection.QueryFirstOrDefaultAsync<Userr>(qry, new { Id = Id });
        }
    }
}
