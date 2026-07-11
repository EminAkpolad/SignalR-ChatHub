using MesjUygulamasi.Models;

namespace MesjUygulamasi.Repositories.Interfaces
{
    public interface IGenericRepository<T> where T:class
    {

        Task<List<Message>> GetSendMessageAsync(string SenderId, string ReceiverId);
        Task<List<Message>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        Task AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);
    }
}
