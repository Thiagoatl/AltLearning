using System.Text.Json;
using AltShop.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;

namespace AltShop.Api.Data;

public static class DbSeeder
{
    private static readonly Dictionary<string, string> CourseThumbnails = new()
    {
        ["csharp-dotnet-apis-modernas"] = "/images/courses/csharp-dotnet.svg",
        ["react-bootstrap-interfaces-responsivas"] = "/images/courses/react-bootstrap.svg",
        ["arquitetura-gateways-pagamento"] = "/images/courses/payment-gateway.svg",
        ["postgresql-nuvem-performance"] = "/images/courses/postgres-cloud.svg",
        ["docker-ci-cd-fullstack"] = "/images/courses/docker-devops.svg",
        ["ui-ux-design-sistemas-web"] = "/images/courses/ui-ux-design.svg"
    };

    public static async Task SeedAsync(AppDbContext db)
    {
        await db.Database.EnsureCreatedAsync();

        // No Neon/PostgreSQL, EnsureCreatedAsync pula a criação se já existir qualquer outra tabela no banco.
        // Verifica se "Courses" existe; se não, força CreateTablesAsync().
        try
        {
            await db.Courses.AnyAsync();
        }
        catch
        {
            var creator = db.Database.GetService<IRelationalDatabaseCreator>();
            await creator.CreateTablesAsync();
        }

        if (db.Database.IsSqlite())
        {
            await TryAddColumnAsync(db, "Users", "Cpf", "TEXT NOT NULL DEFAULT ''");
            await TryAddColumnAsync(db, "Orders", "TargetPlanId", "TEXT NULL");
            await TryAddColumnAsync(db, "Orders", "Description", "TEXT NOT NULL DEFAULT ''");
        }

        if (!await db.Courses.AnyAsync())
        {
            var courses = new List<Course>
            {
                new()
                {
                    Slug = "csharp-dotnet-apis-modernas",
                    Title = "C# e .NET 10: APIs REST Profissionais",
                    Subtitle = "Construa APIs escaláveis com EF Core, PostgreSQL, JWT, Webhooks e Clean Architecture.",
                    Description = "Aprenda do zero ao deploy como projetar APIs robustas em C# com .NET moderno, integração com bancos PostgreSQL na nuvem (Neon), autenticação segura e comunicação entre serviços.",
                    Category = "Backend",
                    Level = "Intermediário",
                    InstructorName = "Lucas Andrade",
                    ThumbnailUrl = CourseThumbnails["csharp-dotnet-apis-modernas"],
                    Price = 149.90m,
                    OriginalPrice = 249.90m,
                    Rating = 4.9,
                    StudentsCount = 1280,
                    DurationHours = 28,
                    IncludedInSubscription = true,
                    ModulesJson = JsonSerializer.Serialize(new[]
                    {
                        "Fundamentos do ASP.NET Core & Controller APIs",
                        "Entity Framework Core + PostgreSQL (Neon)",
                        "Autenticação JWT e Autorização",
                        "Integração com Gateways de Pagamento e Webhooks HMAC"
                    })
                },
                new()
                {
                    Slug = "react-bootstrap-interfaces-responsivas",
                    Title = "React + Bootstrap 5: Front-end Moderno e Responsivo",
                    Subtitle = "Crie aplicações web elegantes com temas claros/escuros, Context API e consumo de APIs.",
                    Description = "Domine React com Vite e Bootstrap 5.3 para entregar interfaces rápidas, acessíveis e responsivas em qualquer tela, com gerenciamento de estado e carrinho de compras.",
                    Category = "Frontend",
                    Level = "Iniciante",
                    InstructorName = "Mariana Costa",
                    ThumbnailUrl = CourseThumbnails["react-bootstrap-interfaces-responsivas"],
                    Price = 119.90m,
                    OriginalPrice = 189.90m,
                    Rating = 4.8,
                    StudentsCount = 2140,
                    DurationHours = 22,
                    IncludedInSubscription = true,
                    ModulesJson = JsonSerializer.Serialize(new[]
                    {
                        "Componentes Reutilizáveis e Hooks Essenciais",
                        "Bootstrap 5.3, Grid Responsivo e Dark Mode Nativo",
                        "Rotas Protegidas e Autenticação no Front-end",
                        "Integração Completa com API REST via Axios"
                    })
                },
                new()
                {
                    Slug = "arquitetura-gateways-pagamento",
                    Title = "Arquitetura de Gateways de Pagamento na Prática",
                    Subtitle = "Entenda idempotência, PIX, cartão, recorrência, estornos e segurança em webhooks.",
                    Description = "Projete um gateway de pagamentos completo do zero, simulando cobranças avulsas e assinaturas recorrentes com notificação assíncrona segura.",
                    Category = "Arquitetura",
                    Level = "Avançado",
                    InstructorName = "Rafael Mendes",
                    ThumbnailUrl = CourseThumbnails["arquitetura-gateways-pagamento"],
                    Price = 199.90m,
                    OriginalPrice = 329.90m,
                    Rating = 4.9,
                    StudentsCount = 860,
                    DurationHours = 34,
                    IncludedInSubscription = true,
                    ModulesJson = JsonSerializer.Serialize(new[]
                    {
                        "Modelagem de Transações e Ledger Financeiro",
                        "Chaves de API, Idempotency Keys e Retry",
                        "Webhooks Assinados com HMAC-SHA256",
                        "Ciclo de Vida de Assinaturas e Cobrança Recorrente"
                    })
                },
                new()
                {
                    Slug = "postgresql-nuvem-performance",
                    Title = "PostgreSQL na Nuvem: Modelagem e Performance",
                    Subtitle = "Índices, queries rápidas, migrations e deploy gratuito com Neon.tech.",
                    Description = "Aprenda a modelar bancos relacionais para produção, otimizar consultas com EXPLAIN ANALYZE e manter projetos no ar com bancos serverless.",
                    Category = "Banco de Dados",
                    Level = "Intermediário",
                    InstructorName = "Camila Ferreira",
                    ThumbnailUrl = CourseThumbnails["postgresql-nuvem-performance"],
                    Price = 99.90m,
                    OriginalPrice = 159.90m,
                    Rating = 4.7,
                    StudentsCount = 950,
                    DurationHours = 18,
                    IncludedInSubscription = true,
                    ModulesJson = JsonSerializer.Serialize(new[]
                    {
                        "Modelagem Relacional para Plataformas de Ensino",
                        "Índices B-Tree, GIN e Otimização de Queries",
                        "Migrations Seguras em Produção",
                        "Configuração Serverless com Neon.tech"
                    })
                },
                new()
                {
                    Slug = "docker-ci-cd-fullstack",
                    Title = "Docker e Deploy Full-Stack para Portfólio",
                    Subtitle = "Containerize seu backend C# e frontend React e publique na nuvem sem gastar nada.",
                    Description = "Coloque seus projetos no ar com Docker, variáveis de ambiente seguras e pipelines de CI/CD prontos para impressionar recrutadores.",
                    Category = "DevOps",
                    Level = "Iniciante",
                    InstructorName = "Thiago Oliveira",
                    ThumbnailUrl = CourseThumbnails["docker-ci-cd-fullstack"],
                    Price = 89.90m,
                    OriginalPrice = 139.90m,
                    Rating = 4.8,
                    StudentsCount = 1530,
                    DurationHours = 16,
                    IncludedInSubscription = true,
                    ModulesJson = JsonSerializer.Serialize(new[]
                    {
                        "Dockerfiles Multi-stage para .NET e React",
                        "Docker Compose para Ambiente Local Completo",
                        "Variáveis de Ambiente e Secrets",
                        "Deploy Gratuito em Render, Railway e Vercel"
                    })
                },
                new()
                {
                    Slug = "ui-ux-design-sistemas-web",
                    Title = "UI/UX Prático para Desenvolvedores Full-Stack",
                    Subtitle = "Tipografia, espaçamento, hierarquia visual e dark mode que realmente funciona.",
                    Description = "Transforme sistemas comuns em interfaces com cara de produto real aplicando princípios práticos de design e acessibilidade.",
                    Category = "Design",
                    Level = "Iniciante",
                    InstructorName = "Beatriz Lima",
                    ThumbnailUrl = CourseThumbnails["ui-ux-design-sistemas-web"],
                    Price = 79.90m,
                    OriginalPrice = 129.90m,
                    Rating = 4.9,
                    StudentsCount = 1120,
                    DurationHours = 14,
                    IncludedInSubscription = false,
                    ModulesJson = JsonSerializer.Serialize(new[]
                    {
                        "Hierarquia Visual e Sistemas de Espaçamento",
                        "Contraste, Acessibilidade e Dark Mode",
                        "Design de Dashboards e Carrinhos de Compra",
                        "Prototipagem Rápida com Bootstrap"
                    })
                }
            };

            db.Courses.AddRange(courses);
            await db.SaveChangesAsync();
        }
        else
        {
            // Atualiza capas antigas externas (Unsplash) para nossas capas SVG locais originais
            var existingCourses = await db.Courses.ToListAsync();
            var updated = false;
            foreach (var c in existingCourses)
            {
                if (CourseThumbnails.TryGetValue(c.Slug, out var localThumb) && c.ThumbnailUrl != localThumb)
                {
                    c.ThumbnailUrl = localThumb;
                    updated = true;
                }
            }
            if (updated) await db.SaveChangesAsync();
        }

        if (!await db.SubscriptionPlans.AnyAsync())
        {
            var plans = new List<SubscriptionPlan>
            {
                new()
                {
                    Code = "sandbox-trial",
                    Name = "Teste Rápido (Sandbox)",
                    Badge = "Para Testes",
                    Description = "Plano de teste curto para validar fluxo de assinatura, renovação e webhooks no AltPay.",
                    Price = 9.90m,
                    BillingCycle = "Teste (7 dias)",
                    DurationDays = 7,
                    IsHighlighted = false,
                    FeaturesJson = JsonSerializer.Serialize(new[]
                    {
                        "Acesso a cursos inclusos por 7 dias",
                        "Ideal para testar ciclo de cobrança no AltPay",
                        "Perfil social com selo Tester",
                        "Cancelamento com 1 clique"
                    })
                },
                new()
                {
                    Code = "plus-monthly",
                    Name = "AltLearning Plus",
                    Badge = "Intermediário",
                    Description = "Ideal para quem quer começar a estudar com constância e desbloquear trilhas essenciais.",
                    Price = 29.90m,
                    BillingCycle = "Mensal",
                    DurationDays = 30,
                    IsHighlighted = false,
                    FeaturesJson = JsonSerializer.Serialize(new[]
                    {
                        "Acesso às trilhas essenciais de Backend e Frontend",
                        "Progresso salvo no perfil social",
                        "Selo Plus no seu perfil público",
                        "Upgrade para Pro pagando apenas a diferença"
                    })
                },
                new()
                {
                    Code = "pro-monthly",
                    Name = "AltLearning Pro Mensal",
                    Badge = "Mais Popular",
                    Description = "Acesso ilimitado ao catálogo de cursos da assinatura com atualizações mensais.",
                    Price = 49.90m,
                    BillingCycle = "Mensal",
                    DurationDays = 30,
                    IsHighlighted = true,
                    FeaturesJson = JsonSerializer.Serialize(new[]
                    {
                        "Acesso a todos os cursos da assinatura",
                        "Certificados verificados no perfil social",
                        "Selo Pro no seu perfil público",
                        "Desconto de 20% em cursos exclusivos",
                        "Suporte prioritário na comunidade"
                    })
                },
                new()
                {
                    Code = "pro-yearly",
                    Name = "AltLearning Pro Anual",
                    Badge = "Economize 30%",
                    Description = "O plano completo para estudar o ano inteiro com o melhor custo-benefício.",
                    Price = 419.00m,
                    BillingCycle = "Anual",
                    DurationDays = 365,
                    IsHighlighted = false,
                    FeaturesJson = JsonSerializer.Serialize(new[]
                    {
                        "Tudo do plano Pro Mensal",
                        "Acesso antecipado a novos lançamentos",
                        "Selo Fundador no perfil social",
                        "Projetos práticos com revisão de código",
                        "Parcelamento simulado via AltPay"
                    })
                }
            };

            db.SubscriptionPlans.AddRange(plans);
            await db.SaveChangesAsync();
        }
        else
        {
            var plans = await db.SubscriptionPlans.ToListAsync();
            var changed = false;
            foreach (var p in plans)
            {
                if (p.Name.Contains("AltShop"))
                {
                    p.Name = p.Name.Replace("AltShop", "AltLearning");
                    changed = true;
                }
            }
            if (changed) await db.SaveChangesAsync();

            // Garante que o plano Plus exista mesmo em bancos já populados
            if (!await db.SubscriptionPlans.AnyAsync(p => p.Code == "plus-monthly"))
            {
                db.SubscriptionPlans.Add(new SubscriptionPlan
                {
                    Code = "plus-monthly",
                    Name = "AltLearning Plus",
                    Badge = "Intermediário",
                    Description = "Ideal para quem quer começar a estudar com constância e desbloquear trilhas essenciais.",
                    Price = 29.90m,
                    BillingCycle = "Mensal",
                    DurationDays = 30,
                    IsHighlighted = false,
                    FeaturesJson = JsonSerializer.Serialize(new[]
                    {
                        "Acesso às trilhas essenciais de Backend e Frontend",
                        "Progresso salvo no perfil social",
                        "Selo Plus no seu perfil público",
                        "Upgrade para Pro pagando apenas a diferença"
                    })
                });
                await db.SaveChangesAsync();
            }
        }

        if (!await db.Users.AnyAsync())
        {
            var demoUser = new User
            {
                FullName = "Ana Silva",
                Username = "anasilva",
                Email = "ana@altlearning.dev",
                Cpf = "12345678901",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
                Headline = "Desenvolvedora Full-Stack .NET & React",
                Location = "São Paulo, SP",
                Bio = "Estudando arquitetura de APIs em C#, gateways de pagamento e interfaces modernas com React + Bootstrap.",
                AvatarUrl = "/images/default-avatar.svg",
                GitHubUrl = "https://github.com",
                LinkedInUrl = "https://linkedin.com"
            };

            db.Users.Add(demoUser);
            await db.SaveChangesAsync();

            var firstCourse = await db.Courses.FirstOrDefaultAsync();
            if (firstCourse != null)
            {
                db.Enrollments.Add(new Enrollment
                {
                    UserId = demoUser.Id,
                    CourseId = firstCourse.Id,
                    ProgressPercent = 50,
                    CompletedModulesJson = JsonSerializer.Serialize(new[] { 0, 1 })
                });
                await db.SaveChangesAsync();
            }
        }
        else
        {
            var demo = await db.Users.FirstOrDefaultAsync(u => u.Username == "anasilva");
            if (demo != null && string.IsNullOrWhiteSpace(demo.Cpf))
            {
                demo.Cpf = "12345678901";
                await db.SaveChangesAsync();
            }
        }
    }

    private static async Task TryAddColumnAsync(AppDbContext db, string table, string column, string definition)
    {
        try
        {
            await db.Database.ExecuteSqlRawAsync($"ALTER TABLE \"{table}\" ADD COLUMN \"{column}\" {definition};");
        }
        catch
        {
            // Coluna já existe
        }
    }
}
