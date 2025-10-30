import { Component, OnInit, Renderer2, ViewChild } from '@angular/core';
import { ConversionComponent } from "../../features/conversion/conversion.component";
import { HistoryComponent } from "../../features/history/history.component";
import { MatToolbarModule } from '@angular/material/toolbar';
import { HttpClientModule } from '@angular/common/http';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';

@Component({
  selector: 'app-dashboard',
  imports: [ConversionComponent, HistoryComponent, HttpClientModule, MatSlideToggleModule, MatToolbarModule],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.css'
})
export class DashboardComponent implements OnInit {
  @ViewChild('historyComp') historyComp!: HistoryComponent;
  darkMode = false;

  constructor(private renderer: Renderer2) {}

  ngOnInit() {
    // ✅ Check saved preference
    const saved = localStorage.getItem('darkMode');
    this.darkMode = saved === 'true';
    if (this.darkMode) this.renderer.addClass(document.body, 'dark');
  }

toggleDarkMode(enabled: boolean) {
  this.darkMode = enabled;
  if (enabled) {
    this.renderer.addClass(document.body, 'dark');
    localStorage.setItem('darkMode', 'true');
  } else {
    this.renderer.removeClass(document.body, 'dark');
    localStorage.setItem('darkMode', 'false');
  }
}

  onConverted() {
    this.historyComp.loadHistory(); // 🔁 Refresh after conversion
  }
}