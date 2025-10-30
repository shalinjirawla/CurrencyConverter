using CurrencyConverter.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverter.Domain.Interfaces
{
    public interface ICurrencyRepository
    {
        Task SaveConversionAsync(ConversionHistory conversion);
        Task<(List<ConversionHistory> Items, int TotalCount)> GetPagedConversionHistoryAsync(int pageNumber, int pageSize);
    }
}
