using Mega7.Interfaces;
using Mega7.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mega7.Factories
{
    abstract class FJogador
    {
        public abstract IJogador Build();
    }

    class FactoryJogador : FJogador
    {
        public override IJogador Build()
        {
            return new Jogador();
        }
    }

}
