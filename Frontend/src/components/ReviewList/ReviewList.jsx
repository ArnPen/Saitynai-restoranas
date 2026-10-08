import StarRating from "../StarRating/StarRating";
import { Trash2 } from "lucide-react";
import "./ReviewList.css";

export default function ReviewList({ reviews, user, isAdmin, onDelete }) {
  if (reviews.length === 0) return <p className="muted">No reviews yet.</p>;

  return (
    <ul className="review-list">
      {reviews.map((r) => (
        <li key={r.id} className="review">
          <div className="review-head">
            <strong>{r.username}</strong>
            <StarRating value={r.rating} />
            <span className="muted review-date">
              {new Date(r.createdAt).toLocaleDateString()}
            </span>
            {(isAdmin || user?.id === r.userId) && (
              <button
                className="btn btn-danger btn-small review-delete"
                onClick={() => onDelete(r)}
              >
                <Trash2 size={14} aria-hidden="true" /> Delete
              </button>
            )}
          </div>
          {r.comment && <p className="review-comment">{r.comment}</p>}
        </li>
      ))}
    </ul>
  );
}
