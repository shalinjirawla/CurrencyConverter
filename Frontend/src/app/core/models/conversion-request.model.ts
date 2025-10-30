export interface ConversionRequest {
  fromCurrency: string;
  toCurrency: string;
  amount: number;
}

export interface ConversionResponse {
  success: boolean;
  data: {
    exchangeRate: number;
    toAmount: number;
    fromCurrency:string;
    toCurrency:string;
    fromAmount:number
  };
}
