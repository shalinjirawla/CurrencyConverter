using CurrencyConverter.Application.DTOs;
using CurrencyConverter.Domain.Entities;

namespace CurrencyConverter.Application.Interfaces
{
    public interface ICurrencyService
    {
        Task<ConversionResultDto> ConvertCurrencyAsync(ConversionDto dto);
        Task<(IEnumerable<ConversionHistoryDto> Items, int TotalCount)> GetPagedHistoryAsync(int pageNumber, int pageSize);

        Task<object> GetRatesAsync(string baseCurrency);
    }
}
