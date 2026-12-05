using ChapterAPI.DTOs;
using ChapterAPI.Models;
using ChapterAPI.Repositories;

namespace ChapterAPI.Services
{
    public class LivroService(ILivroRepository repository) : ILivroService
    {
        public async Task<List<Livro>> ListarTodos()
        {
            return await repository.ListarTodos();
        }

        public async Task<Livro?> BuscarPorId(int id)
        {
            return await repository.BuscarPorId(id);
        }

        public async Task<Livro> Adicionar(LivroDTO livroDTO)
        {
            var livro = new Livro
            {
                Titulo = livroDTO.Titulo,
                QuantidadePaginas = livroDTO.QuantidadePaginas,
                Disponivel = livroDTO.Disponivel
            };

            return await repository.Adicionar(livro);
        }

        public async Task Atualizar(int id, Livro livro)
        {
            var livroExistente = await repository.BuscarPorId(id);

            if (livroExistente == null)
            {
                throw new Exception("Livro não encontrado.");
            }

            livroExistente.Titulo = livro.Titulo;
            livroExistente.QuantidadePaginas = livro.QuantidadePaginas;
            livroExistente.Disponivel = livro.Disponivel;

            await repository.Atualizar(livroExistente);
        }

        public async Task Excluir(int id)
        {
            var livro = await repository.BuscarPorId(id);

            if (livro == null)
            {
                throw new Exception("Livro não encontrado.");
            }

            await repository.Excluir(livro);
        }
    }
}