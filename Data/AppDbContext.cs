using Microsoft.EntityFrameworkCore;
using NotatnikAPI.Models;

namespace NotatnikAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Note> Notes { get; set; }
    public DbSet<User> Users { get; set; }
}