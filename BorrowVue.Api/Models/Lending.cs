namespace BorrowVue.Api.Models
{
    public class Lending
    {
        public int Id { get; set; }
        public int ItemId { get; set; }
        public Item Item { get; set; } = null!;

        public string BorrowerName { get; set; } = string.Empty;
        public string? BorrowerPhone { get; set; }

        public DateTime LentDate { get; set; } = DateTime.UtcNow;
        public DateTime? ReturnDate { get; set; }    
        public bool IsReturned { get; set; } = false;
    }
}
