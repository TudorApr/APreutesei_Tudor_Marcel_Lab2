using Microsoft.EntityFrameworkCore;
using APreutesei_Tudor_Marcel_Lab2.Models;

public class APreutesei_Tudor_Marcel_Lab2Context(DbContextOptions<APreutesei_Tudor_Marcel_Lab2Context> options) : DbContext(options)
{
    public DbSet<APreutesei_Tudor_Marcel_Lab2.Models.Book> Book { get; set; } = default!;
    public DbSet<APreutesei_Tudor_Marcel_Lab2.Models.Publisher> Publisher { get; set; } = default!;
    public DbSet<APreutesei_Tudor_Marcel_Lab2.Models.Author> Author { get; set; } = default!;
    public DbSet<APreutesei_Tudor_Marcel_Lab2.Models.Category> Category { get; set; } = default!;
    public DbSet<APreutesei_Tudor_Marcel_Lab2.Models.Member> Member { get; set; } = default!;
    public DbSet<APreutesei_Tudor_Marcel_Lab2.Models.Borrowing> Borrowing { get; set; } = default!;
}
