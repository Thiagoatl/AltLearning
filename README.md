# AltLearning — Plataforma de Cursos & Assinaturas

Projeto Full-Stack para portfólio com **C# (.NET 10)** no backend e **React + Vite + Bootstrap 5.3** no front-end, com **100% de assets originais sem copyright**, modo escuro automático seguindo o sistema e integrações prontas para **Neon.tech (PostgreSQL)**, **Brevo (e-mails)**, **Cloudinary (fotos)** e o gateway separado **AltPay**.

## Como rodar localmente

### 1. Backend (`http://localhost:5050`)
```powershell
dotnet run --project backend/AltLearning.Api/AltLearning.Api.csproj
```
> Conta demo pré-criada: `ana@altlearning.dev` / `123456`.

### 2. Front-end (`http://localhost:5173`)
```powershell
cd frontend/altlearning-web
npm.cmd run dev
```

## Configurando as integrações na nuvem (`appsettings.Development.json`)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=SEU-HOST;Database=altlearning;Username=SEU-USER;Password=SUA-SENHA;SSL Mode=Require;Trust Server Certificate=true"
  },
  "Brevo": {
    "ApiKey": "suakey",
    "SenderEmail": "seu-email-verificado@exemplo.com",
    "SenderName": "AltLearning"
  },
  "Cloudinary": {
    "CloudName": "seu-cloud-name",
    "ApiKey": "sua-api-key",
    "ApiSecret": "seu-api-secret"
  },
  "AltPay": {
    "BaseUrl": "http://localhost:5070",
    "ApiKey": "altpay_live_...",
    "WebhookSecret": "whsec_..."
  }
}
```
> Enquanto algum campo estiver vazio, a API usa fallbacks locais automaticamente (SQLite `altlearning.db`, uploads em `wwwroot/uploads/avatars`, logs de e-mail no console e checkout em modo preview).
