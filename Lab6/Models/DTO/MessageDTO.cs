namespace Lab6.Models.DTO
{
    public class MessageDTO
    {
        public int Id { get; set; }
        public string? RoomName { get; set; }
        public string MessageBody { get; set; } = string.Empty;
        public byte MessageType { get; set; } 
        public DateTime CreatedAt { get; set; }
    }
}
