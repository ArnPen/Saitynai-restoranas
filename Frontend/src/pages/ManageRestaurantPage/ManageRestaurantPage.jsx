import { useCallback, useEffect, useState } from "react";
import { Link, useNavigate, useParams } from "react-router-dom";
import { api } from "../../api/api";
import { useConfirm } from "../../context/ConfirmContext";
import CategoryEditor from "../../components/CategoryEditor/CategoryEditor";
import PaginationControls from "../../components/PaginationControls/PaginationControls";
import Modal from "../../components/Modal/Modal";
import EntityForm, {
  restaurantFields,
} from "../../components/EntityForm/EntityForm";
import "./ManageRestaurantPage.css";

export default function ManageRestaurantPage() {
  const { id } = useParams();
  const navigate = useNavigate();
  const confirm = useConfirm();
  const [restaurant, setRestaurant] = useState(null);
  const [menuPage, setMenuPage] = useState(null);
  const [categoryName, setCategoryName] = useState("");
  const [categoryError, setCategoryError] = useState("");
  const [addingCategory, setAddingCategory] = useState(false);
  const [error, setError] = useState("");

  const load = useCallback(async () => {
    try {
      const [r, m] = await Promise.all([
        api.getRestaurant(id),
        api.getMenu(id),
      ]);
      setRestaurant(r);
      setMenuPage(m);
    } catch (e) {
      setError(e.message);
    }
  }, [id]);
  const navigateMenuPage = async (href) => {
    try {
      setError("");
      setMenuPage(await api.followPage(href));
    } catch (e) {
      setError(e.message);
    }
  };
  const menu = menuPage?.items ?? [];

  useEffect(() => {
    load();
  }, [load]);

  const saveRestaurant = async (values, file) => {
    await api.updateRestaurant(id, values);
    if (file) await api.uploadRestaurantImage(id, file);
    await load();
  };

  const deleteRestaurant = async () => {
    if (
      !(await confirm({
        title: "Delete restaurant",
        message: `Delete "${restaurant.name}" with its entire menu and all reviews?`,
      }))
    )
      return;
    try {
      await api.deleteRestaurant(id);
      navigate("/my-restaurants");
    } catch (e) {
      setError(e.message);
    }
  };

  const addCategory = async (e) => {
    e.preventDefault();
    setCategoryError("");
    try {
      await api.createCategory(id, { name: categoryName });
      setCategoryName("");
      setAddingCategory(false);
      await load();
    } catch (err) {
      setCategoryError(err.message);
    }
  };

  if (!restaurant)
    return error ? (
      <div className="alert">{error}</div>
    ) : (
      <p className="muted">Loading…</p>
    );

  return (
    <>
      <Link to={`/restaurants/${id}`} className="muted">
        ← View public page
      </Link>
      <h1>Manage: {restaurant.name}</h1>
      {!restaurant.isApproved && (
        <p className="badge">Waiting for administrator approval</p>
      )}
      {error && <div className="alert">{error}</div>}

      <div className="panel manage-section">
        <h2>Details</h2>
        <EntityForm
          fields={restaurantFields}
          initial={restaurant}
          submitLabel="Save changes"
          onSubmit={saveRestaurant}
        />
        <button className="btn btn-danger btn-small" onClick={deleteRestaurant}>
          Delete restaurant
        </button>
      </div>

      <h2>Menu</h2>
      {menu.map((c) => (
        <CategoryEditor
          key={c.id}
          category={c}
          onChanged={load}
          onError={setError}
        />
      ))}
      <PaginationControls pageData={menuPage} onNavigate={navigateMenuPage} />

      <button
        className="btn"
        onClick={() => {
          setCategoryError("");
          setAddingCategory(true);
        }}
      >
        Add category
      </button>
      {addingCategory && (
        <Modal title="Add category" onClose={() => setAddingCategory(false)}>
          {categoryError && <div className="alert">{categoryError}</div>}
          <form onSubmit={addCategory}>
            <div className="field">
              <label htmlFor="category-name">Name</label>
              <input
                id="category-name"
                required
                maxLength={100}
                value={categoryName}
                onChange={(e) => setCategoryName(e.target.value)}
              />
            </div>
            <button className="btn">Add category</button>
          </form>
        </Modal>
      )}
    </>
  );
}
