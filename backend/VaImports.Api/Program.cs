
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Threading.RateLimiting;
using VaImports.Api.Data;
using VaImports.Api.Models;
using VaImports.Api.Repositories;
using VaImports.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// CORS - Origens permitidas por configuração
var origensPermitidas = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>() ?? Array.Empty<string>();

if (origensPermitidas.Length == 0 && builder.Environment.IsDevelopment())
{
    origensPermitidas = ["http://localhost:5173"];
}

if (origensPermitidas.Length == 0)
{
    throw new InvalidOperationException(
        "Configure Cors:AllowedOrigins para permitir o acesso ao frontend.");
}

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy
            .WithOrigins(origensPermitidas)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

// OpenAPI
builder.Services.AddOpenApi();

// Entity Framework Core - SQL Server local ou PostgreSQL em produção
var provedorBanco = builder.Configuration["Database:Provider"] ?? "SqlServer";

var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "A ConnectionStrings:DefaultConnection não foi configurada.");
}

// Seleção do banco principal da aplicação.
if (provedorBanco.Equals("SqlServer", StringComparison.OrdinalIgnoreCase))
{
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlServer(connectionString));
}
else if (
    provedorBanco.Equals("Postgres", StringComparison.OrdinalIgnoreCase) ||
    provedorBanco.Equals("PostgreSQL", StringComparison.OrdinalIgnoreCase))
{
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseNpgsql(
            connectionString,
            npgsql => npgsql.MigrationsHistoryTable("__EFMigrationsHistoryPostgres")));
}
else
{
    throw new InvalidOperationException(
        $"Provedor de banco não reconhecido: {provedorBanco}");
}

// Contexto exclusivo para migrations PostgreSQL.
builder.Services.AddDbContext<AppDbContextPostgres>(options =>
    options.UseNpgsql(
        connectionString,
        npgsql => npgsql.MigrationsHistoryTable("__EFMigrationsHistoryPostgres")));

// ASP.NET Identity
builder.Services
    .AddIdentity<Usuario, IdentityRole>(options =>
    {
        // Política de senha
        options.Password.RequiredLength = 12;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireNonAlphanumeric = true;

        // Política de bloqueio
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
        options.Lockout.AllowedForNewUsers = true;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// Proteção contra excesso de requisições
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.AddPolicy("login", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: context.Connection.RemoteIpAddress?.ToString()
                ?? "ip-desconhecido",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }
        )
    );
    options.AddPolicy("demo-login", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: context.Connection.RemoteIpAddress?.ToString()
                ?? "ip-desconhecido",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }
        )
    );    options.AddPolicy("refresh", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: context.Connection.RemoteIpAddress?.ToString()
                ?? "ip-desconhecido",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 20,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }
        )
    );
});

// Configurações do JWT
var chaveJwt = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Chave JWT não configurada.");

var emissorJwt = builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException("Emissor JWT não configurado.");

var publicoJwt = builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException("Público JWT não configurado.");

// Autenticação JWT
builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme =
            JwtBearerDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme =
            JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = emissorJwt,

            ValidateAudience = true,
            ValidAudience = publicoJwt,

            ValidateLifetime = true,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Convert.FromBase64String(chaveJwt)
            ),

            ClockSkew = TimeSpan.Zero
        };
    });

// Autorização
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("NaoDemonstracao", policy =>
    {
        policy.RequireAuthenticatedUser();

        policy.RequireAssertion(context =>
            !context.User.HasClaim("demonstracao", "true"));
    });
});

// Repositories
builder.Services.AddScoped<IProdutoRepository, ProdutoRepository>();
builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<IEnderecoRepository, EnderecoRepository>();
builder.Services.AddScoped<ICarrinhoRepository, CarrinhoRepository>();
builder.Services.AddScoped<IPedidoRepository, PedidoRepository>();
builder.Services.AddScoped<IPagamentoRepository, PagamentoRepository>();
builder.Services.AddScoped<ICupomRepository, CupomRepository>();

// Services
builder.Services.AddScoped<IProdutoService, ProdutoService>();
builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<IEnderecoService, EnderecoService>();
builder.Services.AddScoped<IAutenticacaoService, AutenticacaoService>();
builder.Services.AddScoped<ICarrinhoService, CarrinhoService>();
builder.Services.AddScoped<IPedidoService, PedidoService>();
builder.Services.AddHostedService<ExpiracaoPedidosHostedService>();
builder.Services.AddScoped<IPagamentoService, PagamentoService>();
builder.Services.AddScoped<ICupomService, CupomService>();

var app = builder.Build();

// MIGRATIONS AUTOMÁTICAS EXCLUSIVAS DO POSTGRESQL
if (
    provedorBanco.Equals("Postgres", StringComparison.OrdinalIgnoreCase) ||
    provedorBanco.Equals("PostgreSQL", StringComparison.OrdinalIgnoreCase))
{
    using (var scopeMigracoes = app.Services.CreateScope())
    {
        var bancoPostgres = scopeMigracoes.ServiceProvider
            .GetRequiredService<AppDbContextPostgres>();

        await bancoPostgres.Database.MigrateAsync();
    }
}
// SEED DA CONTA DEMONSTRATIVA
using (var scope = app.Services.CreateScope())
{
    var servicos = scope.ServiceProvider;
    var configuracao = servicos.GetRequiredService<IConfiguration>();
    var logger = servicos.GetRequiredService<ILogger<Program>>();

    var email = configuracao["DemoAccount:Email"]?.Trim().ToLowerInvariant();
    var senha = configuracao["DemoAccount:Password"];

    if (string.IsNullOrWhiteSpace(email) ||
        string.IsNullOrWhiteSpace(senha))
    {
        logger.LogWarning(
            "Conta demonstrativa não criada: configurações ausentes.");
    }
    else
    {
        var usuarios = servicos.GetRequiredService<UserManager<Usuario>>();
        var funcoes = servicos.GetRequiredService<RoleManager<IdentityRole>>();
        var banco = servicos.GetRequiredService<AppDbContext>();

        const string nomeDemo = "Visitante VaImports";

        if (!await funcoes.RoleExistsAsync("Cliente"))
        {
            var resultadoFuncao =
                await funcoes.CreateAsync(new IdentityRole("Cliente"));

            if (!resultadoFuncao.Succeeded)
                throw new InvalidOperationException(
                    "Não foi possível criar a função Cliente.");
        }

        var usuario = await usuarios.FindByEmailAsync(email);

        if (usuario == null)
        {
            usuario = new Usuario
            {
                Nome = nomeDemo,
                Email = email,
                UserName = email,
                EmailConfirmed = true,
                DataCriacao = DateTime.UtcNow
            };

            var resultadoCriacao =
                await usuarios.CreateAsync(usuario, senha);

            if (!resultadoCriacao.Succeeded)
            {
                var erros = string.Join(
                    "; ",
                    resultadoCriacao.Errors.Select(e => e.Description));

                throw new InvalidOperationException(
                    $"Não foi possível criar a conta demonstrativa: {erros}");
            }

            logger.LogInformation(
                "Conta demonstrativa criada.");
        }
        else if (!string.Equals(
            usuario.Nome,
            nomeDemo,
            StringComparison.Ordinal))
        {
            throw new InvalidOperationException(
                "O e-mail configurado para demonstração já pertence a outro usuário. " +
                "Use um e-mail exclusivo para a conta demonstrativa.");
        }

        var funcoesUsuario = await usuarios.GetRolesAsync(usuario);

        foreach (var funcao in funcoesUsuario)
        {
            if (funcao != "Cliente")
            {
                var resultadoRemocao =
                    await usuarios.RemoveFromRoleAsync(usuario, funcao);

                if (!resultadoRemocao.Succeeded)
                    throw new InvalidOperationException(
                        "Não foi possível restringir as permissões da conta demonstrativa.");
            }
        }

        if (!funcoesUsuario.Contains("Cliente"))
        {
            var resultadoCliente =
                await usuarios.AddToRoleAsync(usuario, "Cliente");

            if (!resultadoCliente.Succeeded)
                throw new InvalidOperationException(
                    "Não foi possível atribuir a função Cliente à conta demonstrativa.");
        }

        var clienteConflitante = await banco.Clientes.AnyAsync(c =>
            c.Email.ToLower() == email &&
            c.UsuarioId != usuario.Id);

        if (clienteConflitante)
            throw new InvalidOperationException(
                "Já existe outro cadastro de cliente com o e-mail demonstrativo.");

        var cliente = await banco.Clientes
            .FirstOrDefaultAsync(c => c.UsuarioId == usuario.Id);

        if (cliente == null)
        {
            cliente = new Cliente
            {
                Nome = nomeDemo,
                Email = email,
                Telefone = "11999999999",
                Ativo = true,
                UsuarioId = usuario.Id,
                DataCriacao = DateTime.UtcNow
            };

            banco.Clientes.Add(cliente);
            await banco.SaveChangesAsync();
        }

        logger.LogInformation(
            "Conta demonstrativa verificada e pronta para uso.");
    }
}

// SEED DA CONTA ADMINISTRADORA
using (var scopeAdmin = app.Services.CreateScope())
{
    var servicos = scopeAdmin.ServiceProvider;
    var configuracao = servicos.GetRequiredService<IConfiguration>();
    var logger = servicos.GetRequiredService<ILogger<Program>>();

    var email = configuracao["AdminAccount:Email"]?
        .Trim().ToLowerInvariant();
    var senha = configuracao["AdminAccount:Password"];

    if (string.IsNullOrWhiteSpace(email) ||
        string.IsNullOrWhiteSpace(senha))
    {
        logger.LogWarning(
            "Conta administradora não criada: configurações ausentes.");
    }
    else
    {
        var usuarios = servicos.GetRequiredService<UserManager<Usuario>>();
        var funcoes = servicos.GetRequiredService<RoleManager<IdentityRole>>();

        var emailDemo = configuracao["DemoAccount:Email"]?
            .Trim();

        if (string.Equals(
            email,
            emailDemo,
            StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "A conta administradora não pode usar o e-mail da conta demonstrativa.");
        }

        if (!await funcoes.RoleExistsAsync("Administrador"))
        {
            var resultadoFuncao =
                await funcoes.CreateAsync(new IdentityRole("Administrador"));

            if (!resultadoFuncao.Succeeded)
            {
                var erros = string.Join(
                    "; ",
                    resultadoFuncao.Errors.Select(e => e.Description));

                throw new InvalidOperationException(
                    $"Não foi possível criar a função Administrador: {erros}");
            }
        }

        var usuario = await usuarios.FindByEmailAsync(email);

        if (usuario == null)
        {
            usuario = new Usuario
            {
                Nome = "Administrador VaImports",
                Email = email,
                UserName = email,
                EmailConfirmed = true,
                DataCriacao = DateTime.UtcNow
            };

            var resultadoCriacao =
                await usuarios.CreateAsync(usuario, senha);

            if (!resultadoCriacao.Succeeded)
            {
                var erros = string.Join(
                    "; ",
                    resultadoCriacao.Errors.Select(e => e.Description));

                throw new InvalidOperationException(
                    $"Não foi possível criar a conta administradora: {erros}");
            }

            logger.LogInformation(
                "Conta administradora criada.");
        }

        var funcoesUsuario = await usuarios.GetRolesAsync(usuario);

        if (funcoesUsuario.Contains("Cliente") &&
            !funcoesUsuario.Contains("Administrador"))
        {
            throw new InvalidOperationException(
                "O e-mail configurado para administração já pertence a uma conta de cliente. " +
                "Use um e-mail exclusivo.");
        }

        if (!funcoesUsuario.Contains("Administrador"))
        {
            var resultadoAdmin =
                await usuarios.AddToRoleAsync(usuario, "Administrador");

            if (!resultadoAdmin.Succeeded)
            {
                var erros = string.Join(
                    "; ",
                    resultadoAdmin.Errors.Select(e => e.Description));

                throw new InvalidOperationException(
                    $"Não foi possível atribuir a função Administrador: {erros}");
            }
        }

        logger.LogInformation(
            "Conta administradora verificada e pronta para uso.");
    }
}

// OpenAPI
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// HTTPS
app.UseHttpsRedirection();
app.UseStaticFiles();

// Roteamento, CORS, limitação de requisições e segurança
app.UseRouting();
app.UseCors("Frontend");
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

// Controllers
app.MapControllers();

app.Run();
