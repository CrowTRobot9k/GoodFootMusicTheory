using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using GoodFootTheory.Domain.Models;
namespace GoodFootTherory.SqlDb.Models;

public partial class GoodFootTheoryDbContext : DbContext, IGoodFootTheoryDbContext
{
    public GoodFootTheoryDbContext()
    {
    }

    public GoodFootTheoryDbContext(DbContextOptions<GoodFootTheoryDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Chord> Chords { get; set; }

    public virtual DbSet<ChordNote> ChordNotes { get; set; }

    public virtual DbSet<MusicKey> MusicKeys { get; set; }

    public virtual DbSet<MusicNote> MusicNotes { get; set; }

    public virtual DbSet<MusicScale> MusicScales { get; set; }

    public virtual DbSet<MusicScaleNote> MusicScaleNotes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Chord>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_dbo.Chord");

            entity.ToTable("Chord");

            entity.Property(e => e.ChordName).HasMaxLength(200);
        });

        modelBuilder.Entity<ChordNote>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_dbo.ChordNote");

            entity.ToTable("ChordNote");
        });

        modelBuilder.Entity<MusicKey>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_dbo.MusicKey");

            entity.ToTable("MusicKey");

            entity.Property(e => e.MusicKey1)
                .HasMaxLength(50)
                .HasColumnName("MusicKey");
        });

        modelBuilder.Entity<MusicNote>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_dbo.MusicNote");

            entity.ToTable("MusicNote");

            entity.Property(e => e.NoteName).HasMaxLength(50);
        });

        modelBuilder.Entity<MusicScale>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_dbo.MusicScale");

            entity.ToTable("MusicScale");

            entity.Property(e => e.ScaleName).HasMaxLength(250);
        });

        modelBuilder.Entity<MusicScaleNote>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_dbo.MusicScaleNote");

            entity.ToTable("MusicScaleNote");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
