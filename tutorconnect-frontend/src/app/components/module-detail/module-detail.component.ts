import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { ActivatedRoute, Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { Module, ModuleResource, ModuleAssignment, ModuleQuiz, TutorModuleAssignment, UserProfile } from '../../models/models';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-module-detail',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './module-detail.component.html',
  styleUrl: './module-detail.component.css'
})
export class ModuleDetailComponent implements OnInit {
  moduleCode = '';
  module: Module | null = null;
  role = '';
  userId = 0;
  isAssigned = false;
  loading = true;
  errorMessage = '';
  successMessage = '';

  activeTab: 'resources' | 'quizzes' | 'assignments' | 'tutors' = 'resources';

  resources: ModuleResource[] = [];
  quizzes: ModuleQuiz[] = [];
  assignments: ModuleAssignment[] = [];
  assignedTutors: TutorModuleAssignment[] = [];
  allTutors: UserProfile[] = [];

  // Resource form
  showResourceForm = false;
  resourceName = '';
  resourceType = '';
  resourceTypes = ['PDF', 'Video', 'Link', 'Document', 'Presentation', 'Other'];
  savingResource = false;

  // Quiz form
  showQuizForm = false;
  quizName = '';
  quizDetails = '';
  quizDate = '';
  quizStartTime = '';
  quizEndTime = '';
  savingQuiz = false;

  // Assignment form
  showAssignmentForm = false;
  assignmentName = '';
  assignmentDate = '';
  savingAssignment = false;

  // Delete confirmations
  deleteResourceId: number | null = null;
  deleteQuizId: number | null = null;
  deleteAssignmentId: number | null = null;

  // Admin: assign tutor
  selectedTutorId: number | null = null;
  assigningTutor = false;

  private apiUrl = environment.apiUrl;

  constructor(
    private http: HttpClient,
    private authService: AuthService,
    private route: ActivatedRoute,
    private router: Router
  ) {}

  ngOnInit() {
    this.role = this.authService.getCurrentUserRole();
    this.userId = this.authService.getCurrentUserId() ?? 0;
    this.moduleCode = this.route.snapshot.paramMap.get('code') ?? '';

    if (!this.moduleCode) {
      this.router.navigate(['/dashboard/courses']);
      return;
    }

    this.loadModule();
    this.loadResources();
    this.loadQuizzes();
    this.loadAssignments();

    if (this.role === 'Tutor') {
      this.checkTutorAssignment();
    }
    if (this.role === 'Admin') {
      this.isAssigned = true;
      this.loadAssignedTutors();
      this.loadAllTutors();
    }
  }

  loadModule() {
    this.http.get<Module[]>(`${this.apiUrl}/Modules`).subscribe({
      next: (modules) => {
        this.module = modules.find(m => m.module_Code === this.moduleCode) ?? null;
        this.loading = false;
      },
      error: () => { this.errorMessage = 'Failed to load module.'; this.loading = false; }
    });
  }

  loadResources() {
    this.http.get<ModuleResource[]>(`${this.apiUrl}/ModuleResources/module/${this.moduleCode}`).subscribe({
      next: (data) => { this.resources = data; },
      error: () => {}
    });
  }

  loadQuizzes() {
    this.http.get<ModuleQuiz[]>(`${this.apiUrl}/Quizzes/module/${this.moduleCode}`).subscribe({
      next: (data) => { this.quizzes = data; },
      error: () => {}
    });
  }

  loadAssignments() {
    this.http.get<ModuleAssignment[]>(`${this.apiUrl}/Assignments/module/${this.moduleCode}`).subscribe({
      next: (data) => { this.assignments = data; },
      error: () => {}
    });
  }

  checkTutorAssignment() {
    this.http.get<{ isAssigned: boolean }>(`${this.apiUrl}/TutorModule/check/${this.userId}/${this.moduleCode}`).subscribe({
      next: (res) => { this.isAssigned = res.isAssigned; },
      error: () => { this.isAssigned = false; }
    });
  }

  loadAssignedTutors() {
    this.http.get<TutorModuleAssignment[]>(`${this.apiUrl}/TutorModule/module/${this.moduleCode}`).subscribe({
      next: (data) => { this.assignedTutors = data; },
      error: () => {}
    });
  }

  loadAllTutors() {
    this.http.get<UserProfile[]>(`${this.apiUrl}/Users`).subscribe({
      next: (users) => { this.allTutors = users.filter(u => u.roleName === 'Tutor' || u.user_Role_ID === 2); },
      error: () => {}
    });
  }

  goBack() {
    this.router.navigate(['/dashboard/courses']);
  }

  clearMessages() { this.errorMessage = ''; this.successMessage = ''; }

  // ─── Resources ──────────────────────────────────────────────────────────────

  openResourceForm() {
    this.resourceName = '';
    this.resourceType = '';
    this.showResourceForm = true;
    this.clearMessages();
  }

  saveResource() {
    if (!this.resourceName || !this.resourceType) { this.errorMessage = 'Please fill in all fields.'; return; }
    this.savingResource = true;
    this.http.post(`${this.apiUrl}/ModuleResources`, {
      module_Resource_Name: this.resourceName,
      module_Resource_Type_ID: this.resourceType,
      module_Code: this.moduleCode
    }).subscribe({
      next: () => {
        this.savingResource = false;
        this.successMessage = 'Resource added!';
        this.showResourceForm = false;
        this.loadResources();
      },
      error: () => { this.savingResource = false; this.errorMessage = 'Failed to add resource.'; }
    });
  }

  confirmDeleteResource(id: number) { this.deleteResourceId = id; this.clearMessages(); }

  deleteResource() {
    if (!this.deleteResourceId) return;
    this.http.delete(`${this.apiUrl}/ModuleResources/${this.deleteResourceId}`).subscribe({
      next: () => {
        this.successMessage = 'Resource deleted.';
        this.deleteResourceId = null;
        this.loadResources();
      },
      error: () => { this.errorMessage = 'Failed to delete resource.'; this.deleteResourceId = null; }
    });
  }

  // ─── Quizzes ────────────────────────────────────────────────────────────────

  openQuizForm() {
    this.quizName = '';
    this.quizDetails = '';
    this.quizDate = '';
    this.quizStartTime = '';
    this.quizEndTime = '';
    this.showQuizForm = true;
    this.clearMessages();
  }

  saveQuiz() {
    if (!this.quizName || !this.quizDate) { this.errorMessage = 'Quiz name and date are required.'; return; }
    this.savingQuiz = true;
    this.http.post(`${this.apiUrl}/Quizzes`, {
      quiz_Name: this.quizName,
      quiz_Details: this.quizDetails,
      quiz_Date: this.quizDate,
      start_Time: this.quizStartTime || '00:00:00',
      end_Time: this.quizEndTime || '00:00:00',
      module_Code: this.moduleCode
    }).subscribe({
      next: () => {
        this.savingQuiz = false;
        this.successMessage = 'Quiz added!';
        this.showQuizForm = false;
        this.loadQuizzes();
      },
      error: () => { this.savingQuiz = false; this.errorMessage = 'Failed to add quiz.'; }
    });
  }

  confirmDeleteQuiz(id: number) { this.deleteQuizId = id; this.clearMessages(); }

  deleteQuiz() {
    if (!this.deleteQuizId) return;
    this.http.delete(`${this.apiUrl}/Quizzes/${this.deleteQuizId}`).subscribe({
      next: () => {
        this.successMessage = 'Quiz deleted.';
        this.deleteQuizId = null;
        this.loadQuizzes();
      },
      error: () => { this.errorMessage = 'Failed to delete quiz.'; this.deleteQuizId = null; }
    });
  }

  // ─── Assignments ────────────────────────────────────────────────────────────

  openAssignmentForm() {
    this.assignmentName = '';
    this.assignmentDate = '';
    this.showAssignmentForm = true;
    this.clearMessages();
  }

  saveAssignment() {
    if (!this.assignmentName || !this.assignmentDate) { this.errorMessage = 'Assignment name and due date are required.'; return; }
    this.savingAssignment = true;
    this.http.post(`${this.apiUrl}/Assignments`, {
      assignment_Name: this.assignmentName,
      assignment_Date: this.assignmentDate,
      module_Code: this.moduleCode
    }).subscribe({
      next: () => {
        this.savingAssignment = false;
        this.successMessage = 'Assignment added!';
        this.showAssignmentForm = false;
        this.loadAssignments();
      },
      error: () => { this.savingAssignment = false; this.errorMessage = 'Failed to add assignment.'; }
    });
  }

  confirmDeleteAssignment(id: number) { this.deleteAssignmentId = id; this.clearMessages(); }

  deleteAssignment() {
    if (!this.deleteAssignmentId) return;
    this.http.delete(`${this.apiUrl}/Assignments/${this.deleteAssignmentId}`).subscribe({
      next: () => {
        this.successMessage = 'Assignment deleted.';
        this.deleteAssignmentId = null;
        this.loadAssignments();
      },
      error: () => { this.errorMessage = 'Failed to delete assignment.'; this.deleteAssignmentId = null; }
    });
  }

  // ─── Admin: Tutor Assignment ─────────────────────────────────────────────────

  getUnassignedTutors(): UserProfile[] {
    const assignedIds = new Set(this.assignedTutors.map(t => t.tutor_ID));
    return this.allTutors.filter(t => !assignedIds.has(t.user_ID));
  }

  assignTutor() {
    if (!this.selectedTutorId) return;
    this.assigningTutor = true;
    this.http.post(`${this.apiUrl}/TutorModule/assign`, {
      tutor_ID: this.selectedTutorId,
      module_Code: this.moduleCode
    }).subscribe({
      next: () => {
        this.assigningTutor = false;
        this.successMessage = 'Tutor assigned!';
        this.selectedTutorId = null;
        this.loadAssignedTutors();
      },
      error: (err) => {
        this.assigningTutor = false;
        this.errorMessage = typeof err.error === 'string' ? err.error : 'Failed to assign tutor.';
      }
    });
  }

  unassignTutor(tutorId: number) {
    this.http.delete(`${this.apiUrl}/TutorModule/unassign/${tutorId}/${this.moduleCode}`).subscribe({
      next: () => {
        this.successMessage = 'Tutor removed from module.';
        this.loadAssignedTutors();
      },
      error: () => { this.errorMessage = 'Failed to remove tutor.'; }
    });
  }

  formatDate(d: string): string {
    if (!d) return '';
    return new Date(d).toLocaleDateString('en-ZA', { day: '2-digit', month: 'short', year: 'numeric' });
  }
}
