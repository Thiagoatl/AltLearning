import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

export default function LoginPage() {
  const [email, setEmail] = useState('ana@altlearning.dev');
  const [password, setPassword] = useState('123456');
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);
  const { login } = useAuth();
  const navigate = useNavigate();

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');
    setLoading(true);
    try {
      const loggedUser = await login(email, password);
      navigate(`/perfil/${loggedUser.username}`);
    } catch (err) {
      setError(err?.response?.data?.message || 'Erro ao entrar.');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="container py-5" style={{ maxWidth: 460 }}>
      <div className="card border rounded-4 shadow-sm p-4">
        <h2 className="fw-bold mb-1">Entrar na AltLearning</h2>
        <p className="text-body-secondary small mb-4">
          Conta demo pré-preenchida para testes rápidos (<code>ana@altlearning.dev</code> / <code>123456</code>).
        </p>

        {error && <div className="alert alert-danger py-2 small">{error}</div>}

        <form onSubmit={handleSubmit} className="d-flex flex-column gap-3">
          <div>
            <label className="form-label">E-mail</label>
            <input
              type="email"
              className="form-control"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              required
            />
          </div>

          <div>
            <label className="form-label">Senha</label>
            <input
              type="password"
              className="form-control"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              required
            />
          </div>

          <button type="submit" className="btn alt-btn-gradient py-2 mt-1" disabled={loading}>
            {loading ? 'Entrando...' : 'Entrar'}
          </button>
        </form>

        <div className="text-center small text-body-secondary mt-4">
          Ainda não tem conta?{' '}
          <Link to="/cadastro" className="text-decoration-none fw-semibold">
            Criar conta com perfil social
          </Link>
        </div>
      </div>
    </div>
  );
}
