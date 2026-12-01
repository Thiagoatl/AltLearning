import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import api from '../services/api';
import CourseCard from '../components/CourseCard';

const CATEGORIES = ['Todos', 'Backend', 'Frontend', 'Arquitetura', 'Banco de Dados', 'DevOps', 'Design'];

export default function HomePage() {
  const [courses, setCourses] = useState([]);
  const [category, setCategory] = useState('Todos');
  const [search, setSearch] = useState('');
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    let active = true;
    const load = async () => {
      setLoading(true);
      setError('');
      try {
        const params = {};
        if (category !== 'Todos') params.category = category;
        if (search.trim()) params.q = search.trim();
        const { data } = await api.get('/courses', { params });
        if (active) setCourses(data);
      } catch {
        if (active) {
          setError('Não foi possível conectar à API em http://localhost:5050. Verifique se o backend está rodando.');
        }
      } finally {
        if (active) setLoading(false);
      }
    };

    const timer = setTimeout(load, 200);
    return () => {
      active = false;
      clearTimeout(timer);
    };
  }, [category, search]);

  return (
    <>
      <section className="alt-hero py-5">
        <div className="container py-lg-3">
          <div className="row align-items-center gy-4">
            <div className="col-lg-7">
              <span className="badge rounded-pill bg-primary-subtle text-primary-emphasis px-3 py-2 mb-3">
                <i className="bi bi-lightning-charge-fill me-1"></i>
                Aprenda Full-Stack na prática • Integrado ao AltPay
              </span>
              <h1 className="display-5 fw-bold lh-sm mb-3">
                Cursos práticos e assinaturas para evoluir seu{' '}
                <span className="alt-brand-gradient">código de verdade</span>
              </h1>
              <p className="lead text-body-secondary mb-4">
                Compre cursos avulsos no carrinho ou escolha um plano de assinatura de teste,
                crie seu perfil social de desenvolvedor e teste o fluxo completo de pagamentos.
              </p>
              <div className="d-flex flex-wrap gap-2">
                <a href="#catalogo" className="btn alt-btn-gradient btn-lg px-4">
                  Explorar cursos
                </a>
                <Link to="/planos" className="btn btn-outline-secondary btn-lg px-4">
                  <i className="bi bi-stars me-1"></i>Ver planos de teste
                </Link>
              </div>
            </div>

            <div className="col-lg-5">
              <div className="card border rounded-4 shadow-sm p-4 bg-body">
                <div className="d-flex align-items-center gap-3 mb-3">
                  <div
                    className="rounded-3 d-flex align-items-center justify-content-center text-white"
                    style={{ width: 48, height: 48, background: 'var(--alt-gradient)' }}
                  >
                    <i className="bi bi-layers-fill fs-4"></i>
                  </div>
                  <div>
                    <div className="fw-bold">Stack do Projeto</div>
                    <small className="text-body-secondary">C# .NET 10 + React + Bootstrap 5.3</small>
                  </div>
                </div>
                <ul className="list-unstyled mb-0 small d-flex flex-column gap-2 text-body-secondary">
                  <li>
                    <i className="bi bi-check-circle-fill text-success me-2"></i>
                    Modo escuro automático seguindo o tema do sistema
                  </li>
                  <li>
                    <i className="bi bi-check-circle-fill text-success me-2"></i>
                    Perfis sociais públicos com upload de foto e portfólio
                  </li>
                  <li>
                    <i className="bi bi-check-circle-fill text-success me-2"></i>
                    Carrinho + Planos de Assinatura + Gateway AltPay separado
                  </li>
                </ul>
              </div>
            </div>
          </div>
        </div>
      </section>

      <section id="catalogo" className="container py-5">
        <div className="d-flex flex-column flex-md-row justify-content-between align-items-md-center gap-3 mb-4">
          <div>
            <h2 className="fw-bold mb-1">Catálogo de Cursos</h2>
            <p className="text-body-secondary mb-0">
              Escolha seus cursos favoritos ou assine para desbloquear o catálogo.
            </p>
          </div>

          <div className="input-group" style={{ maxWidth: 340 }}>
            <span className="input-group-text">
              <i className="bi bi-search"></i>
            </span>
            <input
              type="search"
              className="form-control"
              placeholder="Buscar cursos..."
              value={search}
              onChange={(e) => setSearch(e.target.value)}
            />
          </div>
        </div>

        <div className="d-flex flex-wrap gap-2 mb-4">
          {CATEGORIES.map((cat) => (
            <button
              key={cat}
              type="button"
              className={`btn btn-sm rounded-pill px-3 ${
                category === cat ? 'btn-primary' : 'btn-outline-secondary'
              }`}
              onClick={() => setCategory(cat)}
            >
              {cat}
            </button>
          ))}
        </div>

        {error && (
          <div className="alert alert-warning d-flex align-items-center gap-2">
            <i className="bi bi-exclamation-triangle-fill"></i>
            <span>{error}</span>
          </div>
        )}

        {loading ? (
          <div className="row g-4">
            {[1, 2, 3].map((n) => (
              <div className="col-md-6 col-lg-4" key={n}>
                <div className="card rounded-4 p-4 placeholder-glow">
                  <div className="placeholder col-12 mb-3 rounded" style={{ height: 150 }} />
                  <div className="placeholder col-8 mb-2" />
                  <div className="placeholder col-10" />
                </div>
              </div>
            ))}
          </div>
        ) : courses.length === 0 ? (
          <div className="text-center py-5 text-body-secondary">
            <i className="bi bi-search display-5 d-block mb-2 opacity-50"></i>
            Nenhum curso encontrado para essa busca.
          </div>
        ) : (
          <div className="row g-4">
            {courses.map((course) => (
              <div className="col-md-6 col-lg-4" key={course.id}>
                <CourseCard course={course} />
              </div>
            ))}
          </div>
        )}
      </section>
    </>
  );
}
