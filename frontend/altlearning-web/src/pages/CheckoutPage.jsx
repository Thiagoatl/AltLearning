import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import api, { formatCurrency } from '../services/api';
import { useAuth } from '../context/AuthContext';
import { useCart } from '../context/CartContext';

const ALTPAY_WEB_URL = import.meta.env.VITE_ALTPAY_WEB_URL || 'http://localhost:5174';

export default function CheckoutPage() {
  const { user } = useAuth();
  const { items, total, removeFromCart } = useCart();
  const [processing, setProcessing] = useState(false);
  const [error, setError] = useState('');
  const navigate = useNavigate();

  const handleRedirectToAltPay = async () => {
    if (!user) {
      navigate('/entrar');
      return;
    }

    setProcessing(true);
    setError('');
    try {
      const { data } = await api.post('/checkout/courses', {});
      if (data.checkoutUrl) {
        window.location.href = data.checkoutUrl;
        return;
      }
      navigate('/meus-pedidos');
    } catch (err) {
      setError(err?.response?.data?.message || 'Erro ao iniciar cobrança no AltPay.');
    } finally {
      setProcessing(false);
    }
  };

  return (
    <div className="container py-5">
      <h1 className="fw-bold mb-1">Resumo do Carrinho</h1>
      <p className="text-body-secondary mb-4">
        Ao prosseguir, você será redirecionado ao ambiente seguro do <strong>AltPay</strong> usando seu CPF para pagar com Cartão ou PIX.
      </p>

      {error && <div className="alert alert-danger">{error}</div>}

      {items.length === 0 ? (
        <div className="card border rounded-4 p-5 text-center">
          <p className="text-body-secondary mb-3">Seu carrinho está vazio no momento.</p>
          <div>
            <Link to="/" className="btn alt-btn-gradient">
              Explorar cursos
            </Link>
          </div>
        </div>
      ) : (
        <div className="row g-4">
          <div className="col-lg-7">
            <div className="card border rounded-4 p-4">
              <h5 className="fw-bold mb-3">Cursos Selecionados ({items.length})</h5>
              <div className="d-flex flex-column gap-3">
                {items.map((item) => (
                  <div
                    key={item.courseId}
                    className="d-flex align-items-center gap-3 pb-3 border-bottom"
                  >
                    <img
                      src={item.thumbnailUrl}
                      alt={item.title}
                      className="rounded-3 object-fit-cover"
                      width={88}
                      height={60}
                    />
                    <div className="flex-grow-1">
                      <div className="fw-semibold">{item.title}</div>
                      <small className="text-body-secondary">{item.instructorName}</small>
                    </div>
                    <div className="fw-bold">{formatCurrency(item.price)}</div>
                    <button
                      type="button"
                      className="btn btn-sm btn-outline-danger"
                      onClick={() => removeFromCart(item.courseId)}
                    >
                      <i className="bi bi-trash"></i>
                    </button>
                  </div>
                ))}
              </div>
            </div>
          </div>

          <div className="col-lg-5">
            <div className="card border rounded-4 p-4 bg-body-tertiary">
              <h5 className="fw-bold mb-3">Pagamento via AltPay</h5>

              {user && (
                <div className="small text-body-secondary mb-3 p-2 rounded bg-body border">
                  <div><strong>Pagador:</strong> {user.fullName}</div>
                  <div><strong>CPF de cobrança:</strong> <code>{user.cpf || '12345678901'}</code></div>
                </div>
              )}

              <div className="d-flex justify-content-between mb-2">
                <span className="text-body-secondary">Cursos ({items.length})</span>
                <span>{formatCurrency(total)}</span>
              </div>
              <div className="d-flex justify-content-between mb-3 pb-3 border-bottom">
                <span className="text-body-secondary">Processamento</span>
                <span className="text-success fw-semibold">AltPay Checkout</span>
              </div>
              <div className="d-flex justify-content-between fs-4 fw-bold mb-4">
                <span>Total</span>
                <span>{formatCurrency(total)}</span>
              </div>

              <button
                type="button"
                className="btn alt-btn-gradient w-100 py-2 mb-2"
                disabled={processing}
                onClick={handleRedirectToAltPay}
              >
                <i className="bi bi-wallet2 me-2"></i>
                {processing
                  ? 'Redirecionando ao AltPay...'
                  : user
                  ? `Ir para o AltPay (${formatCurrency(total)})`
                  : 'Entrar para pagar no AltPay'}
              </button>

              {user?.cpf && (
                <a
                  href={`${ALTPAY_WEB_URL}/cliente/${user.cpf}`}
                  target="_blank"
                  rel="noreferrer"
                  className="btn btn-outline-secondary btn-sm w-100"
                >
                  <i className="bi bi-person-vcard me-1"></i>Ver minhas contas em aberto no AltPay
                </a>
              )}
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
