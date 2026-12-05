
using ChapterAPI.DTOs;
using ChapterAPI.Models;
using ChapterAPI.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ChapterAPI.Services
{
    public class UsuarioService(
        IUsuarioRepository repository,
        IConfiguration configuration) : IUsuarioService
    {
        private readonly PasswordHasher<Usuario> _passwordHasher = new();

        public async Task<LoginRespostaDTO?> Autenticar(LoginDTO login)
        {
            var usuario = await repository.BuscarPorEmail(login.Email);

            Console.WriteLine("USUARIO ENCONTRADO: " + (usuario != null));

            if (usuario == null)
                return null;

            // Verifica se a senha já está protegida por hash
            var resultado = _passwordHasher.VerifyHashedPassword(
                usuario,
                usuario.Senha,
                login.Senha
            );

            Console.WriteLine("RESULTADO DA VERIFICACAO: " + resultado);

            // Se a senha ainda estiver em texto simples,
            // converte para hash durante o primeiro login
            if (resultado == PasswordVerificationResult.Failed)
            {
                if (usuario.Senha != login.Senha)
                {
                    throw new Exception(
                        "A senha informada não corresponde à senha salva."
                    );
                }

                usuario.Senha = _passwordHasher.HashPassword(
                    usuario,
                    login.Senha
                );

                await repository.AtualizarSenha(usuario);

                Console.WriteLine("SENHA ATUALIZADA PARA HASH!");
            }

            // Geração do token JWT
            var jwt = configuration.GetSection("Jwt");

            var chave = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwt["Key"]!)
            );

            var credenciais = new SigningCredentials(
                chave,
                SecurityAlgorithms.HmacSha256
            );

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Email, usuario.Email)
            };

            var token = new JwtSecurityToken(
                issuer: jwt["Issuer"],
                audience: jwt["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: credenciais
            );

            return new LoginRespostaDTO
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token)
            };
        }
    }
}

