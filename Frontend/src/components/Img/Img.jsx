import { useState } from "react";
import { imageUrl } from "../../api/api";
import "./Img.css";

export default function Img({ src, alt, className = "" }) {
  const [failed, setFailed] = useState(false);
  const url = imageUrl(src);

  if (!url || failed) {
    return (
      <div
        className={`img-placeholder ${className}`}
        role="img"
        aria-label={alt}
      >
        No image
      </div>
    );
  }
  return (
    <img
      className={className}
      src={url}
      alt={alt}
      loading="lazy"
      onError={() => setFailed(true)}
    />
  );
}
