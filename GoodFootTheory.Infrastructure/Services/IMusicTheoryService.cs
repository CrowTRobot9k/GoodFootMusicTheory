using GoodFootTheory.Domain.DTOs;
using GoodFootTheory.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoodFootTheory.Infrastructure.Services
{
    public interface IMusicTheoryService
    {
       // Task<GuitarVm> GetGuitarVm(GetFretBoardModel getRequest);
        Task<GuitarVm> GetGuitarVmV2(GetFretBoardModel getRequest);
        Task<List<MusicNote>> GetNotes(List<string> notes);
       // Task<List<MusicNote>> GetTuning(List<string> notes, int numberStrings);

        Task<List<MusicNote>> GetTuningV2(List<MusicNote> notes, int numberStrings);
    }
}
