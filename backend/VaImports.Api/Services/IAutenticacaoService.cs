
using Microsoft.AspNetCore.Identity;
using VaImports.Api.DTOs.Autenticacao;

namespace VaImports.Api.Services;

public interface IAutenticacaoService
{
    Task<LoginResponseDto?> LoginAsync(LoginRequestDto dto);

    Task<IdentityResult> CadastrarAsync(CadastroUsuarioRequestDto dto);
}
