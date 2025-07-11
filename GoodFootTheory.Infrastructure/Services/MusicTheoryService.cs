using GoodFootTheory.Domain.Constants;
using GoodFootTheory.Domain.DTOs;
using GoodFootTheory.Domain.Models;
using GoodFootTheory.SqlDb.Models;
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

        public async Task<GuitarVm> GetGuitarVm(List<string> notes, int numberOfFrets, int numberOfStrings)
        {
            var allNotes = await _dbContext.MusicNotes.ToListAsync();
            var tuning = await GetTuning(notes, numberOfStrings);
            return new GuitarVm(allNotes, tuning, numberOfFrets);
        }

        public async Task<GuitarVm> GetGuitarVmV2(GetGuitarFretBoardModel getRequest)
        {
            //todo: replace with params
            //var scaleName = ScaleNames.Major;
            //var currentNoteName = NoteNames.E;
            //var currentChordName = "E Major";
            var tasks = new List<Task>();
            var allNotesT =  _dbContext.MusicNotes.ToListAsync();
            var scaleT = _dbContext.MusicScales.FirstOrDefaultAsync(s => s.ScaleName == getRequest.CurrentScaleName);
            var rootNoteT = _dbContext.MusicNotes.FirstOrDefaultAsync(n => n.NoteName == getRequest.CurrentNoteName);
            var chordT = _dbContext.Chords.FirstOrDefaultAsync(i => i.ChordName == getRequest.CurrentChordName);
            var tuningT = GetTuning(getRequest.OpenStringNoteNames, getRequest.NumberOfStrings);
            await Task.WhenAll(allNotesT,scaleT,rootNoteT,chordT,tuningT);

            var model= new GuitarVm(allNotesT.Result.FindAll(i => getRequest.OpenStringNoteNames.Contains(i.NoteName)), 
                tuningT.Result, getRequest.NumberOfFrets);


            model.NoteId = rootNoteT.Result.Id;
            //take into account open string.
            model.NumberOfFrets = model.NumberOfFrets + 1;
            model.Guitar = new Guitar(allNotesT.Result, model.Tuning, model.NumberOfFrets);
            model.Guitar.ShowScale(rootNoteT.Result, scaleT.Result);
            model.Guitar.ShowChord(allNotesT.Result, rootNoteT.Result, chordT.Result, model.CurrentFret);
            return model;
        }
        public async Task<List<MusicNote>> GetNotes(List<string> notes)
        {
            var musicNotes = notes.Any() ? await _dbContext.MusicNotes.Where(i => notes.Contains(i.NoteName)).ToListAsync() :
                await _dbContext.MusicNotes.ToListAsync();

            if (!notes.Any())
            {
                return musicNotes;
            }

            var retNotes = new List<MusicNote>();
            foreach (var note in notes)
            {
                var musicNote = musicNotes.FirstOrDefault(i => i.NoteName == note);
                if (musicNote != null)
                {
                    retNotes.Add(musicNote);
                }
            }

            return retNotes;
        }

        public async Task<List<MusicNote>> GetTuning(List<string> notes, int numberStrings)
        {
            var tuning = await GetNotes(notes);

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
