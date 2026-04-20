import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { AuthService } from '../../services/auth.service';
import { environment } from '../../../environments/environment';

interface TutorReview {
  tutor_Review_ID: number;
  tutor_Rating: number;
  student_ID: number;
  tutor_ID: number;
}

interface SessionReview {
  session_Review_ID: number;
  session_Rating: number;
  session_Description: string;
  student_ID: number;
  session_ID: number;
}

@Component({
  selector: 'app-reviews',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './reviews.component.html',
  styleUrl: './reviews.component.css'
})
export class ReviewsComponent implements OnInit {
  activeTab: 'tutor' | 'session' = 'tutor';
  tutorReviews: TutorReview[] = [];
  sessionReviews: SessionReview[] = [];
  loading = false;
  errorMessage = '';
  successMessage = '';

  // Create tutor review form
  showTutorForm = false;
  tutorIdInput: number | null = null;
  tutorRating = 5;
  savingTutor = false;

  // Create session review form
  showSessionForm = false;
  sessionIdInput: number | null = null;
  sessionRating = 5;
  sessionDescription = '';
  savingSession = false;

  private apiUrl = environment.apiUrl;
  userId = 0;
  userRole = '';

  constructor(private http: HttpClient, private authService: AuthService) {}

  ngOnInit() {
    this.userId = this.authService.getCurrentUserId() ?? 0;
    this.userRole = this.authService.getCurrentUserRole();
    this.loadTutorReviews();
  }

  setTab(tab: 'tutor' | 'session') {
    this.activeTab = tab;
    if (tab === 'tutor') this.loadTutorReviews();
    else this.loadSessionReviews();
  }

  loadTutorReviews() {
    this.loading = true;
    const url = this.userRole === 'Tutor'
      ? `${this.apiUrl}/Reviews/tutor/${this.userId}`
      : `${this.apiUrl}/Reviews/tutor/${this.userId}`;
    this.http.get<TutorReview[]>(url).subscribe({
      next: (data) => { this.tutorReviews = data; this.loading = false; },
      error: () => { this.tutorReviews = []; this.loading = false; }
    });
  }

  loadSessionReviews() {
    this.loading = true;
    this.http.get<SessionReview[]>(`${this.apiUrl}/Reviews/session/${this.userId}`).subscribe({
      next: (data) => { this.sessionReviews = data; this.loading = false; },
      error: () => { this.sessionReviews = []; this.loading = false; }
    });
  }

  submitTutorReview() {
    if (!this.tutorIdInput) { this.errorMessage = 'Please enter a tutor ID.'; return; }
    this.savingTutor = true;
    this.clearMessages();
    this.http.post(`${this.apiUrl}/Reviews/tutor`, {
      rating: this.tutorRating,
      student_ID: this.userId,
      tutor_ID: this.tutorIdInput
    }).subscribe({
      next: () => {
        this.savingTutor = false;
        this.successMessage = 'Tutor review submitted!';
        this.showTutorForm = false;
        this.tutorIdInput = null;
        this.tutorRating = 5;
        this.loadTutorReviews();
      },
      error: () => { this.savingTutor = false; this.errorMessage = 'Failed to submit review.'; }
    });
  }

  submitSessionReview() {
    if (!this.sessionIdInput || !this.sessionDescription) { this.errorMessage = 'Please fill in all fields.'; return; }
    this.savingSession = true;
    this.clearMessages();
    this.http.post(`${this.apiUrl}/Reviews/session`, {
      rating: this.sessionRating,
      description: this.sessionDescription,
      student_ID: this.userId,
      session_ID: this.sessionIdInput
    }).subscribe({
      next: () => {
        this.savingSession = false;
        this.successMessage = 'Session review submitted!';
        this.showSessionForm = false;
        this.sessionIdInput = null;
        this.sessionRating = 5;
        this.sessionDescription = '';
        this.loadSessionReviews();
      },
      error: () => { this.savingSession = false; this.errorMessage = 'Failed to submit review.'; }
    });
  }

  getStars(rating: number): number[] {
    return Array.from({ length: 5 }, (_, i) => i + 1);
  }

  clearMessages() { this.errorMessage = ''; this.successMessage = ''; }
}
