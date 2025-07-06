using GoodFootTheory.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoodFootTherory.SqlDb.Models
{
    public interface IGoodFootTheoryDbContext
    {
        DatabaseFacade Database { get; }
        DbSet<Chord> Chords { get; set; }
        DbSet<ChordNote> ChordNotes { get; set; }
        DbSet<MusicKey> MusicKeys { get; set; }
        DbSet<MusicNote> MusicNotes { get; set; }
        DbSet<MusicScale> MusicScales { get; set; }
        DbSet<MusicScaleNote> MusicScaleNotes { get; set; }

        int SaveChanges();
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
