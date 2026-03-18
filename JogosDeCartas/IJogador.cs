using System.Collections.Generic;

namespace JogosDeCartas
{
    public interface IJogador
    {
        string Nome { get; }
        List<ICarta> Mao { get; }
        void ReceberCarta(ICarta carta);
        ICarta DescartarCarta(int indice);
        bool TemCartas();
    }
}

