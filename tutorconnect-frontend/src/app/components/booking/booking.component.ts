import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { AuthService } from '../../services/auth.service';
import { environment } from '../../../environments/environment';

interface EnrolledModule {
  module_Code: string;
  module_Name: string;
}

interface AvailableSlot {
  booking_Slot_ID: number;
  slotDate: string;
  slotTime: string;
  session_Type: string;
  location: string;
  tutor_ID: number;
  tutorName: string;
  maxCapacity: number | null;
  bookingCount: number;
  remaining: number;
}

@Component({
  selector: 'app-booking',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './booking.component.html',
  styleUrl: './booking.component.css'
})
export class BookingComponent implements OnInit {
  enrolledModules: EnrolledModule[] = [];
  allSlots: AvailableSlot[] = [];
  filteredSlots: AvailableSlot[] = [];

  selectedModule = '';
  selectedFormat = '';   // 'One-on-One' | 'Group'
  selectedSlotId: number | null = null;

  loadingModules = false;
  loadingSlots = false;
  booking = false;
  successMessage = '';
  errorMessage = '';

  private apiUrl = environment.apiUrl;
  private userId = 0;

  constructor(private http: HttpClient, private authService: AuthService) {}

  ngOnInit() {
    this.userId = this.authService.getCurrentUserId() ?? 0;
    this.loadEnrolledModules();
  }

  loadEnrolledModules() {
    this.loadingModules = true;
    this.http.get<any[]>(`${this.apiUrl}/enrollment/student/${this.userId}`).subscribe({
      next: (data) => {
        this.enrolledModules = data.map(e => ({
          module_Code: e.module_Code,
          module_Name: e.module_Name
        }));
        this.loadingModules = false;
      },
      error: () => { this.loadingModules = false; }
    });
  }

  onModuleChange() {
    this.selectedFormat = '';
    this.selectedSlotId = null;
    this.allSlots = [];
    this.filteredSlots = [];
    if (!this.selectedModule) return;
    this.loadingSlots = true;
    this.http.get<AvailableSlot[]>(`${this.apiUrl}/BookingSlots/available/module/${this.selectedModule}`).subscribe({
      next: (data) => { this.allSlots = data; this.loadingSlots = false; },
      error: () => { this.loadingSlots = false; }
    });
  }

  onFormatChange() {
    this.selectedSlotId = null;
    if (!this.selectedFormat) { this.filteredSlots = []; return; }
    this.filteredSlots = this.allSlots.filter(s =>
      s.session_Type.toLowerCase().startsWith(this.selectedFormat.toLowerCase())
    );
  }

  selectSlot(id: number) {
    this.selectedSlotId = this.selectedSlotId === id ? null : id;
  }

  getSelectedSlot(): AvailableSlot | undefined {
    return this.filteredSlots.find(s => s.booking_Slot_ID === this.selectedSlotId);
  }

  submitBooking() {
    if (!this.selectedSlotId) { this.errorMessage = 'Please select a time slot.'; return; }
    this.booking = true;
    this.errorMessage = '';
    this.http.post(`${this.apiUrl}/Bookings`, {
      student_ID: this.userId,
      booking_Slot_ID: this.selectedSlotId
    }).subscribe({
      next: () => {
        this.booking = false;
        this.successMessage = 'Session booked successfully!';
        this.resetForm();
      },
      error: (err) => {
        this.booking = false;
        this.errorMessage = err?.error || 'Failed to book session.';
      }
    });
  }

  resetForm() {
    this.selectedModule = '';
    this.selectedFormat = '';
    this.selectedSlotId = null;
    this.allSlots = [];
    this.filteredSlots = [];
  }

  formatTime(t: string): string {
    try {
      const [h, m] = t.split(':').map(Number);
      const d = new Date(); d.setHours(h, m);
      return d.toLocaleTimeString('en-US', { hour: 'numeric', minute: '2-digit', hour12: true });
    } catch { return t; }
  }

  formatDate(d: string): string {
    try {
      return new Date(d + 'T00:00:00').toLocaleDateString('en-ZA', {
        weekday: 'short', day: 'numeric', month: 'short', year: 'numeric'
      });
    } catch { return d; }
  }

  getSessionMode(sessionType: string): string {
    const parts = sessionType.split('·');
    return parts.length > 1 ? parts[1].trim() : sessionType;
  }
}
