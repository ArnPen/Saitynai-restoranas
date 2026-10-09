import { useEffect, useMemo, useState } from "react";
import { Link, useParams } from "react-router-dom";
import { ArrowLeft, MapPin, Settings } from "lucide-react";
import { api } from "../../api/api";
import { useAuth } from "../../context/AuthContext";
import FoodCard from "../../components/FoodCard/FoodCard";
import PaginationControls from "../../components/PaginationControls/PaginationControls";
import Img from "../../components/Img/Img";
import "./RestaurantPage.css";

export default function RestaurantPage() {
  const { id } = useParams();
  const { user, isAdmin } = useAuth();
  const [restaurant, setRestaurant] = useState(null);
  const [menuPage, setMenuPage] = useState(null);
  const [error, setError] = useState("");
  const [maxPrice, setMaxPrice] = useState(null);
  const [ratedOnly, setRatedOnly] = useState(false);

  useEffect(() => {
    setError("");
    setMenuPage(null);
    Promise.all([api.getRestaurant(id), api.getMenu(id)])
      .then(([r, m]) => {
        setRestaurant(r);
        setMenuPage(m);
      })
      .catch((e) => setError(e.message));
  }, [id, user]);
  const navigateMenuPage = async (href) => {
    try {
      setError("");
      setMenuPage(await api.followPage(href));
    } catch (e) {
      setError(e.message);
    }
  };
  const menu = menuPage?.items ?? [];

  const priceCeiling = useMemo(
    () =>
      Math.ceil(
        Math.max(0, ...menu.flatMap((c) => c.foods.map((f) => f.price))),
      ),
    [menu],
  );
  const limit = maxPrice ?? priceCeiling;

  if (error) return <div className="alert">{error}</div>;
  if (!restaurant) return <p className="muted">Loading…</p>;

  const canManage = user && (isAdmin || user.id === restaurant.ownerId);
  const filtering = limit < priceCeiling || ratedOnly;
  const sections = menu
    .map((c) => ({
      ...c,
      foods: c.foods.filter(
        (f) => f.price <= limit && (!ratedOnly || f.reviewCount > 0),
      ),
    }))
    .filter((c) => !filtering || c.foods.length > 0);

  return (
    <>
      <Link to="/" className="content-link restaurant-back">
        <ArrowLeft size={16} aria-hidden="true" /> All restaurants
      </Link>
      <div className="restaurant-header">
        <Img
          src={restaurant.imageUrl}
          alt={restaurant.name}
          className="restaurant-header-img"
        />
        <div>
          <h1>{restaurant.name}</h1>
          {!restaurant.isApproved && (
            <span className="badge">Pending approval</span>
          )}
          <p>{restaurant.description}</p>
          {restaurant.address && (
            <p className="muted restaurant-address">
              <MapPin size={16} aria-hidden="true" /> {restaurant.address}
            </p>
          )}
          {canManage && (
            <Link
              to={`/manage/${restaurant.id}`}
              className="btn btn-secondary btn-small"
            >
              <Settings size={14} aria-hidden="true" /> Manage restaurant
            </Link>
          )}
        </div>
      </div>

      <div className="restaurant-menu-head">
        <h2>Menu</h2>
        {priceCeiling > 0 && (
          <div className="panel menu-filters">
            <div className="field">
              <label htmlFor="max-price">Max price: {limit.toFixed(0)} €</label>
              <input
                id="max-price"
                type="range"
                min={0}
                max={priceCeiling}
                step={1}
                value={limit}
                onChange={(e) => setMaxPrice(Number(e.target.value))}
              />
            </div>
            <label className="check">
              <input
                type="checkbox"
                checked={ratedOnly}
                onChange={(e) => setRatedOnly(e.target.checked)}
              />
              Only rated dishes
            </label>
          </div>
        )}
      </div>

      {menu.length === 0 && <p className="muted">The menu is empty.</p>}
      {menu.length > 0 && sections.length === 0 && (
        <p className="muted">No dishes match the filters.</p>
      )}
      {sections.map((category) => (
        <section key={category.id} className="menu-category">
          <h3>{category.name}</h3>
          {category.foods.length === 0 ? (
            <p className="muted">No dishes in this category.</p>
          ) : (
            <div className="card-grid">
              {category.foods.map((f) => (
                <FoodCard key={f.id} food={f} />
              ))}
            </div>
          )}
        </section>
      ))}
      <PaginationControls pageData={menuPage} onNavigate={navigateMenuPage} />
    </>
  );
}
