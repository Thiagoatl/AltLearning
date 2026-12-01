import { Link } from 'react-router-dom';
import { useCart } from '../context/CartContext';
import { formatCurrency } from '../services/api';

export default function CourseCard({ course }) {
  const { addToCart, hasCourse, setIsOpen } = useCart();
  const inCart = hasCourse(course.id);

  const handleAction = async () => {
    if (inCart) {
      setIsOpen(true);
      return;
    }
    try {
      await addToCart(course);
    } catch (err) {
      alert(err?.response?.data?.message || 'Não foi possível adicionar ao carrinho.');
    }
  };

  return (
    <div className="card h-100 border alt-course-card rounded-4">
      <div className="position-relative">
        <Link to={`/curso/${course.slug}`}>
          <img
            src={course.thumbnailUrl}
            className="alt-course-thumb"
            alt={course.title}
            loading="lazy"
          />
        </Link>
        <span className="badge text-bg-dark bg-opacity-75 position-absolute top-0 start-0 m-2">
          {course.category}
        </span>
        {course.includedInSubscription && (
          <span className="badge bg-primary position-absolute top-0 end-0 m-2">
            <i className="bi bi-stars me-1"></i>Assinatura
          </span>
        )}
      </div>

      <div className="card-body d-flex flex-column">
        <div className="d-flex justify-content-between align-items-center small text-body-secondary mb-1">
          <span>
            <i className="bi bi-bar-chart me-1"></i>
            {course.level}
          </span>
          <span>
            <i className="bi bi-clock me-1"></i>
            {course.durationHours}h
          </span>
        </div>

        <Link
          to={`/curso/${course.slug}`}
          className="text-decoration-none text-body fw-bold fs-6 mb-1"
        >
          {course.title}
        </Link>

        <p className="text-body-secondary small mb-3 flex-grow-1">{course.subtitle}</p>

        <div className="d-flex align-items-center justify-content-between small mb-3">
          <span className="text-body-secondary">
            <i className="bi bi-person-circle me-1"></i>
            {course.instructorName}
          </span>
          <span className="fw-semibold text-warning">
            <i className="bi bi-star-fill me-1"></i>
            {course.rating.toFixed(1)}
          </span>
        </div>

        <div className="d-flex align-items-center justify-content-between pt-2 border-top">
          <div>
            {course.originalPrice && (
              <div className="text-body-secondary text-decoration-line-through small">
                {formatCurrency(course.originalPrice)}
              </div>
            )}
            <div className="fw-bold fs-5">{formatCurrency(course.price)}</div>
          </div>

          <button
            type="button"
            className={`btn btn-sm px-3 py-2 ${
              inCart ? 'btn-success' : 'btn-outline-primary'
            }`}
            onClick={handleAction}
          >
            {inCart ? (
              <>
                <i className="bi bi-check2 me-1"></i>No carrinho
              </>
            ) : (
              <>
                <i className="bi bi-cart-plus me-1"></i>Adicionar
              </>
            )}
          </button>
        </div>
      </div>
    </div>
  );
}
