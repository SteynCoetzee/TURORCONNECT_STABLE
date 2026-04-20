import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { AuthService } from '../../services/auth.service';
import { environment } from '../../../environments/environment';

interface CalendarBooking {
  booking_ID: number;
  slot_Date: string;
  slot_Time: string;
  session_Type: string;
}

@Component({
  selector: 'app-calendar',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './calendar.component.html',
  styleUrl: './calendar.component.css'
})
export class CalendarComponent implements OnInit {
  currentMonth: Date = new Date();
  calendarDays: (Date | null)[] = [];
  bookings: CalendarBooking[] = [];
  loading = false;
  errorMessage = '';

  selectedDay: Date | null = null;
  dayBookings: CalendarBooking[] = [];

  private apiUrl = environment.apiUrl;
  private userId = 0;

  constructor(private http: HttpClient, private authService: AuthService) {}

  ngOnInit() {
    this.userId = this.authService.getCurrentUserId() ?? 0;
    this.buildCalendar(this.currentMonth);
    this.loadBookings();
  }

  loadBookings() {
    this.loading = true;
    this.http.get<any[]>(`${this.apiUrl}/Bookings`).subscribe({
      next: (data) => {
        // Filter to only the current user's bookings and flatten slot info
        this.bookings = data
          .filter(b => b.student_ID === this.userId)
          .map(b => ({
            booking_ID: b.booking_ID,
            slot_Date: b.booking_Slot?.slot_Date ?? '',
            slot_Time: b.booking_Slot?.slot_Time ?? '',
            session_Type: b.booking_Slot?.session_Type ?? ''
          }))
          .filter(b => b.slot_Date !== '');
        this.loading = false;
      },
      error: () => {
        this.errorMessage = 'Failed to load bookings.';
        this.loading = false;
      }
    });
  }

  buildCalendar(month: Date) {
    this.calendarDays = [];
    const year = month.getFullYear();
    const m = month.getMonth();
    const firstDay = new Date(year, m, 1).getDay();
    const daysInMonth = new Date(year, m + 1, 0).getDate();

    for (let i = 0; i < firstDay; i++) this.calendarDays.push(null);
    for (let d = 1; d <= daysInMonth; d++) this.calendarDays.push(new Date(year, m, d));
  }

  prevMonth() {
    this.currentMonth = new Date(this.currentMonth.getFullYear(), this.currentMonth.getMonth() - 1, 1);
    this.buildCalendar(this.currentMonth);
    this.selectedDay = null;
    this.dayBookings = [];
  }

  nextMonth() {
    this.currentMonth = new Date(this.currentMonth.getFullYear(), this.currentMonth.getMonth() + 1, 1);
    this.buildCalendar(this.currentMonth);
    this.selectedDay = null;
    this.dayBookings = [];
  }

  selectDay(day: Date | null) {
    if (!day) return;
    this.selectedDay = day;
    const dateStr = this.toLocalDateStr(day);
    this.dayBookings = this.bookings.filter(b => b.slot_Date.startsWith(dateStr));
  }

  getBookingsForDay(day: Date | null): CalendarBooking[] {
    if (!day) return [];
    const dateStr = this.toLocalDateStr(day);
    return this.bookings.filter(b => b.slot_Date.startsWith(dateStr));
  }

  private toLocalDateStr(d: Date): string {
    const y = d.getFullYear();
    const m = String(d.getMonth() + 1).padStart(2, '0');
    const day = String(d.getDate()).padStart(2, '0');
    return `${y}-${m}-${day}`;
  }

  hasBooking(day: Date | null): boolean {
    return this.getBookingsForDay(day).length > 0;
  }

  isToday(day: Date | null): boolean {
    if (!day) return false;
    return day.toDateString() === new Date().toDateString();
  }

  isSelected(day: Date | null): boolean {
    if (!day || !this.selectedDay) return false;
    return day.toDateString() === this.selectedDay.toDateString();
  }

  getMonthName(): string {
    return this.currentMonth.toLocaleDateString('en-US', { month: 'long', year: 'numeric' });
  }

  formatTime(timeStr: string): string {
    try {
      const [h, m] = timeStr.split(':').map(Number);
      const date = new Date();
      date.setHours(h, m);
      return date.toLocaleTimeString('en-US', { hour: 'numeric', minute: '2-digit', hour12: true });
    } catch {
      return timeStr;
    }
  }

  get upcomingBookings(): CalendarBooking[] {
    const today = this.toLocalDateStr(new Date());
    return this.bookings
      .filter(b => b.slot_Date >= today)
      .sort((a, b) => a.slot_Date.localeCompare(b.slot_Date))
      .slice(0, 5);
  }
}
