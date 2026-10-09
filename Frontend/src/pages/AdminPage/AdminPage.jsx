import { useCallback, useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { api } from "../../api/api";
import { useAuth } from "../../context/AuthContext";
import { useConfirm } from "../../context/ConfirmContext";
import PaginationControls from "../../components/PaginationControls/PaginationControls";
import "./AdminPage.css";

export default function AdminPage() {
  const { user } = useAuth();
  const confirm = useConfirm();
  const [pendingPage, setPendingPage] = useState(null);
  const [users, setUsers] = useState([]);
  const [error, setError] = useState("");

  const load = useCallback(async () => {
    try {
      const [p, u] = await Promise.all([
        api.getPendingRestaurants(),
        api.getUsers(),
      ]);
      setPendingPage(p);
      setUsers(u);
    } catch (e) {
      setError(e.message);
    }
  }, []);

  useEffect(() => {
    load();
  }, [load]);

  const run = async (action, confirmText) => {
    if (confirmText && !(await confirm({ message: confirmText }))) return;
    try {
      await action();
      await load();
    } catch (e) {
      setError(e.message);
    }
  };
  const navigatePendingPage = async (href) => {
    try {
      setError("");
      setPendingPage(await api.followPage(href));
    } catch (e) {
      setError(e.message);
    }
  };
  const pending = pendingPage?.items ?? [];

  return (
    <>
      <h1>Administration</h1>
      {error && <div className="alert">{error}</div>}

      <h2>Restaurants awaiting approval</h2>
      {pendingPage && pending.length === 0 && (
        <p className="muted">Nothing to approve.</p>
      )}
      <div className="admin-list">
        {pending.map((r) => (
          <div key={r.id} className="panel admin-row">
            <div className="admin-row-info">
              <Link to={`/restaurants/${r.id}`}>
                <strong>{r.name}</strong>
              </Link>
              <div className="muted">{r.description}</div>
            </div>
            <button
              className="btn btn-small"
              onClick={() => run(() => api.approveRestaurant(r.id))}
            >
              Approve
            </button>
            <button
              className="btn btn-danger btn-small"
              onClick={() =>
                run(
                  () => api.deleteRestaurant(r.id),
                  `Reject and delete "${r.name}"?`,
                )
              }
            >
              Reject
            </button>
          </div>
        ))}
      </div>
      <PaginationControls
        pageData={pendingPage}
        onNavigate={navigatePendingPage}
      />

      <h2>Users</h2>
      <div className="admin-list">
        {users.map((u) => (
          <div key={u.id} className="panel admin-row">
            <div className="admin-row-info">
              <strong>{u.username}</strong>{" "}
              <span className="muted">{u.email}</span>
              {u.role === "Admin" && (
                <span className="badge admin-badge">Admin</span>
              )}
            </div>
            {u.id !== user.id && (
              <button
                className="btn btn-danger btn-small"
                onClick={() =>
                  run(
                    () => api.deleteUser(u.id),
                    `Delete user "${u.username}" and all their content?`,
                  )
                }
              >
                Delete
              </button>
            )}
          </div>
        ))}
      </div>
    </>
  );
}
