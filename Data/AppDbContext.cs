using Microsoft.EntityFrameworkCore;
using OneTimeSecret.Models;

namespace OneTimeSecret.Data;

public class AppDbContext : DbContext
{
    public DbSet<SecretMessage> SecretMessages => Set<SecretMessage>();
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
}