using MesjUygulamasi.Models;
using MesjUygulamasi.Services;
using MesjUygulamasi.Services.Interface;
using Microsoft.AspNetCore.Mvc;
namespace MesjUygulamasi.Controllers
{
    public class MessageController : Controller
    {
        private readonly IMessageService _messageService;

        public MessageController(IMessageService messageService)
        {
            _messageService = messageService;
        }


        public async Task<ActionResult> Index()
        {
            var message=await _messageService.GetAllAsync();
            return View(message);
        }
    }
}
