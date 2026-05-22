using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Domain.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace DataAccess.DBContext;


public partial class ShippingProjectContext : IdentityDbContext<
       TbBaseUsers,
       IdentityRole<Guid>,
       Guid,
       IdentityUserClaim<Guid>,
       IdentityUserRole<Guid>,
       IdentityUserLogin<Guid>,
       IdentityRoleClaim<Guid>,
       IdentityUserToken<Guid>>
{
    public ShippingProjectContext()
    {
    }

    public ShippingProjectContext(DbContextOptions<ShippingProjectContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TbAboutU> TbAboutUs { get; set; }

    public virtual DbSet<TbCarrier> TbCarriers { get; set; }

    public virtual DbSet<TbCity> TbCities { get; set; }

    public virtual DbSet<TbCountry> TbCountries { get; set; }

    public virtual DbSet<TbHomeSlider> TbHomeSliders { get; set; }

    public virtual DbSet<TbPaymentMethod> TbPaymentMethods { get; set; }

    public virtual DbSet<TbSetting> TbSettings { get; set; }

    public virtual DbSet<TbShipment> TbShipments { get; set; }

    public virtual DbSet<TbShipmentStatus> TbShipmentStatuses { get; set; }

    public virtual DbSet<TbShipmentType> TbShipmentTypes { get; set; }

    public virtual DbSet<TbSubscriptionPackage> TbSubscriptionPackages { get; set; }

    public virtual DbSet<TbUserSubscription> TbUserSubscriptions { get; set; }

    public virtual DbSet<TbUsersReceiver> TbUsersReceivers { get; set; }

    public virtual DbSet<TbUsersSender> TbUsersSenders { get; set; }

    public virtual DbSet<TbRefreshTokens> TbRefreshTokens { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-V70L4OI;Database=ShippingProject;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<TbAboutU>(entity =>
        {
            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.ImagePath).HasMaxLength(500);
            entity.Property(e => e.Title).HasMaxLength(500);
        });

        modelBuilder.Entity<TbCarrier>(entity =>
        {
            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.HasOne(c => c.User).WithMany(c => c.Carrier).HasForeignKey(c => c.UserId);
        });

        modelBuilder.Entity<TbCity>(entity =>
        {
            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.CityArabicName).HasMaxLength(100);
            entity.Property(e => e.CityEnglithName).HasMaxLength(100);

            entity.HasOne(d => d.Country).WithMany(p => p.TbCities)
                .HasForeignKey(d => d.CountryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbCities_TbCountries");
        });

        modelBuilder.Entity<TbCountry>(entity =>
        {
            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.CountryArabicName).HasMaxLength(100);
            entity.Property(e => e.CountryEnglishName).HasMaxLength(100);
        });

        modelBuilder.Entity<TbHomeSlider>(entity =>
        {
            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.ImagePath).HasMaxLength(500);
            entity.Property(e => e.Title).HasMaxLength(500);
        });

        modelBuilder.Entity<TbPaymentMethod>(entity =>
        {
            entity.ToTable("TbPaymentMethod");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.MethodArabicName).HasMaxLength(500);
            entity.Property(e => e.MethodEnglishName).HasMaxLength(500);
        });

        modelBuilder.Entity<TbSetting>(entity =>
        {
            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.FaceBookLink).HasMaxLength(500);
            entity.Property(e => e.FaxNumber).HasMaxLength(50);
            entity.Property(e => e.InsatgrLink).HasMaxLength(500);
            entity.Property(e => e.LinkedInLink).HasMaxLength(500);
            entity.Property(e => e.LogoPath).HasMaxLength(500);
            entity.Property(e => e.PhoneNumber).HasMaxLength(50);
            entity.Property(e => e.TheardLink).HasMaxLength(500);
            entity.Property(e => e.WebSiteName).HasMaxLength(500);
            entity.Property(e => e.Xlink).HasMaxLength(500);
        });

        modelBuilder.Entity<TbShipment>(entity =>
        {
            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.TrackingNumber).HasMaxLength(500);

            entity.HasOne(d => d.PaymentMethod).WithMany(p => p.TbShipments)
                .HasForeignKey(d => d.PaymentMethodId)
                .HasConstraintName("FK_TbShipments_TbPaymentMethod");

            entity.HasOne(d => d.Receiver).WithMany(p => p.TbShipments)
                .HasForeignKey(d => d.ReceiverId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbShipments_TbUsersReceivers");

            entity.HasOne(d => d.Sender).WithMany(p => p.TbShipments)
                .HasForeignKey(d => d.SenderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbShipments_TbUsersSender");

            entity.HasOne(d => d.UserSubscription).WithMany(p => p.TbShipments)
                .HasForeignKey(d => d.UserSubscriptionId)
                .HasConstraintName("FK_TbShipments_TbUserSubscriptions");
        });

        modelBuilder.Entity<TbShipmentStatus>(entity =>
        {
            entity.ToTable("TbShipmentStatus");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Notes).HasMaxLength(200);

            entity.HasOne(d => d.Shipment).WithMany(p => p.TbShipmentStatuses)
                .HasForeignKey(d => d.ShipmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbShipmentStatus_TbShipments");
        });

        modelBuilder.Entity<TbShipmentType>(entity =>
        {
            entity.ToTable("TbShipmentType");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.TypeArabicName).HasMaxLength(500);
            entity.Property(e => e.TypeEnglishName).HasMaxLength(500);
        });

        modelBuilder.Entity<TbSubscriptionPackage>(entity =>
        {
            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.PackageName).HasMaxLength(100);
        });

        modelBuilder.Entity<TbUserSubscription>(entity =>
        {
            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

            entity.HasOne(d => d.Package).WithMany(p => p.TbUserSubscriptions)
                .HasForeignKey(d => d.PackageId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbUserSubscriptions_TbSubscriptionPackages");
            entity.HasOne(c => c.User).WithMany(c => c.UserSubscription).HasForeignKey(c => c.UserId);
        });

        modelBuilder.Entity<TbUsersReceiver>(entity =>
        {
            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Address).HasMaxLength(100);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.PhoneNumber).HasMaxLength(100);
            entity.Property(e => e.ReceiverName).HasMaxLength(100);

            entity.HasOne(d => d.City).WithMany(p => p.TbUsersReceivers)
                .HasForeignKey(d => d.CityId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbUsersReceivers_TbCities");
            entity.HasOne(c => c.User).WithMany(c => c.UsersReceiver).HasForeignKey(c => c.UserId);
        });

        modelBuilder.Entity<TbUsersSender>(entity =>
        {
            entity.ToTable("TbUsersSender");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Address).HasMaxLength(100);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.PhoneNumber).HasMaxLength(100);
            entity.Property(e => e.SenderName).HasMaxLength(100);

            entity.HasOne(d => d.City).WithMany(p => p.TbUsersSenders)
                .HasForeignKey(d => d.CityId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbUsersSender_TbCities");
            entity.HasOne(c => c.User).WithMany(c => c.UsersSender).HasForeignKey(c => c.UserId);
        });

        modelBuilder.Entity<TbRefreshTokens>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.CurrentState).HasDefaultValue(1).IsRequired();
            entity.Property(e => e.CreatedBy).IsRequired();
            entity.Property(e => e.CreatedDate).IsRequired().HasDefaultValueSql("GETDATE()");
            entity.Property(e => e.UpdatedDate).HasDefaultValueSql("GETDATE()");



            entity.HasOne(e => e.TbBaseUsers).WithMany().HasForeignKey(e => e.UserId);
        });
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
