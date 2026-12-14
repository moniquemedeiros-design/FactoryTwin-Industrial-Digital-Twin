
using FactoryTwin.API.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace FactoryTwin.API.Services
{
    public class JwtService
    {
        private readonly IConfiguration _configuration;

        public JwtService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public (string Token, DateTime Expiracao) GerarToken(
            Usuario usuario)
        {
            var chave = _configuration["Jwt:Key"]
                ?? throw new InvalidOperationException(
                    "Chave JWT não configurada."
                );

            var emissor = _configuration["Jwt:Issuer"];
            var audiencia = _configuration["Jwt:Audience"];

            var minutos = _configuration.GetValue<int>(
                "Jwt:ExpiresInMinutes"
            );

            if (string.IsNullOrWhiteSpace(emissor) ||
                string.IsNullOrWhiteSpace(audiencia) ||
                minutos <= 0)
            {
                throw new InvalidOperationException(
                    "Configuração JWT inválida."
                );
            }

            var chaveBytes = Encoding.UTF8.GetBytes(chave);

            var chaveSeguranca = new SymmetricSecurityKey(
                chaveBytes
            );

            var credenciais = new SigningCredentials(
                chaveSeguranca,
                SecurityAlgorithms.HmacSha256
            );

            var expiracao = DateTime.UtcNow.AddMinutes(minutos);

            var claims = new[]
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    usuario.Id.ToString()
                ),
                new Claim(
                    ClaimTypes.Name,
                    usuario.Nome
                ),
                new Claim(
                    ClaimTypes.Email,
                    usuario.Email
                )
            };

            var token = new JwtSecurityToken(
                issuer: emissor,
                audience: audiencia,
                claims: claims,
                expires: expiracao,
                signingCredentials: credenciais
            );

            var tokenGerado = new JwtSecurityTokenHandler()
                .WriteToken(token);

            return (tokenGerado, expiracao);
        }
    }
}
