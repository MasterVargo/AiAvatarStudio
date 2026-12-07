using AiAvatar.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace AiAvatar.Server.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Avatar> Avatars => Set<Avatar>();
    public DbSet<ChatMessageEntity> Messages => Set<ChatMessageEntity>();
}
