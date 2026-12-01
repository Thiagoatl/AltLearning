import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

export default function RegisterPage() {
  const [fullName, setFullName] = useState('');
  const [username, setUsername] = useState('');
  const [email, setEmail] = useState('');
  const [cpf, setCpf] = useState('');
  const [password, setPassword] = useState('');
  const [headline, setHeadline] = useState('');
  const [bio, setBio] = useState('');
  const [avatarFile, setAvatarFile] = useState(null);
  const [previewUrl, setPreviewUrl] = useState('');
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);

  const { register } = useAuth();
  const navigate = useNavigate();

  const handlePhotoChange = (e) => {
    const file = e.target.files?.[0];
    if (!file) return;
    setAvatarFile(file);
    setPreviewUrl(URL.createObjectURL(file));
  };

  const handleCpfChange = (val) => {
    const digits = val.replace(/\D/g, '').slice(0, 11);
    const formatted = digits
      .replace(/(\d{3})(\d)/, '$1.$2')
      .replace(/(\d{3})(\d)/, '$1.$2')
      .replace(/(\d{3})(\d{1,2})$/, '$1-$2');
    setCpf(formatted);
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');
    setLoading(true);
    try {
      const fd = new FormData();
      fd.append('fullName', fullName);
      fd.append('username', username);
      fd.append('email', email);
      fd.append('cpf', cpf);
      fd.append('password', password);
      fd.append('headline', headline);
      fd.append('bio', bio);
      if (avatarFile) fd.append('avatar', avatarFile);

      const createdUser = await register(fd);
      navigate(`/perfil/${createdUser.username}`);
    } catch (err) {
      setError(err?.response?.data?.message || 'Erro ao criar conta.');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="container py-5" style={{ maxWidth: 560 }}>
      <div className="card border rounded-4 shadow-sm p-4">
        <h2 className="fw-bold mb-1">Criar Conta</h2>
        <p className="text-body-secondary small mb-4">
          Monte seu perfil social na AltLearning. Seu CPF será sua chave de cobrança no <strong>AltPay</strong>.
        </p>

        {error && <div className="alert alert-danger py-2 small">{error}</div>}

        <form onSubmit={handleSubmit} className="d-flex flex-column gap-3">
          <div className="d-flex align-items-center gap-3">
            <img
              src={previewUrl || '/images/default-avatar.svg'}
              alt="Preview"
              className="alt-avatar"
              width={72}
              height={72}
            />
            <div>
              <label className="btn btn-sm btn-outline-primary mb-1">
                <i className="bi bi-camera me-1"></i>Escolher foto de perfil
                <input
                  type="file"
                  accept="image/*"
                  className="d-none"
                  onChange={handlePhotoChange}
                />
              </label>
              <div className="small text-body-secondary">Opcional • PNG ou JPG</div>
            </div>
          </div>

          <div className="row g-3">
            <div className="col-md-6">
              <label className="form-label">Nome completo</label>
              <input
                className="form-control"
                value={fullName}
                onChange={(e) => setFullName(e.target.value)}
                required
              />
            </div>
            <div className="col-md-6">
              <label className="form-label">Usuário (perfil público)</label>
              <div className="input-group">
                <span className="input-group-text">@</span>
                <input
                  className="form-control"
                  placeholder="seunome"
                  value={username}
                  onChange={(e) => setUsername(e.target.value)}
                  required
                />
              </div>
            </div>
          </div>

          <div className="row g-3">
            <div className="col-md-6">
              <label className="form-label">E-mail</label>
              <input
                type="email"
                className="form-control"
                value={email}
                onChange={(e) => setEmail(e.target.value)}
                required
              />
            </div>
            <div className="col-md-6">
              <label className="form-label">CPF (chave AltPay)</label>
              <input
                className="form-control font-monospace"
                placeholder="000.000.000-00"
                value={cpf}
                onChange={(e) => handleCpfChange(e.target.value)}
                required
              />
            </div>
          </div>

          <div>
            <label className="form-label">Senha</label>
            <input
              type="password"
              className="form-control"
              minLength={6}
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              required
            />
          </div>

          <div>
            <label className="form-label">Título no perfil</label>
            <input
              className="form-control"
              placeholder="Ex: Estudante Full-Stack C# & React"
              value={headline}
              onChange={(e) => setHeadline(e.target.value)}
            />
          </div>

          <div>
            <label className="form-label">Bio curta</label>
            <textarea
              className="form-control"
              rows={2}
              placeholder="Conte um pouco sobre o que você está estudando..."
              value={bio}
              onChange={(e) => setBio(e.target.value)}
            />
          </div>

          <button type="submit" className="btn alt-btn-gradient py-2 mt-1" disabled={loading}>
            {loading ? 'Criando conta...' : 'Criar conta'}
          </button>
        </form>

        <div className="text-center small text-body-secondary mt-4">
          Já possui conta?{' '}
          <Link to="/entrar" className="text-decoration-none fw-semibold">
            Entrar
          </Link>
        </div>
      </div>
    </div>
  );
}
