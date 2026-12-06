namespace ColoniaEmMarte.Comum
{
    /// Posição na grelha 8x8 de Marte, converte o texto "A1".."H8" para índices
    public class Coordenada
    {
        /// Número de colunas e de linhas da grelha.
        public const int Tamanho = 8;

        /// Índice da coluna, de 0 (A) a 7 (H).
        public int Coluna { get; }

        /// Índice da linha de 0 (linha 1) a 7 (linha 8).
        public int Linha { get; }

        /// Cria uma coordenada a partir de índices já conhecidos (0 a 7).
        public Coordenada(int coluna, int linha)
        {
            Coluna = coluna;
            Linha = linha;
        }

        /// Indica se o texto é uma coordenada válida: exatamente 2 caracteres,uma letra maiúscula de A a H seguida de um algarismo de 1 a 8.

        public static bool EhValida(string texto)
        {
            if (texto == null || texto.Length != 2)
            {
                return false;
            }

            bool colunaValida = texto[0] >= 'A' && texto[0] <= 'H';
            bool linhaValida = texto[1] >= '1' && texto[1] <= '8';
            return colunaValida && linhaValida;
        }

        /// Converte um texto válido, tipo "C2" dá Coluna 2 e Linha 1.
        public static Coordenada Converter(string texto)
        {
            return new Coordenada(texto[0] - 'A', texto[1] - '1');
        }

        /// Indica se a outra coordenada é vizinha direta (cima, baixo, esquerda ou direita). A diagonal e a própria posição não contam.
        public bool EstaAdjacenteA(Coordenada outra)
        {
            int difColuna = Coluna - outra.Coluna;
            int difLinha = Linha - outra.Linha;
            if (difColuna < 0)
            {
                difColuna = -difColuna;
            }
            if (difLinha < 0)
            {
                difLinha = -difLinha;
            }
            return difColuna + difLinha == 1;
        }

        /// Devolve as vizinhas diretas que existem dentro da grelha (2 num canto, 3 numa borda, 4 no interior).
        public Coordenada[] Vizinhas()
        {
            // Deslocamentos: cima, baixo, esquerda, direita.
            int[] deltaColuna = { 0, 0, -1, 1 };
            int[] deltaLinha = { -1, 1, 0, 0 };

            int total = 0;
            for (int i = 0; i < 4; i++)
            {
                if (DentroDaGrelha(Coluna + deltaColuna[i], Linha + deltaLinha[i]))
                {
                    total++;
                }
            }

            Coordenada[] vizinhas = new Coordenada[total];
            int posicao = 0;
            for (int i = 0; i < 4; i++)
            {
                int coluna = Coluna + deltaColuna[i];
                int linha = Linha + deltaLinha[i];
                if (DentroDaGrelha(coluna, linha))
                {
                    vizinhas[posicao] = new Coordenada(coluna, linha);
                    posicao++;
                }
            }
            return vizinhas;
        }

        /// Escreve a coordenada no formato do enunciado, por exemplo "C2".
        public override string ToString()
        {
            return "" + (char)('A' + Coluna) + (char)('1' + Linha);
        }

        private static bool DentroDaGrelha(int coluna, int linha)
        {
            return coluna >= 0 && coluna < Tamanho && linha >= 0 && linha < Tamanho;
        }
    }
}