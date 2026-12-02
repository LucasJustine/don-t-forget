using DontForget.Shared;
using Microsoft.EntityFrameworkCore;

namespace DontForget.Api.Models;

public partial class DontForgetContext : DbContext
{
    public DontForgetContext(DbContextOptions<DontForgetContext> options)
        : base(options)
    {
    }

    public DbSet<Note> Notes { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Note>()
         .Property(n => n.Type)
         .HasConversion<string>()
         .HasMaxLength(20)
         .HasDefaultValue(NoteType.Text);
    }
}