import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { BookingService } from '../../services/booking.service';
import { ModuleService } from '../../services/module.service';
import { AuthService } from '../../services/auth.service';
import { Module, BookingSlot } from '../../models/models';

@Component({
  selector: 'app-booking',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './booking.component.html',
  styleUrl: './booking.component.css'
})
export class BookingComponent implements OnInit {
  modules: Module[] = [];
  slots: BookingSlot[] = [];
  filteredSlots: BookingSlot[] = [];

  selectedModule = '';
  selectedSessionType = '';
  selectedSlotId: number | null = null;
  selectedLocation = '';
  additionalNotes = '';

  selectedDate: Date | null = null;
  currentMonth: Date = new Date();
  calendarDays: (Date | null)[] = [];

  booking = false;
  successMessage = '';
  errorMessage = '';

  sessionTypes = ['One-on-One', 'Group Session', 'Online', 'In-Person'];
  locations = ['Campus Library', 'Room 101', 'Room 202', 'Online (Zoom)', 'Online (Teams)'];

  constructor(
    private bookingService: BookingService,
    private moduleService: ModuleService,
    private authService: AuthService
  ) {}

  ngOnInit() {
    this.moduleService.getModules().subscribe({ next: (d) => { this.modules = d; }, error: () => {} });
    this.bookingService.getAvailableSlots().subscribe({ next: (d) => { this.slots = d; this.updateFilteredSlots(); }, error: () => {} });
    this.buildCalendar(this.currentMonth);
  }

  updateFilteredSlots() {
    this.filteredSlots = this.slots.filter(s => !s.is_Booked);
  }

  getAvailableTimeSlots(): string[] {
    return this.filteredSlots.map(s => `${s.slot_Time} (${s.session_Type})`);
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
  }

  nextMonth() {
    this.currentMonth = new Date(this.currentMonth.getFullYear(), this.currentMonth.getMonth() + 1, 1);
    this.buildCalendar(this.currentMonth);
  }

  selectDate(day: Date | null) {
    if (!day || day < new Date(new Date().setHours(0,0,0,0))) return;
    this.selectedDate = day;
  }

  isSelected(day: Date | null): boolean {
    if (!day || !this.selectedDate) return false;
    return day.toDateString() === this.selectedDate.toDateString();
  }

  isToday(day: Date | null): boolean {
    if (!day) return false;
    return day.toDateString() === new Date().toDateString();
  }

  isPast(day: Date | null): boolean {
    if (!day) return false;
    return day < new Date(new Date().setHours(0,0,0,0));
  }

  submitBooking() {
    if (!this.selectedModule || !this.selectedSessionType || !this.selectedSlotId) {
      this.errorMessage = 'Please fill in all required fields.';
      return;
    }
    const userId = this.authService.getCurrentUserId();
    if (!userId) { this.errorMessage = 'Not authenticated.'; return; }

    this.booking = true;
    this.errorMessage = '';
    this.bookingService.bookSession({ student_ID: userId, booking_Slot_ID: this.selectedSlotId }).subscribe({
      next: () => {
        this.booking = false;
        this.successMessage = 'Session booked successfully!';
        this.resetForm();
        this.bookingService.getAvailableSlots().subscribe({ next: (d) => { this.slots = d; this.updateFilteredSlots(); } });
      },
      error: (err) => {
        this.booking = false;
        this.errorMessage = err.error || 'Failed to book session. The slot may no longer be available.';
      }
    });
  }

  resetForm() {
    this.selectedModule = '';
    this.selectedSessionType = '';
    this.selectedSlotId = null;
    this.selectedLocation = '';
    this.additionalNotes = '';
    this.selectedDate = null;
  }

  getMonthName(): string {
    return this.currentMonth.toLocaleDateString('en-US', { month: 'long', year: 'numeric' });
  }
}
