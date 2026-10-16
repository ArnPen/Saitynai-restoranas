import { useState } from "react";
import { api } from "../../api/api";
import { Send } from "lucide-react";
import StarRating from "../StarRating/StarRating";
import "./ReviewForm.css";

export default function ReviewForm({ restaurantId, categoryId, foodId, onCreated }) {
  const [rating, setRating] = useState(0);
  const [comment, setComment] = useState("");
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);

  const submit = async (e) => {
    e.preventDefault();
    if (rating === 0) return setError("Please select a rating.");
    setBusy(true);
    setError("");
    try {
      await api.createReview(restaurantId, categoryId, foodId, { rating, comment });
      setRating(0);
      setComment("");
      onCreated();
    } catch (err) {
      setError(err.message);
    } finally {
      setBusy(false);
    }
  };

  return (
    <form className="panel review-form" onSubmit={submit}>
      <h3>Write a review</h3>
      {error && <div className="alert">{error}</div>}
      <StarRating value={rating} onChange={setRating} />
      <div className="field">
        <label htmlFor="review-comment">Comment</label>
        <textarea
          id="review-comment"
          rows={3}
          maxLength={2000}
          value={comment}
          onChange={(e) => setComment(e.target.value)}
        />
      </div>
      <button className="btn" disabled={busy}>
        <Send size={16} aria-hidden="true" /> Submit review
      </button>
    </form>
  );
}
