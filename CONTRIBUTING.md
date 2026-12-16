# Contributing

## Mandatory Study Journal Requirements

The Study Journal project must preserve the following functional and architectural requirements:

- Support multiple grades for the same student and course. Each grade must have a type, value, date, and optional comment.
- Provide separate pages for Students, Courses, Grade Journal, Grade Entry, and Statement.
- Keep grade creation and editing on the Grade Entry page; the Grade Journal is for viewing, filtering, and deleting grades.
- Courses use a human-readable title and must not require course codes or catalog identifiers.
- Use `EditForm` and DataAnnotations validation for forms. Validate grade values, required grade types, existing students and courses, and non-future dates.
- Require confirmation dialogs before deleting students, courses, or grades.
- Show toast notifications after successful saves, deletes, and errors.
- Provide meaningful empty states for empty lists and filters that return no results.
- Provide a responsive student-by-course Statement matrix with scrolling or an adaptive layout for narrow screens.
- Keep domain models, services, reusable components, and pages separated. Pages should remain thin composition layers.
- Implement service operations asynchronously with `Task`-based APIs and call them with `await`.
- Wrap asynchronous operations in error handling and present understandable errors to users.
- Handle missing entities and referential-integrity conflicts gracefully without unhandled component failures.