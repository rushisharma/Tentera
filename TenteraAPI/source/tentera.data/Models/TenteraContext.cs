using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace tentera.data.Models;

public partial class TenteraContext : DbContext
{
    public TenteraContext()
    {
    }

    public TenteraContext(DbContextOptions<TenteraContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Account> Accounts { get; set; }

    public virtual DbSet<EmailValidate> EmailValidates { get; set; }

    public virtual DbSet<MobileValidate> MobileValidates { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseNpgsql("Host=localhost;Database=tentera;Username=postgres;Password=root");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("account_pkey");

            entity.ToTable("account");

            entity.HasIndex(e => e.IcNum, "account_ic_num_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.IcNum).HasColumnName("ic_num");
            entity.Property(e => e.IsBiometric)
                .HasDefaultValue(false)
                .HasColumnName("is_biometric");
            entity.Property(e => e.MobNum).HasColumnName("mob_num");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.Pin)                
                .HasColumnName("pin");
        });

        modelBuilder.Entity<EmailValidate>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("email_validate_pkey");

            entity.ToTable("email_validate");

            entity.HasIndex(e => e.Otp, "email_validate_otp_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.Otp).HasColumnName("otp");
            entity.Property(e => e.ValidTill).HasColumnName("valid_till");
        });

        modelBuilder.Entity<MobileValidate>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("otp_master_pkey");

            entity.ToTable("mobile_validate");

            entity.HasIndex(e => e.Otp, "otp_master_code_key").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('otp_master_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.MobNum).HasColumnName("mob_num");
            entity.Property(e => e.Otp).HasColumnName("otp");
            entity.Property(e => e.ValidTill).HasColumnName("valid_till");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
