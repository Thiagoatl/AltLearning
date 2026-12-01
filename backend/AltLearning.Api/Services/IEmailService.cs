using System.Net;
using System.Net.Http.Json;
using System.Net.Mail;

namespace AltShop.Api.Services;

public interface IEmailService
{
    Task SendAsync(string toEmail, string toName, string subject, string htmlContent);
    Task SendWelcomeAsync(string toEmail, string toName, string username);
    Task SendOrderReceiptAsync(string toEmail, string toName, string paymentId, decimal total, string paymentMethod, IEnumerable<string> itemTitles);
    Task SendSubscriptionActivatedAsync(string toEmail, string toName, string planName, DateTime expiresAt);
}

public class BrevoEmailService(
    IConfiguration config,
    IHttpClientFactory httpClientFactory,
    ILogger<BrevoEmailService> logger) : IEmailService
{
    public async Task SendAsync(string toEmail, string toName, string subject, string htmlContent)
    {
        var senderEmail = config["Brevo:SenderEmail"] ?? config["Smtp:SenderEmail"] ?? "no-reply@altlearning.dev";
        var senderName = config["Brevo:SenderName"] ?? config["Smtp:SenderName"] ?? "AltLearning";
        var wrappedHtml = WrapLayout(subject, htmlContent);

        // 1) Prioriza Brevo REST API via HTTPS (porta 443 — funciona 100% no Render Free!)
        var apiKey = config["Brevo:ApiKey"];
        if (!string.IsNullOrWhiteSpace(apiKey))
        {
            try
            {
                var client = httpClientFactory.CreateClient("Brevo");
                client.Timeout = TimeSpan.FromSeconds(8);
                using var req = new HttpRequestMessage(HttpMethod.Post, "https://api.brevo.com/v3/smtp/email");
                req.Headers.Add("api-key", apiKey);
                req.Content = JsonContent.Create(new
                {
                    sender = new { name = senderName, email = senderEmail },
                    to = new[] { new { email = toEmail, name = toName } },
                    subject,
                    htmlContent = wrappedHtml
                });

                using var response = await client.SendAsync(req);
                if (!response.IsSuccessStatusCode)
                {
                    var body = await response.Content.ReadAsStringAsync();
                    logger.LogWarning("Falha ao enviar e-mail via Brevo API: {Status} - {Body}", response.StatusCode, body);
                }
                return;
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Erro ao enviar e-mail via Brevo HTTPS API para {Email}.", toEmail);
                return;
            }
        }

        // 2) Fallback SMTP (local) com timeout curto de 6s
        var smtpUser = config["Smtp:User"];
        var smtpPass = config["Smtp:Password"];
        if (!string.IsNullOrWhiteSpace(smtpUser) && !string.IsNullOrWhiteSpace(smtpPass))
        {
            try
            {
                var host = config["Smtp:Host"] ?? "smtp-relay.brevo.com";
                var port = int.TryParse(config["Smtp:Port"], out var p) ? p : 587;
                using var client = new SmtpClient(host, port)
                {
                    EnableSsl = true,
                    Timeout = 6000,
                    Credentials = new NetworkCredential(smtpUser, smtpPass)
                };
                using var msg = new MailMessage
                {
                    From = new MailAddress(senderEmail, senderName),
                    Subject = subject,
                    Body = wrappedHtml,
                    IsBodyHtml = true
                };
                msg.To.Add(new MailAddress(toEmail, toName));
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(6));
                await client.SendMailAsync(msg, cts.Token);
                return;
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Falha ao enviar e-mail via Brevo SMTP para {Email}.", toEmail);
            }
        }

        logger.LogInformation(
            "[AltLearning Email Dev Log] Para: {Email} ({Name}) | Assunto: {Subject}",
            toEmail, toName, subject);
    }

    public Task SendWelcomeAsync(string toEmail, string toName, string username)
    {
        var body = $"""
            <h2 style="margin:0 0 12px;color:#1e1b4b;">Bem-vindo à AltLearning, {toName}!</h2>
            <p style="color:#475569;line-height:1.6;">
              Sua conta <strong>@{username}</strong> foi criada com sucesso. Agora você já pode explorar o catálogo de cursos,
              personalizar seu perfil social e testar os planos de assinatura.
            </p>
        """;
        return SendAsync(toEmail, toName, "Bem-vindo à AltLearning!", body);
    }

    public Task SendOrderReceiptAsync(
        string toEmail,
        string toName,
        string paymentId,
        decimal total,
        string paymentMethod,
        IEnumerable<string> itemTitles)
    {
        var itemsHtml = string.Join("", itemTitles.Select(t => $"<li>{t}</li>"));
        var body = $"""
            <h2 style="margin:0 0 12px;color:#065f46;">Pagamento confirmado!</h2>
            <p style="color:#475569;">Olá, {toName}. Recebemos seu pagamento via <strong>{paymentMethod}</strong>.</p>
            <p style="color:#475569;"><strong>Referência AltPay:</strong> {paymentId}<br/>
            <strong>Total:</strong> R$ {total:F2}</p>
            <ul style="color:#334155;">{itemsHtml}</ul>
            <p style="color:#475569;">Seus cursos já estão liberados no seu perfil.</p>
        """;
        return SendAsync(toEmail, toName, "Recibo de compra — AltLearning", body);
    }

    public Task SendSubscriptionActivatedAsync(string toEmail, string toName, string planName, DateTime expiresAt)
    {
        var body = $"""
            <h2 style="margin:0 0 12px;color:#4338ca;">Assinatura {planName} ativada!</h2>
            <p style="color:#475569;">
              Olá, {toName}! Seu plano <strong>{planName}</strong> está ativo até <strong>{expiresAt:dd/MM/yyyy}</strong>.
            </p>
        """;
        return SendAsync(toEmail, toName, $"Assinatura {planName} ativada — AltLearning", body);
    }

    private static string WrapLayout(string title, string innerHtml) => $"""
        <!DOCTYPE html>
        <html lang="pt-BR">
        <body style="font-family:Inter,Segoe UI,Arial,sans-serif;background:#f8fafc;padding:24px;">
          <div style="max-width:560px;margin:0 auto;background:#ffffff;border-radius:14px;border:1px solid #e2e8f0;overflow:hidden;">
            <div style="background:linear-gradient(135deg,#6366f1,#8b5cf6,#06b6d4);padding:20px 24px;color:#fff;">
              <strong style="font-size:20px;">AltLearning</strong>
            </div>
            <div style="padding:24px;">
              {innerHtml}
            </div>
            <div style="padding:14px 24px;background:#f1f5f9;color:#64748b;font-size:12px;">
              {title} • Enviado via Brevo
            </div>
          </div>
        </body>
        </html>
    """;
}
