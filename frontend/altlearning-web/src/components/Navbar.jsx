import { Link, NavLink, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { useCart } from '../context/CartContext';
import { useTheme } from '../context/ThemeContext';

const ALTPAY_WEB_URL = import.meta.env.VITE_ALTPAY_WEB_URL || 'http://localhost:5174';

export default function Navbar() {
  const { user, activeSubscription, logout } = useAuth();
  const { items, setIsOpen } = useCart();
  const { themeMode, setThemeMode } = useTheme();
  const navigate = useNavigate();

  const themeIcon =
    themeMode === 'dark'
      ? 'bi-moon-stars-fill'
      : themeMode === 'light'
      ? 'bi-sun-fill'
      : 'bi-circle-half';

  const handleLogout = () => {
    logout();
    navigate('/');
  };

  return (
    <nav className="navbar navbar-expand-lg sticky-top bg-body border-bottom py-2">
      <div className="container">
        <Link className="navbar-brand fw-bold fs-4 d-flex align-items-center gap-2" to="/">
          <span
            className="d-inline-flex align-items-center justify-content-center rounded-3 text-white"
            style={{
              width: 34,
              height: 34,
              background: 'var(--alt-gradient)',
            }}
          >
            <i className="bi bi-mortarboard-fill fs-5"></i>
          </span>
          <span className="alt-brand-gradient">AltLearning</span>
        </Link>

        <div className="d-flex align-items-center gap-2 d-lg-none">
          <button
            type="button"
            className="btn btn-outline-secondary position-relative"
            onClick={() => setIsOpen(true)}
            aria-label="Abrir carrinho"
          >
            <i className="bi bi-cart3"></i>
            {items.length > 0 && (
              <span className="position-absolute top-0 start-100 translate-middle badge rounded-pill bg-primary">
                {items.length}
              </span>
            )}
          </button>

          <button
            className="navbar-toggler"
            type="button"
            data-bs-toggle="collapse"
            data-bs-target="#altNavbar"
            aria-controls="altNavbar"
            aria-expanded="false"
            aria-label="Alternar navegação"
          >
            <span className="navbar-toggler-icon"></span>
          </button>
        </div>

        <div className="collapse navbar-collapse" id="altNavbar">
          <ul className="navbar-nav me-auto mb-2 mb-lg-0 ms-lg-3 gap-lg-1">
            <li className="nav-item">
              <NavLink className="nav-link fw-medium" to="/" end>
                <i className="bi bi-grid me-1"></i>Cursos
              </NavLink>
            </li>
            <li className="nav-item">
              <NavLink className="nav-link fw-medium" to="/planos">
                <i className="bi bi-stars me-1"></i>Planos de Assinatura
              </NavLink>
            </li>
            <li className="nav-item">
              <NavLink className="nav-link fw-medium" to="/comunidade">
                <i className="bi bi-people me-1"></i>Comunidade
              </NavLink>
            </li>
          </ul>

          <div className="d-flex flex-column flex-lg-row align-items-stretch align-items-lg-center gap-2 mt-2 mt-lg-0">
            <div className="dropdown">
              <button
                className="btn btn-outline-secondary dropdown-toggle w-100"
                type="button"
                data-bs-toggle="dropdown"
                aria-expanded="false"
                title="Tema de aparência"
              >
                <i className={`bi ${themeIcon} me-1`}></i>
                <span className="d-lg-none">
                  {themeMode === 'system'
                    ? 'Tema: Sistema'
                    : themeMode === 'dark'
                    ? 'Tema: Escuro'
                    : 'Tema: Claro'}
                </span>
              </button>
              <ul className="dropdown-menu dropdown-menu-end">
                <li>
                  <button
                    className={`dropdown-item d-flex align-items-center gap-2 ${
                      themeMode === 'system' ? 'active' : ''
                    }`}
                    onClick={() => setThemeMode('system')}
                  >
                    <i className="bi bi-circle-half"></i> Padrão do sistema
                  </button>
                </li>
                <li>
                  <button
                    className={`dropdown-item d-flex align-items-center gap-2 ${
                      themeMode === 'light' ? 'active' : ''
                    }`}
                    onClick={() => setThemeMode('light')}
                  >
                    <i className="bi bi-sun-fill"></i> Claro
                  </button>
                </li>
                <li>
                  <button
                    className={`dropdown-item d-flex align-items-center gap-2 ${
                      themeMode === 'dark' ? 'active' : ''
                    }`}
                    onClick={() => setThemeMode('dark')}
                  >
                    <i className="bi bi-moon-stars-fill"></i> Escuro
                  </button>
                </li>
              </ul>
            </div>

            <button
              type="button"
              className="btn btn-outline-secondary position-relative d-none d-lg-inline-flex align-items-center gap-1"
              onClick={() => setIsOpen(true)}
            >
              <i className="bi bi-cart3"></i>
              <span>Carrinho</span>
              {items.length > 0 && (
                <span className="badge rounded-pill bg-primary ms-1">{items.length}</span>
              )}
            </button>

            {user ? (
              <div className="dropdown">
                <button
                  className="btn btn-outline-secondary dropdown-toggle d-flex align-items-center gap-2 w-100"
                  type="button"
                  data-bs-toggle="dropdown"
                  aria-expanded="false"
                >
                  <img
                    src={user.avatarUrl || '/images/default-avatar.svg'}
                    alt={user.fullName}
                    className="alt-avatar"
                    width={26}
                    height={26}
                  />
                  <span className="text-truncate" style={{ maxWidth: 130 }}>
                    {user.fullName.split(' ')[0]}
                  </span>
                  {activeSubscription && (
                    <span className="badge bg-primary-subtle text-primary-emphasis">
                      PRO
                    </span>
                  )}
                </button>
                <ul className="dropdown-menu dropdown-menu-end">
                  <li>
                    <Link className="dropdown-item" to={`/perfil/${user.username}`}>
                      <i className="bi bi-person-badge me-2"></i>Meu Perfil Social
                    </Link>
                  </li>
                  <li>
                    <Link className="dropdown-item" to="/meus-pedidos">
                      <i className="bi bi-receipt me-2"></i>Meus Pedidos
                    </Link>
                  </li>
                  <li>
                    <a
                      className="dropdown-item"
                      href={`${ALTPAY_WEB_URL}/cliente/${user.cpf || '12345678901'}`}
                      target="_blank"
                      rel="noreferrer"
                    >
                      <i className="bi bi-wallet2 me-2"></i>Minhas Contas (AltPay)
                    </a>
                  </li>
                  <li>
                    <Link className="dropdown-item" to="/checkout">
                      <i className="bi bi-credit-card me-2"></i>Checkout ({items.length})
                    </Link>
                  </li>
                  <li>
                    <hr className="dropdown-divider" />
                  </li>
                  <li>
                    <button className="dropdown-item text-danger" onClick={handleLogout}>
                      <i className="bi bi-box-arrow-right me-2"></i>Sair
                    </button>
                  </li>
                </ul>
              </div>
            ) : (
              <div className="d-flex gap-2">
                <Link className="btn btn-outline-primary flex-fill" to="/entrar">
                  Entrar
                </Link>
                <Link className="btn alt-btn-gradient flex-fill" to="/cadastro">
                  Criar conta
                </Link>
              </div>
            )}
          </div>
        </div>
      </div>
    </nav>
  );
}
