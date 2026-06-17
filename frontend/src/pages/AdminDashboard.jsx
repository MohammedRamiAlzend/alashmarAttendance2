import { useEffect, useState } from 'react';

const NAV_ITEMS = [
  { key: 'courses', label: 'Courses', icon: '📚' },
  { key: 'sessions', label: 'Sessions', icon: '🗓️' },
  { key: 'attendance', label: 'Attendance', icon: '✅' },
  { key: 'students', label: 'Students', icon: '👥' },
];

/* ─────────────────────────────────────────────── helpers */
function fmt(dt) {
  return dt ? new Date(dt).toLocaleString() : '—';
}

function shortId(id) {
  return id ? id.slice(0, 8) + '…' : '—';
}

/* ─────────────────────────────────────────────── QR Modal */
function QrModal({ qrData, onClose }) {
  if (!qrData) {
    return null;
  }

  return (
    <div className="modal-backdrop" onClick={onClose}>
      <div className="modal-card" onClick={(e) => e.stopPropagation()}>
        <div className="modal-header">
          <h3>Session QR Code</h3>
          <button type="button" className="btn-icon" onClick={onClose}>✕</button>
        </div>
        <div className="modal-body qr-body">
          {qrData.qrImageBase64 ? (
            <img
              src={`data:image/png;base64,${qrData.qrImageBase64}`}
              alt="QR Code"
              className="qr-image"
            />
          ) : (
            <p className="text-mono">{qrData.qrToken}</p>
          )}
          <p className="qr-token text-mono">{qrData.qrToken}</p>
          <p className="text-muted text-sm">Expires: {fmt(qrData.qrExpiresAt)}</p>
        </div>
      </div>
    </div>
  );
}

/* ─────────────────────────────────────────────── Notification */
function Toast({ notification, onClose }) {
  useEffect(() => {
    if (!notification) {
      return;
    }

    const t = setTimeout(onClose, 4000);
    return () => clearTimeout(t);
  }, [notification, onClose]);

  if (!notification) {
    return null;
  }

  return (
    <div className={`toast ${notification.type === 'error' ? 'toast-error' : 'toast-success'}`}>
      <span>{notification.message}</span>
      <button type="button" className="btn-icon-sm" onClick={onClose}>✕</button>
    </div>
  );
}

/* ─────────────────────────────────────────────── Courses Section */
function CoursesSection({ api }) {
  const [courses, setCourses] = useState([]);
  const [loading, setLoading] = useState(false);
  const [form, setForm] = useState({ title: '', description: '' });
  const [editId, setEditId] = useState(null);
  const [showForm, setShowForm] = useState(false);
  const [notification, setNotification] = useState(null);

  const notify = (message, type = 'success') => setNotification({ message, type });

  const load = async () => {
    setLoading(true);
    try {
      const res = await api.loadCourses();
      setCourses(res ?? []);
    } catch (e) {
      notify(e.message, 'error');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => { load(); }, []); // eslint-disable-line react-hooks/exhaustive-deps


  const openCreate = () => {
    setEditId(null);
    setForm({ title: '', description: '' });
    setShowForm(true);
  };

  const openEdit = (course) => {
    setEditId(course.id);
    setForm({ title: course.title, description: course.description });
    setShowForm(true);
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      if (editId) {
        await api.updateCourse(editId, form);
        notify('Course updated');
      } else {
        await api.createCourse(form);
        notify('Course created');
      }

      setShowForm(false);
      setEditId(null);
      setForm({ title: '', description: '' });
      await load();
    } catch (err) {
      notify(err.message, 'error');
    }
  };

  const handleDelete = async (id) => {
    if (!confirm('Delete this course?')) {
      return;
    }

    try {
      await api.deleteCourse(id);
      notify('Course deleted');
      await load();
    } catch (err) {
      notify(err.message, 'error');
    }
  };

  return (
    <div className="section-content">
      <Toast notification={notification} onClose={() => setNotification(null)} />

      <div className="section-header">
        <div>
          <h2>📚 Courses</h2>
          <p className="text-muted">Manage the course catalogue</p>
        </div>
        <button type="button" className="btn btn-primary" onClick={openCreate}>+ New Course</button>
      </div>

      {showForm && (
        <form onSubmit={handleSubmit} className="inline-form">
          <h4>{editId ? 'Edit Course' : 'New Course'}</h4>
          <div className="form-row">
            <div className="field">
              <label>Title</label>
              <input
                placeholder="Course title"
                value={form.title}
                onChange={(e) => setForm({ ...form, title: e.target.value })}
                required
              />
            </div>
            <div className="field">
              <label>Description</label>
              <input
                placeholder="Short description"
                value={form.description}
                onChange={(e) => setForm({ ...form, description: e.target.value })}
              />
            </div>
          </div>
          <div className="form-actions">
            <button type="submit" className="btn btn-primary">{editId ? 'Save Changes' : 'Create Course'}</button>
            <button type="button" className="btn btn-ghost" onClick={() => setShowForm(false)}>Cancel</button>
          </div>
        </form>
      )}

      {loading && <p className="loading-text">Loading…</p>}

      {!loading && courses.length === 0 && (
        <p className="empty-state">No courses yet. Create the first one.</p>
      )}

      {courses.length > 0 && (
        <div className="table-wrap">
          <table className="data-table">
            <thead>
              <tr>
                <th>Title</th>
                <th>Description</th>
                <th>Created</th>
                <th>Actions</th>
              </tr>
            </thead>
            <tbody>
              {courses.map((c) => (
                <tr key={c.id}>
                  <td className="fw-medium">{c.title}</td>
                  <td className="text-muted">{c.description || '—'}</td>
                  <td className="text-sm">{fmt(c.createdAt)}</td>
                  <td>
                    <div className="action-btns">
                      <button type="button" className="btn btn-outline btn-sm" onClick={() => openEdit(c)}>Edit</button>
                      <button type="button" className="btn btn-danger btn-sm" onClick={() => handleDelete(c.id)}>Delete</button>
                    </div>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
}

/* ─────────────────────────────────────────────── Sessions Section */
function SessionsSection({ api }) {
  const [sessions, setSessions] = useState([]);
  const [courses, setCourses] = useState([]);
  const [loading, setLoading] = useState(false);
  const [form, setForm] = useState({ title: '', courseId: '', startTime: '', endTime: '', qrExpiryMinutes: 30 });
  const [editId, setEditId] = useState(null);
  const [showForm, setShowForm] = useState(false);
  const [qrData, setQrData] = useState(null);
  const [filterCourseId, setFilterCourseId] = useState('');
  const [notification, setNotification] = useState(null);

  const notify = (message, type = 'success') => setNotification({ message, type });


  const loadCourses = async () => {
    try {
      const res = await api.loadCourses();
      setCourses(res ?? []);
    } catch {
      // not critical
    }
  };

  const load = async (cid) => {
    setLoading(true);
    try {
      const res = await api.loadSessions(cid);
      setSessions(res ?? []);
    } catch (e) {
      notify(e.message, 'error');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadCourses();
    load();
  }, []); // eslint-disable-line react-hooks/exhaustive-deps


  const applyFilter = () => load(filterCourseId || undefined);

  const openCreate = () => {
    setEditId(null);
    setForm({ title: '', courseId: '', startTime: '', endTime: '', qrExpiryMinutes: 30 });
    setShowForm(true);
  };

  const openEdit = (session) => {
    setEditId(session.id);
    const toLocal = (dt) => new Date(dt).toISOString().slice(0, 16);
    setForm({
      title: session.title,
      courseId: session.courseId,
      startTime: toLocal(session.startTime),
      endTime: toLocal(session.endTime),
      qrExpiryMinutes: 30,
    });
    setShowForm(true);
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      const payload = {
        ...form,
        startTime: new Date(form.startTime).toISOString(),
        endTime: new Date(form.endTime).toISOString(),
      };
      if (editId) {
        await api.updateSession(editId, { title: payload.title, startTime: payload.startTime, endTime: payload.endTime, qrExpiryMinutes: payload.qrExpiryMinutes });
        notify('Session updated');
      } else {
        await api.createSession(payload);
        notify('Session created');
      }

      setShowForm(false);
      setEditId(null);
      await load(filterCourseId || undefined);
    } catch (err) {
      notify(err.message, 'error');
    }
  };

  const handleDelete = async (id) => {
    if (!confirm('Delete this session?')) {
      return;
    }

    try {
      await api.deleteSession(id);
      notify('Session deleted');
      await load(filterCourseId || undefined);
    } catch (err) {
      notify(err.message, 'error');
    }
  };

  const openQr = async (sessionId) => {
    try {
      const data = await api.getSessionQr(sessionId);
      setQrData(data);
    } catch (err) {
      notify(err.message, 'error');
    }
  };

  const regenerateQr = async (sessionId) => {
    try {
      await api.regenerateQr(sessionId);
      notify('QR regenerated');
      await openQr(sessionId);
    } catch (err) {
      notify(err.message, 'error');
    }
  };

  const courseLabel = (id) => courses.find((c) => c.id === id)?.title ?? shortId(id);

  return (
    <div className="section-content">
      <Toast notification={notification} onClose={() => setNotification(null)} />
      <QrModal qrData={qrData} onClose={() => setQrData(null)} />

      <div className="section-header">
        <div>
          <h2>🗓️ Sessions</h2>
          <p className="text-muted">Manage class sessions and QR codes</p>
        </div>
        <button type="button" className="btn btn-primary" onClick={openCreate}>+ New Session</button>
      </div>

      <div className="filter-bar">
        <select
          value={filterCourseId}
          onChange={(e) => setFilterCourseId(e.target.value)}
        >
          <option value="">All Courses</option>
          {courses.map((c) => <option key={c.id} value={c.id}>{c.title}</option>)}
        </select>
        <button type="button" className="btn btn-outline btn-sm" onClick={applyFilter}>Filter</button>
      </div>

      {showForm && (
        <form onSubmit={handleSubmit} className="inline-form">
          <h4>{editId ? 'Edit Session' : 'New Session'}</h4>
          <div className="form-row">
            <div className="field">
              <label>Title</label>
              <input
                placeholder="Session title"
                value={form.title}
                onChange={(e) => setForm({ ...form, title: e.target.value })}
                required
              />
            </div>
            {!editId && (
              <div className="field">
                <label>Course</label>
                <select
                  value={form.courseId}
                  onChange={(e) => setForm({ ...form, courseId: e.target.value })}
                  required
                >
                  <option value="">Select course…</option>
                  {courses.map((c) => <option key={c.id} value={c.id}>{c.title}</option>)}
                </select>
              </div>
            )}
            <div className="field">
              <label>Start Time</label>
              <input
                type="datetime-local"
                value={form.startTime}
                onChange={(e) => setForm({ ...form, startTime: e.target.value })}
                required
              />
            </div>
            <div className="field">
              <label>End Time</label>
              <input
                type="datetime-local"
                value={form.endTime}
                onChange={(e) => setForm({ ...form, endTime: e.target.value })}
                required
              />
            </div>
            <div className="field">
              <label>QR Expiry (min)</label>
              <input
                type="number"
                min="1"
                value={form.qrExpiryMinutes}
                onChange={(e) => setForm({ ...form, qrExpiryMinutes: Number(e.target.value) })}
              />
            </div>
          </div>
          <div className="form-actions">
            <button type="submit" className="btn btn-primary">{editId ? 'Save Changes' : 'Create Session'}</button>
            <button type="button" className="btn btn-ghost" onClick={() => setShowForm(false)}>Cancel</button>
          </div>
        </form>
      )}

      {loading && <p className="loading-text">Loading…</p>}

      {!loading && sessions.length === 0 && (
        <p className="empty-state">No sessions found.</p>
      )}

      {sessions.length > 0 && (
        <div className="table-wrap">
          <table className="data-table">
            <thead>
              <tr>
                <th>Title</th>
                <th>Course</th>
                <th>Start</th>
                <th>End</th>
                <th>QR Expires</th>
                <th>Actions</th>
              </tr>
            </thead>
            <tbody>
              {sessions.map((s) => (
                <tr key={s.id}>
                  <td className="fw-medium">{s.title}</td>
                  <td>{courseLabel(s.courseId)}</td>
                  <td className="text-sm">{fmt(s.startTime)}</td>
                  <td className="text-sm">{fmt(s.endTime)}</td>
                  <td className="text-sm">{fmt(s.qrExpiresAt)}</td>
                  <td>
                    <div className="action-btns">
                      <button type="button" className="btn btn-outline btn-sm" onClick={() => openQr(s.id)}>QR</button>
                      <button type="button" className="btn btn-outline btn-sm" onClick={() => regenerateQr(s.id)}>↻ QR</button>
                      <button type="button" className="btn btn-outline btn-sm" onClick={() => openEdit(s)}>Edit</button>
                      <button type="button" className="btn btn-danger btn-sm" onClick={() => handleDelete(s.id)}>Delete</button>
                    </div>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
}

/* ─────────────────────────────────────────────── Attendance Section */
function AttendanceSection({ api }) {
  const [tab, setTab] = useState('session');
  const [sessions, setSessions] = useState([]);
  const [students, setStudents] = useState([]);
  const [records, setRecords] = useState([]);
  const [loading, setLoading] = useState(false);
  const [sessionId, setSessionId] = useState('');
  const [studentId, setStudentId] = useState('');
  const [notification, setNotification] = useState(null);

  const notify = (message, type = 'success') => setNotification({ message, type });


  const loadDropdowns = async () => {
    try {
      const [s, st] = await Promise.all([api.loadSessions(), api.loadStudents()]);
      setSessions(s ?? []);
      setStudents(st ?? []);
    } catch {
      // optional
    }
  };

  useEffect(() => {
    loadDropdowns();
  }, []); // eslint-disable-line react-hooks/exhaustive-deps

  const loadBySession = async () => {
    if (!sessionId) {
      return;
    }

    setLoading(true);
    try {
      const data = await api.getAttendanceBySession(sessionId);
      setRecords(data ?? []);
    } catch (e) {
      notify(e.message, 'error');
    } finally {
      setLoading(false);
    }
  };

  const loadByStudent = async () => {
    if (!studentId) {
      return;
    }

    setLoading(true);
    try {
      const data = await api.getAttendanceByStudent(studentId);
      setRecords(data ?? []);
    } catch (e) {
      notify(e.message, 'error');
    } finally {
      setLoading(false);
    }
  };

  const sessionLabel = (id) => sessions.find((s) => s.id === id)?.title ?? shortId(id);
  const studentLabel = (id) => students.find((s) => s.id === id)?.userName ?? shortId(id);

  return (
    <div className="section-content">
      <Toast notification={notification} onClose={() => setNotification(null)} />

      <div className="section-header">
        <div>
          <h2>✅ Attendance</h2>
          <p className="text-muted">View attendance records by session or student</p>
        </div>
      </div>

      <div className="sub-tabs">
        <button type="button" className={`sub-tab${tab === 'session' ? ' active' : ''}`} onClick={() => { setTab('session'); setRecords([]); }}>By Session</button>
        <button type="button" className={`sub-tab${tab === 'student' ? ' active' : ''}`} onClick={() => { setTab('student'); setRecords([]); }}>By Student</button>
      </div>

      {tab === 'session' && (
        <div className="filter-bar">
          <select value={sessionId} onChange={(e) => setSessionId(e.target.value)}>
            <option value="">Select a session…</option>
            {sessions.map((s) => <option key={s.id} value={s.id}>{s.title}</option>)}
          </select>
          <button type="button" className="btn btn-primary btn-sm" onClick={loadBySession} disabled={!sessionId || loading}>
            {loading ? 'Loading…' : 'Load Records'}
          </button>
        </div>
      )}

      {tab === 'student' && (
        <div className="filter-bar">
          <select value={studentId} onChange={(e) => setStudentId(e.target.value)}>
            <option value="">Select a student…</option>
            {students.map((s) => <option key={s.id} value={s.id}>{s.userName}</option>)}
          </select>
          <button type="button" className="btn btn-primary btn-sm" onClick={loadByStudent} disabled={!studentId || loading}>
            {loading ? 'Loading…' : 'Load Records'}
          </button>
        </div>
      )}

      {records.length === 0 && !loading && <p className="empty-state">No records to display.</p>}

      {records.length > 0 && (
        <div className="table-wrap">
          <p className="records-count">{records.length} record{records.length !== 1 ? 's' : ''} found</p>
          <table className="data-table">
            <thead>
              <tr>
                <th>Student</th>
                <th>Session</th>
                <th>Attended At</th>
              </tr>
            </thead>
            <tbody>
              {records.map((r) => (
                <tr key={r.id}>
                  <td>{studentLabel(r.studentId)}</td>
                  <td>{sessionLabel(r.sessionId)}</td>
                  <td>{fmt(r.attendedAt)}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
}

/* ─────────────────────────────────────────────── Students Section */
function StudentsSection({ api }) {
  const [students, setStudents] = useState([]);
  const [loading, setLoading] = useState(false);
  const [form, setForm] = useState({ userName: '', email: '', password: '' });
  const [editId, setEditId] = useState(null);
  const [showForm, setShowForm] = useState(false);
  const [notification, setNotification] = useState(null);

  const notify = (message, type = 'success') => setNotification({ message, type });

  const load = async () => {
    setLoading(true);
    try {
      const res = await api.loadStudents();
      setStudents(res ?? []);
    } catch (e) {
      notify(e.message, 'error');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => { load(); }, []); // eslint-disable-line react-hooks/exhaustive-deps

  const openCreate = () => {
    setEditId(null);
    setForm({ userName: '', email: '', password: '' });
    setShowForm(true);
  };

  const openEdit = (student) => {
    setEditId(student.id);
    setForm({ userName: student.userName, email: student.email, password: '' });
    setShowForm(true);
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      if (editId) {
        await api.updateStudent(editId, { userName: form.userName, email: form.email });
        notify('Student updated');
      } else {
        await api.createStudent(form);
        notify('Student created');
      }

      setShowForm(false);
      setEditId(null);
      setForm({ userName: '', email: '', password: '' });
      await load();
    } catch (err) {
      notify(err.message, 'error');
    }
  };

  const handleDelete = async (id) => {
    if (!confirm('Delete this student?')) {
      return;
    }

    try {
      await api.deleteStudent(id);
      notify('Student deleted');
      await load();
    } catch (err) {
      notify(err.message, 'error');
    }
  };

  return (
    <div className="section-content">
      <Toast notification={notification} onClose={() => setNotification(null)} />

      <div className="section-header">
        <div>
          <h2>👥 Students</h2>
          <p className="text-muted">Manage student accounts</p>
        </div>
        <button type="button" className="btn btn-primary" onClick={openCreate}>+ New Student</button>
      </div>

      {showForm && (
        <form onSubmit={handleSubmit} className="inline-form">
          <h4>{editId ? 'Edit Student' : 'New Student'}</h4>
          <div className="form-row">
            <div className="field">
              <label>Username</label>
              <input
                placeholder="Username"
                value={form.userName}
                onChange={(e) => setForm({ ...form, userName: e.target.value })}
                required
              />
            </div>
            <div className="field">
              <label>Email</label>
              <input
                type="email"
                placeholder="student@example.com"
                value={form.email}
                onChange={(e) => setForm({ ...form, email: e.target.value })}
                required
              />
            </div>
            {!editId && (
              <div className="field">
                <label>Password</label>
                <input
                  type="password"
                  placeholder="Initial password"
                  value={form.password}
                  onChange={(e) => setForm({ ...form, password: e.target.value })}
                  required
                />
              </div>
            )}
          </div>
          <div className="form-actions">
            <button type="submit" className="btn btn-primary">{editId ? 'Save Changes' : 'Create Student'}</button>
            <button type="button" className="btn btn-ghost" onClick={() => setShowForm(false)}>Cancel</button>
          </div>
        </form>
      )}

      {loading && <p className="loading-text">Loading…</p>}

      {!loading && students.length === 0 && (
        <p className="empty-state">No students yet.</p>
      )}

      {students.length > 0 && (
        <div className="table-wrap">
          <table className="data-table">
            <thead>
              <tr>
                <th>Username</th>
                <th>Email</th>
                <th>ID</th>
                <th>Actions</th>
              </tr>
            </thead>
            <tbody>
              {students.map((s) => (
                <tr key={s.id}>
                  <td className="fw-medium">{s.userName}</td>
                  <td>{s.email}</td>
                  <td className="text-mono text-sm">{shortId(s.id)}</td>
                  <td>
                    <div className="action-btns">
                      <button type="button" className="btn btn-outline btn-sm" onClick={() => openEdit(s)}>Edit</button>
                      <button type="button" className="btn btn-danger btn-sm" onClick={() => handleDelete(s.id)}>Delete</button>
                    </div>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
}

/* ─────────────────────────────────────────────── Admin Dashboard Root */
export function AdminDashboard({ userName, onLogout, api }) {
  const [active, setActive] = useState('courses');
  const [sidebarOpen, setSidebarOpen] = useState(true);

  return (
    <div className="app-layout">
      <nav className="navbar">
        <div className="navbar-brand">
          <button type="button" className="btn-icon sidebar-toggle" onClick={() => setSidebarOpen(!sidebarOpen)}>☰</button>
          <span>📋</span>
          <span>Attendance System</span>
        </div>
        <div className="navbar-right">
          <span className="role-badge">Admin</span>
          <span className="user-chip">👤 {userName}</span>
          <button type="button" className="btn btn-ghost" onClick={onLogout}>Logout</button>
        </div>
      </nav>

      <div className="dashboard-body">
        <aside className={`sidebar${sidebarOpen ? '' : ' collapsed'}`}>
          <nav>
            {NAV_ITEMS.map((item) => (
              <button
                key={item.key}
                type="button"
                className={`sidebar-item${active === item.key ? ' active' : ''}`}
                onClick={() => setActive(item.key)}
              >
                <span className="sidebar-icon">{item.icon}</span>
                {sidebarOpen && <span className="sidebar-label">{item.label}</span>}
              </button>
            ))}
          </nav>
        </aside>

        <main className="dashboard-main">
          {active === 'courses' && <CoursesSection api={api} />}
          {active === 'sessions' && <SessionsSection api={api} />}
          {active === 'attendance' && <AttendanceSection api={api} />}
          {active === 'students' && <StudentsSection api={api} />}
        </main>
      </div>
    </div>
  );
}
