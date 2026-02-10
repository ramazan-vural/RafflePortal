using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using RafflePortal.DataServices.EntityFrameworkCore.Entities;

namespace RafflePortal.DataServices.EntityFrameworkCore.Context;

public partial class RafflePortaldbContext : DbContext
{
    public RafflePortaldbContext()
    {
    }

    public RafflePortaldbContext(DbContextOptions<RafflePortaldbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<RaffleEntry> RaffleEntries { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=***;Database= RafflePortal;User ID=***;Password=***;Connect Timeout=30;Encrypt=False;TrustServerCertificate=True;ApplicationIntent=ReadWrite;MultiSubnetFailover=False;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RaffleEntry>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__RaffleEn__3214EC07D702BB7F");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
        });
        modelBuilder.HasSequence("RaffleSeq");

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
