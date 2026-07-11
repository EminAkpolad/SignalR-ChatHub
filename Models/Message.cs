namespace MesjUygulamasi.Models
{
    public class Message
    {
        public int Id { get; set; }
        public string? Content { get; set; }
        public string? SenderId {  get; set; }
        public string? UserName { get; set; }
        public string? ReceiverId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsRead { get; set; } = false;
        public string? Status { get; set; }
    }
}
