import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';

interface MediaContent { media_ID: number; media_Name: string; media_Address: string; }

@Component({
  selector: 'app-admin-media',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './admin-media.component.html',
  styleUrl: './admin-media.component.css'
})
export class AdminMediaComponent implements OnInit {
  mediaItems: MediaContent[] = [];
  loading = false;
  successMessage = '';
  errorMessage = '';

  showForm = false;
  editingItem: MediaContent | null = null;
  formName = '';
  formAddress = '';
  saving = false;
  deleteTargetId: number | null = null;

  private apiUrl = environment.apiUrl;

  constructor(private http: HttpClient) {}

  ngOnInit() { this.loadMedia(); }

  loadMedia() {
    this.loading = true;
    this.http.get<MediaContent[]>(`${this.apiUrl}/AdminContent/media`).subscribe({
      next: (data) => { this.mediaItems = data; this.loading = false; },
      error: () => { this.errorMessage = 'Failed to load media.'; this.loading = false; }
    });
  }

  openForm(item?: MediaContent) {
    this.editingItem = item ?? null;
    this.formName = item?.media_Name ?? '';
    this.formAddress = item?.media_Address ?? '';
    if (!item) { this.showForm = true; }
    this.clearMessages();
  }

  save() {
    if (!this.formName || !this.formAddress) { this.errorMessage = 'Please fill in all fields.'; return; }
    this.saving = true;
    const payload = { media_Name: this.formName, media_Address: this.formAddress };
    const obs = this.editingItem
      ? this.http.put(`${this.apiUrl}/AdminContent/media/${this.editingItem.media_ID}`, payload)
      : this.http.post(`${this.apiUrl}/AdminContent/media`, payload);
    obs.subscribe({
      next: () => { this.saving = false; this.successMessage = 'Media saved.'; this.showForm = false; this.editingItem = null; this.loadMedia(); },
      error: () => { this.saving = false; this.errorMessage = 'Failed to save media.'; }
    });
  }

  confirmDelete(id: number) { this.deleteTargetId = id; }
  cancelDelete() { this.deleteTargetId = null; }

  deleteMedia() {
    if (!this.deleteTargetId) return;
    this.http.delete(`${this.apiUrl}/AdminContent/media/${this.deleteTargetId}`).subscribe({
      next: () => { this.successMessage = 'Media deleted.'; this.deleteTargetId = null; this.loadMedia(); },
      error: () => { this.errorMessage = 'Failed to delete media.'; this.deleteTargetId = null; }
    });
  }

  isImage(url: string): boolean { return /\.(jpg|jpeg|png|gif|webp|svg)$/i.test(url); }
  isVideo(url: string): boolean { return /\.(mp4|webm|ogg)$/i.test(url); }
  clearMessages() { this.errorMessage = ''; this.successMessage = ''; }
}
