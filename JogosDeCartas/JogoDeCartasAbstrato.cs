using System;
using System.Collections.Generic;
using System.Linq;

namespace JogosDeCartas
{
    public abstract class JogoDeCartasAbstrato : IGameDeCartas
    {
        public List<IJogador> Jogadores { get; protected set; }
        public Baralho Baralho { get; protected set; }
        public IJogador JogadorAtual { get; protected set; }
        public bool JogoTerminado { get; protected set; }
        protected int indiceJogadorAtual;
        protected Random random;

        protected JogoDeCartasAbstrato(int numeroJogadores)
        {
            random = new Random();
            Jogadores = new List<IJogador>();
            for (int i = 0; i < numeroJogadores; i++)
            {
                Jogadores.Add(CriarJogador($"Jogador {i + 1}"));
            }
            indiceJogadorAtual = 0;
            JogadorAtual = Jogadores[indiceJogadorAtual];
        }

        protected abstract Baralho CriarBaralho();
        protected abstract IJogador CriarJogador(string nome);
        protected abstract bool VerificarCondicaoVitória();
        protected abstract void RealizarJogada(IJogador jogador);

        public void IniciarJogo()
        {
            Baralho = CriarBaralho();
            Baralho.Embaralhar();
            DistribuirCartasIniciais();
        }

        protected virtual void DistribuirCartasIniciais()
        {
            int cartasPorJogador = NumeroCartasIniciaisPorJogador;
            for (int i = 0; i < cartasPorJogador; i++)
            {
                foreach (var jogador in Jogadores)
                {
                    if (Baralho.NumeroDeCartas > 0)
                    {
                        jogador.ReceberCarta(Baralho.PuxarCarta());
                    }
                }
            }
        }

        protected virtual int NumeroCartasIniciaisPorJogador => 5;

        public void JogarTurno()
        {
            if (JogoTerminado) return;

            RealizarJogada(JogadorAtual);
            ProximoJogador();
        }

        private void ProximoJogador()
        {
            indiceJogadorAtual = (indiceJogadorAtual + 1) % Jogadores.Count;
            JogadorAtual = Jogadores[indiceJogadorAtual];
        }

        public void TerminarJogo()
        {
            JogoTerminado = true;
        }
    }
}

