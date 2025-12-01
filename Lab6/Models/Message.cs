namespace Lab6.Models
{
    public class Message
    {
        public int Id { get; set; }
        public int? SenderId { get; set; }
        public int? ReceiverId { get; set; }
        public string? RoomName { get; set; }
        public string MessageBody { get; set; } = string.Empty!;
        public MessageType MessageType { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
