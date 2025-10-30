using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverter.Domain.Entities
{
    public class ConversionHistory
    {
        [Key]
        public Guid ConversionId { get; set; } = Guid.NewGuid();
        public string FromCurrency { get; set; } = string.Empty;
        public string ToCurrency { get; set; } = string.Empty;
        public decimal FromAmount { get; set; }
        public decimal ToAmount { get; set; }
        public decimal ExchangeRate { get; set; }
        public DateTime ConversionDate { get; set; } = DateTime.Now;
        public int UserId { get; set; } = 1; // hardcoded for now
    }
}
