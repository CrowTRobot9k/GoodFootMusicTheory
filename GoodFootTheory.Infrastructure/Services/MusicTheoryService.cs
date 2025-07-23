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

        //public async Task<GuitarVm> GetGuitarVm(GetFretBoardModel getRequest)
        //{
        //    if (!getRequest.OpenStringNotes.Any())
        //    { 
        //        getRequest.OpenStringNotes = InstrumentTunings.Guitar;
        //    }

        //    if (getRequest.CurrentOctave == null)
        //    {
        //        getRequest.CurrentOctave = getRequest.OpenStringNotes.LastOrDefault()?.Octave;
        //    }


        //    var tasks = new List<Task>();
        //    var allNotes = await _dbContext.MusicNotes.ToListAsync();
        //    var scale = await _dbContext.MusicScales.FirstOrDefaultAsync(s => s.ScaleName == getRequest.CurrentScaleName);
        //    var chord = await _dbContext.Chords.FirstOrDefaultAsync(i => i.ChordName == getRequest.CurrentChordName);

        //    var rootNote = allNotes.FirstOrDefault(n => n.NoteName == getRequest.CurrentKeyName && n.Octave == getRequest.CurrentOctave);
        //    var currentNote = allNotes.FirstOrDefault(n => n.NoteName == getRequest.CurrentNote);
        //    var tuning =await GetTuning(getRequest.OpenStringNotes.Select(s=>s.NoteName), getRequest.NumberOfStrings);

        //    var model = new GuitarVm(allNotes.FindAll(i => getRequest.OpenStringNotes.Contains(i.NoteName)),
        //        tuning, getRequest.NumberOfFrets);

        //    model.NoteId = rootNote.Id;
        //    //take into account open string.
        //    model.NumberOfFrets = model.NumberOfFrets + 1;
        //    model.Guitar = new Guitar(allNotes, model.Tuning, model.NumberOfFrets);
        //    model.Guitar.ShowScale(rootNote, scale);

        //    //default chord to first instance of key;
        //    var defaultIndex = 0;
        //    if (!string.IsNullOrEmpty(getRequest.CurrentKeyName) && model.Guitar.GuitarStrings.Any())
        //    {
        //        defaultIndex = model.Guitar.GuitarStrings.LastOrDefault().Frets
        //                                                 .Select((value, index) => new { Value = value, Index = index })
        //                                                 .FirstOrDefault(f => f.Value.FretNote.NoteName == getRequest.CurrentKeyName).Index;
        //    }

        //    model.Guitar.ShowChord(allNotes, currentNote??rootNote, chord, getRequest.CurrentFret??defaultIndex);
        //    return model;
        //}

        public async Task<GuitarVm> GetGuitarVmV2(GetFretBoardModel getRequest)
        {
            getRequest.OpenStringNotes = new Instrument().GetTuning(getRequest.Instrument);

            if (getRequest.CurrentOctave == null)
            {
                getRequest.CurrentOctave = getRequest.OpenStringNotes.LastOrDefault()?.Octave;
            }


            var tasks = new List<Task>();
            var allNotes = await _dbContext.MusicNotes.ToListAsync();
            var scale = await _dbContext.MusicScales.FirstOrDefaultAsync(s => s.ScaleName == getRequest.CurrentScaleName);
            var chord = await _dbContext.Chords.FirstOrDefaultAsync(i => i.ChordName == getRequest.CurrentChordName);

            var rootNote = allNotes.FirstOrDefault(n => n.NoteName == getRequest.CurrentKeyName && n.Octave == getRequest.CurrentOctave);
            var currentNote = allNotes.FirstOrDefault(n => n.NoteName == getRequest.CurrentNote);
           // var tuning = await GetTuning(getRequest.OpenStringNotes, getRequest.NumberOfStrings);

            var model = new GuitarVm(allNotes,
                getRequest.OpenStringNotes, getRequest.NumberOfFrets);

            model.NoteId = rootNote.Id;
            //take into account open string.
            model.NumberOfFrets = model.NumberOfFrets + 1;
            model.Guitar = new Guitar(allNotes, model.Tuning, model.NumberOfFrets);
            model.Guitar.ShowScale(rootNote, scale);

            //default chord to first instance of key;
            var defaultIndex = 0;
            if (!string.IsNullOrEmpty(getRequest.CurrentKeyName) && model.Guitar.GuitarStrings.Any())
            {
                defaultIndex = model.Guitar.GuitarStrings.LastOrDefault().Frets
                                                         .Select((value, index) => new { Value = value, Index = index })
                                                         .FirstOrDefault(f => f.Value.FretNote.NoteName == getRequest.CurrentKeyName && f.Value.FretNote.Octave == getRequest.CurrentOctave).Index;
            }

            model.Guitar.ShowChord(allNotes, currentNote ?? rootNote, chord, getRequest.CurrentFret ?? defaultIndex);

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



        //public async Task<List<MusicNote>> GetTuning(List<string> notes, int numberStrings)
        //{
        //    var tuning = await GetNotes(notes);

        //    if (numberStrings > notes.Count())
        //    {
        //        var stringsToAdd = numberStrings - notes.Count();
        //        var noteIdsToAdd = new List<int>();
        //        for (var i = 0; i < stringsToAdd; i++)
        //        {
        //            var last = tuning.Last();
        //            noteIdsToAdd.Add((last.Id + 7) <= 12 ? last.Id + 7 : (last.Id + 7) % 12);
        //        }

        //        var notesToAdd = await _dbContext.MusicNotes.Where(i => noteIdsToAdd.Contains(i.Id)).ToListAsync();
        //        tuning.AddRange(notesToAdd.OrderBy(o=>noteIdsToAdd.IndexOf(o.Id)));

        //    }
        //    else if (numberStrings < notes.Count)
        //    {
        //        tuning.RemoveRange(numberStrings, notes.Count() - numberStrings);
        //    }
        //    return tuning;

        //}

        public async Task<List<MusicNote>> GetTuningV2(List<MusicNote> notes, int numberStrings)
        {
            return notes;

        }
    }
}
