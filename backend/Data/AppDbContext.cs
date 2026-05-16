using Microsoft.EntityFrameworkCore;
using Monitorim.Api.Entities;

namespace Monitorim.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Bashki> Bashki => Set<Bashki>();
    public DbSet<AnomaliIlegale> AnomaliIlegale => Set<AnomaliIlegale>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("mt");

        modelBuilder.Entity<Role>(entity =>
        {
            entity.ToTable("roles");
            entity.Property(x => x.Name).HasColumnName("name");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");
            entity.Property(x => x.Username).HasColumnName("username");
            entity.Property(x => x.PasswordHash).HasColumnName("password_hash");
            entity.Property(x => x.RoleId).HasColumnName("role_id");
            entity.Property(x => x.IsActive).HasColumnName("is_active");
            entity.Property(x => x.CreatedAt).HasColumnName("created_at");
            entity.HasOne(x => x.Role).WithMany(r => r.Users).HasForeignKey(x => x.RoleId);
        });

        modelBuilder.Entity<Bashki>(entity =>
        {
            entity.ToTable("bashki");
            entity.Property(x => x.Emri).HasColumnName("emri");
            entity.Property(x => x.Kodi).HasColumnName("kodi");
            entity.Property(x => x.Kufiri).HasColumnName("kufiri");
            entity.Property(x => x.CreatedAt).HasColumnName("created_at");
        });

        modelBuilder.Entity<AnomaliIlegale>(entity =>
        {
            entity.ToTable("anomali_ilegale");
            entity.Property(x => x.BashkiId).HasColumnName("bashki_id");
            entity.Property(x => x.Titull).HasColumnName("titull");
            entity.Property(x => x.Pershkrim).HasColumnName("pershkrim");
            entity.Property(x => x.Status).HasColumnName("status");
            entity.Property(x => x.ShkallaRrezikut).HasColumnName("shkalla_rrezikut");
            entity.Property(x => x.Geometry6870).HasColumnName("geometry_6870");
            entity.Property(x => x.ImageryUrl).HasColumnName("imagery_url");
            entity.Property(x => x.CreatedByUserId).HasColumnName("created_by_user_id");
            entity.Property(x => x.CreatedAt).HasColumnName("created_at");
            entity.Property(x => x.UpdatedAt).HasColumnName("updated_at");
            entity.HasOne(x => x.Bashki).WithMany(b => b.Anomali).HasForeignKey(x => x.BashkiId);
        });
    }
}
