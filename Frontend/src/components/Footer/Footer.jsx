import { Link } from "react-router-dom";
import { ArrowUp, Mail, MapPin, UtensilsCrossed } from "lucide-react";
import { useAuth } from "../../context/AuthContext";
import "./Footer.css";

export default function Footer() {
  const { user } = useAuth();

  return (
    <footer className="footer">
      <div className="footer-inner">
        <div className="footer-col">
          <h4 className="footer-title">
            <UtensilsCrossed size={18} aria-hidden="true" /> Restaurants
          </h4>
          <p>
            Discover restaurants, browse their menus and read honest reviews of
            every dish.
          </p>
        </div>
        <div className="footer-col">
          <h4 className="footer-title">Explore</h4>
          <ul className="footer-links">
            <li>
              <Link to="/">All restaurants</Link>
            </li>
            {user ? (
              <li>
                <Link to="/my-restaurants">My restaurants</Link>
              </li>
            ) : (
              <>
                <li>
                  <Link to="/login">Log in</Link>
                </li>
                <li>
                  <Link to="/register">Create an account</Link>
                </li>
              </>
            )}
          </ul>
        </div>
        <div className="footer-col">
          <h4 className="footer-title">Contact</h4>
          <ul className="footer-links">
            <li>
              <Mail size={14} aria-hidden="true" /> hello@restaurants.local
            </li>
            <li>
              <MapPin size={14} aria-hidden="true" /> Kaunas, Lithuania
            </li>
          </ul>
        </div>
      </div>
      <div className="footer-bottom">
        <span>© {new Date().getFullYear()} Restaurants</span>
        <button
          className="footer-top"
          onClick={() => window.scrollTo({ top: 0, behavior: "smooth" })}
        >
          <ArrowUp size={14} aria-hidden="true" /> Back to top
        </button>
      </div>
    </footer>
  );
}
