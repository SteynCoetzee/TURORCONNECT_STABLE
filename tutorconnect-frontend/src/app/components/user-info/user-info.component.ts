import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../services/auth.service';
import { UserService } from '../../services/user.service';
import { UserProfile, UserProfileUpdate } from '../../models/models';

@Component({
  selector: 'app-user-info',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './user-info.component.html',
  styleUrl: './user-info.component.css'
})
export class UserInfoComponent implements OnInit {
  profile: UserProfile | null = null;
  editMode = false;
  saving = false;
  successMessage = '';
  errorMessage = '';

  editData: UserProfileUpdate = { firstName: '', lastName: '' };

  constructor(
    private authService: AuthService,
    private userService: UserService
  ) {}

  ngOnInit() {
    const userId = this.authService.getCurrentUserId();
    if (userId) {
      this.userService.getUser(userId).subscribe({
        next: (data) => { this.profile = data; },
        error: () => { this.errorMessage = 'Failed to load profile.'; }
      });
    }
  }

  startEdit() {
    if (!this.profile) return;
    this.editData = {
      firstName: this.profile.firstName,
      lastName: this.profile.lastName,
      phone: this.profile.phone,
      address: this.profile.address,
      bio: this.profile.bio
    };
    this.editMode = true;
  }

  cancelEdit() {
    this.editMode = false;
    this.errorMessage = '';
  }

  saveProfile() {
    const userId = this.authService.getCurrentUserId();
    if (!userId) return;
    this.saving = true;
    this.userService.updateUser(userId, this.editData).subscribe({
      next: () => {
        this.saving = false;
        this.editMode = false;
        this.successMessage = 'Profile updated successfully!';
        // Refresh profile
        this.userService.getUser(userId).subscribe({ next: (d) => { this.profile = d; } });
        setTimeout(() => { this.successMessage = ''; }, 3000);
      },
      error: () => {
        this.saving = false;
        this.errorMessage = 'Failed to save profile.';
      }
    });
  }

  getStudentId(): string {
    if (!this.profile) return '';
    return `STU${new Date().getFullYear()}${String(this.profile.user_ID).padStart(3, '0')}`;
  }
}
