import { Component, OnInit } from '@angular/core';
import { CommonModule, DatePipe, NgClass } from '@angular/common';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { ModuleService } from '../../services/module.service';
import { AnnouncementService } from '../../services/announcement.service';
import { Module, Announcement } from '../../models/models';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, RouterLink, DatePipe, NgClass],
  templateUrl: './home.component.html',
  styleUrl: './home.component.css'
})
export class HomeComponent implements OnInit {
  userName = '';
  role = '';
  modules: Module[] = [];
  announcements: Announcement[] = [];
  recentAnnouncements: Announcement[] = [];

  constructor(
    private authService: AuthService,
    private moduleService: ModuleService,
    private announcementService: AnnouncementService
  ) {}

  ngOnInit() {
    this.userName = this.authService.getCurrentUserName();
    this.role = this.authService.getCurrentUserRole();

    this.moduleService.getModules().subscribe({ next: (data) => { this.modules = data; }, error: () => {} });
    this.announcementService.getAnnouncements().subscribe({
      next: (data) => {
        this.announcements = data;
        this.recentAnnouncements = data.slice(0, 3);
      },
      error: () => {}
    });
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

  getGreeting(): string {
    const hour = new Date().getHours();
    if (hour < 12) return 'Good morning';
    if (hour < 17) return 'Good afternoon';
    return 'Good evening';
  }
}
