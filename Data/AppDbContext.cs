using Microsoft.EntityFrameworkCore;
using FrontEndPeople.Models;

namespace FrontEndPeople.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<People> Peoples { get; set; }
}
