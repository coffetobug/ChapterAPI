
using ChapterAPI.DTOs;
using ChapterAPI.Models;
using ChapterAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChapterAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LivrosController(ILivroService service) : ControllerBase
    {
        // GET: api/livros
        [HttpGet]
        public async Task<IActionResult> ListarLivros()
        {
            var livros = await service.ListarTodos();

            return Ok(livros);
        }

        // GET: api/livros/1
        [HttpGet("{id}")]
        public async Task<IActionResult> BuscarLivro(int id)
        {
            var livro = await service.BuscarPorId(id);

            if (livro == null)
            {
                return NotFound("Livro não encontrado.");
            }

            return Ok(livro);
        }

        // POST: api/livros
        [HttpPost]
        public async Task<IActionResult> AdicionarLivro(LivroDTO livroDTO)
        {
            var livro = await service.Adicionar(livroDTO);

            return CreatedAtAction(
                nameof(BuscarLivro),
                new { id = livro.Id },
                livro
            );
        }

        // PUT: api/livros/1
        [HttpPut("{id}")]
        public async Task<IActionResult> AtualizarLivro(
            int id,
            LivroDTO livroDTO)
        {
            var livroExistente = await service.BuscarPorId(id);

            if (livroExistente == null)
            {
                return NotFound("Livro não encontrado.");
            }

            var livro = new Livro
            {
                Titulo = livroDTO.Titulo,
                QuantidadePaginas = livroDTO.QuantidadePaginas,
                Disponivel = livroDTO.Disponivel
            };

            await service.Atualizar(id, livro);

            return NoContent();
        }

        // DELETE: api/livros/1
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> ExcluirLivro(int id)
        {
            var livro = await service.BuscarPorId(id);

            if (livro == null)
            {
                return NotFound("Livro não encontrado.");
            }

            await service.Excluir(id);

            return NoContent();
        }
    }
}
