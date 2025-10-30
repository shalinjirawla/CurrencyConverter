import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { CurrencyService } from '../../core/services/currency.service';
import { FormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { CommonModule } from '@angular/common';
import { HttpClientModule } from '@angular/common/http';
import { MatIconModule } from '@angular/material/icon';
import { ConversionResponse, ConversionRequest } from '../../core/models/conversion-request.model';
import { Currency } from '../../core/models/currency.model';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
@Component({
  selector: 'app-conversion',
  standalone: true,
  imports: [
    CommonModule, FormsModule, MatCardModule, HttpClientModule,
    MatFormFieldModule,MatProgressSpinnerModule, MatInputModule, MatSelectModule, MatButtonModule, MatIconModule
  ],
  providers: [CurrencyService],
  templateUrl: './conversion.component.html',
  styleUrl: './conversion.component.css'
})
export class ConversionComponent implements OnInit {
  @Output() converted = new EventEmitter<void>();

  currencies: Currency[] = [];
  amount = 0;
  fromCurrency = '';
  toCurrency = '';
  loading = false;
  result?: ConversionResponse['data'];

  constructor(private currencyService: CurrencyService) {}

  ngOnInit(): void {
    this.currencyService.getCurrencies().subscribe(currencies => {
      this.currencies = currencies;
    });
  }

  convert(): void {
    const request: ConversionRequest = {
      fromCurrency: this.fromCurrency,
      toCurrency: this.toCurrency,
      amount: this.amount
    };

    this.loading = true;
    this.currencyService.convertCurrency(request).subscribe({
      next: res => {
        this.result = res.data;
        this.loading = false;
        this.converted.emit(); // refresh history table
      },
      error: () => (this.loading = false)
    });
  }
}
