import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { UserProfile } from '../../models/models';

interface Role { id: number; name: string; }

@Component({
  selector: 'app-admin-users',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './admin-users.component.html',
  styleUrl: './admin-users.component.css'
})
export class AdminUsersComponent implements OnInit {
  users: UserProfile[] = [];
  filteredUsers: UserProfile[] = [];
  loading = false;
  errorMessage = '';
  successMessage = '';

  filterRole = 'All';
  searchQuery = '';
  deleteTargetId: number | null = null;

  // Role change
  roleChangeTarget: UserProfile | null = null;
  selectedRoleId: number | null = null;
  changingRole = false;

  roles: Role[] = [
    { id: 1, name: 'Admin' },
    { id: 2, name: 'Tutor' },
    { id: 3, name: 'Student' },
  ];

  private apiUrl = environment.apiUrl;

  constructor(private http: HttpClient) {}

  ngOnInit() { this.loadUsers(); }

  loadUsers() {
    this.loading = true;
    this.http.get<UserProfile[]>(`${this.apiUrl}/Users`).subscribe({
      next: (data) => { this.users = data; this.applyFilters(); this.loading = false; },
      error: () => { this.errorMessage = 'Failed to load users.'; this.loading = false; }
    });
  }

  applyFilters() {
    let result = this.users;
    if (this.filterRole !== 'All') {
      result = result.filter(u => u.roleName === this.filterRole);
    }
    if (this.searchQuery.trim()) {
      const q = this.searchQuery.toLowerCase();
      result = result.filter(u =>
        u.firstName.toLowerCase().includes(q) ||
        u.lastName.toLowerCase().includes(q) ||
        u.email.toLowerCase().includes(q)
      );
    }
    this.filteredUsers = result;
  }

  openRoleChange(user: UserProfile) {
    this.roleChangeTarget = user;
    this.selectedRoleId = user.user_Role_ID;
    this.clearMessages();
  }

  closeRoleChange() {
    this.roleChangeTarget = null;
    this.selectedRoleId = null;
  }

  confirmRoleChange() {
    if (!this.roleChangeTarget || !this.selectedRoleId) return;
    this.changingRole = true;
    this.http.put(`${this.apiUrl}/Users/${this.roleChangeTarget.user_ID}/role`, { roleId: this.selectedRoleId }).subscribe({
      next: () => {
        this.changingRole = false;
        const roleName = this.roles.find(r => r.id === this.selectedRoleId)?.name ?? '';
        this.successMessage = `${this.roleChangeTarget!.firstName}'s role changed to ${roleName}.`;
        this.closeRoleChange();
        this.loadUsers();
      },
      error: () => { this.changingRole = false; this.errorMessage = 'Failed to change role.'; }
    });
  }

  confirmDelete(id: number) { this.deleteTargetId = id; }
  cancelDelete() { this.deleteTargetId = null; }

  deleteUser() {
    if (!this.deleteTargetId) return;
    this.clearMessages();
    this.http.delete(`${this.apiUrl}/Users/${this.deleteTargetId}`).subscribe({
      next: () => {
        this.successMessage = 'User deleted successfully.';
        this.deleteTargetId = null;
        this.loadUsers();
      },
      error: (err: any) => {
        this.errorMessage = typeof err.error === 'string' ? err.error : 'Failed to delete user.';
        this.deleteTargetId = null;
      }
    });
  }

  get studentCount() { return this.users.filter(u => u.roleName === 'Student').length; }
  get tutorCount() { return this.users.filter(u => u.roleName === 'Tutor').length; }
  get adminCount() { return this.users.filter(u => u.roleName === 'Admin').length; }

  getRoleBadgeClass(role?: string): string {
    if (role === 'Admin') return 'badge-purple';
    if (role === 'Tutor') return 'badge-teal';
    return 'badge-success';
  }

  getInitials(user: UserProfile): string {
    return `${user.firstName?.charAt(0) ?? ''}${user.lastName?.charAt(0) ?? ''}`.toUpperCase();
  }

  clearMessages() { this.errorMessage = ''; this.successMessage = ''; }
}
