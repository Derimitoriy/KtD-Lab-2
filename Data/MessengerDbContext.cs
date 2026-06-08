using Microsoft.EntityFrameworkCore;
using KtD_Lab_2.Models;

namespace KtD_Lab_2.Data;

public class MessengerDbContext : DbContext
{
    public MessengerDbContext(DbContextOptions<MessengerDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Conversation> Conversations => Set<Conversation>();
    public DbSet<Message> Messages => Set<Message>();
    public DbSet<MessageStatus> MessageStatuses => Set<MessageStatus>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasIndex(u => u.Name).IsUnique();

        modelBuilder.Entity<Conversation>()
            .HasMany(c => c.Participants)
            .WithMany(u => u.Conversations)
            .UsingEntity(j => j.ToTable("ConversationParticipants"));

        modelBuilder.Entity<Message>()
            .HasOne(m => m.Sender)
            .WithMany()
            .HasForeignKey(m => m.SenderId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MessageStatus>()
            .HasOne(ms => ms.Message)
            .WithMany(m => m.Statuses)
            .HasForeignKey(ms => ms.MessageId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<MessageStatus>()
            .HasOne(ms => ms.User)
            .WithMany()
            .HasForeignKey(ms => ms.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MessageStatus>()
            .HasIndex(ms => new { ms.MessageId, ms.UserId })
            .IsUnique();
    }
}