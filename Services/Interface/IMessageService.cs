using MesjUygulamasi.Models;
namespace MesjUygulamasi.Services.Interface
{
    public interface IMessageService
    {
        Task<List<Message>> GetSendMessageAsync(string SenderId, string ReceiverId);
        Task<List<Message>> GetAllAsync();
        Task <Message> GetByIdAsync(int id);
        Task AddAsync(Message model);
        Task UpdateAsync(int id,string status);
        Task DeleteAsync(int id);
    }
}
