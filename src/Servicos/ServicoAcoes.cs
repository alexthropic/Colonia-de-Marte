using ColoniaEmMarte.Comum;
using ColoniaEmMarte.Modelos;

namespace ColoniaEmMarte.Servicos;

/// <summary>
/// Regras das instruções CM (construir módulo) e DS (desistir), e a validação
/// E1/E2/E3 que também é usada pelo DM e pelo TR.
///
/// Tabela "Módulos" do enunciado:
///
///   Letra  Módulo        Terreno            Custo
///   S      Painel solar  Planície           2 metal
///   X      Extrator      Gelo ou Minério    2 metal + 1 energia
///   H      Habitat       Planície           3 metal + 1 energia
/// </summary>
public static class ServicoAcoes
{
    // ------------------------------------------------------------------
    // Mensagens (texto exato do enunciado)
    // ------------------------------------------------------------------

    public const string ErroSemJogo = "Não existe jogo em curso.";                         // E1
    public const string ErroNaoParticipa = "Jogador não participa no jogo em curso.";      // E2
    public const string ErroNaoEAVez = "Não é a vez do jogador.";                          // E3

    public const string ModuloConstruido = "Módulo construído.";
    public const string ErroTipoInexistente = "Tipo de módulo inexistente.";
    public const string ErroCoordenadaInvalida = "Coordenada inválida.";
    public const string ErroLimiteConstrucoes = "Limite de construções do turno atingido.";
    public const string ErroEspacoOcupado = "Espaço ocupado.";
    public const string ErroTerrenoIncompativel = "Terreno incompatível.";
    public const string ErroNaoLigado = "Espaço não ligado à colónia.";
    public const string ErroRecursosInsuficientes = "Recursos insuficientes.";

    public const string JogadorDesistiu = "Jogador desistiu.";

    // ------------------------------------------------------------------
    // E1, E2, E3 — comum a CM, DS, DM e TR
    // ------------------------------------------------------------------

    /// <summary>
    /// Verifica, por esta ordem:
    ///   E1 — existe jogo em curso;
    ///   E2 — o nome é de um jogador que participa e não desistiu;
    ///   E3 — é a vez desse jogador (só se <paramref name="exigirVez"/> for true; o DS não exige).
    /// </summary>
    /// <param name="jogador">O jogador encontrado (só tem valor se o método devolver null).</param>
    /// <returns>A mensagem do primeiro erro, ou null se estiver tudo bem.</returns>
    public static string? ValidarJogador(string nome, bool exigirVez, out EstadoJogador? jogador)
    {
        jogador = null;
        EstadoJogo? jogo = EstadoJogo.Atual;

        if (jogo == null)
        {
            return ErroSemJogo;
        }

        jogador = jogo.ProcurarAtivo(nome);
        if (jogador == null)
        {
            return ErroNaoParticipa;
        }

        if (exigirVez && jogo.JogadorDaVez != jogador)
        {
            return ErroNaoEAVez;
        }

        return null;
    }

    // ------------------------------------------------------------------
    // CM — Construir módulo
    // ------------------------------------------------------------------

    /// <summary>
    /// CM Nome Tipo Coordenada. Verifica os 10 erros pela ordem do enunciado e,
    /// se nenhum acontecer, constrói o módulo e paga o custo.
    /// Devolve sempre a mensagem a mostrar (só a do primeiro erro, se houver).
    /// </summary>
    public static string ConstruirModulo(string nome, string textoTipo, string textoCoordenada)
    {
        // 1, 2, 3 — jogo em curso, jogador no jogo, é a vez dele
        string? erro = ValidarJogador(nome, true, out EstadoJogador? encontrado);
        if (erro != null)
        {
            return erro;
        }
        EstadoJogador jogador = encontrado!;
        MapaMarte mapa = EstadoJogo.Atual!.Mapa;

        // 4 — tipo de módulo é S, X ou H
        if (!TentarLerTipo(textoTipo, out TipoModulo tipo))
        {
            return ErroTipoInexistente;
        }

        // 5 — coordenada de A1 a H8
        if (!Coordenada.EhValida(textoCoordenada))
        {
            return ErroCoordenadaInvalida;
        }
        Coordenada coordenada = Coordenada.Converter(textoCoordenada);

        // 6 — no máximo 2 construções por turno
        if (!jogador.PodeConstruirMais())
        {
            return ErroLimiteConstrucoes;
        }

        // 7 — o espaço não tem uma Base atribuída nem um módulo
        Celula celula = mapa.Obter(coordenada);
        if (celula.EstaOcupada())
        {
            return ErroEspacoOcupado;
        }

        // 8 — o tipo de módulo pode ser construído neste terreno
        if (!TerrenoPermite(tipo, celula.Terreno))
        {
            return ErroTerrenoIncompativel;
        }

        // 9 — o espaço toca (sem diagonais) na Base ou num módulo do próprio jogador
        if (!mapa.TocaColoniaDe(coordenada, jogador.NumeroBase))
        {
            return ErroNaoLigado;
        }

        // 10 — há energia e metal suficientes
        int custoEnergia = CustoEnergia(tipo);
        int custoMetal = CustoMetal(tipo);
        if (!jogador.TemRecursosPara(custoEnergia, custoMetal))
        {
            return ErroRecursosInsuficientes;
        }

        // Tudo certo: paga, conta a construção do turno e coloca o módulo no mapa
        jogador.RegistarConstrucao(custoEnergia, custoMetal);
        celula.ColocarModulo(LetraDoTipo(tipo), jogador.NumeroBase);
        return ModuloConstruido;
    }

    // ------------------------------------------------------------------
    // DS — Desistir
    // ------------------------------------------------------------------

    /// <summary>Resultado do DS: a mensagem e, se o jogo acabou, o vencedor.</summary>
    public class ResultadoDesistencia
    {
        public string Mensagem { get; }

        /// <summary>Último jogador ativo, se a desistência terminou o jogo; senão null.</summary>
        public EstadoJogador? Vencedor { get; }

        public bool JogoTerminou => Vencedor != null;

        public ResultadoDesistencia(string mensagem, EstadoJogador? vencedor)
        {
            Mensagem = mensagem;
            Vencedor = vencedor;
        }
    }

    /// <summary>
    /// DS Nome. Pode ser feito em qualquer momento (não precisa de ser a vez do jogador).
    /// O jogador deixa de participar, os seus módulos saem do mapa e a sua Base
    /// passa a ser Planície vazia. Se era a vez dele, a vez passa ao jogador ativo
    /// seguinte (sem produção). Se só sobrar um jogador ativo, esse vence.
    /// </summary>
    public static ResultadoDesistencia Desistir(string nome)
    {
        // E1 e E2 (sem E3)
        string? erro = ValidarJogador(nome, false, out EstadoJogador? encontrado);
        if (erro != null)
        {
            return new ResultadoDesistencia(erro, null);
        }
        EstadoJogador jogador = encontrado!;
        EstadoJogo jogo = EstadoJogo.Atual!;

        bool eraAVez = jogo.JogadorDaVez == jogador;
        jogador.Desistir();
        jogo.Mapa.LimparJogador(jogador.NumeroBase);

        List<EstadoJogador> ativos = jogo.JogadoresAtivos();
        if (ativos.Count == 1)
        {
            EstadoJogador vencedor = ativos[0];
            return new ResultadoDesistencia(
                $"{JogadorDesistiu} Jogo terminado. Vencedor: {vencedor.Nome}.", vencedor);
        }

        if (eraAVez)
        {
            jogo.PassarVez();
        }
        return new ResultadoDesistencia(JogadorDesistiu, null);
    }

    // ------------------------------------------------------------------
    // Regras fixas de cada tipo de módulo
    // ------------------------------------------------------------------

    /// <summary>
    /// Converte a letra escrita na instrução CM ("S", "X" ou "H") no tipo de módulo.
    /// Distingue maiúsculas de minúsculas: "s" não é válido.
    /// </summary>
    /// <returns>true se o texto for S, X ou H.</returns>
    public static bool TentarLerTipo(string texto, out TipoModulo tipo)
    {
        switch (texto)
        {
            case "S":
                tipo = TipoModulo.PainelSolar;
                return true;
            case "X":
                tipo = TipoModulo.Extrator;
                return true;
            case "H":
                tipo = TipoModulo.Habitat;
                return true;
            default:
                tipo = TipoModulo.PainelSolar; // valor qualquer, não é usado
                return false;
        }
    }

    /// <summary>Letra do tipo de módulo (S, X ou H), a que fica guardada na Celula e aparece no DJ.</summary>
    public static char LetraDoTipo(TipoModulo tipo)
    {
        switch (tipo)
        {
            case TipoModulo.PainelSolar: return 'S';
            case TipoModulo.Extrator: return 'X';
            default: return 'H';
        }
    }

    /// <summary>Metal necessário para construir um módulo deste tipo.</summary>
    public static int CustoMetal(TipoModulo tipo)
    {
        switch (tipo)
        {
            case TipoModulo.PainelSolar: return 2;
            case TipoModulo.Extrator: return 2;
            default: return 3; // Habitat
        }
    }

    /// <summary>Energia necessária para construir um módulo deste tipo.</summary>
    public static int CustoEnergia(TipoModulo tipo)
    {
        switch (tipo)
        {
            case TipoModulo.PainelSolar: return 0;
            case TipoModulo.Extrator: return 1;
            default: return 1; // Habitat
        }
    }

    /// <summary>
    /// Indica se um tipo de módulo pode ser construído num terreno
    /// (o terreno vem da Celula: "Planície", "Gelo", "Minério" ou "Cratera").
    /// Painel solar e Habitat: só Planície. Extrator: Gelo ou Minério.
    /// Na Cratera não se pode construir nada.
    /// </summary>
    public static bool TerrenoPermite(TipoModulo tipo, string terreno)
    {
        if (tipo == TipoModulo.Extrator)
        {
            return terreno == Celula.Gelo || terreno == Celula.Minerio;
        }

        // Painel solar ou Habitat
        return terreno == Celula.Planicie;
    }
}
