import { useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import api, { formatCurrency } from '../services/api';
import { useCart } from '../context/CartContext';
import { useAuth } from '../context/AuthContext';

export default function CourseDetailPage() {
  const { slug } = useParams();
  const [course, setCourse] = useState(null);
  const [loading, setLoading] = useState(true);
  const [access, setAccess] = useState({ hasAccess: false, progressPercent: 0, completedModules: [] });
  const { addToCart, hasCourse, setIsOpen } = useCart();
  const { user } = useAuth();

  useEffect(() => {
    setLoading(true);
    api
      .get(`/courses/${slug}`)
      .then((res) => setCourse(res.data))
      .catch(() => setCourse(null))
      .finally(() => setLoading(false));
  }, [slug]);

  useEffect(() => {
    if (!user) {
      setAccess({ hasAccess: false, progressPercent: 0, completedModules: [] });
      return;
    }
    api
      .get(`/enrollments/${slug}`)
      .then((res) => setAccess(res.data))
      .catch(() => setAccess({ hasAccess: false, progressPercent: 0, completedModules: [] }));
  }, [slug, user]);

  const handleToggleModule = async (idx) => {
    if (!course || !access.hasAccess) return;
    try {
      const { data } = await api.patch(`/enrollments/${course.id}/modules`, { moduleIndex: idx });
      setAccess((prev) => ({
        ...prev,
        progressPercent: data.progressPercent,
        completedModules: data.completedModules,
      }));
    } catch {
      // ignora erro transitório
    }
  };

  if (loading) {
    return (
      <div className="container py-5 text-center">
        <div className="spinner-border text-primary" />
      </div>
    );
  }

  if (!course) {
    return (
      <div className="container py-5 text-center">
        <h3>Curso não encontrado</h3>
        <Link to="/" className="btn btn-primary mt-3">
          Voltar ao catálogo
        </Link>
      </div>
    );
  }

  const inCart = hasCourse(course.id);

  return (
    <div className="container py-5">
      <Link to="/" className="text-decoration-none text-body-secondary small d-inline-block mb-3">
        <i className="bi bi-arrow-left me-1"></i>Voltar para cursos
      </Link>

      <div className="row g-4">
        <div className="col-lg-8">
          <div className="d-flex flex-wrap gap-2 mb-2">
            <span className="badge bg-primary-subtle text-primary-emphasis">{course.category}</span>
            <span className="badge bg-secondary-subtle text-secondary-emphasis">{course.level}</span>
            {course.includedInSubscription && (
              <span className="badge bg-success-subtle text-success-emphasis">
                <i className="bi bi-stars me-1"></i>Incluso na Assinatura Pro
              </span>
            )}
            {access.hasAccess && (
              <span className="badge bg-primary">
                <i className="bi bi-unlock-fill me-1"></i>Acesso Liberado
              </span>
            )}
          </div>

          <h1 className="fw-bold mb-2">{course.title}</h1>
          <p className="lead text-body-secondary mb-4">{course.subtitle}</p>

          <img
            src={course.thumbnailUrl}
            alt={course.title}
            className="img-fluid rounded-4 border mb-4 w-100"
            style={{ maxHeight: 380, objectFit: 'cover' }}
          />

          {access.hasAccess && (
            <div className="card border rounded-4 p-3 mb-4 bg-body-tertiary">
              <div className="d-flex justify-content-between align-items-center mb-2">
                <span className="fw-semibold">
                  <i className="bi bi-trophy me-2 text-warning"></i>Seu progresso no curso
                </span>
                <span className="fw-bold text-primary">{access.progressPercent}%</span>
              </div>
              <div className="progress" style={{ height: 10 }}>
                <div
                  className="progress-bar"
                  style={{ width: `${access.progressPercent}%` }}
                />
              </div>
              <small className="text-body-secondary mt-2">
                Marque os módulos abaixo conforme for concluindo as aulas.
              </small>
            </div>
          )}

          <h4 className="fw-bold mb-2">Sobre o curso</h4>
          <p className="text-body-secondary mb-4">{course.description}</p>

          <h4 className="fw-bold mb-3">Conteúdo Programático</h4>
          <div className="list-group rounded-4 overflow-hidden">
            {(course.modules || []).map((mod, idx) => {
              const isDone = access.completedModules.includes(idx);
              return (
                <div
                  key={idx}
                  className="list-group-item d-flex align-items-center justify-content-between py-3"
                >
                  <div className="d-flex align-items-center gap-3">
                    {access.hasAccess ? (
                      <input
                        type="checkbox"
                        className="form-check-input mt-0"
                        style={{ width: 20, height: 20, cursor: 'pointer' }}
                        checked={isDone}
                        onChange={() => handleToggleModule(idx)}
                      />
                    ) : (
                      <span className="badge rounded-pill bg-primary-subtle text-primary-emphasis">
                        Módulo {idx + 1}
                      </span>
                    )}
                    <span className={`fw-medium ${isDone ? 'text-decoration-line-through text-body-secondary' : ''}`}>
                      {mod}
                    </span>
                  </div>
                  <i className={`bi ${isDone ? 'bi-check-circle-fill text-success' : 'bi-play-circle text-primary'} fs-5`}></i>
                </div>
              );
            })}
          </div>
        </div>

        <div className="col-lg-4">
          <div className="card border rounded-4 shadow-sm p-4 sticky-top" style={{ top: 88 }}>
            {access.hasAccess ? (
              <div className="mb-3">
                <div className="badge bg-success-subtle text-success-emphasis mb-2">
                  Você tem acesso a este curso
                </div>
                <p className="small text-body-secondary mb-0">
                  Seu progresso fica visível no seu perfil social da AltLearning!
                </p>
              </div>
            ) : (
              <>
                <div className="mb-3">
                  {course.originalPrice && (
                    <div className="text-body-secondary text-decoration-line-through">
                      {formatCurrency(course.originalPrice)}
                    </div>
                  )}
                  <div className="display-6 fw-bold">{formatCurrency(course.price)}</div>
                  <small className="text-body-secondary">Pagamento único via AltPay</small>
                </div>

                <button
                  type="button"
                  className={`btn w-100 py-2 mb-2 ${inCart ? 'btn-success' : 'alt-btn-gradient'}`}
                  onClick={() => (inCart ? setIsOpen(true) : addToCart(course))}
                >
                  {inCart ? (
                    <>
                      <i className="bi bi-check2-circle me-2"></i>Ver no carrinho
                    </>
                  ) : (
                    <>
                      <i className="bi bi-cart-plus me-2"></i>Adicionar ao carrinho
                    </>
                  )}
                </button>

                <Link to="/planos" className="btn btn-outline-primary w-100 py-2 mb-4">
                  <i className="bi bi-stars me-2"></i>Ou assine um plano Pro
                </Link>
              </>
            )}

            <ul className="list-unstyled small text-body-secondary d-flex flex-column gap-2 mb-0">
              <li>
                <i className="bi bi-person-video3 me-2 text-primary"></i>
                Instrutor: <strong>{course.instructorName}</strong>
              </li>
              <li>
                <i className="bi bi-clock me-2 text-primary"></i>
                Carga horária: <strong>{course.durationHours} horas</strong>
              </li>
              <li>
                <i className="bi bi-people me-2 text-primary"></i>
                <strong>{course.studentsCount}</strong> alunos matriculados
              </li>
              <li>
                <i className="bi bi-star-fill me-2 text-warning"></i>
                Avaliação: <strong>{course.rating.toFixed(1)} / 5.0</strong>
              </li>
            </ul>
          </div>
        </div>
      </div>
    </div>
  );
}
