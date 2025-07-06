using GoodFootTherory.SqlDb.Models;
using Microsoft.Extensions.Logging;


namespace GoodFootTheory.Infrastructure.Services
{
    public class ServiceBase
    {
        protected readonly ILogger _logger;
        protected readonly IGoodFootTheoryDbContext _dbContext;

        public ServiceBase(ILogger logger, IGoodFootTheoryDbContext dbContext)
        {
            _logger = logger;
            _dbContext = dbContext;
        }
    }
}
