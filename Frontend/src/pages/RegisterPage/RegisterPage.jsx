import { useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import { useAuth } from "../../context/AuthContext";
import Modal from "../../components/Modal/Modal";
import "./RegisterPage.css";

export default function RegisterPage() {
  const { register } = useAuth();
  const navigate = useNavigate();
  const [form, setForm] = useState({ username: "", email: "", password: "" });
  const [accepted, setAccepted] = useState(false);
  const [showTerms, setShowTerms] = useState(false);
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);

  const set = (key) => (e) => setForm({ ...form, [key]: e.target.value });

  const submit = async (e) => {
    e.preventDefault();
    setBusy(true);
    setError("");
    try {
      await register(form);
      navigate("/", { replace: true });
    } catch (err) {
      setError(err.message);
      setBusy(false);
    }
  };

  return (
    <form className="panel register-form" onSubmit={submit}>
      <h1>Sign up</h1>
      {error && <div className="alert">{error}</div>}
      <div className="field">
        <label htmlFor="username">Username</label>
        <input
          id="username"
          type="text"
          required
          minLength={3}
          maxLength={50}
          value={form.username}
          onChange={set("username")}
        />
      </div>
      <div className="field">
        <label htmlFor="email">Email</label>
        <input
          id="email"
          type="email"
          required
          value={form.email}
          onChange={set("email")}
        />
      </div>
      <div className="field">
        <label htmlFor="password">Password (min. 8 characters)</label>
        <input
          id="password"
          type="password"
          required
          minLength={8}
          value={form.password}
          onChange={set("password")}
        />
      </div>
      <label className="check">
        <input
          type="checkbox"
          required
          checked={accepted}
          onChange={(e) => setAccepted(e.target.checked)}
        />
        <span>
          I accept the{" "}
          <button
            type="button"
            className="register-terms-link"
            onClick={() => setShowTerms(true)}
          >
            terms of use
          </button>
        </span>
      </label>
      <button className="btn" disabled={busy}>
        Create account
      </button>
      <p className="muted">
        Already registered?{" "}
        <Link to="/login" className="content-link">
          Log in
        </Link>
      </p>

      {showTerms && (
        <Modal
          title="Terms of use"
          onClose={() => setShowTerms(false)}
          footer={
            <button
              type="button"
              className="btn"
              onClick={() => {
                setAccepted(true);
                setShowTerms(false);
              }}
            >
              Accept
            </button>
          }
        >
          <p>By creating an account you agree to the following:</p>
          <ul>
            <li>Reviews must be honest and based on your own experience.</li>
            <li>
              Offensive or misleading content may be removed by an
              administrator.
            </li>
            <li>
              New restaurants are published only after administrator approval.
            </li>
            <li>Your password is stored encrypted and never shared.</li>
          </ul>
        </Modal>
      )}
    </form>
  );
}
