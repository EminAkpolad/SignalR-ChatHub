using MesjUygulamasi.Models;
using MesjUygulamasi.Services.Interface;
using Microsoft.AspNetCore.SignalR;

namespace MesjUygulamasi.Hubs
{
    public class ChatHub : Hub
    {
        private readonly IMessageService _messageService;
        public ChatHub(IMessageService messageService)
        {
            _messageService = messageService;
        }
        public async Task SendMessage(string UserName, string message)
        {
            var msg = new Message
            {
                UserName = UserName,
                Content = message
            };

            try
            {
                await _messageService.AddAsync(msg);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                throw;
            }

            await Clients.All.SendAsync("ReceiveMessage", UserName, message);
        }

        public async Task DeleteMessage(int id)
        {
            await _messageService.DeleteAsync(id);

            await Clients.All.SendAsync("MessageDeleted", id);
        }
    }
}
