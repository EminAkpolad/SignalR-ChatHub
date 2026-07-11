using MesjUygulamasi.Repositories.Interfaces;
using MesjUygulamasi.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using MesjUygulamasi.Models;

namespace MesjUygulamasi.Repositories.Implement
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly AppDbContext _context;
        private readonly DbSet<T> _dbSet;

        public GenericRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public async Task<List<Message>> GetSendMessageAsync(string SenderId, string ReceiverId)
        {
            return await _context.Messages
         .Where(m => (m.SenderId == SenderId && m.ReceiverId == ReceiverId) ||
                     (m.SenderId == ReceiverId && m.ReceiverId == SenderId))
         .OrderBy(m => m.CreatedAt)
         .ToListAsync();
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }
        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
        }
        public void Update(T entity)
        {
            _dbSet.Update(entity);
        }

        public void Delete(T entity)
        {
            _dbSet.Remove(entity);
        }

        public async Task<List<Message>> GetAllAsync()
        {
            return await _context.Messages.ToListAsync();
        }
    }
}
