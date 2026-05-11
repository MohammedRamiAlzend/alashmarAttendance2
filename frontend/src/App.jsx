import { useMemo, useState } from 'react';
import { apiRequest } from './apiClient';
import { LoginPage } from './pages/LoginPage';
import { ScanPage } from './pages/ScanPage';
import { AdminDashboard } from './pages/AdminDashboard';
import './App.css';

const ROLE_CLAIM_KEYS = [
  'role',
  'roles',
  'http://schemas.microsoft.com/ws/2008/06/identity/claims/role',
];

function parseJwt(token) {
  if (!token) return null;
  try {
    const base64 = token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/');
    const json = decodeURIComponent(
      atob(base64)
        .split('')
        .map((c) => `%${`00${c.charCodeAt(0).toString(16)}`.slice(-2)}`)
        .join(''),
    );
    return JSON.parse(json);
  } catch {
    return null;
  }
}

function extractClaim(claims, keys) {
  if (!claims) return null;
  for (const key of keys) {
    const v = claims[key];
    if (Array.isArray(v) && v.length) return v[0];
    if (typeof v === 'string' && v) return v;
  }
  return null;
}

export default function App() {
  const [token, setToken] = useState('');
  const [refreshToken, setRefreshToken] = useState('');
  const [authError, setAuthError] = useState('');
  const [loading, setLoading] = useState(false);

  const claims = useMemo(() => parseJwt(token), [token]);
  const role = useMemo(() => extractClaim(claims, ROLE_CLAIM_KEYS), [claims]);
  const userName = useMemo(
    () =>
      extractClaim(claims, [
        'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name',
        'unique_name',
        'name',
      ]) ??
      extractClaim(claims, ['email', 'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress']) ??
      'User',
    [claims],
  );
  const userId = useMemo(
    () =>
      extractClaim(claims, [
        'sub',
        'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier',
      ]),
    [claims],
  );

  const auth = (headers) => ({ token, ...headers });

  /* ── auth handlers ── */
  const handleLogin = async (form) => {
    setAuthError('');
    setLoading(true);
    try {
      const res = await apiRequest('/api/v1/auth/login', { method: 'POST', body: form });
      setToken(res.data.accessToken);
      setRefreshToken(res.data.refreshToken);
    } catch (e) {
      setAuthError(e.message);
    } finally {
      setLoading(false);
    }
  };

  const handleRegister = async (form) => {
    setAuthError('');
    setLoading(true);
    try {
      const res = await apiRequest('/api/v1/auth/register', { method: 'POST', body: form });
      setToken(res.data.accessToken);
      setRefreshToken(res.data.refreshToken);
    } catch (e) {
      setAuthError(e.message);
    } finally {
      setLoading(false);
    }
  };

  const handleLogout = async () => {
    try {
      if (token) await apiRequest('/api/v1/auth/logout', { method: 'POST', token });
    } catch {
      // ignore
    }
    setToken('');
    setRefreshToken('');
    setAuthError('');
  };

  const handleScan = async (qrToken) => {
    const res = await apiRequest('/api/v1/attendance/scan', {
      method: 'POST',
      body: { qrToken },
      token,
    });
    return `${res.message} at ${res.data.attendedAt}`;
  };

  /* ── admin api object ── */
  const adminApi = {
    // courses
    loadCourses: async () => {
      const res = await apiRequest('/api/v1/courses?pageNumber=1&pageSize=100', auth());
      return res.data.items;
    },
    createCourse: async (form) => {
      await apiRequest('/api/v1/courses', { method: 'POST', body: form, ...auth() });
    },
    updateCourse: async (id, form) => {
      await apiRequest(`/api/v1/courses/${id}`, { method: 'PUT', body: form, ...auth() });
    },
    deleteCourse: async (id) => {
      await apiRequest(`/api/v1/courses/${id}`, { method: 'DELETE', ...auth() });
    },

    // sessions
    loadSessions: async (courseId) => {
      const q = courseId ? `?courseId=${courseId}&pageNumber=1&pageSize=100` : '?pageNumber=1&pageSize=100';
      const res = await apiRequest(`/api/v1/sessions${q}`, auth());
      return res.data.items;
    },
    createSession: async (form) => {
      await apiRequest('/api/v1/sessions', { method: 'POST', body: form, ...auth() });
    },
    updateSession: async (id, form) => {
      await apiRequest(`/api/v1/sessions/${id}`, { method: 'PUT', body: form, ...auth() });
    },
    deleteSession: async (id) => {
      await apiRequest(`/api/v1/sessions/${id}`, { method: 'DELETE', ...auth() });
    },
    getSessionQr: async (id) => {
      const res = await apiRequest(`/api/v1/sessions/${id}/qr`, auth());
      return res.data;
    },
    regenerateQr: async (id) => {
      await apiRequest(`/api/v1/sessions/${id}/regenerate-qr?qrExpiryMinutes=30`, { method: 'POST', ...auth() });
    },

    // attendance
    getAttendanceBySession: async (sessionId) => {
      const res = await apiRequest(`/api/v1/attendance/session/${sessionId}`, auth());
      return res.data;
    },
    getAttendanceByStudent: async (studentId) => {
      const res = await apiRequest(`/api/v1/attendance/student/${studentId}`, auth());
      return res.data;
    },

    // students
    loadStudents: async () => {
      const res = await apiRequest('/api/v1/students?pageNumber=1&pageSize=100', auth());
      return res.data.items;
    },
    createStudent: async (form) => {
      await apiRequest('/api/v1/students', { method: 'POST', body: form, ...auth() });
    },
    updateStudent: async (id, form) => {
      await apiRequest(`/api/v1/students/${id}`, { method: 'PUT', body: form, ...auth() });
    },
    deleteStudent: async (id) => {
      await apiRequest(`/api/v1/students/${id}`, { method: 'DELETE', ...auth() });
    },
  };

  /* ── student api object ── */
  const studentApi = {
    getAttendanceByStudent: async (studentId) => {
      const res = await apiRequest(`/api/v1/attendance/student/${studentId}`, auth());
      return res.data;
    },
  };

  /* ── routing ── */
  if (!token) {
    return (
      <LoginPage
        onLogin={handleLogin}
        onRegister={handleRegister}
        error={authError}
        loading={loading}
      />
    );
  }

  if (role === 'Student') {
    return (
      <ScanPage
        userName={userName}
        userId={userId}
        onScan={handleScan}
        onLogout={handleLogout}
        apiHandlers={studentApi}
      />
    );
  }

  if (role === 'Admin') {
    return (
      <AdminDashboard
        userName={userName}
        onLogout={handleLogout}
        api={adminApi}
      />
    );
  }

  // Fallback: unknown role – show logout option
  return (
    <div className="auth-page">
      <div className="auth-card">
        <p>Logged in, but role &quot;{role}&quot; is not recognised.</p>
        <button type="button" className="btn btn-primary btn-full" onClick={handleLogout}>Logout</button>
      </div>
    </div>
  );
}
