namespace ColoniaEmMarte.Modelos
{
    /// Um espaço da grelha marciana. Guarda o terreno fixo, a base atribuída (se existir) e o módulo construído (se existir).
    public class Celula
    {
        public const string Planicie = "Planície";
        public const string Gelo = "Gelo";
        public const string Minerio = "Minério";
        public const string Cratera = "Cratera";
        public const char SemModulo = '-';
        public string Terreno { get; }
        public int BaseDoJogador { get; private set; }
        public char TipoModulo { get; private set; }
        public int DonoModulo { get; private set; }
        public Celula(string terreno)
        {
            Terreno = terreno;
            BaseDoJogador = 0;
            TipoModulo = SemModulo;
            DonoModulo = 0;
        }

        /// Diz se o espaço tem uma Base atribuída a algum jogador.
        public bool TemBase()
        {
            return BaseDoJogador != 0;
        }

        /// Diz se o espaço tem um módulo construído.
        public bool TemModulo()
        {
            return DonoModulo != 0;
        }

        /// Diz se o espaço está ocupado por uma Base atribuída ou por um módulo.
        public bool EstaOcupada()
        {
            return TemBase() || TemModulo();
        }

        /// Atribui a Base do jogador a este espaço.
        public void AtribuirBase(int jogador)
        {
            BaseDoJogador = jogador;
        }

        /// Remove a Base e o espaço passa a ser tratado como Planície vazia.
        public void RemoverBase()
        {
            BaseDoJogador = 0;
        }

        /// Coloca um módulo do tipo indicado, pertencente ao jogador.
        public void ColocarModulo(char tipo, int jogador)
        {
            TipoModulo = tipo;
            DonoModulo = jogador;
        }

        /// Remove o módulo e deixa o espaço vazio.
        public void RemoverModulo()
        {
            TipoModulo = SemModulo;
            DonoModulo = 0;
        }
    }
}