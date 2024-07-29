using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using United.CCE.MyOffersAudienceLoad.Provider.Models.DB;

namespace United.CCE.MyOffersAudienceLoad.Provider.DbContexts;

public partial class PersonalizationContext : DbContext
{
    public PersonalizationContext()
    {
    }

    public PersonalizationContext(DbContextOptions<PersonalizationContext> options)
        : base(options)
    {
    }

    public virtual DbSet<MyOffersAudienceFileUpload> MyOffersAudienceFileUploads { get; set; }

    public virtual DbSet<MyOffersAudienceFileUploadStatus> MyOffersAudienceFileUploadStatuses { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {

    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MyOffersAudienceFileUpload>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("MyOffersAudienceFileUpload");

            entity.HasIndex(e => e.StatusId, "StatusID");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CreatedBy).HasMaxLength(50);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.FileName).HasMaxLength(100);
            entity.Property(e => e.OfferCode).HasMaxLength(100);
            entity.Property(e => e.OfferEndDate).HasColumnType("datetime");
            entity.Property(e => e.OfferStartDate).HasColumnType("datetime");
            entity.Property(e => e.StatusId).HasColumnName("StatusID");
            entity.Property(e => e.TargetTable).HasMaxLength(100);
            entity.Property(e => e.UpdatedBy).HasMaxLength(50);
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.HasOne(d => d.Status).WithMany(p => p.MyOffersAudienceFileUploads)
                .HasForeignKey(d => d.StatusId)
                .HasConstraintName("MyOffersAudienceFileUpload_ibfk_1");
        });

        modelBuilder.Entity<MyOffersAudienceFileUploadStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("MyOffersAudienceFileUploadStatus");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.StatusName).HasMaxLength(30);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
