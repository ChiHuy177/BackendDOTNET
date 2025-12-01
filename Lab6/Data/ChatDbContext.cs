using Lab6.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab6.Data
{
    public class ChatDbContext: DbContext
    {
        public ChatDbContext(DbContextOptions<ChatDbContext> options): base(options) { }

        public DbSet<Message> Messages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Message>(entity =>
            {
                entity.ToTable("Messages");

                entity.HasKey(m => m.Id);

                entity.Property(m => m.RoomName)
                      .HasMaxLength(50);

                entity.Property(m => m.MessageBody)
                      .IsRequired()
                      .HasColumnType("nvarchar(max)");

                entity.Property(m => m.MessageType)
                      .HasConversion<byte>();

                entity.Property(m => m.CreatedAt)
                      .HasColumnType("datetime");
            });
        }
    }
}
