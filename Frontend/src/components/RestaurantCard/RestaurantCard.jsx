import { Link } from "react-router-dom";
import Img from "../Img/Img";
import "./RestaurantCard.css";

export default function RestaurantCard({ restaurant }) {
  return (
    <Link to={`/restaurants/${restaurant.id}`} className="restaurant-card">
      <Img
        src={restaurant.imageUrl}
        alt={restaurant.name}
        className="restaurant-card-img"
      />
      <div className="restaurant-card-body">
        <h3>{restaurant.name}</h3>
        {!restaurant.isApproved && (
          <span className="badge">Pending approval</span>
        )}
      </div>
    </Link>
  );
}
