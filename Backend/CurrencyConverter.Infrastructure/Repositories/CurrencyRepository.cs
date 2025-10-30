using CurrencyConverter.Domain.Entities;
using CurrencyConverter.Domain.Interfaces;
using CurrencyConverter.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverter.Infrastructure.Repositories
{
    public class CurrencyRepository : ICurrencyRepository
    {
        private readonly AppDbContext _context;

        public CurrencyRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task SaveConversionAsync(ConversionHistory conversion)
        {
            _context.ConversionHistories.Add(conversion);
            await _context.SaveChangesAsync();
        }

        public async Task<(List<ConversionHistory> Items, int TotalCount)> GetPagedConversionHistoryAsync(int pageNumber, int pageSize)
        {
            var query = _context.ConversionHistories.AsNoTracking().OrderByDescending(x => x.ConversionDate);

            var totalCount = await query.CountAsync();
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

    }
}
