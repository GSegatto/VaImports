using VaImports.Api.DTOs.Autenticacao;

namespace VaImports.Api.Services;

public sealed record AutenticacaoResultado(
    LoginResponseDto Resposta,
    string RefreshToken
);