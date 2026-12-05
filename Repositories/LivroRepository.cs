
using ChapterAPI.Data;
using ChapterAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ChapterAPI.Repositories
{
    public class LivroRepository(AppDbContext context) : ILivroRepository
    {
        public async Task<List<Livro>> ListarTodos()
        {
            return await context.Livros.ToListAsync();
        }

        public async Task<Livro?> BuscarPorId(int id)
        {
            return await context.Livros.FindAsync(id);
        }

        public async Task<Livro> Adicionar(Livro livro)
        {
            await context.Livros.AddAsync(livro);
            await context.SaveChangesAsync();

            return livro;
        }

        public async Task Atualizar(Livro livro)
        {
            context.Livros.Update(livro);
            await context.SaveChangesAsync();
        }

        public async Task Excluir(Livro livro)
        {
            context.Livros.Remove(livro);
            await context.SaveChangesAsync();
        }
    }
}
