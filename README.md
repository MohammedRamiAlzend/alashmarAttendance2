# Attendance System API (ASP.NET Core 10)

## تشغيل المشروع خطوة بخطوة
1. حدّث الإعدادات في `src/AttendanceSystem.Presentation/appsettings.json` (Connection String + JWT key).
2. نفّذ الهجرة:
   ```bash
   dotnet ef database update --project src/AttendanceSystem.Infrastructure --startup-project src/AttendanceSystem.Presentation
   ```
3. شغّل التطبيق:
   ```bash
   dotnet run --project src/AttendanceSystem.Presentation
   ```
4. افتح Swagger من الرابط الظاهر في console.

## Docker
```bash
docker compose up --build
```

## React Frontend (Views)
تم إضافة مشروع React داخل `frontend` لعرض واجهات مرتبطة مباشرة بالـ Controllers:
- Auth
- Courses
- Sessions
- Attendance
- Students

### تشغيل الواجهة
1. انسخ الإعدادات:
   ```bash
   cp frontend/.env.example frontend/.env
   ```
2. شغّل الواجهة:
   ```bash
   cd frontend
   npm install
   npm run dev
   ```
3. افتح المتصفح على:
   - `http://localhost:5173`

> تأكد أن الـ API يعمل على `http://localhost:5266` أو عدّل `VITE_API_BASE_URL` في `.env`.

## Seed Data
- Admin: `admin@attendance.local` / `Admin@123`
- Student: `student@attendance.local` / `Student@123`

## Endpoints
- Auth: `/api/v1/auth/*`
- Courses: `/api/v1/courses/*`
- Sessions: `/api/v1/sessions/*`
- Attendance: `/api/v1/attendance/*`
- Students: `/api/v1/students/*`
- Health: `/health`
