using MesjUygulamasi.Data;
using MesjUygulamasi.Models;
using MesjUygulamasi.Repositories.Interfaces;

namespace MesjUygulamasi.Repositories.Implement
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public IGenericRepository<Message> Messages { get; set; }

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Messages = new GenericRepository<Message>(_context);
        }

        public async Task<int> CompleteAsync()
        {
            try
            {
                var result = await _context.SaveChangesAsync();
                Console.WriteLine($"Kaydedilen kayıt sayısı: {result}");
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine("===== HATA =====");
                Console.WriteLine(ex.ToString());

                if (ex.InnerException != null)
                {
                    Console.WriteLine("===== INNER EXCEPTION =====");
                    Console.WriteLine(ex.InnerException.ToString());
                }
                throw;
            }
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}