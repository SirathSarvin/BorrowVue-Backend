using BorrowVue.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BorrowVue.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Item> Items => Set<Item>();
    public DbSet<Lending> Lendings => Set<Lending>();
}