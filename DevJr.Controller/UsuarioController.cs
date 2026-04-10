using DevJr.DTO;
using DevJr.Entity;
using DevJr.Repository;
using System.Collections.Generic;
using System.Linq;

namespace DevJr.Controller
{
    public class UsuarioController
    {
        private readonly UsuarioRepository _repository;

        public UsuarioController(UsuarioRepository repository = null)
        {
            _repository = repository ?? new UsuarioRepository();
        }

        public bool ValidarSenha(UsuarioDTO usuarioDTO)
        {
            var senha = _repository.AutenticarAcesso(usuarioDTO.NomeUsuario);
            return BCrypt.Net.BCrypt.Verify(usuarioDTO.SenhaUsuario, senha);
        }

        public bool ValidarNomeUsuario(UsuarioDTO usuarioDTO)
        {
            var usuario = _repository.ValidarNomeUsuario(usuarioDTO.NomeUsuario);

            if (usuario != 0)
                return true;

            return false;
        }
        public bool ValidarUsuarioPossuiCertificado(UsuarioDTO usuarioDTO)
        {
            var usuario = _repository.UsuarioPossuiCertificado(usuarioDTO.NomeUsuario);

            if (usuario != 0)
                return true;

            return false;
        }

        public IQueryable<Usuario> NomeUsuario()
        {
            return _repository.NomesUsuarios();
        }

        public void AtualizaUsuario(UsuarioDTO entity)
        {
            var usuario = new Usuario {
                Id = 1,
                NomeUsuario = entity.NomeUsuario,
                SenhaUsuario = entity.SenhaUsuario,
                Certificado = entity.Certificado
            };
            _repository.AtualizaCertificado(usuario);
        }

        public string BuscaThumbPrintCertificado(string NomeUsuario)
        {
            return _repository.BuscaThumbprintCertificado(NomeUsuario);
        }
    }
}
