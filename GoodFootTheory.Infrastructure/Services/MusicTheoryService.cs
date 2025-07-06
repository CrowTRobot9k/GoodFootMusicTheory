using GoodFootTheory.Domain.Constants;
using GoodFootTheory.Domain.Models;
using GoodFootTherory.SqlDb.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoodFootTheory.Infrastructure.Services
{
    public class MusicTheoryService : ServiceBase, IMusicTheoryService
    {
        public MusicTheoryService(ILogger logger, IGoodFootTheoryDbContext dbContext) : base(logger, dbContext)
        {
        }
        public async Task<List<MusicNote>> GetTuning(List<string> notes)
        {
            return await _dbContext.MusicNotes.Where(i => notes.Contains(i.NoteName)).ToListAsync();
        }

        public async Task<IEnumerable<MusicNote>> GetTuning(List<string> notes, int numberStrings)
        {
            var tuning = await GetTuning(notes);

            if (numberStrings > notes.Count())
            {
                var stringsToAdd = numberStrings - notes.Count();
                var noteIdsToAdd = new List<int>();
                for (var i = 0; i < stringsToAdd; i++)
                {
                    var last = tuning.Last();
                    noteIdsToAdd.Add((last.Id + 7) <= 12 ? last.Id + 7 : (last.Id + 7) % 12);
                }

                var notesToAdd = await _dbContext.MusicNotes.Where(i => noteIdsToAdd.Contains(i.Id)).ToListAsync();
                tuning.AddRange(notesToAdd.OrderBy(o=>noteIdsToAdd.IndexOf(o.Id)));

            }
            else if (numberStrings < notes.Count)
            {
                tuning.RemoveRange(numberStrings, notes.Count() - numberStrings);
            }
            return tuning;

        }
    }
}
