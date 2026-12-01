import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import api, { formatCurrency } from '../services/api';
import { useAuth } from '../context/AuthContext';

export default function OrdersPage() {
  const { user } = useAuth();
  const [orders, setOrders] = useState([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    if (!user) {
      setLoading(false);
      return;
    }
    api
      .get('/orders/me')
      .then((res) => setOrders(res.data))
      .finally(() => setLoading(false));
  }, [user]);

  if (!user) {
    return (
      <div className="container py-5 text-center">
        <h3>Faça login para ver seus pedidos</h3>
        <Link to="/entrar" className="btn alt-btn-gradient mt-3">
          Entrar
        </Link>
      </div>
    );
  }

  const badgeForStatus = (status) => {
    if (status === 'Paid') return 'bg-success-subtle text-success-emphasis';
    if (status === 'Pending') return 'bg-warning-subtle text-warning-emphasis';
    return 'bg-danger-subtle text-danger-emphasis';
  };

  return (
    <div className="container py-5" style={{ maxWidth: 880 }}>
      <h1 className="fw-bold mb-1">Meus Pedidos & Recibos</h1>
      <p className="text-body-secondary mb-4">
        Histórico de compras de cursos e assinaturas processadas via AltPay.
      </p>

      {loading ? (
        <div className="text-center py-5">
          <div className="spinner-border text-primary" />
        </div>
      ) : orders.length === 0 ? (
        <div className="card border rounded-4 p-5 text-center text-body-secondary">
          Você ainda não fez nenhuma compra.
        </div>
      ) : (
        <div className="d-flex flex-column gap-3">
          {orders.map((o) => (
            <div className="card border rounded-4 p-4" key={o.id}>
              <div className="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-3">
                <div>
                  <span className={`badge ${badgeForStatus(o.status)} me-2`}>{o.status}</span>
                  <small className="text-body-secondary">
                    {new Date(o.createdAt).toLocaleString('pt-BR')} • {o.paymentMethod}
                  </small>
                </div>
                <div className="fw-bold fs-5">{formatCurrency(o.totalAmount)}</div>
              </div>

              <ul className="list-unstyled mb-2 small">
                {o.items.map((item, idx) => (
                  <li key={idx} className="d-flex justify-content-between py-1 border-top">
                    <span>{item.title}</span>
                    <span className="text-body-secondary">{formatCurrency(item.price)}</span>
                  </li>
                ))}
              </ul>

              {o.externalPaymentId && (
                <small className="text-body-secondary">
                  Ref. AltPay: <code>{o.externalPaymentId}</code>
                </small>
              )}
            </div>
          ))}
        </div>
      )}
    </div>
  );
}
