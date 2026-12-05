using ChapterAPI.DTOs;
using ChapterAPI.Models;

namespace ChapterAPI.Services
{
    public interface ILivroService
    {
        Task<List<Livro>> ListarTodos();

        Task<Livro?> BuscarPorId(int id);

        Task<Livro> Adicionar(LivroDTO livroDTO);

        Task Atualizar(int id, Livro livro);

        Task Excluir(int id);
    }
}