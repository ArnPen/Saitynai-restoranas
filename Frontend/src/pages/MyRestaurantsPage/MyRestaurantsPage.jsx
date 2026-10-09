import { useCallback, useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { api } from "../../api/api";
import RestaurantCard from "../../components/RestaurantCard/RestaurantCard";
import PaginationControls from "../../components/PaginationControls/PaginationControls";
import EntityForm, {
  restaurantFields,
} from "../../components/EntityForm/EntityForm";
import "./MyRestaurantsPage.css";

export default function MyRestaurantsPage() {
  const [restaurantPage, setRestaurantPage] = useState(null);
  const [error, setError] = useState("");

  const load = useCallback(
    () =>
      api
        .getMyRestaurants()
        .then(setRestaurantPage)
        .catch((e) => setError(e.message)),
    [],
  );

  useEffect(() => {
    load();
  }, [load]);

  const create = async (values, file) => {
    const created = await api.createRestaurant(values);
    if (file) await api.uploadRestaurantImage(created.id, file);
    await load();
  };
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
      <h1>My restaurants</h1>
      {error && <div className="alert">{error}</div>}
      {restaurantPage && restaurants.length === 0 && (
        <p className="muted">You have not created any restaurants yet.</p>
      )}
      <div className="card-grid my-grid">
        {restaurants.map((r) => (
          <div key={r.id} className="my-restaurant">
            <RestaurantCard restaurant={r} />
            <Link
              to={`/manage/${r.id}`}
              className="btn btn-secondary btn-small"
            >
              Manage
            </Link>
          </div>
        ))}
      </div>
      <PaginationControls pageData={restaurantPage} onNavigate={navigatePage} />

      <div className="panel my-create">
        <h2>Create a restaurant</h2>
        <p className="muted">
          New restaurants become visible to everyone after an administrator
          approves them.
        </p>
        <EntityForm
          fields={restaurantFields}
          submitLabel="Create restaurant"
          onSubmit={create}
          resetOnSubmit
        />
      </div>
    </>
  );
}
