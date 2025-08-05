using QLConnector.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QLConnector.Repository
{
    public interface IQueryStorageRepository
    {
        Task SaveQueryAsync(SavedQueryModel query);
        Task<List<SavedQueryModel>> GetAllQueriesAsync();
        Task<SavedQueryModel?> GetQueryByIdAsync(int id);

    }
}
