using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Db_First_Calismasi.Models;

public partial class KutuphaneDbFirstContext : DbContext
{
    public KutuphaneDbFirstContext()
    {
    }

    public KutuphaneDbFirstContext(DbContextOptions<KutuphaneDbFirstContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Kitaplar> Kitaplars { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=Kutuphane_Db_First;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Kitaplar>(entity =>
        {
            entity.HasKey(e => e.KitapId);

            entity.ToTable("Kitaplar");

            entity.Property(e => e.Isbn)
                .HasMaxLength(50)
                .HasColumnName("ISBN");
            entity.Property(e => e.KitapAdi).HasMaxLength(50);
            entity.Property(e => e.Konu).HasMaxLength(50);
            entity.Property(e => e.YazarAdi).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
