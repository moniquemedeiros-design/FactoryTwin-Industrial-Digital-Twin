
using FactoryTwin.API.DTOs.Autenticacao;
using FactoryTwin.API.Interfaces;
using FactoryTwin.API.Models;
using FactoryTwin.API.Repositories;
using Microsoft.AspNetCore.Identity;
using System;
using System.Threading.Tasks;

namespace FactoryTwin.API.Services
{
    public class AutenticacaoService : IAutenticacaoService
    {
        private readonly UsuarioRepository _usuarioRepository;
        private readonly PasswordHasher<Usuario> _passwordHasher;
        private readonly JwtService _jwtService;

        public AutenticacaoService(
            UsuarioRepository usuarioRepository,
            JwtService jwtService)
        {
            _usuarioRepository = usuarioRepository;
            _jwtService = jwtService;
            _passwordHasher = new PasswordHasher<Usuario>();
        }

        public async Task<UsuarioRespostaDTO> CadastrarAsync(
            CadastroUsuarioDTO dto)
        {
            if (await _usuarioRepository.EmailExisteAsync(dto.Email))
            {
                throw new Exception("Este e-mail já está cadastrado.");
            }

            var usuario = new Usuario
            {
                Nome = dto.Nome,
                Email = dto.Email,
                Ativo = true,
                DataCadastro = DateTime.Now
            };

            usuario.SenhaHash = _passwordHasher.HashPassword(
                usuario,
                dto.Senha
            );

            await _usuarioRepository.AdicionarAsync(usuario);

            return new UsuarioRespostaDTO
            {
                Id = usuario.Id,
                Nome = usuario.Nome,
                Email = usuario.Email,
                Ativo = usuario.Ativo,
                DataCadastro = usuario.DataCadastro
            };
        }

        public async Task<LoginRespostaDTO?> LoginAsync(LoginDTO dto)
        {
            var usuario = await _usuarioRepository
                .ObterPorEmailAsync(dto.Email);

            if (usuario == null)
            {
                throw new Exception("E-mail ou senha inválidos.");
            }

            var resultado = _passwordHasher.VerifyHashedPassword(
                usuario,
                usuario.SenhaHash,
                dto.Senha
            );

            if (resultado == PasswordVerificationResult.Failed)
            {
                throw new Exception("E-mail ou senha inválidos.");
            }

            var tokenGerado = _jwtService.GerarToken(usuario);

            return new LoginRespostaDTO
            {
                Token = tokenGerado.Token,
                Expiracao = tokenGerado.Expiracao,
                Usuario = new UsuarioRespostaDTO
                {
                    Id = usuario.Id,
                    Nome = usuario.Nome,
                    Email = usuario.Email,
                    Ativo = usuario.Ativo,
                    DataCadastro = usuario.DataCadastro
                }
            };
        }
    }
}
