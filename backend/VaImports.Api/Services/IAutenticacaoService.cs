using Microsoft.AspNetCore.Identity;
using VaImports.Api.DTOs.Autenticacao;

namespace VaImports.Api.Services;

public interface IAutenticacaoService
{
    Task<AutenticacaoResultado?> LoginAsync(LoginRequestDto dto);

    Task<AutenticacaoResultado?> RenovarTokenAsync(string refreshToken);

    Task RevogarRefreshTokenAsync(string refreshToken);

    Task<IdentityResult> CadastrarAsync(CadastroUsuarioRequestDto dto);
}