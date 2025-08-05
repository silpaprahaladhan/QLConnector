using Microsoft.EntityFrameworkCore;
using QLConnector.Models;
using QLConnector.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QLConnector.Repository
{
    public class QueryStorageRepository : IQueryStorageRepository
    {
        private readonly AppDbContext _context;

        public QueryStorageRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task SaveQueryAsync(SavedQueryModel query)
        {
            _context.SavedQueries.Add(query);
            await _context.SaveChangesAsync();
        }

        public async Task<List<SavedQueryModel>> GetAllQueriesAsync()
        {
            return await _context.SavedQueries.ToListAsync();
        }


        public async Task<SavedQueryModel?> GetQueryByIdAsync(int id)
        {
            return await _context.Set<SavedQueryModel>().FindAsync(id);
        }

    }
}
