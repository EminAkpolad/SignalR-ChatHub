using MesjUygulamasi.Models;

namespace MesjUygulamasi.Repositories.Interfaces
{
    public interface IUnitOfWork:IDisposable
    {
        IGenericRepository<Message> Messages { get; set; }

        Task<int> CompleteAsync();
        new void Dispose();
    }
}
