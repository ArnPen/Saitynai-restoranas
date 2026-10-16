import { Link } from "react-router-dom";
import Img from "../Img/Img";
import StarRating from "../StarRating/StarRating";
import "./FoodCard.css";

export default function FoodCard({ food }) {
  return (
    <Link
      to={`/restaurants/${food.restaurantId}/categories/${food.categoryId}/foods/${food.id}`}
      className="food-card"
    >
      <Img src={food.imageUrl} alt={food.name} className="food-card-img" />
      <div className="food-card-body">
        <h3>{food.name}</h3>
        <div className="food-card-price">{food.price.toFixed(2)} €</div>
        <StarRating value={food.averageRating} count={food.reviewCount} />
      </div>
    </Link>
  );
}
