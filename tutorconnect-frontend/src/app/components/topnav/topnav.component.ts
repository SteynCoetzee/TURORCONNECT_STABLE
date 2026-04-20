import { Component, OnInit } from '@angular/core';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../services/auth.service';
import { NotificationService } from '../../services/notification.service';
import { Notification } from '../../models/models';

@Component({
  selector: 'app-topnav',
  standalone: true,
  imports: [RouterLink, RouterLinkActive, CommonModule],
  templateUrl: './topnav.component.html',
  styleUrl: './topnav.component.css'
})
export class TopnavComponent implements OnInit {
  userName = '';
  notifications: Notification[] = [];
  unreadCount = 0;
  showNotifications = false;

  constructor(
    private authService: AuthService,
    private notificationService: NotificationService,
    private router: Router
  ) {}

  ngOnInit() {
    this.userName = this.authService.getCurrentUserName();
    const userId = this.authService.getCurrentUserId();
    if (userId) {
      this.notificationService.getUserNotifications(userId).subscribe({
        next: (data) => {
          this.notifications = data;
          this.unreadCount = data.filter(n => !n.is_Read).length;
        },
        error: () => {}
      });
    }
  }

  toggleNotifications() {
    this.showNotifications = !this.showNotifications;
  }

  signOut() {
    this.authService.logout();
    this.router.navigate(['/login']);
  }

  getInitials(): string {
    return this.userName ? this.userName.charAt(0).toUpperCase() : 'U';
  }
}
