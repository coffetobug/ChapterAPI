
using ChapterAPI.Data;
using ChapterAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ChapterAPI.Repositories
{
    public class UsuarioRepository(AppDbContext context) : IUsuarioRepository
    {
        public async Task<Usuario?> BuscarPorEmail(string email)
        {
            return await context.Usuarios
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task AtualizarSenha(Usuario usuario)
        {
            context.Usuarios.Update(usuario);
            await context.SaveChangesAsync();
        }
    }
}
