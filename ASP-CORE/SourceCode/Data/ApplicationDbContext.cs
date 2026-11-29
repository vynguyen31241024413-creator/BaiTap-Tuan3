
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using _31241024413_NguyenPhuongVy.Models;

namespace _31241024413_NguyenPhuongVy.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public DbSet<Movie> Movies { get; set; }
    public DbSet<Genre> Genres { get; set; }
    public DbSet<ChiTietHoaDon> ChiTietHoaDons { get; set; }
    public DbSet<HoaDon> HoaDons { get; set; }
    public DbSet<ShippingDetail> ShippingDetails { get; set; }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<HoaDon>()
            .HasOne(h => h.ShippingDetail)
            .WithMany()
            .HasForeignKey(h => h.ShippingDetailId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<HoaDon>()
            .HasIndex(h => h.UserId);
    }
}
