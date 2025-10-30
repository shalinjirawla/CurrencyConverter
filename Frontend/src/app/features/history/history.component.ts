import { Component, OnInit, ViewChild } from '@angular/core';
import { CurrencyService } from '../../core/services/currency.service';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatTableDataSource, MatTableModule } from '@angular/material/table';
import { MatPaginator, MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { HttpClientModule } from '@angular/common/http';
import { saveAs } from 'file-saver';
import { MatButtonModule } from '@angular/material/button';
import { ConversionHistory } from '../../core/models/conversion-history.model';

@Component({
  selector: 'app-history',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    MatButtonModule,
    MatTableModule,
    MatPaginatorModule,
    HttpClientModule
  ],
  providers: [CurrencyService],
  templateUrl: './history.component.html',
  styleUrl: './history.component.css'
})
export class HistoryComponent implements OnInit {
  displayedColumns = ['date', 'fromTo', 'amounts', 'rate'];
   dataSource = new MatTableDataSource<ConversionHistory>([]);
  totalCount = 0;
  pageSize = 5;
  pageNumber = 1;

  @ViewChild(MatPaginator) paginator!: MatPaginator;

  constructor(private currencyService: CurrencyService) { }

  ngOnInit(): void {
    this.loadHistory();
  }

  loadHistory() {
  this.currencyService.getConversionHistory(this.pageNumber, this.pageSize).subscribe({
    next: (res: any) => {
      if (res.success) {
        this.dataSource.data = res.data;
        this.totalCount = res.totalCount;
      }
    },
    error: (err) => console.error('Failed to load history:', err)
  });
}


  onPageChange(event: PageEvent) {
    this.pageNumber = event.pageIndex + 1;
    this.pageSize = event.pageSize;
    this.loadHistory();
  }
}
