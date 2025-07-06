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
        Task<List<MusicNote>> GetTuning(List<string> notes);
        Task<IEnumerable<MusicNote>> GetTuning(List<string> notes, int numberStrings);
    }
}
