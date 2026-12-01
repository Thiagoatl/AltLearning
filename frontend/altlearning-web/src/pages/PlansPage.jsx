import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import api, { formatCurrency } from '../services/api';
import { useAuth } from '../context/AuthContext';

export default function PlansPage() {
  const [plans, setPlans] = useState([]);
  const [loading, setLoading] = useState(true);
  const [submittingId, setSubmittingId] = useState(null);
  const [cancelling, setCancelling] = useState(false);
  const [feedback, setFeedback] = useState(null);
  const { user, activeSubscription, refreshMe } = useAuth();
  const navigate = useNavigate();

  useEffect(() => {
    api
      .get('/plans')
      .then((res) => setPlans(res.data))
      .finally(() => setLoading(false));
  }, []);

  const handleSubscribe = async (plan) => {
    if (!user) {
      navigate('/entrar');
      return;
    }

    setSubmittingId(plan.id);
    setFeedback(null);
    try {
      const { data } = await api.post('/checkout/subscription', {
        planId: plan.id,
      });

      if (data.checkoutUrl) {
        window.location.href = data.checkoutUrl;
        return;
      }

      await refreshMe();
      setFeedback({
        type: 'success',
        text: `Assinatura "${data.planName}" ativada (${data.gateway})! Referência: ${data.externalSubscriptionId}`,
      });
    } catch (err) {
      setFeedback({
        type: 'danger',
        text: err?.response?.data?.message || 'Erro ao iniciar assinatura.',
      });
    } finally {
      setSubmittingId(null);
    }
  };

  const handleCancel = async () => {
    setCancelling(true);
    setFeedback(null);
    try {
      await api.post('/checkout/subscription/cancel');
      await refreshMe();
      setFeedback({ type: 'info', text: 'Sua assinatura foi cancelada.' });
    } catch (err) {
      setFeedback({
        type: 'danger',
        text: err?.response?.data?.message || 'Erro ao cancelar assinatura.',
      });
    } finally {
      setCancelling(false);
    }
  };

  const currentPrice = Number(activeSubscription?.planPrice || 0);

  return (
    <div className="container py-5">
      <div className="text-center mx-auto mb-5" style={{ maxWidth: 700 }}>
        <span className="badge rounded-pill bg-primary-subtle text-primary-emphasis px-3 py-2 mb-2">
          <i className="bi bi-stars me-1"></i>Assinaturas & Upgrades — AltLearning
        </span>
        <h1 className="fw-bold mb-2">Escolha seu plano ou faça upgrade pagando só a diferença</h1>
        <p className="text-body-secondary">
          Ao assinar ou fazer upgrade, você é redirecionado ao <strong>AltPay</strong> usando seu CPF como chave de cobrança.
        </p>
      </div>

      {activeSubscription && (
        <div className="alert alert-info d-flex align-items-center justify-content-between flex-wrap gap-2 mb-4">
          <div>
            <i className="bi bi-patch-check-fill me-2"></i>
            Seu plano atual: <strong>{activeSubscription.planName}</strong> (ativo até{' '}
            {new Date(activeSubscription.expiresAt).toLocaleDateString('pt-BR')}) — você pode fazer upgrade para planos superiores pagando apenas a diferença!
          </div>
          <button
            type="button"
            className="btn btn-sm btn-outline-danger"
            onClick={handleCancel}
            disabled={cancelling}
          >
            {cancelling ? 'Cancelando...' : 'Cancelar assinatura'}
          </button>
        </div>
      )}

      {feedback && (
        <div className={`alert alert-${feedback.type} mb-4`}>{feedback.text}</div>
      )}

      {loading ? (
        <div className="text-center py-5">
          <div className="spinner-border text-primary" />
        </div>
      ) : (
        <div className="row g-4 align-items-stretch">
          {plans.map((plan) => {
            const isCurrent = activeSubscription?.planCode === plan.code;
            const isUpgrade = activeSubscription && !isCurrent && Number(plan.price) > currentPrice;
            const upgradeDiff = isUpgrade ? Math.max(1, Number(plan.price) - currentPrice) : Number(plan.price);

            return (
              <div className="col-md-6 col-xl-3" key={plan.id}>
                <div
                  className={`card h-100 rounded-4 p-4 d-flex flex-column ${
                    plan.isHighlighted ? 'alt-plan-highlighted' : 'border'
                  }`}
                >
                  <div className="d-flex justify-content-between align-items-center mb-3">
                    <span
                      className={`badge rounded-pill ${
                        isUpgrade
                          ? 'bg-success-subtle text-success-emphasis'
                          : 'bg-primary-subtle text-primary-emphasis'
                      }`}
                    >
                      {isUpgrade ? 'Upgrade com desconto' : plan.badge}
                    </span>
                    <small className="text-body-secondary">{plan.billingCycle}</small>
                  </div>

                  <h3 className="fw-bold">{plan.name}</h3>
                  <p className="text-body-secondary small">{plan.description}</p>

                  <div className="my-3">
                    {isUpgrade ? (
                      <>
                        <div className="text-body-secondary text-decoration-line-through small">
                          De {formatCurrency(plan.price)}
                        </div>
                        <span className="display-6 fw-bold text-success">{formatCurrency(upgradeDiff)}</span>
                        <div className="small text-success fw-medium">
                          Pague apenas a diferença do seu plano atual
                        </div>
                      </>
                    ) : (
                      <>
                        <span className="display-6 fw-bold">{formatCurrency(plan.price)}</span>
                        <span className="text-body-secondary small"> / {plan.durationDays} dias</span>
                      </>
                    )}
                  </div>

                  <ul className="list-unstyled d-flex flex-column gap-2 small mb-4 flex-grow-1">
                    {(plan.features || []).map((feat, i) => (
                      <li key={i} className="d-flex align-items-start gap-2">
                        <i className="bi bi-check-circle-fill text-success mt-1"></i>
                        <span>{feat}</span>
                      </li>
                    ))}
                  </ul>

                  <button
                    type="button"
                    className={`btn w-100 py-2 ${
                      isUpgrade
                        ? 'btn-success'
                        : plan.isHighlighted
                        ? 'alt-btn-gradient'
                        : 'btn-outline-primary'
                    }`}
                    disabled={submittingId === plan.id || isCurrent}
                    onClick={() => handleSubscribe(plan)}
                  >
                    {submittingId === plan.id
                      ? 'Redirecionando ao AltPay...'
                      : isCurrent
                      ? 'Plano Atual'
                      : isUpgrade
                      ? `Fazer Upgrade (${formatCurrency(upgradeDiff)})`
                      : `Assinar no AltPay`}
                  </button>
                </div>
              </div>
            );
          })}
        </div>
      )}
    </div>
  );
}
