import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { AuthService } from '../../services/auth.service';
import { environment } from '../../../environments/environment';

interface BookingSlot {
  booking_Slot_ID: number;
  slot_Date: string;
  slot_Time: string;
  session_Type: string;
  is_Booked: boolean;
  tutor_ID: number;
}

@Component({
  selector: 'app-booking-slots',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './booking-slots.component.html',
  styleUrl: './booking-slots.component.css'
})
export class BookingSlotsComponent implements OnInit {
  slots: BookingSlot[] = [];
  loading = false;
  successMessage = '';
  errorMessage = '';

  showForm = false;
  formDate = '';
  formTime = '';
  formSessionType = '';
  saving = false;
  deleteTargetId: number | null = null;

  sessionTypes = ['One-on-One', 'Group Session', 'Online', 'In-Person'];
  today = new Date().toISOString().split('T')[0];
  private apiUrl = environment.apiUrl;
  private tutorId = 0;

  constructor(private http: HttpClient, private authService: AuthService) {}

  ngOnInit() {
    this.tutorId = this.authService.getCurrentUserId() ?? 0;
    this.loadSlots();
  }

  loadSlots() {
    this.loading = true;
    this.http.get<BookingSlot[]>(`${this.apiUrl}/BookingSlots/tutor/${this.tutorId}`).subscribe({
      next: (data) => { this.slots = data; this.loading = false; },
      error: () => { this.errorMessage = 'Failed to load slots.'; this.loading = false; }
    });
  }

  openForm() {
    this.formDate = '';
    this.formTime = '';
    this.formSessionType = '';
    this.showForm = true;
    this.clearMessages();
  }

  saveSlot() {
    if (!this.formDate || !this.formTime || !this.formSessionType) {
      this.errorMessage = 'Please fill in all fields.';
      return;
    }
    this.saving = true;
    this.http.post(`${this.apiUrl}/BookingSlots`, {
      slot_Date: this.formDate,
      slot_Time: this.formTime + ':00',
      session_Type: this.formSessionType,
      tutor_ID: this.tutorId
    }).subscribe({
      next: () => {
        this.saving = false;
        this.successMessage = 'Booking slot created!';
        this.showForm = false;
        this.loadSlots();
      },
      error: () => { this.saving = false; this.errorMessage = 'Failed to create slot.'; }
    });
  }

  confirmDelete(id: number) { this.deleteTargetId = id; }
  cancelDelete() { this.deleteTargetId = null; }

  deleteSlot() {
    if (!this.deleteTargetId) return;
    this.http.delete(`${this.apiUrl}/BookingSlots/${this.deleteTargetId}`).subscribe({
      next: () => {
        this.successMessage = 'Slot deleted.';
        this.deleteTargetId = null;
        this.loadSlots();
      },
      error: (err) => {
        this.errorMessage = err.error || 'Failed to delete slot.';
        this.deleteTargetId = null;
      }
    });
  }

  get availableSlots(): BookingSlot[] { return this.slots.filter(s => !s.is_Booked); }
  get bookedSlots(): BookingSlot[] { return this.slots.filter(s => s.is_Booked); }

  formatDate(d: string): string {
    try { return new Date(d).toLocaleDateString('en-ZA', { weekday: 'short', year: 'numeric', month: 'short', day: 'numeric' }); }
    catch { return d; }
  }

  clearMessages() { this.errorMessage = ''; this.successMessage = ''; }
}
