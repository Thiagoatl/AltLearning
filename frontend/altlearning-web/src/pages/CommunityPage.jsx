import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import api from '../services/api';

export default function CommunityPage() {
  const [profiles, setProfiles] = useState([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    api
      .get('/profiles')
      .then((res) => setProfiles(res.data))
      .finally(() => setLoading(false));
  }, []);

  return (
    <div className="container py-5">
      <div className="mb-4">
        <h1 className="fw-bold mb-1">Comunidade AltLearning</h1>
        <p className="text-body-secondary mb-0">
          Conheça os perfis sociais dos estudantes, siga colegas e acompanhe cursos e portfólios.
        </p>
      </div>

      {loading ? (
        <div className="text-center py-5">
          <div className="spinner-border text-primary" />
        </div>
      ) : (
        <div className="row g-4">
          {profiles.map((p) => (
            <div className="col-md-6 col-lg-4" key={p.id}>
              <Link to={`/perfil/${p.username}`} className="text-decoration-none text-body">
                <div className="card h-100 border rounded-4 p-4 alt-course-card">
                  <div className="d-flex align-items-center gap-3 mb-3">
                    <img
                      src={p.avatarUrl || '/images/default-avatar.svg'}
                      alt={p.fullName}
                      className="alt-avatar"
                      width={60}
                      height={60}
                    />
                    <div className="min-w-0">
                      <div className="fw-bold text-truncate d-flex align-items-center gap-2">
                        {p.fullName}
                        {p.planBadge && (
                          <span className="badge bg-primary-subtle text-primary-emphasis">
                            {p.planBadge}
                          </span>
                        )}
                      </div>
                      <div className="small text-body-secondary">@{p.username}</div>
                    </div>
                  </div>

                  {p.headline && <div className="fw-medium small mb-2">{p.headline}</div>}
                  <p className="small text-body-secondary mb-3 flex-grow-1">
                    {p.bio || 'Estudante na AltLearning.'}
                  </p>

                  <div className="d-flex justify-content-between align-items-center small text-body-secondary pt-2 border-top">
                    <span>
                      <i className="bi bi-people me-1"></i>
                      {p.followersCount || 0} seg.
                    </span>
                    <span>
                      <i className="bi bi-journal-code me-1"></i>
                      {p.coursesCount} curso(s)
                    </span>
                  </div>
                </div>
              </Link>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}
