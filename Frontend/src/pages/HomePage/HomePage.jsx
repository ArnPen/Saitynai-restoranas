import { useEffect, useState } from "react";
import { Search } from "lucide-react";
import { api } from "../../api/api";
import PaginationControls from "../../components/PaginationControls/PaginationControls";
import RestaurantCard from "../../components/RestaurantCard/RestaurantCard";
import "./HomePage.css";

export default function HomePage() {
  const [restaurantPage, setRestaurantPage] = useState(null);
  const [error, setError] = useState("");
  const [query, setQuery] = useState("");
  const [sort, setSort] = useState("name");

  useEffect(() => {
    let cancelled = false;
    setError("");
    setRestaurantPage(null);
    api
      .getRestaurants({ search: query.trim(), sort })
      .then((page) => {
        if (!cancelled) setRestaurantPage(page);
      })
      .catch((e) => {
        if (!cancelled) setError(e.message);
      });
    return () => {
      cancelled = true;
    };
  }, [query, sort]);

  const navigatePage = async (href) => {
    try {
      setError("");
      setRestaurantPage(await api.followPage(href));
    } catch (e) {
      setError(e.message);
    }
  };
  const restaurants = restaurantPage?.items ?? [];

  return (
    <>
      <section className="home-hero">
        <h1>Find your next favourite dish</h1>
        <p>Browse restaurants, explore their menus and read reviews.</p>
      </section>

      <div className="home-filters">
        <div className="field home-search">
          <label htmlFor="search">Search</label>
          <div className="home-search-box">
            <Search size={18} aria-hidden="true" />
            <input
              id="search"
              type="search"
              placeholder="Name or address"
              maxLength={100}
              value={query}
              onChange={(e) => setQuery(e.target.value)}
            />
          </div>
        </div>
        <div className="field">
          <label htmlFor="sort">Sort by</label>
          <select
            id="sort"
            value={sort}
            onChange={(e) => setSort(e.target.value)}
          >
            <option value="name">Name (A–Z)</option>
            <option value="nameDesc">Name (Z–A)</option>
            <option value="newest">Newest first</option>
          </select>
        </div>
      </div>

      {error && <div className="alert">{error}</div>}
      {!restaurantPage && !error && <p className="muted">Loading…</p>}
      {restaurantPage && restaurants.length === 0 && (
        <p className="muted">No restaurants found.</p>
      )}
      <div className="card-grid">
        {restaurants.map((r) => (
          <RestaurantCard key={r.id} restaurant={r} />
        ))}
      </div>
      <PaginationControls pageData={restaurantPage} onNavigate={navigatePage} />
    </>
  );
}
