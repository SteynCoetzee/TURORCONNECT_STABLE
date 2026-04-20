import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ReportService } from '../../services/report.service';
import { Observable } from 'rxjs';

interface ReportType {
  id: string;
  name: string;
  icon: string;
  description: string;
}

interface RecentReport {
  name: string;
  icon: string;
  generatedOn: string;
}

@Component({
  selector: 'app-reports',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './reports.component.html',
  styleUrl: './reports.component.css'
})
export class ReportsComponent implements OnInit {
  selectedReportType = 'tutor-hours';
  generating = false;
  errorMessage = '';

  reportTypes: ReportType[] = [
    { id: 'tutor-hours',      name: 'Tutor Hours Report',        icon: 'timer',         description: 'Total hours worked per tutor' },
    { id: 'tutor-ratings',    name: 'Tutor Ratings Report',      icon: 'star',          description: 'Average ratings and review counts per tutor' },
    { id: 'monthly-income',   name: 'Monthly Income Report',     icon: 'payments',      description: 'Total income received per month' },
    { id: 'monthly-students', name: 'Monthly Students Report',   icon: 'people',        description: 'Unique students enrolled per month' },
    { id: 'sessions',         name: 'Sessions Report',           icon: 'calendar_today', description: 'All booked sessions with dates and types' },
    { id: 'popular-modules',  name: 'Popular Modules Report',    icon: 'menu_book',     description: 'Module popularity based on announcement activity' },
  ];

  recentReports: RecentReport[] = [];

  constructor(private reportService: ReportService) {}

  ngOnInit() {}

  get selectedReport(): ReportType | undefined {
    return this.reportTypes.find(r => r.id === this.selectedReportType);
  }

  generateReport() {
    this.generating = true;
    this.errorMessage = '';

    const handleSuccess = (data: any[]) => {
      this.generating = false;
      if (!data || data.length === 0) {
        this.errorMessage = 'No data available for this report yet.';
        return;
      }
      const csv = this.toCsv(data);
      this.downloadCsv(csv, `${this.selectedReportType}-report.csv`);
      const date = new Date().toLocaleDateString('en-US', { month: 'long', day: 'numeric', year: 'numeric' });
      this.recentReports.unshift({
        name: `${this.selectedReport?.name} - ${date}`,
        icon: this.selectedReport?.icon || 'description',
        generatedOn: date
      });
    };

    const handleError = () => {
      this.generating = false;
      this.errorMessage = 'Failed to generate report. Please try again.';
    };

    let obs: Observable<any[]>;
    switch (this.selectedReportType) {
      case 'tutor-hours':      obs = this.reportService.getTutorHoursReport();      break;
      case 'tutor-ratings':    obs = this.reportService.getTutorRatingsReport();    break;
      case 'monthly-income':   obs = this.reportService.getMonthlyIncome();         break;
      case 'monthly-students': obs = this.reportService.getMonthlyStudentsReport(); break;
      case 'sessions':         obs = this.reportService.getSessionsReport();        break;
      case 'popular-modules':  obs = this.reportService.getPopularModulesReport();  break;
      default:                 obs = this.reportService.getTutorHoursReport();
    }

    obs.subscribe({ next: handleSuccess, error: handleError });
  }

  toCsv(data: any[]): string {
    if (!data || data.length === 0) return '';
    const headers = Object.keys(data[0]).join(',');
    const rows = data.map(row =>
      Object.values(row).map(v => `"${String(v ?? '').replace(/"/g, '""')}"`).join(',')
    );
    return [headers, ...rows].join('\n');
  }

  downloadCsv(csv: string, filename: string) {
    const blob = new Blob([csv], { type: 'text/csv' });
    const url = URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = filename;
    a.click();
    URL.revokeObjectURL(url);
  }

  downloadRecent(report: RecentReport) {
    const csv = `Report Name,Generated On\n"${report.name}","${report.generatedOn}"`;
    this.downloadCsv(csv, `${report.name.replace(/\s/g, '-')}.csv`);
  }
}
