using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mega7.Interfaces
{
    public interface IJogador
    {
        int Id {  get; }
        string Nome { get; }
        int IdTipo {  get; }
        int IdAposta { get; }
        int IdGrupo { get; }
        int IdAtivo { get; }
    }
}
