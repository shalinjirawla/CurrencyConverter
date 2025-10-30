using AutoFixture;
using AutoFixture.AutoMoq;
using AutoMapper;
using CurrencyConverter.Application.DTOs;
using CurrencyConverter.Application.Services;
using CurrencyConverter.Domain.Entities;
using CurrencyConverter.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Moq;
using System.Reflection;
using System.Threading.Tasks;
using Xunit;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CurrencyConverter.Test.Services
{
    public class CurrencyServiceTests
    {
        private readonly Mock<ICurrencyRepository> _repo;
        private readonly Mock<IConfiguration> _config;
        private readonly Mock<IMapper> _mapper;
        private readonly CurrencyService _service;
        private readonly IFixture _fixture;

        public CurrencyServiceTests()
        {
            _repo = new Mock<ICurrencyRepository>();
            _config = new Mock<IConfiguration>();
            _mapper = new Mock<IMapper>();
            _fixture = new Fixture().Customize(new AutoMoqCustomization());

            _config.Setup(c => c["OpenExchangeRates:ApiKey"]).Returns("test-api-key");

            _service = new CurrencyService(_repo.Object, _config.Object, _mapper.Object);
        }

        [Fact]
        public async Task ConvertCurrencyAsync_ShouldSaveHistory()
        {
            var dto = new ConversionDto { FromCurrency = "USD", ToCurrency = "INR", Amount = 100 };

            string fakeApiResponse = @"{ ""rates"": { ""USD"": 1, ""INR"": 80 } }";

            var httpField = typeof(CurrencyService).GetField("_httpClient", BindingFlags.NonPublic | BindingFlags.Instance);
            httpField.SetValue(_service, new HttpClient(new FakeHttpHandler(fakeApiResponse)));

            _repo.Setup(r => r.SaveConversionAsync(It.IsAny<ConversionHistory>()))
                 .Returns(Task.CompletedTask);

            var result = await _service.ConvertCurrencyAsync(dto);

            Assert.Equal("USD", result.FromCurrency);
            Assert.Equal("INR", result.ToCurrency);
            Assert.Equal(100, result.FromAmount);
            Assert.True(result.ToAmount > 0);

            _repo.Verify(r => r.SaveConversionAsync(It.IsAny<ConversionHistory>()), Times.Once);
        }

        [Fact]
        public async Task ConvertCurrencyAsync_ShouldThrow_WhenRatesMissing()
        {
            var dto = new ConversionDto { FromCurrency = "USD", ToCurrency = "ABC", Amount = 100 };
            string badResponse = @"{ ""rates"": { ""USD"": 1 } }";

            var field = typeof(CurrencyService).GetField("_httpClient", BindingFlags.NonPublic | BindingFlags.Instance);
            field.SetValue(_service, new HttpClient(new FakeHttpHandler(badResponse)));

            await Assert.ThrowsAsync<Exception>(() => _service.ConvertCurrencyAsync(dto));
        }

        [Fact]
        public async Task GetPagedHistoryAsync_ShouldReturnMappedResult()
        {
            var data = new List<ConversionHistory>
            {
                new ConversionHistory { FromCurrency = "USD", ToCurrency = "INR" }
            };

            _repo.Setup(r => r.GetPagedConversionHistoryAsync(1, 10)).ReturnsAsync((data, 1));

            _mapper.Setup(m => m.Map<List<ConversionHistoryDto>>(It.IsAny<List<ConversionHistory>>()))
                   .Returns(new List<ConversionHistoryDto>
                   {
                       new ConversionHistoryDto { FromCurrency = "USD", ToCurrency = "INR" }
                   });

            var result = await _service.GetPagedHistoryAsync(1, 10);

            Assert.Single(result.Items);
            Assert.Equal(1, result.TotalCount);
        }

        [Fact]
        public async Task ConvertCurrencyAsync_ShouldWork_WithAutoFixtureData()
        {
            var dto = _fixture.Build<ConversionDto>()
                .With(x => x.FromCurrency, "USD")
                .With(x => x.ToCurrency, "EUR")
                .With(x => x.Amount, 150)
                .Create();

            string fakeApiResponse = @"{ ""rates"": { ""USD"": 1, ""EUR"": 0.9 } }";

            var field = typeof(CurrencyService).GetField("_httpClient", BindingFlags.NonPublic | BindingFlags.Instance);
            field.SetValue(_service, new HttpClient(new FakeHttpHandler(fakeApiResponse)));

            _repo.Setup(r => r.SaveConversionAsync(It.IsAny<ConversionHistory>()))
                 .Returns(Task.CompletedTask);

            var result = await _service.ConvertCurrencyAsync(dto);

            Assert.Equal("USD", result.FromCurrency);
            Assert.Equal("EUR", result.ToCurrency);
            Assert.True(result.ToAmount > 0);
        }
    }

    public class FakeHttpHandler : HttpMessageHandler
    {
        private readonly string _response;
        public FakeHttpHandler(string response) => _response = response;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            return Task.FromResult(new HttpResponseMessage
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Content = new StringContent(_response)
            });
        }
    }
}