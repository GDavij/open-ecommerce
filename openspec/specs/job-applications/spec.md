# job-applications Specification

## Purpose
Specification of candidate recruitment and Applicant Tracking (ATS) (`Core.Modules.HumanResources`), including public application intake, resume upload to Azure Blob Storage, and HR status evaluation.

## Requirements

### Requirement: Submit Job Application with Resume
The system SHALL accept candidate job applications and resume files via `POST /api/v1/human-resources/job-applications`.

#### Scenario: Application submission
- **WHEN** a candidate submits name, email, phone, and a resume file stream
- **THEN** the resume is uploaded to Azure Blob Storage container `job-applications`
- **AND** a `JobApplication` record is created storing candidate info, initial status `Pending`, and the resume blob URL

### Requirement: Application Review and Status Tracking
The system SHALL support HR review of applications via `/api/v1/human-resources/job-applications`.

#### Scenario: Search and view applications
- **WHEN** HR staff call `GET /api/v1/human-resources/job-applications` with status filters
- **THEN** matching applications are returned in a paginated list
- **WHEN** `GET /api/v1/human-resources/job-applications/{id}` is called
- **THEN** single application details and the resume blob link are returned

#### Scenario: Update application status
- **WHEN** `PATCH /api/v1/human-resources/job-applications/{id}` is called with a new status (`Pending`, `UnderReview`, `Approved`, `Rejected`)
- **THEN** the application status is updated

## Known Gaps and Incomplete Work
- **Gap 1: Temporary File Cache:** `GetJobApplicationQueryHandler.cs` has `//TODO: Implement Managed Background Temporary File Cache Service` to avoid repeated remote blob reads.
- **Gap 2: File Security Sanitization:** No virus scan or binary validation is performed on uploaded candidate resumes.
