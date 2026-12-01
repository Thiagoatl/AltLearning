import { useNavigate } from 'react-router-dom';
import { useCart } from '../context/CartContext';
import { formatCurrency } from '../services/api';

export default function CartOffcanvas() {
  const { items, total, isOpen, setIsOpen, removeFromCart, clearCart } = useCart();
  const navigate = useNavigate();

  if (!isOpen) return null;

  const goToCheckout = () => {
    setIsOpen(false);
    navigate('/checkout');
  };

  return (
    <>
      <div className="alt-cart-backdrop" onClick={() => setIsOpen(false)} />
      <aside className="alt-cart-drawer bg-body border-start">
        <div className="d-flex align-items-center justify-content-between p-3 border-bottom">
          <h5 className="mb-0 fw-bold d-flex align-items-center gap-2">
            <i className="bi bi-cart3 text-primary"></i>
            Seu Carrinho
            <span className="badge rounded-pill bg-primary-subtle text-primary-emphasis">
              {items.length}
            </span>
          </h5>
          <button
            type="button"
            className="btn-close"
            aria-label="Fechar"
            onClick={() => setIsOpen(false)}
          />
        </div>

        <div className="flex-grow-1 overflow-auto p-3">
          {items.length === 0 ? (
            <div className="text-center py-5 text-body-secondary">
              <i className="bi bi-bag-x display-4 d-block mb-3 opacity-50"></i>
              <p className="mb-1 fw-medium">Seu carrinho está vazio</p>
              <small>Adicione cursos do catálogo ou escolha um plano de assinatura.</small>
            </div>
          ) : (
            <div className="d-flex flex-column gap-3">
              {items.map((item) => (
                <div
                  key={item.courseId}
                  className="d-flex gap-3 p-2 rounded-3 border bg-body-tertiary align-items-center"
                >
                  <img
                    src={item.thumbnailUrl}
                    alt={item.title}
                    className="rounded-2 object-fit-cover"
                    width={72}
                    height={56}
                  />
                  <div className="flex-grow-1 min-w-0">
                    <div className="fw-semibold small text-truncate">{item.title}</div>
                    <div className="text-body-secondary" style={{ fontSize: '0.78rem' }}>
                      {item.instructorName}
                    </div>
                    <div className="fw-bold text-primary small mt-1">
                      {formatCurrency(item.price)}
                    </div>
                  </div>
                  <button
                    type="button"
                    className="btn btn-sm btn-outline-danger"
                    title="Remover do carrinho"
                    onClick={() => removeFromCart(item.courseId)}
                  >
                    <i className="bi bi-trash"></i>
                  </button>
                </div>
              ))}
            </div>
          )}
        </div>

        <div className="p-3 border-top bg-body-tertiary">
          <div className="d-flex justify-content-between align-items-center mb-3">
            <span className="text-body-secondary fw-medium">Subtotal</span>
            <span className="fs-4 fw-bold">{formatCurrency(total)}</span>
          </div>

          <button
            type="button"
            className="btn alt-btn-gradient w-100 py-2 mb-2"
            disabled={items.length === 0}
            onClick={goToCheckout}
          >
            <i className="bi bi-shield-lock me-2"></i>
            Finalizar com AltPay
          </button>

          {items.length > 0 && (
            <button
              type="button"
              className="btn btn-link btn-sm text-decoration-none text-body-secondary w-100"
              onClick={clearCart}
            >
              Limpar carrinho
            </button>
          )}
        </div>
      </aside>
    </>
  );
}
