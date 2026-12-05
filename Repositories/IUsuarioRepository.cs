using ChapterAPI.Models;

namespace ChapterAPI.Repositories
{
    public interface IUsuarioRepository
    {
        Task<Usuario?> BuscarPorEmail(string email);

        Task AtualizarSenha(Usuario usuario);
    }
}