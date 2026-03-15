using AssetManagerAPI.Model;
using Microsoft.EntityFrameworkCore;
public class AppDBContext : DbContext
{
  public AppDBContext(DbContextOptions<AppDBContext> options) : base(options) { }
  public DbSet<User> Users { get; set; }
  public DbSet<Asset> Assets { get; set; }
  public DbSet<RequestTicket> RequestTickets { get; set; }
  public DbSet<MainTenanceLog> MainTenanceLogs { get; set; }

  //Override SaveChanges to automatically audit logs
  public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
  {
    var entities = ChangeTracker.Entries<Base>();
    foreach (var entity in entities)
    {
      if (entity.State == EntityState.Added)
      {
        entity.Entity.CreatedAt = DateTime.UtcNow;
        entity.Entity.UpdatedAt = DateTime.UtcNow;
      }
      if (entity.State == EntityState.Modified)
      {
        entity.Entity.UpdatedAt = DateTime.UtcNow;
      }
    }
    return base.SaveChangesAsync(cancellationToken);
  }
  //Override OnModelCreating to configure relationships
  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<Asset>()
    .HasOne(a => a.AssignedUser)
    .WithMany(u => u.AssignedAssets)
    .HasForeignKey(a => a.AssignedUserId)
    .OnDelete(DeleteBehavior.SetNull);

    modelBuilder.Entity<RequestTicket>()
    .HasOne(r => r.Requester)
    .WithMany(u => u.RequestTickets)
    .HasForeignKey(r => r.RequesterId);

    modelBuilder.Entity<MainTenanceLog>()
    .HasOne(m => m.Asset)
    .WithMany(a => a.MainTenanceLogs)
    .HasForeignKey(m => m.AssetId);
  }
}