using AutoMapper;
using CurrencyConverter.Application.DTOs;
using CurrencyConverter.Application.Interfaces;
using CurrencyConverter.Domain.Entities;
using CurrencyConverter.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using System.Text.Json;

namespace CurrencyConverter.Application.Services
{
    public class CurrencyService : ICurrencyService
    {
        private readonly ICurrencyRepository _repository;
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly IMapper _mapper;

        public CurrencyService(ICurrencyRepository repository, IConfiguration configuration, IMapper mapper)
        {
            _repository = repository;
            _httpClient = new HttpClient();
            _apiKey = configuration["OpenExchangeRates:ApiKey"];
            _mapper = mapper;
        }

        public async Task<ConversionResultDto> ConvertCurrencyAsync(ConversionDto dto)
        {
            try
            {
                string url = $"https://openexchangerates.org/api/latest.json?app_id={_apiKey}";
                var response = await _httpClient.GetStringAsync(url);
                var json = JsonDocument.Parse(response);

                var rates = json.RootElement.GetProperty("rates");

                if (!rates.TryGetProperty(dto.FromCurrency, out var fromRateProp) ||
                    !rates.TryGetProperty(dto.ToCurrency, out var toRateProp))
                    throw new Exception("Invalid currency codes.");

                decimal fromRate = fromRateProp.GetDecimal();
                decimal toRate = toRateProp.GetDecimal();

                decimal usdAmount = dto.Amount / fromRate;
                decimal convertedAmount = usdAmount * toRate;
                decimal rate = toRate / fromRate;

                var conversion = new ConversionHistory
                {
                    FromCurrency = dto.FromCurrency,
                    ToCurrency = dto.ToCurrency,
                    FromAmount = dto.Amount,
                    ToAmount = Math.Round(convertedAmount, 2),
                    ExchangeRate = Math.Round(rate, 4)
                };

                await _repository.SaveConversionAsync(conversion);

                return new ConversionResultDto
                {
                    ExchangeRate = conversion.ExchangeRate,
                    ToAmount = conversion.ToAmount,
                    FromAmount = conversion.FromAmount,
                    FromCurrency = conversion.FromCurrency,
                    ToCurrency = conversion.ToCurrency
                };
            }
            catch (HttpRequestException)
            {
                throw new Exception("Failed to fetch live exchange rates. Please try again later.");
            }
        }

        public async Task<(IEnumerable<ConversionHistoryDto> Items, int TotalCount)> GetPagedHistoryAsync(int pageNumber, int pageSize)
        {
            var (items, totalCount) = await _repository.GetPagedConversionHistoryAsync(pageNumber, pageSize);

            var mapped = _mapper.Map<List<ConversionHistoryDto>>(items);

            return (mapped, totalCount);
        }



        public async Task<object> GetRatesAsync(string baseCurrency)
        {
            string url = $"https://openexchangerates.org/api/latest.json?app_id={_apiKey}&base={baseCurrency}";
            var response = await _httpClient.GetStringAsync(url);
            return JsonDocument.Parse(response).RootElement;
        }
    }
}
