using ChapterAPI.Models;

namespace ChapterAPI.Repositories
{
    public interface ILivroRepository
    {
        Task<List<Livro>> ListarTodos();

        Task<Livro?> BuscarPorId(int id);

        Task<Livro> Adicionar(Livro livro);

        Task Atualizar(Livro livro);

        Task Excluir(Livro livro);
    }
}