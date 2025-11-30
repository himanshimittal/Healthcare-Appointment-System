# Healthcare Appointment System (MVP)

This solution is a minimal healthcare appointment system implementing core features for an MVP:

- User Registration & JWT-based login
- Doctor listing & availability
- Book / Cancel / Reschedule appointments
- View upcoming & past appointments
- Admin: create doctors, timings, departments
- Email/SMS notifications via Hangfire background jobs
- Swagger documentation and Serilog logging
- Dockerfile for containerized deployment (simple multi-stage build)

Quick run (development):

1. Configure appsettings.json with your DB connection strings and JWT keys.
2. Run the app:

```bash
# from workspace root
cd src/HealthcareSystem.API
dotnet run
```

3. Open Swagger UI: http://localhost:5000/swagger/index.html

Docker:

```bash
docker build -t healthcare-mvp .
docker run -p 80:80 healthcare-mvp
```

Notes:
- The project includes simplified implementations for Email/SMS services, authentication, and background jobs for MVP.
- For demo purposes, seed data includes an Admin user (admin@healthcare.com / admin123). Replace this with real secure credentials in production.
- This repository is a work in progress and is intended to demonstrate MVP-level features for a 3-week timeline.
