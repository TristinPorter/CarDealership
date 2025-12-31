using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    // DbSet for staff table
    public DbSet<Staff> Staff { get; set; }

    // DbSet for stock table (unchanged)
    public DbSet<Stock> Stock { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Map the entity to the Staff table
        modelBuilder.Entity<Staff>()
            .ToTable("staff") // Ensure table name is in lowercase
            .HasKey(s => s.uid); // Use 'uid' as the primary key

        modelBuilder.Entity<Staff>()
            .Property(s => s.username)
            .HasColumnName("username"); // Ensure the username is mapped correctly

        modelBuilder.Entity<Staff>()
            .Property(s => s.hashword)
            .HasColumnName("hashword"); // Ensure the password hash column is correctly mapped

        // Map the Stock entity
        modelBuilder.Entity<Stock>()
            .ToTable("stock") // Ensure table name is in lowercase
            .HasKey(s => s.model); // Use 'model' as the primary key for Stock

        // Call the base implementation
        base.OnModelCreating(modelBuilder);
    }
}
