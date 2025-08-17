using Microsoft.EntityFrameworkCore;
using Laboratorio_16082025.Models;
using Microsoft.Extensions.Options;

namespace Laboratorio_16082025.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

   

   public DbSet<Message> Messages => Set<Message>();

    
}
