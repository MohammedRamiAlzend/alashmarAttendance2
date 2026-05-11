import { useEffect, useState } from 'react';

export function ScanPage({ userName, userId, onScan, onLogout, apiHandlers }) {
  const [qrToken, setQrToken] = useState('');
  const [scanning, setScanning] = useState(false);
  const [lastResult, setLastResult] = useState(null);
  const [history, setHistory] = useState([]);
  const [loadingHistory, setLoadingHistory] = useState(false);

  const loadHistory = async () => {
    if (!userId) {
      return;
    }

    setLoadingHistory(true);
    try {
      const data = await apiHandlers.getAttendanceByStudent(userId);
      setHistory(data ?? []);
    } catch {
      // history is optional; ignore errors silently
    } finally {
      setLoadingHistory(false);
    }
  };

  const handleScan = async (e) => {
    e.preventDefault();
    if (!qrToken.trim()) {
      return;
    }

    setScanning(true);
    setLastResult(null);
    try {
      const result = await onScan(qrToken.trim());
      setLastResult({ success: true, message: result });
      setQrToken('');
      await loadHistory();
    } catch (err) {
      setLastResult({ success: false, message: err.message });
    } finally {
      setScanning(false);
    }
  };

  useEffect(() => {
    if (userId) {
      loadHistory();
    }
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [userId]);

  return (
    <div className="app-layout">
      <nav className="navbar">
        <div className="navbar-brand">
          <span>📋</span>
          <span>Attendance System</span>
        </div>
        <div className="navbar-right">
          <span className="user-chip">👤 {userName}</span>
          <button type="button" className="btn btn-ghost" onClick={onLogout}>
            Logout
          </button>
        </div>
      </nav>

      <main className="scan-main">
        <div className="scan-card">
          <div className="scan-icon">📸</div>
          <h2>Mark Your Attendance</h2>
          <p className="text-muted">Enter the QR token shared by your instructor to record your attendance.</p>

          {lastResult && (
            <div className={`alert ${lastResult.success ? 'alert-success' : 'alert-error'}`}>
              {lastResult.message}
            </div>
          )}

          <form onSubmit={handleScan} className="scan-form">
            <input
              className="scan-input"
              placeholder="Paste QR token here…"
              value={qrToken}
              onChange={(e) => setQrToken(e.target.value)}
              autoFocus
            />
            <button
              type="submit"
              className="btn btn-primary btn-full"
              disabled={scanning || !qrToken.trim()}
            >
              {scanning ? 'Recording…' : '✅ Mark Attendance'}
            </button>
          </form>
        </div>

        <div className="scan-history">
          <div className="section-header">
            <h3>My Attendance History</h3>
            <button type="button" className="btn btn-outline btn-sm" onClick={loadHistory} disabled={loadingHistory}>
              {loadingHistory ? 'Loading…' : '↻ Refresh'}
            </button>
          </div>

          {history.length === 0 && !loadingHistory && (
            <p className="empty-state">No attendance records found.</p>
          )}

          {history.length > 0 && (
            <div className="table-wrap">
              <table className="data-table">
                <thead>
                  <tr>
                    <th>Session ID</th>
                    <th>Date &amp; Time</th>
                  </tr>
                </thead>
                <tbody>
                  {history.map((record) => (
                    <tr key={record.id}>
                      <td className="text-mono text-sm">{record.sessionId}</td>
                      <td>{new Date(record.attendedAt).toLocaleString()}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </div>
      </main>
    </div>
  );
}
