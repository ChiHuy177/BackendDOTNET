namespace Lab_4.Models.DTO
{
    public class LoanCreateDTO
    {
        public int UserId { get; set; }
        public int BookId { get; set; }
        public DateTime DueDate { get; set; }
    }
}
