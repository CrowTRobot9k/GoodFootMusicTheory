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
        Task<GuitarVm> GetGuitarVm(List<string> notes, int numberOfFrets, int numberOfStrings);
        Task<GuitarVm> GetGuitarVmV2(GetGuitarFretBoardModel getRequest);
        Task<List<MusicNote>> GetNotes(List<string> notes);
        Task<List<MusicNote>> GetTuning(List<string> notes, int numberStrings);
    }
}
