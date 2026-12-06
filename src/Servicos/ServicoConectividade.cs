using ColoniaEmMarte.Comum;
using ColoniaEmMarte.Modelos;

namespace ColoniaEmMarte.Servicos
{
    public class ServicoConectividade
    {
        /// Indica se todos os módulos do jogador estão ligados à sua Base.
        public bool TodosLigadosABase(MapaMarte mapa, int jogador)
        {
            return TodosLigadosABase(mapa, jogador, null);
        }

        /// Indica se, depois de demolir o módulo da coordenada indicada, pelo menos um módulo do jogador ficaria sem ligação à sua Base.

        public bool DemolicaoIsolaModulos(MapaMarte mapa, int jogador, Coordenada demolida)
        {
            return !TodosLigadosABase(mapa, jogador, demolida);
        }

        /// Pesquisa em largura (BFS) a partir da Base do jogador.
        private bool TodosLigadosABase(MapaMarte mapa, int jogador, Coordenada? ignorada)
        {
            int totalModulos = ContarModulos(mapa, jogador, ignorada);

            bool[,] visitada = new bool[Coordenada.Tamanho, Coordenada.Tamanho];
            Coordenada[] fila = new Coordenada[Coordenada.Tamanho * Coordenada.Tamanho];
            int inicio = 0;
            int fim = 0;

            Coordenada posicaoBase = mapa.PosicaoDaBase(jogador);
            visitada[posicaoBase.Coluna, posicaoBase.Linha] = true;
            fila[fim] = posicaoBase;
            fim++;

            int modulosAlcancados = 0;
            while (inicio < fim)
            {
                Coordenada atual = fila[inicio];
                inicio++;

                Coordenada[] vizinhas = atual.Vizinhas();
                for (int i = 0; i < vizinhas.Length; i++)
                {
                    Coordenada vizinha = vizinhas[i];
                    if (visitada[vizinha.Coluna, vizinha.Linha])
                    {
                        continue;
                    }
                    if (!EhModuloDoJogador(mapa, jogador, vizinha, ignorada))
                    {
                        continue;
                    }

                    visitada[vizinha.Coluna, vizinha.Linha] = true;
                    fila[fim] = vizinha;
                    fim++;
                    modulosAlcancados++;
                }
            }

            return modulosAlcancados == totalModulos;
        }

        /// Conta os módulos do jogador no mapa, sem contar a Base nem o espaço ignorado.
        private int ContarModulos(MapaMarte mapa, int jogador, Coordenada? ignorada)
        {
            int total = 0;
            for (int linha = 0; linha < Coordenada.Tamanho; linha++)
            {
                for (int coluna = 0; coluna < Coordenada.Tamanho; coluna++)
                {
                    Coordenada coordenada = new Coordenada(coluna, linha);
                    if (EhModuloDoJogador(mapa, jogador, coordenada, ignorada))
                    {
                        total++;
                    }
                }
            }
            return total;
        }

        /// Indica se o espaço tem um módulo do jogador e não é o espaço ignorado.
        private bool EhModuloDoJogador(MapaMarte mapa, int jogador, Coordenada coordenada, Coordenada? ignorada)
        {
            bool eIgnorada = ignorada != null
                && coordenada.Coluna == ignorada.Coluna
                && coordenada.Linha == ignorada.Linha;
            return !eIgnorada && mapa.TemModuloDoJogador(coordenada, jogador);
        }
    }
}