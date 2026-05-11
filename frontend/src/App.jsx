import { useMemo, useState } from 'react';
import { API_BASE_URL, apiRequest } from './apiClient';
import './App.css';

const initialSessionForm = {
  title: '',
  courseId: '',
  startTime: '',
  endTime: '',
  qrExpiryMinutes: 30,
};

const roleClaimKeys = [
  'role',
  'roles',
  'http://schemas.microsoft.com/ws/2008/06/identity/claims/role',
];

function parseJwt(token) {
  if (!token) {
    return null;
  }

  try {
    const payload = token.split('.')[1];
    if (!payload) {
      return null;
    }

    const base64 = payload.replace(/-/g, '+').replace(/_/g, '/');
    const json = decodeURIComponent(
      atob(base64)
        .split('')
        .map((char) => `%${`00${char.charCodeAt(0).toString(16)}`.slice(-2)}`)
        .join(''),
    );

    return JSON.parse(json);
  } catch {
    return null;
  }
}

function extractRole(claims) {
  if (!claims) {
    return null;
  }

  for (const key of roleClaimKeys) {
    const value = claims[key];
    if (Array.isArray(value) && value.length > 0) {
      return value[0];
    }

    if (typeof value === 'string' && value.length > 0) {
      return value;
    }
  }

  return null;
}

function App() {
  const [message, setMessage] = useState('Ready');
  const [token, setToken] = useState('');
  const [refreshToken, setRefreshToken] = useState('');

  const [loginForm, setLoginForm] = useState({ email: 'admin@attendance.local', password: 'Admin@123' });
  const [registerForm, setRegisterForm] = useState({ userName: '', email: '', password: '', role: 'Student' });

  const [courses, setCourses] = useState([]);
  const [courseForm, setCourseForm] = useState({ title: '', description: '' });
  const [courseId, setCourseId] = useState('');

  const [sessions, setSessions] = useState([]);
  const [sessionForm, setSessionForm] = useState(initialSessionForm);
  const [sessionId, setSessionId] = useState('');

  const [attendanceQrToken, setAttendanceQrToken] = useState('');
  const [attendanceSessionId, setAttendanceSessionId] = useState('');
  const [attendanceStudentId, setAttendanceStudentId] = useState('');

  const [students, setStudents] = useState([]);
  const [studentForm, setStudentForm] = useState({ userName: '', email: '', password: '' });

  const authHeaders = useMemo(() => ({ token }), [token]);
  const claims = useMemo(() => parseJwt(token), [token]);
  const role = useMemo(() => extractRole(claims), [claims]);
  const activePage = !token ? 'login' : role === 'Admin' ? 'admin' : role === 'Student' ? 'scan' : 'login';

  const run = async (action) => {
    try {
      setMessage('Loading...');
      await action();
    } catch (error) {
      setMessage(error.message);
    }
  };

  const requireRole = (requiredRole, action) =>
    run(async () => {
      if (role !== requiredRole) {
        throw new Error(`${requiredRole} access only.`);
      }

      await action();
    });

  const login = () =>
    run(async () => {
      const response = await apiRequest('/api/v1/auth/login', { method: 'POST', body: loginForm });
      setToken(response.data.accessToken);
      setRefreshToken(response.data.refreshToken);
      setMessage(response.message);
    });

  const register = () =>
    run(async () => {
      const response = await apiRequest('/api/v1/auth/register', { method: 'POST', body: registerForm });
      setToken(response.data.accessToken);
      setRefreshToken(response.data.refreshToken);
      setMessage(response.message);
    });

  const refresh = () =>
    run(async () => {
      const response = await apiRequest('/api/v1/auth/refresh-token', {
        method: 'POST',
        body: { refreshToken },
      });
      setToken(response.data.accessToken);
      setRefreshToken(response.data.refreshToken);
      setMessage(response.message);
    });

  const logout = () =>
    run(async () => {
      if (token) {
        await apiRequest('/api/v1/auth/logout', { method: 'POST', ...authHeaders });
      }

      setToken('');
      setRefreshToken('');
      setCourses([]);
      setSessions([]);
      setStudents([]);
      setMessage('Logout successful');
    });

  const loadCourses = () =>
    requireRole('Admin', async () => {
      const response = await apiRequest('/api/v1/courses?pageNumber=1&pageSize=50', authHeaders);
      setCourses(response.data.items ?? []);
      setMessage('Courses loaded');
    });

  const createCourse = () =>
    requireRole('Admin', async () => {
      const response = await apiRequest('/api/v1/courses', { method: 'POST', body: courseForm, ...authHeaders });
      setCourseForm({ title: '', description: '' });
      setMessage(response.message);
      await loadCourses();
    });

  const loadSessions = () =>
    run(async () => {
      if (!token) {
        throw new Error('Login first.');
      }

      const query = courseId ? `?courseId=${courseId}&pageNumber=1&pageSize=50` : '?pageNumber=1&pageSize=50';
      const response = await apiRequest(`/api/v1/sessions${query}`, authHeaders);
      setSessions(response.data.items ?? []);
      setMessage('Sessions loaded');
    });

  const createSession = () =>
    requireRole('Admin', async () => {
      const payload = {
        ...sessionForm,
        startTime: new Date(sessionForm.startTime).toISOString(),
        endTime: new Date(sessionForm.endTime).toISOString(),
      };
      const response = await apiRequest('/api/v1/sessions', { method: 'POST', body: payload, ...authHeaders });
      setSessionForm(initialSessionForm);
      setMessage(response.message);
      await loadSessions();
    });

  const getSessionQr = () =>
    requireRole('Admin', async () => {
      const response = await apiRequest(`/api/v1/sessions/${sessionId}/qr`, authHeaders);
      setMessage(`QR token: ${response.data.qrToken}`);
    });

  const regenerateQr = () =>
    requireRole('Admin', async () => {
      const response = await apiRequest(`/api/v1/sessions/${sessionId}/regenerate-qr?qrExpiryMinutes=30`, {
        method: 'POST',
        ...authHeaders,
      });
      setMessage(response.message);
    });

  const scanAttendance = () =>
    requireRole('Student', async () => {
      const response = await apiRequest('/api/v1/attendance/scan', {
        method: 'POST',
        body: { qrToken: attendanceQrToken },
        ...authHeaders,
      });
      setMessage(`${response.message} at ${response.data.attendedAt}`);
    });

  const getAttendanceBySession = () =>
    requireRole('Admin', async () => {
      const response = await apiRequest(`/api/v1/attendance/session/${attendanceSessionId}`, authHeaders);
      setMessage(`Attendance records for session: ${response.data.length}`);
    });

  const getAttendanceByStudent = () =>
    requireRole('Admin', async () => {
      const response = await apiRequest(`/api/v1/attendance/student/${attendanceStudentId}`, authHeaders);
      setMessage(`Attendance records for student: ${response.data.length}`);
    });

  const loadStudents = () =>
    requireRole('Admin', async () => {
      const response = await apiRequest('/api/v1/students?pageNumber=1&pageSize=50', authHeaders);
      setStudents(response.data.items ?? []);
      setMessage('Students loaded');
    });

  const createStudent = () =>
    requireRole('Admin', async () => {
      const response = await apiRequest('/api/v1/students', {
        method: 'POST',
        body: studentForm,
        ...authHeaders,
      });
      setStudentForm({ userName: '', email: '', password: '' });
      setMessage(response.message);
      await loadStudents();
    });

  return (
    <main className="container">
      <header className="header">
        <h1>Attendance System</h1>
        <p>API Base URL: {API_BASE_URL}</p>
        <p className="status">{token ? `Logged in as ${role ?? 'Unknown'}` : 'Logged out'}</p>
        <p className="message">{message}</p>
      </header>

      {!token && (
        <section>
          <h2>Login</h2>
          <div className="grid">
            <input placeholder="Email" value={loginForm.email} onChange={(e) => setLoginForm({ ...loginForm, email: e.target.value })} />
            <input placeholder="Password" type="password" value={loginForm.password} onChange={(e) => setLoginForm({ ...loginForm, password: e.target.value })} />
            <button onClick={login}>Login</button>
          </div>

          <h3>Register</h3>
          <div className="grid">
            <input placeholder="User Name" value={registerForm.userName} onChange={(e) => setRegisterForm({ ...registerForm, userName: e.target.value })} />
            <input placeholder="Email" value={registerForm.email} onChange={(e) => setRegisterForm({ ...registerForm, email: e.target.value })} />
            <input placeholder="Password" type="password" value={registerForm.password} onChange={(e) => setRegisterForm({ ...registerForm, password: e.target.value })} />
            <select value={registerForm.role} onChange={(e) => setRegisterForm({ ...registerForm, role: e.target.value })}>
              <option value="Student">Student</option>
              <option value="Admin">Admin</option>
            </select>
            <button onClick={register}>Register</button>
          </div>
        </section>
      )}

      {token && (
        <>
          <section>
            <div className="toolbar">
              <button onClick={refresh}>Refresh Token</button>
              <button onClick={logout}>Logout</button>
            </div>
          </section>

          {activePage === 'scan' && role === 'Student' && (
            <section>
              <h2>Scan Attendance</h2>
              <div className="grid">
                <input placeholder="QR Token" value={attendanceQrToken} onChange={(e) => setAttendanceQrToken(e.target.value)} />
                <button onClick={scanAttendance}>Scan</button>
              </div>
            </section>
          )}

          {activePage === 'admin' && role === 'Admin' && (
            <>
              <section>
                <h2>Courses</h2>
                <div className="grid">
                  <input placeholder="Title" value={courseForm.title} onChange={(e) => setCourseForm({ ...courseForm, title: e.target.value })} />
                  <input placeholder="Description" value={courseForm.description} onChange={(e) => setCourseForm({ ...courseForm, description: e.target.value })} />
                  <button onClick={createCourse}>Create Course</button>
                  <button onClick={loadCourses}>Load Courses</button>
                </div>
                <ul>{courses.map((course) => <li key={course.id}>{course.title} ({course.id})</li>)}</ul>
              </section>

              <section>
                <h2>Sessions</h2>
                <div className="grid">
                  <input placeholder="Course Id (for filter)" value={courseId} onChange={(e) => setCourseId(e.target.value)} />
                  <button onClick={loadSessions}>Load Sessions</button>
                </div>
                <div className="grid">
                  <input placeholder="Title" value={sessionForm.title} onChange={(e) => setSessionForm({ ...sessionForm, title: e.target.value })} />
                  <input placeholder="Course Id" value={sessionForm.courseId} onChange={(e) => setSessionForm({ ...sessionForm, courseId: e.target.value })} />
                  <input type="datetime-local" value={sessionForm.startTime} onChange={(e) => setSessionForm({ ...sessionForm, startTime: e.target.value })} />
                  <input type="datetime-local" value={sessionForm.endTime} onChange={(e) => setSessionForm({ ...sessionForm, endTime: e.target.value })} />
                  <button onClick={createSession}>Create Session</button>
                </div>
                <div className="grid">
                  <input placeholder="Session Id" value={sessionId} onChange={(e) => setSessionId(e.target.value)} />
                  <button onClick={getSessionQr}>Get QR</button>
                  <button onClick={regenerateQr}>Regenerate QR</button>
                </div>
                <ul>{sessions.map((session) => <li key={session.id}>{session.title} ({session.id})</li>)}</ul>
              </section>

              <section>
                <h2>Attendance Reports</h2>
                <div className="grid">
                  <input placeholder="Session Id" value={attendanceSessionId} onChange={(e) => setAttendanceSessionId(e.target.value)} />
                  <button onClick={getAttendanceBySession}>Get By Session</button>
                  <input placeholder="Student Id" value={attendanceStudentId} onChange={(e) => setAttendanceStudentId(e.target.value)} />
                  <button onClick={getAttendanceByStudent}>Get By Student</button>
                </div>
              </section>

              <section>
                <h2>Students</h2>
                <div className="grid">
                  <input placeholder="User Name" value={studentForm.userName} onChange={(e) => setStudentForm({ ...studentForm, userName: e.target.value })} />
                  <input placeholder="Email" value={studentForm.email} onChange={(e) => setStudentForm({ ...studentForm, email: e.target.value })} />
                  <input placeholder="Password" type="password" value={studentForm.password} onChange={(e) => setStudentForm({ ...studentForm, password: e.target.value })} />
                  <button onClick={createStudent}>Create Student</button>
                  <button onClick={loadStudents}>Load Students</button>
                </div>
                <ul>{students.map((student) => <li key={student.id}>{student.userName} - {student.email}</li>)}</ul>
              </section>
            </>
          )}
        </>
      )}
    </main>
  );
}

export default App;
