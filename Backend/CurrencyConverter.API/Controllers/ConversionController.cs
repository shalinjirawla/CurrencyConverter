using CurrencyConverter.Application.DTOs;
using CurrencyConverter.Application.Interfaces;
using CurrencyConverter.Application.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace CurrencyConverter.API.Controllers
{
    [ApiController]
    [Route("api")]
    public class ConversionController : ControllerBase
    {
        private readonly ICurrencyService _service;

        public ConversionController(ICurrencyService service)
        {
            _service = service;
        }

        // ✅ POST /api/conversion
        [HttpPost("conversion")]
        public async Task<IActionResult> Convert([FromBody] ConversionDto dto)
        {
            if (dto == null)
                return BadRequest(new { Error = "Invalid request." });

            if (dto.Amount <= 0)
                return BadRequest(new { Error = "Amount must be greater than zero." });

            if (string.IsNullOrWhiteSpace(dto.FromCurrency) || string.IsNullOrWhiteSpace(dto.ToCurrency))
                return BadRequest(new { Error = "Please select both currencies." });

            try
            {
                var result = await _service.ConvertCurrencyAsync(dto);
                return Ok(new
                {
                    Success = true,
                    Data = result
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Success = false, Error = ex.Message });
            }
        }

        // ✅ GET /api/conversion/history
        [HttpGet("conversion/history")]
        public async Task<IActionResult> GetHistory([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var (items, totalCount) = await _service.GetPagedHistoryAsync(pageNumber, pageSize);

            return Ok(new
            {
                success = true,
                data = items,
                totalCount
            });
        }

        // ✅ GET /api/currencies
        [HttpGet("currencies")]
        public async Task<IActionResult> GetCurrencies()
        {
            try
            {
                using var client = new HttpClient();
                string url = "https://openexchangerates.org/api/currencies.json";
                var response = await client.GetStringAsync(url);

                var currencies = JsonDocument.Parse(response).RootElement
                    .EnumerateObject()
                    .ToDictionary(c => c.Name, c => c.Value.GetString());

                return Ok(new { Success = true, Data = currencies });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Success = false, Error = ex.Message });
            }
        }

        // ✅ GET /api/rates/{base}
        [HttpGet("rates/{baseCurrency}")]
        public async Task<IActionResult> GetRates(string baseCurrency)
        {
            try
            {
                var result = await _service.GetRatesAsync(baseCurrency);
                return Ok(new { Success = true, Data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Success = false, Error = ex.Message });
            }
        }
    }
}
