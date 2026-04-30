# ITERATION 2 - CRITICAL ACTION ITEMS (Week 1 Sprint)

## 🔴 **DO NOT DEMO WITHOUT THESE**

### TASK 1: Create Student_Module Enrollment System
**Priority:** P0 - BLOCKS ALL STUDENT FEATURES  
**Estimated Effort:** 4 hours  
**Files to Create/Modify:**
1. Create `Models/Student_Module.cs`
2. Add to `Data/AppDbContext.cs`
3. Create `Controllers/EnrollmentController.cs`
4. Create DTOs: `EnrollmentCreateDto`, `EnrollmentViewDto`
5. Create migration: `_AddStudentModuleTable.cs`

**What to Implement:**
```
POST /api/modules/{code}/enroll
- Student can enroll in module
- Validates student exists
- Validates module exists  
- Creates Student_Module record
- Send notification to admin

DELETE /api/modules/{code}/unenroll
- Student can unenroll from module
- Soft delete or mark inactive
- Return reason form

GET /api/students/{id}/modules
- Return only enrolled modules for student
- Show module details, tutor list
```

---

### TASK 2: Add Quiz Submission Endpoint
**Priority:** P0 - CRITICAL FOR STUDENT ASSESSMENT  
**Estimated Effort:** 3 hours  
**Files to Modify:**
1. `Controllers/QuizzesController.cs`
2. `DTOs/CoreSystemDtos.cs` (add QuizSubmitDto, QuizAnswerDto)

**What to Implement:**
```
POST /api/quizzes/{id}/submit
- Accept quiz answers from student
- Auto-grade based on answer key
- Store score in Student_Quiz
- Return grade immediately

Required DTO:
{
  quizId: int,
  studentId: int,
  answers: [
    { questionId: int, selectedAnswer: string },
    ...
  ]
}
```

---

### TASK 3: Add Assignment Upload Capability
**Priority:** P0 - CRITICAL FOR STUDENT SUBMISSION  
**Estimated Effort:** 5 hours  
**Files to Modify:**
1. `Models/Assignment_Submission.cs` (add file fields)
2. `Controllers/AssignmentsController.cs` (add upload endpoint)
3. `DTOs/CoreSystemDtos.cs` (add AssignmentSubmitDto)
4. Create migration for file fields
5. Create `Services/FileStorageService.cs`

**What to Implement:**
```
POST /api/assignments/{id}/submit
Content-Type: multipart/form-data
- Accept file upload (PDF, DOC, etc)
- Validate file size (<50MB typical)
- Store file to /uploads/assignments/
- Create Assignment_Submission record
- Store file_path, file_name, submission_date
- Return success confirmation

PUT /api/assignments/{assignmentId}/submissions/{submissionId}/grade
- Tutor can grade submission
- Store grade and feedback
```

---

### TASK 4: Add View Grades Endpoint
**Priority:** P1 - HIGH (NEEDED FOR FEEDBACK)  
**Estimated Effort:** 2 hours  
**Files to Modify:**
1. Create `Controllers/GradesController.cs`
2. `DTOs/CoreSystemDtos.cs` (add GradeViewDto)

**What to Implement:**
```
GET /api/students/{id}/grades
- Return all grades for student
- Include quiz scores + assignment grades
- Show percentage, feedback
- Order by date

Response:
[
  {
    type: "Quiz" | "Assignment",
    name: string,
    score: decimal,
    outOf: decimal,
    percentage: decimal,
    feedback: string,
    date: datetime
  }
]
```

---

### TASK 5: Fix AppDbContext Missing DbSet
**Priority:** P0 - AFFECTS QUERIES  
**Estimated Effort:** 30 minutes  
**Files to Modify:**
1. `Data/AppDbContext.cs`

**What to Add:**
```csharp
// Add missing DbSet
public DbSet<Recorded_Session> Recorded_Sessions { get; set; }
```

---

### TASK 6: Add Username to User Model
**Priority:** P1 - SECURITY  
**Estimated Effort:** 1 hour  
**Files to Modify:**
1. `Models/User.cs` (add Username field)
2. `Controllers/AuthController.cs` (update login logic)
3. Create migration: `_AddUsernameToUser.cs`

**What to Add:**
```csharp
public string? Username { get; set; }  // Unique, optional
// Allow login by email OR username
```

---

## 🟡 **WEEK 2 TASKS (High Priority)**

### TASK 7: Create Recorded Sessions Controller
**Files:** Create `Controllers/RecordedSessionsController.cs`

### TASK 8: Complete Review CRUD
**Files:** Modify `Controllers/ReviewsController.cs` (add PUT/DELETE)

### TASK 9: Create Session Model
**Files:** Create `Models/Session.cs`, add migration

### TASK 10: Create Tutor_Module Assignment System
**Files:** Create model, controller, add admin endpoints

---

## 🟢 **WEEK 3 TASKS (Medium Priority)**

### TASK 11-20: Complete remaining CRUD operations and bug fixes
See full audit report for details

---

## QUICK WIN FIXES (Do Today)

1. Add `.ToListAsync()` in UsersController line 106
2. Add [Authorize(Roles = "Admin")] to AdminContentController.ApproveTestimonial
3. Fix FAQ/Help to [AllowAnonymous] for public viewing
4. Add role filtering to GetAllUsers() endpoint

---

## TESTING REQUIREMENTS AFTER EACH TASK

- [ ] Unit tests for each new endpoint
- [ ] Postman/Thunder Client test for happy path
- [ ] Test error cases (validation, 404, 401, 403)
- [ ] Frontend component mock data test
- [ ] Database migration test (rollback/forward)

---

## DEPLOYMENT CHECKLIST

Before any demo or go-live:
- [ ] All P0 tasks completed
- [ ] All migrations applied to test database
- [ ] Unit tests passing
- [ ] Integration tests passing  
- [ ] Frontend components updated to use new endpoints
- [ ] Error messages tested
- [ ] Authorization verified for all endpoints
- [ ] File upload limits configured
- [ ] Database backups created
