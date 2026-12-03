using ColoniaEmMarte.Comum;

namespace ColoniaEmMarte.Modelos
{
    public class MapaMarte
    {
        private const string PrefixoBase = "Base ";
        private static readonly string[,] MapaDoEnunciado =
        {
            { "Planície", "Gelo",   "Planície", "Minério",  "Minério", "Planície", "Gelo",   "Planície" },
            { "Minério",  "Base 1", "Planície", "Planície", "Cratera", "Planície", "Base 3", "Minério"  },
            { "Planície", "Planície", "Gelo",   "Planície", "Planície", "Gelo",    "Planície", "Planície" },
            { "Cratera",  "Planície", "Minério", "Planície", "Gelo",    "Minério", "Planície", "Cratera" },
            { "Cratera",  "Planície", "Minério", "Gelo",     "Planície", "Minério", "Planície", "Cratera" },
            { "Planície", "Planície", "Gelo",   "Planície", "Planície", "Gelo",    "Planície", "Planície" },
            { "Minério",  "Base 4", "Planície", "Cratera",  "Planície", "Planície", "Base 2", "Minério"  },
            { "Planície", "Gelo",   "Planície", "Minério",  "Minério", "Planície", "Gelo",   "Planície" }
        };

        private readonly Celula[,] celulas;

        /// Posição da Base de cada jogador (índice 0 = Base 1).
        private readonly Coordenada[] posicoesDasBases;

        /// Cria o mapa sem módulos e sem Bases atribuídas.
        public MapaMarte()
        {
            celulas = new Celula[Coordenada.Tamanho, Coordenada.Tamanho];
            posicoesDasBases = new Coordenada[4];

            for (int linha = 0; linha < Coordenada.Tamanho; linha++)
            {
                for (int coluna = 0; coluna < Coordenada.Tamanho; coluna++)
                {
                    string texto = MapaDoEnunciado[linha, coluna];
                    if (texto.StartsWith(PrefixoBase))
                    {
                        int numeroDaBase = texto[PrefixoBase.Length] - '1';
                        posicoesDasBases[numeroDaBase] = new Coordenada(coluna, linha);
                        texto = Celula.Planicie;
                    }
                    celulas[coluna, linha] = new Celula(texto);
                }
            }
        }

        /// Devolve a célula da coordenada indicada.
        public Celula Obter(Coordenada coordenada)
        {
            return celulas[coordenada.Coluna, coordenada.Linha];
        }

        /// Posição da Base do jogador.
        public Coordenada PosicaoDaBase(int jogador)
        {
            return posicoesDasBases[jogador - 1];
        }

        /// Atribui ao jogador (1 a 4) a sua Base, na posição fixa do enunciado.
        public void AtribuirBase(int jogador)
        {
            Obter(PosicaoDaBase(jogador)).AtribuirBase(jogador);
        }

        /// Indica se o espaço toca a Base ou um módulo do jogador, módulos de outros jogadores não contam.
        public bool TocaColoniaDe(Coordenada coordenada, int jogador)
        {
            Coordenada[] vizinhas = coordenada.Vizinhas();
            for (int i = 0; i < vizinhas.Length; i++)
            {
                Celula vizinha = Obter(vizinhas[i]);
                if (vizinha.BaseDoJogador == jogador || vizinha.DonoModulo == jogador)
                {
                    return true;
                }
            }
            return false;
        }

        /// Indica se existe um módulo do jogador nesse espaço (a Base não conta).
        public bool TemModuloDoJogador(Coordenada coordenada, int jogador)
        {
            return Obter(coordenada).DonoModulo == jogador;
        }

        /// Remove do mapa todos os módulos do jogador e a sua Base, a posição da Base passa a Planície vazia.
        public void LimparJogador(int jogador)
        {
            for (int linha = 0; linha < Coordenada.Tamanho; linha++)
            {
                for (int coluna = 0; coluna < Coordenada.Tamanho; coluna++)
                {
                    Celula celula = celulas[coluna, linha];
                    if (celula.DonoModulo == jogador)
                    {
                        celula.RemoverModulo();
                    }
                    if (celula.BaseDoJogador == jogador)
                    {
                        celula.RemoverBase();
                    }
                }
            }
        }
    }
}