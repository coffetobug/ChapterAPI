
using ChapterAPI.DTOs;

namespace ChapterAPI.Services
{
    public interface IUsuarioService
    {
        Task<LoginRespostaDTO?> Autenticar(LoginDTO login);
    }
}