using System;
using System.Collections.Generic;
using System.Linq;

namespace JogosDeCartas
{
    /// <summary>
    /// Classe abstrata genérica para qualquer monte/pilha/talha de cartas.
    /// Pode representar baralho, pilha de descarte, reserva, etc.
    /// </summary>
    public abstract class MonteDeCartas
    {
        protected List<ICarta> cartas;
        protected Random random;

        public MonteDeCartas()
        {
            cartas
