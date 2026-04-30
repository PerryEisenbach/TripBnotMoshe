using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace TripWebAPI.Models;

public partial class TripBmotMosheContext : DbContext
{
    public TripBmotMosheContext()
    {
    }

    public TripBmotMosheContext(DbContextOptions<TripBmotMosheContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Location> Locations { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=TripBmotMoshe;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Location>(entity =>
        {
            entity.HasKey(e => e.LogId).HasName("PK__Location__5E5499A8D71BF943");

            entity.HasIndex(e => new { e.EntityId, e.RecordTime }, "IX_Entity_Time").IsDescending(false, true);

            entity.Property(e => e.LogId).HasColumnName("LogID");
            entity.Property(e => e.EntityId)
                .HasMaxLength(9)
                .HasColumnName("EntityID");

            entity.HasOne(d => d.Entity).WithMany(p => p.Locations)
                .HasForeignKey(d => d.EntityId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_User_Location");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CCAC6E46212D");

            entity.Property(e => e.UserId)
                .HasMaxLength(9)
                .HasColumnName("UserID");
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.UserType).HasMaxLength(7);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
