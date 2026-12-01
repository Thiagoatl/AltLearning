import { Link } from 'react-router-dom';

export default function Footer() {
  return (
    <footer className="border-top py-4 mt-5 bg-body-tertiary">
      <div className="container">
        <div className="row gy-3 align-items-center">
          <div className="col-md-6">
            <div className="fw-bold fs-5 alt-brand-gradient">AltLearning</div>
            <small className="text-body-secondary">
              Plataforma de cursos & assinaturas em C# (.NET 10) + React + Bootstrap 5.3 —
              integrada ao gateway <strong>AltPay</strong>.
            </small>
          </div>
          <div className="col-md-6 d-flex gap-3 justify-content-md-end small">
            <Link to="/" className="text-decoration-none text-body-secondary">
              Cursos
            </Link>
            <Link to="/planos" className="text-decoration-none text-body-secondary">
              Planos
            </Link>
            <Link to="/comunidade" className="text-decoration-none text-body-secondary">
              Comunidade
            </Link>
          </div>
        </div>
      </div>
    </footer>
  );
}
