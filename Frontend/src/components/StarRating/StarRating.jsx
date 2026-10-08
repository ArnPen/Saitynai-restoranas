import "./StarRating.css";

export default function StarRating({ value, count, onChange }) {
  const rounded = Math.round(value);

  if (onChange) {
    return (
      <div className="stars stars-input" role="radiogroup" aria-label="Rating">
        {[1, 2, 3, 4, 5].map((n) => (
          <button
            type="button"
            key={n}
            className={n <= value ? "star filled" : "star"}
            onClick={() => onChange(n)}
            aria-label={`${n} star${n > 1 ? "s" : ""}`}
            aria-checked={n === value}
            role="radio"
          >
            ★
          </button>
        ))}
      </div>
    );
  }

  return (
    <span className="stars" title={`${value} / 5`}>
      {[1, 2, 3, 4, 5].map((n) => (
        <span key={n} className={n <= rounded ? "star filled" : "star"}>
          ★
        </span>
      ))}
      <span className="stars-text">
        {value.toFixed(1)}/5{count !== undefined && ` (${count})`}
      </span>
    </span>
  );
}
