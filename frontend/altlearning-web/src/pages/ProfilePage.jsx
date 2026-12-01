import { useEffect, useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import api from '../services/api';
import { useAuth } from '../context/AuthContext';

export default function ProfilePage() {
  const { username } = useParams();
  const { user, refreshMe } = useAuth();
  const navigate = useNavigate();
  const [profile, setProfile] = useState(null);
  const [loading, setLoading] = useState(true);
  const [editing, setEditing] = useState(false);
  const [saving, setSaving] = useState(false);
  const [uploadingAvatar, setUploadingAvatar] = useState(false);
  const [togglingFollow, setTogglingFollow] = useState(false);
  const [form, setForm] = useState({
    fullName: '',
    headline: '',
    bio: '',
    location: '',
    gitHubUrl: '',
    linkedInUrl: '',
    websiteUrl: '',
  });

  const isOwner = user && profile && user.username === profile.username;

  const loadProfile = async () => {
    setLoading(true);
    try {
      const { data } = await api.get(`/profiles/${username}`);
      setProfile(data);
      setForm({
        fullName: data.fullName || '',
        headline: data.headline || '',
        bio: data.bio || '',
        location: data.location || '',
        gitHubUrl: data.gitHubUrl || '',
        linkedInUrl: data.linkedInUrl || '',
        websiteUrl: data.websiteUrl || '',
      });
    } catch {
      setProfile(null);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadProfile();
  }, [username]);

  const handleSave = async (e) => {
    e.preventDefault();
    setSaving(true);
    try {
      await api.put('/profiles/me', form);
      await loadProfile();
      await refreshMe();
      setEditing(false);
    } finally {
      setSaving(false);
    }
  };

  const handleAvatarChange = async (e) => {
    const file = e.target.files?.[0];
    if (!file) return;
    setUploadingAvatar(true);
    try {
      const fd = new FormData();
      fd.append('avatar', file);
      await api.post('/profiles/me/avatar', fd, {
        headers: { 'Content-Type': 'multipart/form-data' },
      });
      await loadProfile();
      await refreshMe();
    } finally {
      setUploadingAvatar(false);
    }
  };

  const handleFollowToggle = async () => {
    if (!user) {
      navigate('/entrar');
      return;
    }
    setTogglingFollow(true);
    try {
      const { data } = await api.post(`/profiles/${profile.username}/follow`);
      setProfile((prev) => ({
        ...prev,
        isFollowing: data.isFollowing,
        followersCount: data.followersCount,
      }));
    } finally {
      setTogglingFollow(false);
    }
  };

  if (loading) {
    return (
      <div className="container py-5 text-center">
        <div className="spinner-border text-primary" />
      </div>
    );
  }

  if (!profile) {
    return (
      <div className="container py-5 text-center">
        <h3>Perfil não encontrado</h3>
        <Link to="/comunidade" className="btn btn-primary mt-3">
          Ver comunidade
        </Link>
      </div>
    );
  }

  return (
    <div className="container py-5">
      <div className="card border rounded-4 shadow-sm overflow-hidden mb-4">
        <div className="alt-profile-cover" />
        <div className="card-body px-4 pb-4">
          <div className="d-flex flex-column flex-md-row align-items-md-end justify-content-between gap-3" style={{ marginTop: -64 }}>
            <div className="d-flex align-items-end gap-3">
              <div className="position-relative">
                <img
                  src={profile.avatarUrl || '/images/default-avatar.svg'}
                  alt={profile.fullName}
                  className="alt-avatar bg-body"
                  width={112}
                  height={112}
                  style={{ borderWidth: 4 }}
                />
                {isOwner && (
                  <label
                    className="btn btn-sm btn-primary rounded-circle position-absolute bottom-0 end-0"
                    title="Alterar foto de perfil"
                    style={{ width: 34, height: 34, padding: 0, lineHeight: '32px' }}
                  >
                    <i className={`bi ${uploadingAvatar ? 'bi-hourglass-split' : 'bi-camera-fill'}`}></i>
                    <input
                      type="file"
                      accept="image/*"
                      className="d-none"
                      onChange={handleAvatarChange}
                      disabled={uploadingAvatar}
                    />
                  </label>
                )}
              </div>

              <div className="pb-1">
                <div className="d-flex align-items-center gap-2 flex-wrap">
                  <h2 className="fw-bold mb-0">{profile.fullName}</h2>
                  {profile.activePlan && (
                    <span className="badge bg-primary">{profile.activePlan.name}</span>
                  )}
                </div>
                <div className="text-body-secondary">
                  @{profile.username} • <strong>{profile.followersCount || 0}</strong> seguidores •{' '}
                  <strong>{profile.followingCount || 0}</strong> seguindo
                </div>
              </div>
            </div>

            {isOwner ? (
              <button
                type="button"
                className="btn btn-outline-primary"
                onClick={() => setEditing(!editing)}
              >
                <i className="bi bi-pencil-square me-1"></i>
                {editing ? 'Cancelar edição' : 'Editar perfil'}
              </button>
            ) : (
              <button
                type="button"
                className={`btn ${profile.isFollowing ? 'btn-outline-secondary' : 'alt-btn-gradient'} px-4`}
                onClick={handleFollowToggle}
                disabled={togglingFollow}
              >
                <i className={`bi ${profile.isFollowing ? 'bi-person-check-fill' : 'bi-person-plus-fill'} me-1`}></i>
                {profile.isFollowing ? 'Seguindo' : 'Seguir'}
              </button>
            )}
          </div>

          {!editing ? (
            <div className="mt-4">
              {profile.headline && <p className="fw-semibold fs-5 mb-2">{profile.headline}</p>}
              <p className="text-body-secondary mb-3">
                {profile.bio || 'Ainda sem biografia.'}
              </p>

              <div className="d-flex flex-wrap gap-3 small text-body-secondary">
                {profile.location && (
                  <span>
                    <i className="bi bi-geo-alt me-1"></i>
                    {profile.location}
                  </span>
                )}
                <span>
                  <i className="bi bi-calendar3 me-1"></i>
                  Membro desde {new Date(profile.createdAt).toLocaleDateString('pt-BR')}
                </span>
                {profile.gitHubUrl && (
                  <a href={profile.gitHubUrl} target="_blank" rel="noreferrer" className="text-decoration-none">
                    <i className="bi bi-github me-1"></i>GitHub
                  </a>
                )}
                {profile.linkedInUrl && (
                  <a href={profile.linkedInUrl} target="_blank" rel="noreferrer" className="text-decoration-none">
                    <i className="bi bi-linkedin me-1"></i>LinkedIn
                  </a>
                )}
                {profile.websiteUrl && (
                  <a href={profile.websiteUrl} target="_blank" rel="noreferrer" className="text-decoration-none">
                    <i className="bi bi-globe me-1"></i>Website
                  </a>
                )}
              </div>
            </div>
          ) : (
            <form onSubmit={handleSave} className="mt-4 pt-3 border-top">
              <div className="row g-3">
                <div className="col-md-6">
                  <label className="form-label">Nome completo</label>
                  <input
                    className="form-control"
                    value={form.fullName}
                    onChange={(e) => setForm({ ...form, fullName: e.target.value })}
                    required
                  />
                </div>
                <div className="col-md-6">
                  <label className="form-label">Título / Cargo</label>
                  <input
                    className="form-control"
                    placeholder="Ex: Dev Full-Stack C# & React"
                    value={form.headline}
                    onChange={(e) => setForm({ ...form, headline: e.target.value })}
                  />
                </div>
                <div className="col-12">
                  <label className="form-label">Bio</label>
                  <textarea
                    className="form-control"
                    rows={3}
                    value={form.bio}
                    onChange={(e) => setForm({ ...form, bio: e.target.value })}
                  />
                </div>
                <div className="col-md-4">
                  <label className="form-label">Localização</label>
                  <input
                    className="form-control"
                    placeholder="Cidade, UF"
                    value={form.location}
                    onChange={(e) => setForm({ ...form, location: e.target.value })}
                  />
                </div>
                <div className="col-md-4">
                  <label className="form-label">GitHub URL</label>
                  <input
                    className="form-control"
                    value={form.gitHubUrl}
                    onChange={(e) => setForm({ ...form, gitHubUrl: e.target.value })}
                  />
                </div>
                <div className="col-md-4">
                  <label className="form-label">LinkedIn URL</label>
                  <input
                    className="form-control"
                    value={form.linkedInUrl}
                    onChange={(e) => setForm({ ...form, linkedInUrl: e.target.value })}
                  />
                </div>
              </div>
              <div className="mt-3 d-flex justify-content-end">
                <button type="submit" className="btn alt-btn-gradient px-4" disabled={saving}>
                  {saving ? 'Salvando...' : 'Salvar alterações'}
                </button>
              </div>
            </form>
          )}
        </div>
      </div>

      <h4 className="fw-bold mb-3">Cursos no Perfil ({profile.courses?.length || 0})</h4>
      {!profile.courses || profile.courses.length === 0 ? (
        <div className="card border rounded-4 p-4 text-center text-body-secondary">
          Nenhum curso adquirido ainda.{' '}
          <Link to="/" className="text-decoration-none">
            Explorar catálogo
          </Link>
        </div>
      ) : (
        <div className="row g-3">
          {profile.courses.map((c) => (
            <div className="col-md-6 col-lg-4" key={c.id}>
              <Link to={`/curso/${c.slug}`} className="text-decoration-none text-body">
                <div className="card border rounded-4 overflow-hidden h-100 alt-course-card">
                  <img
                    src={c.thumbnailUrl}
                    alt={c.title}
                    className="alt-course-thumb"
                    style={{ height: 140 }}
                  />
                  <div className="card-body">
                    <span className="badge bg-primary-subtle text-primary-emphasis mb-2">
                      {c.category}
                    </span>
                    <h6 className="fw-bold mb-2">{c.title}</h6>
                    <div className="progress" style={{ height: 8 }}>
                      <div
                        className="progress-bar"
                        style={{ width: `${c.progressPercent}%` }}
                      />
                    </div>
                    <small className="text-body-secondary d-block mt-1">
                      Progresso: {c.progressPercent}%
                    </small>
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
