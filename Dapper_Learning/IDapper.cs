using System.Data;
using Dapper_Learning.Model;

namespace Dapper_Learning
{
    public interface IDapper
    {
        Task<IEnumerable<Userr>> AllUsers();
        Task<Userr> UserByID(int Id);
        Task<int> Add(Userr user);

    }
}
