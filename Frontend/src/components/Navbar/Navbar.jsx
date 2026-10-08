import { useEffect, useState } from "react";
import { Link, NavLink, useLocation, useNavigate } from "react-router-dom";
import {
  Home,
  LogIn,
  LogOut,
  Menu,
  ShieldCheck,
  Store,
  UserPlus,
  UtensilsCrossed,
  X,
} from "lucide-react";
import { useAuth } from "../../context/AuthContext";
import "./Navbar.css";

export default function Navbar() {
  const { user, isAdmin, logout } = useAuth();
  const navigate = useNavigate();
  const location = useLocation();
  const [open, setOpen] = useState(false);

  useEffect(() => setOpen(false), [location.pathname]);

  const handleLogout = async () => {
    await logout();
    navigate("/");
  };

  return (
    <header className="navbar">
      <div className="navbar-inner">
        <Link to="/" className="navbar-brand">
          <UtensilsCrossed size={22} aria-hidden="true" />
          Restaurants
        </Link>

        <button
          className="navbar-toggle"
          onClick={() => setOpen((o) => !o)}
          aria-label={open ? "Close menu" : "Open menu"}
          aria-expanded={open}
        >
          {open ? <X size={24} /> : <Menu size={24} />}
        </button>

        <div className={open ? "navbar-menu open" : "navbar-menu"}>
          <nav className="navbar-links">
            <NavLink to="/" end>
              <Home size={16} aria-hidden="true" /> Home
            </NavLink>
            {user && (
              <NavLink to="/my-restaurants">
                <Store size={16} aria-hidden="true" /> My restaurants
              </NavLink>
            )}
            {isAdmin && (
              <NavLink to="/admin">
                <ShieldCheck size={16} aria-hidden="true" /> Admin
              </NavLink>
            )}
          </nav>
          <div className="navbar-auth">
            {user ? (
              <>
                <span className="navbar-user">{user.username}</span>
                <button className="navbar-pill" onClick={handleLogout}>
                  <LogOut size={16} aria-hidden="true" /> Log out
                </button>
              </>
            ) : (
              <>
                <Link to="/login" className="navbar-pill">
                  <LogIn size={16} aria-hidden="true" /> Log in
                </Link>
                <Link to="/register" className="navbar-pill navbar-pill-fill">
                  <UserPlus size={16} aria-hidden="true" /> Sign up
                </Link>
              </>
            )}
          </div>
        </div>
      </div>
    </header>
  );
}
