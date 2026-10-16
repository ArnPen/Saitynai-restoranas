import { useCallback, useEffect, useState } from "react";
import { Link, useParams } from "react-router-dom";
import { ArrowLeft } from "lucide-react";
import { api } from "../../api/api";
import { useAuth } from "../../context/AuthContext";
import { useConfirm } from "../../context/ConfirmContext";
import Img from "../../components/Img/Img";
import StarRating from "../../components/StarRating/StarRating";
import ReviewList from "../../components/ReviewList/ReviewList";
import ReviewForm from "../../components/ReviewForm/ReviewForm";
import PaginationControls from "../../components/PaginationControls/PaginationControls";
import "./FoodPage.css";

export default function FoodPage() {
  const { restaurantId, categoryId, foodId } = useParams();
  const { user, isAdmin } = useAuth();
  const confirm = useConfirm();
  const [food, setFood] = useState(null);
  const [reviewPage, setReviewPage] = useState(null);
  const [error, setError] = useState("");

  const load = useCallback(async () => {
    try {
      const [f, r] = await Promise.all([
        api.getFood(restaurantId, categoryId, foodId),
        api.getReviews(restaurantId, categoryId, foodId),
      ]);
      setFood(f);
      setReviewPage(r);
    } catch (e) {
      setError(e.message);
    }
  }, [restaurantId, categoryId, foodId]);
  const navigateReviewPage = async (href) => {
    try {
      setError("");
      setReviewPage(await api.followPage(href));
    } catch (e) {
      setError(e.message);
    }
  };
  const reviews = reviewPage?.items ?? [];

  useEffect(() => {
    load();
  }, [load]);

  const handleDelete = async (review) => {
    if (
      !(await confirm({
        title: "Delete review",
        message: `Delete the review by ${review.username}?`,
      }))
    )
      return;
    try {
      await api.deleteReview(restaurantId, categoryId, foodId, review.id);
      await load();
    } catch (e) {
      setError(e.message);
    }
  };

  if (error && !food) return <div className="alert">{error}</div>;
  if (!food) return <p className="muted">Loading…</p>;

  const alreadyReviewed = user && food.hasReviewed;

  return (
    <>
      <Link
        to={`/restaurants/${food.restaurantId}`}
        className="content-link food-back"
      >
        <ArrowLeft size={16} aria-hidden="true" /> Back to menu
      </Link>
      <div className="food-detail">
        <Img src={food.imageUrl} alt={food.name} className="food-detail-img" />
        <div>
          <h1>{food.name}</h1>
          <div className="food-detail-price">{food.price.toFixed(2)} €</div>
          <StarRating value={food.averageRating} count={food.reviewCount} />
          <p>{food.description}</p>
        </div>
      </div>

      <h2>Reviews</h2>
      {error && <div className="alert">{error}</div>}
      {!user && (
        <p className="muted">
          <Link to="/login" className="food-login-link">
            Log in
          </Link>{" "}
          to write a review.
        </p>
      )}
      {user && !alreadyReviewed && (
        <ReviewForm
          restaurantId={restaurantId}
          categoryId={categoryId}
          foodId={food.id}
          onCreated={load}
        />
      )}
      {alreadyReviewed && (
        <p className="muted">You have already reviewed this dish.</p>
      )}
      <ReviewList
        reviews={reviews}
        user={user}
        isAdmin={isAdmin}
        onDelete={handleDelete}
      />
      <PaginationControls pageData={reviewPage} onNavigate={navigateReviewPage} />
    </>
  );
}
