import { Component, OnInit } from '@angular/core';
import { CommonModule, DatePipe, NgClass } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AnnouncementService } from '../../services/announcement.service';
import { AuthService } from '../../services/auth.service';
import { Announcement, AnnouncementCreate, AnnouncementUpdate } from '../../models/models';

@Component({
  selector: 'app-announcements',
  standalone: true,
  imports: [CommonModule, FormsModule, DatePipe, NgClass],
  templateUrl: './announcements.component.html',
  styleUrl: './announcements.component.css'
})
export class AnnouncementsComponent implements OnInit {
  announcements: Announcement[] = [];
  loading = true;
  canEdit = false;

  // Error modal
  showErrorModal = false;
  errorModalMessage = '';

  // Create modal
  showCreateModal = false;
  createData: AnnouncementCreate = {
    announcement_Name: '',
    announcement_Details: '',
    announcement_Type: 'Update',
    module_Code: ''
  };
  creating = false;

  // Edit (inline)
  editingAnnouncement: Announcement | null = null;
  editData: AnnouncementUpdate = { announcement_Name: '', announcement_Details: '', announcement_Type: 'Update', module_Code: '' };
  updating = false;

  // Delete (inline)
  deletingId: number | null = null;
  deleting = false;

  types = ['Update', 'Deadline', 'Event', 'Resource'];

  constructor(
    private announcementService: AnnouncementService,
    private authService: AuthService
  ) {}

  ngOnInit() {
    const role = this.authService.getCurrentUserRole();
    this.canEdit = role === 'Admin' || role === 'Tutor';
    this.loadAnnouncements();
  }

  loadAnnouncements() {
    this.loading = true;
    this.announcementService.getAnnouncements().subscribe({
      next: (data) => { this.announcements = data; this.loading = false; },
      error: () => {
        this.loading = false;
        this.showError('Failed to load announcements.');
      }
    });
  }

  // ── Create ────────────────────────────────────────────────────────
  openCreate() {
    this.createData = { announcement_Name: '', announcement_Details: '', announcement_Type: 'Update', module_Code: '' };
    this.showCreateModal = true;
  }

  submitCreate() {
    if (!this.createData.announcement_Name || !this.createData.module_Code) {
      this.showError('Module and Title are required.');
      return;
    }
    const userId = this.authService.getCurrentUserId();
    const role = this.authService.getCurrentUserRole();
    this.createData.tutor_ID = role === 'Tutor' ? userId ?? undefined : undefined;
    this.createData.admin_ID = role === 'Admin' ? userId ?? undefined : undefined;

    this.creating = true;
    this.announcementService.createAnnouncement(this.createData).subscribe({
      next: () => {
        this.creating = false;
        this.showCreateModal = false;
        this.loadAnnouncements();
      },
      error: () => {
        this.creating = false;
        this.showError('Failed to create announcement.');
      }
    });
  }

  // ── Edit ──────────────────────────────────────────────────────────
  openEdit(a: Announcement) {
    this.editingAnnouncement = a;
    this.editData = {
      announcement_Name: a.announcement_Name,
      announcement_Details: a.announcement_Details,
      announcement_Type: a.announcement_Type,
      module_Code: a.module_Code
    };
  }

  cancelEdit() { this.editingAnnouncement = null; }

  submitEdit() {
    if (!this.editingAnnouncement) return;
    this.updating = true;
    this.announcementService.updateAnnouncement(this.editingAnnouncement.announcement_ID, this.editData).subscribe({
      next: () => {
        this.updating = false;
        this.editingAnnouncement = null;
        this.loadAnnouncements();
      },
      error: () => {
        this.updating = false;
        this.showError('Failed to update announcement.');
      }
    });
  }

  // ── Delete ────────────────────────────────────────────────────────
  openDelete(id: number) { this.deletingId = id; }

  cancelDelete() { this.deletingId = null; }

  confirmDelete() {
    if (this.deletingId === null) return;
    this.deleting = true;
    this.announcementService.deleteAnnouncement(this.deletingId).subscribe({
      next: () => {
        this.deleting = false;
        this.deletingId = null;
        this.loadAnnouncements();
      },
      error: () => {
        this.deleting = false;
        this.showError('Failed to delete announcement.');
      }
    });
  }

  // ── Helpers ───────────────────────────────────────────────────────
  showError(msg: string) {
    this.errorModalMessage = msg;
    this.showErrorModal = true;
  }

  getBadgeClass(type: string): string {
    const map: Record<string, string> = {
      'Update': 'badge badge-teal',
      'Deadline': 'badge badge-warning',
      'Event': 'badge badge-info',
      'Resource': 'badge badge-purple'
    };
    return map[type] || 'badge badge-teal';
  }
}
