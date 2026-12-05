
using ChapterAPI.DTOs;
using ChapterAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace ChapterAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(IUsuarioService service) : ControllerBase
    {
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDTO login)
        {
            var resposta = await service.Autenticar(login);

            if (resposta == null)
            {
                return Unauthorized(new
                {
                    mensagem = "E-mail ou senha inválidos."
                });
            }

            return Ok(resposta);
        }
    }
}
