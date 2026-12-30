using System;
using System.Collections.Generic;
using BokhandelApp.Models;
using Microsoft.EntityFrameworkCore;

namespace BokhandelApp.Data;

public partial class BokhandelContext : DbContext
{
    public BokhandelContext(DbContextOptions<BokhandelContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Bocker> Bockers { get; set; }

    public virtual DbSet<Butiker> Butikers { get; set; }

    public virtual DbSet<Forfattare> Forfattares { get; set; }

    public virtual DbSet<Forlag> Forlags { get; set; }

    public virtual DbSet<KundBestallningar> KundBestallningars { get; set; }

    public virtual DbSet<Kunder> Kunders { get; set; }

    public virtual DbSet<LagerSaldo> LagerSaldos { get; set; }

    public virtual DbSet<OrderDetaljer> OrderDetaljers { get; set; }

    public virtual DbSet<Ordrar> Ordrars { get; set; }

    public virtual DbSet<TitlarPerForfattare> TitlarPerForfattares { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Bocker>(entity =>
        {
            entity.HasKey(e => e.Isbn13).HasName("PK__Bocker__3BF79E03D45B1332");

            entity.ToTable("Bocker");

            entity.Property(e => e.Isbn13)
                .HasMaxLength(13)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ISBN13");
            entity.Property(e => e.ForlagId).HasColumnName("ForlagID");
            entity.Property(e => e.Genre)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Pris).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Sprak)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Titel)
                .HasMaxLength(200)
                .IsUnicode(false);

            entity.HasOne(d => d.Forlag).WithMany(p => p.Bockers)
                .HasForeignKey(d => d.ForlagId)
                .HasConstraintName("FK__Bocker__ForlagID__4F7CD00D");

            entity.HasMany(d => d.Forfattares).WithMany(p => p.Isbn13s)
                .UsingEntity<Dictionary<string, object>>(
                    "BokForfattare",
                    r => r.HasOne<Forfattare>().WithMany()
                        .HasForeignKey("ForfattareId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__BokForfat__Forfa__534D60F1"),
                    l => l.HasOne<Bocker>().WithMany()
                        .HasForeignKey("Isbn13")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__BokForfat__ISBN1__52593CB8"),
                    j =>
                    {
                        j.HasKey("Isbn13", "ForfattareId").HasName("PK__BokForfa__1F03DF76CC5F981D");
                        j.ToTable("BokForfattare");
                        j.IndexerProperty<string>("Isbn13")
                            .HasMaxLength(13)
                            .IsUnicode(false)
                            .IsFixedLength()
                            .HasColumnName("ISBN13");
                        j.IndexerProperty<int>("ForfattareId").HasColumnName("ForfattareID");
                    });
        });

        modelBuilder.Entity<Butiker>(entity =>
        {
            entity.HasKey(e => e.ButikId).HasName("PK__Butiker__B5D66BFA449A0FE4");

            entity.ToTable("Butiker");

            entity.Property(e => e.ButikId).HasColumnName("ButikID");
            entity.Property(e => e.Adress)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Butiksnamn)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Postnummer)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Stad)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Forfattare>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Forfatta__3214EC27E7229F53");

            entity.ToTable("Forfattare");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Efternamn)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Fornamn)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Forlag>(entity =>
        {
            entity.HasKey(e => e.ForlagId).HasName("PK__Forlag__07B04BC84B4EE9B9");

            entity.ToTable("Forlag");

            entity.Property(e => e.ForlagId).HasColumnName("ForlagID");
            entity.Property(e => e.Land)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Namn)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<KundBestallningar>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("KundBestallningar");

            entity.Property(e => e.Kund)
                .HasMaxLength(101)
                .IsUnicode(false);
            entity.Property(e => e.KundId).HasColumnName("KundID");
        });

        modelBuilder.Entity<Kunder>(entity =>
        {
            entity.HasKey(e => e.KundId).HasName("PK__Kunder__F2B5DEAC67FBA0C0");

            entity.ToTable("Kunder");

            entity.Property(e => e.KundId).HasColumnName("KundID");
            entity.Property(e => e.Efternamn)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Fornamn)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Telefon)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<LagerSaldo>(entity =>
        {
            entity.HasKey(e => new { e.ButikId, e.Isbn13 }).HasName("PK__LagerSal__9669121A51E27B8A");

            entity.ToTable("LagerSaldo");

            entity.Property(e => e.ButikId).HasColumnName("ButikID");
            entity.Property(e => e.Isbn13)
                .HasMaxLength(13)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ISBN13");

            entity.HasOne(d => d.Butik).WithMany(p => p.LagerSaldos)
                .HasForeignKey(d => d.ButikId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__LagerSald__Butik__59063A47");

            entity.HasOne(d => d.Isbn13Navigation).WithMany(p => p.LagerSaldos)
                .HasForeignKey(d => d.Isbn13)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__LagerSald__ISBN1__59FA5E80");
        });

        modelBuilder.Entity<OrderDetaljer>(entity =>
        {
            entity.HasKey(e => new { e.OrderId, e.Isbn13 }).HasName("PK__OrderDet__E02F224F4B95341F");

            entity.ToTable("OrderDetaljer");

            entity.Property(e => e.OrderId).HasColumnName("OrderID");
            entity.Property(e => e.Isbn13)
                .HasMaxLength(13)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ISBN13");
            entity.Property(e => e.Forsaljningspris)
                .HasDefaultValue(1m, "DF_OrderDetaljer_Forsaljningspris")
                .HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Isbn13Navigation).WithMany(p => p.OrderDetaljers)
                .HasForeignKey(d => d.Isbn13)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__OrderDeta__ISBN1__6383C8BA");

            entity.HasOne(d => d.Order).WithMany(p => p.OrderDetaljers)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__OrderDeta__Order__628FA481");
        });

        modelBuilder.Entity<Ordrar>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("PK__Ordrar__C3905BAF9D26762A");

            entity.ToTable("Ordrar");

            entity.Property(e => e.OrderId).HasColumnName("OrderID");
            entity.Property(e => e.KundId).HasColumnName("KundID");
            entity.Property(e => e.Orderdatum).HasDefaultValueSql("(getdate())", "DF_Ordrar_Orderdatum");

            entity.HasOne(d => d.Kund).WithMany(p => p.Ordrars)
                .HasForeignKey(d => d.KundId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Ordrar__KundID__5EBF139D");
        });

        modelBuilder.Entity<TitlarPerForfattare>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("TitlarPerForfattare");

            entity.Property(e => e.ForfattarId).HasColumnName("ForfattarID");
            entity.Property(e => e.Lagervarde).HasColumnType("decimal(38, 2)");
            entity.Property(e => e.Namn)
                .HasMaxLength(101)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
