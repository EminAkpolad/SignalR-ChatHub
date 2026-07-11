using MesjUygulamasi.Models;
using MesjUygulamasi.Repositories.Interfaces;
using MesjUygulamasi.Services.Interface;

namespace MesjUygulamasi.Services.Implement
{
    public class MessageService:IMessageService
    {

        private readonly IUnitOfWork _uow;

        public MessageService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<Message> GetByIdAsync(int id)
        {
            var msg = await _uow.Messages.GetByIdAsync(id);
            if (msg == null) throw new KeyNotFoundException("Mesaj Bulunamadi");
            return msg;
        }

        public async Task<List<Message>> GetSendMessageAsync(string SenderId,string ReceiverId)
        {
            return await _uow.Messages.GetSendMessageAsync(SenderId, ReceiverId);
        }

        public async Task AddAsync(Message model)
        {
            Console.WriteLine("service girdi");
            await _uow.Messages.AddAsync(model);
                Console.WriteLine("Repository geçti");
            await _uow.CompleteAsync();
                Console.WriteLine("SaveChanges oldu");

        }

        public async Task UpdateAsync(int id,string status)
        {
            var msg = await GetByIdAsync(id);
                msg.Status = status;
                _uow.Messages.Update(msg);
                await _uow.CompleteAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var msg = await GetByIdAsync(id);
                _uow.Messages.Delete(msg);
                await _uow.CompleteAsync();
        }

        public async Task<List<Message>> GetAllAsync()
        {
            return await _uow.Messages.GetAllAsync();
        }
    }
}
