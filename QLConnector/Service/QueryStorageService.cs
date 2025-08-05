using QLConnector.Models;
using QLConnector.Repository;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QLConnector.Service
{
    public class QueryStorageService
    {
        private readonly IQueryStorageRepository _repository;

        public QueryStorageService(IQueryStorageRepository repository)
        {
            _repository = repository;
        }

        public async Task SaveQueryAsync(SavedQueryModel query)
        {
            await _repository.SaveQueryAsync(query);
        }

        public async Task<List<SavedQueryModel>> GetAllQueriesAsync()
        {
            return await _repository.GetAllQueriesAsync();
        }


        public async Task<SavedQueryModel?> GetQueryByIdAsync(int id)
        {
            return await _repository.GetQueryByIdAsync(id);
        }
    }
}
