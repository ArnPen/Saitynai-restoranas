import { useEffect, useMemo, useState } from "react";
import { Search } from "lucide-react";
import { api } from "../../api/api";
import RestaurantCard from "../../components/RestaurantCard/RestaurantCard";
import "./HomePage.css";

const sorters = {
  name: (a, b) => a.name.localeCompare(b.name),
  nameDesc: (a, b) => b.name.localeCompare(a.name),
  newest: (a, b) => new Date(b.createdAt) - new Date(a.createdAt),
};

export default function HomePage() {
  const [restaurants, setRestaurants] = useState(null);
  const [error, setError] = useState("");
  const [query, setQuery] = useState("");
  const [sort, setSort] = useState("name");

  useEffect(() => {
    api
      .getRestaurants()
      .then(setRestaurants)
      .catch((e) => setError(e.message));
  }, []);

  const visible = useMemo(() => {
    const q = query.trim().toLowerCase();
    return (restaurants ?? [])
      .filter(
        (r) =>
          !q ||
          r.name.toLowerCase().includes(q) ||
          r.address?.toLowerCase().includes(q),
      )
      .sort(sorters[sort]);
  }, [restaurants, query, sort]);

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
      {!restaurants && !error && <p className="muted">Loading…</p>}
      {restaurants && visible.length === 0 && (
        <p className="muted">No restaurants found.</p>
      )}
      <div className="card-grid">
        {visible.map((r) => (
          <RestaurantCard key={r.id} restaurant={r} />
        ))}
      </div>
    </>
  );
}
