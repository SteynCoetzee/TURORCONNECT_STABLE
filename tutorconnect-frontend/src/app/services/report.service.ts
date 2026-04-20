import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import {
  TutorHoursReport,
  MonthlyIncomeReport,
  TutorRatingsReport,
  MonthlyStudentsReport,
  SessionsReport,
  PopularModulesReport
} from '../models/models';

@Injectable({ providedIn: 'root' })
export class ReportService {
  private apiUrl = `${environment.apiUrl}/Reports`;

  constructor(private http: HttpClient) {}

  // Use Case 6.9 & 6.10
  getTutorHoursReport(): Observable<TutorHoursReport[]> {
    return this.http.get<TutorHoursReport[]>(`${this.apiUrl}/tutor-hours`);
  }

  // Use Case 6.5 & 6.6
  getMonthlyIncome(): Observable<MonthlyIncomeReport[]> {
    return this.http.get<MonthlyIncomeReport[]>(`${this.apiUrl}/monthly-income`);
  }

  // Use Case 6.1 & 6.2
  getTutorRatingsReport(): Observable<TutorRatingsReport[]> {
    return this.http.get<TutorRatingsReport[]>(`${this.apiUrl}/tutor-ratings`);
  }

  // Use Case 6.3 & 6.4
  getMonthlyStudentsReport(): Observable<MonthlyStudentsReport[]> {
    return this.http.get<MonthlyStudentsReport[]>(`${this.apiUrl}/monthly-students`);
  }

  // Use Case 6.7 & 6.8
  getSessionsReport(): Observable<SessionsReport[]> {
    return this.http.get<SessionsReport[]>(`${this.apiUrl}/sessions`);
  }

  // Use Case 6.11 & 6.12
  getPopularModulesReport(): Observable<PopularModulesReport[]> {
    return this.http.get<PopularModulesReport[]>(`${this.apiUrl}/popular-modules`);
  }
}
