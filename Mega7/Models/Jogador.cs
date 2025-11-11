using Mega7.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Mega7.Models
{
    class Jogador : IJogador
    {
        private int _idNome;
        private string _nome;
        private int _tipo;
        private int _ativo;
        private int _idAposta;
        private int idGrupo;
        public int Id { get { return _idNome; } }
        public string Nome { get { return _nome; } }
        public int IdTipo { get { return _tipo; } }
        public int IdAtivo { get { return _ativo; } }
        public int IdAposta { get { return _idAposta; } }
        public int IdGrupo { get { return idGrupo; } }


        public Jogador()
        {
            LerConfiguracoesBanco();
        }

        private void LerConfiguracoesBanco()
        {

        }
    }
}
