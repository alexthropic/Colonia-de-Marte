namespace ColoniaEmMarte.Modelos;

/// <summary>
/// Estado de um jogador DENTRO do jogo em curso: a sua Base, os recursos,
/// os colonos, quantos módulos já construiu neste turno e se ainda está ativo.
///
/// É diferente da classe Jogador, que guarda o historial (jogos, vitórias, ...)
/// e existe mesmo sem jogo em curso. Um EstadoJogador é criado no IJ
/// (pelo EstadoJogo) e deixa de ser usado quando o jogo termina.
///
/// Os valores só mudam através dos métodos desta classe (private set),
/// para nenhuma outra parte do programa os alterar por engano.
/// </summary>
public class EstadoJogador
{
    // ---------- Constantes do enunciado ----------

    /// <summary>Recursos com que cada jogador começa o jogo.</summary>
    public const int EnergiaInicial = 3;
    public const int AguaInicial = 2;
    public const int MetalInicial = 6;

    /// <summary>Máximo de módulos que se podem construir num turno (erro 6 do CM).</summary>
    public const int MaximoConstrucoesPorTurno = 2;

    // ---------- Dados do jogador no jogo ----------

    /// <summary>Nome do jogador (o mesmo do RJ).</summary>
    public string Nome { get; }

    /// <summary>
    /// Número da Base (1 a 4), igual à posição do jogador na ordem do IJ:
    /// 1.º = Base 1 (B2), 2.º = Base 2 (G7), 3.º = Base 3 (G2), 4.º = Base 4 (B7).
    /// É também o número que aparece no mapa (B1, S1, X2, ...).
    /// </summary>
    public int NumeroBase { get; }

    public int Energia { get; private set; }
    public int Agua { get; private set; }
    public int Metal { get; private set; }
    public int Colonos { get; private set; }

    /// <summary>Quantos módulos o jogador já construiu no turno atual.</summary>
    public int ConstrucoesNoTurno { get; private set; }

    /// <summary>Fica false quando o jogador desiste (DS).</summary>
    public bool Ativo { get; private set; }

    /// <summary>
    /// Estado inicial de um jogador quando o jogo começa (IJ):
    /// recursos iniciais, 0 colonos, 0 construções e ativo.
    /// </summary>
    public EstadoJogador(string nome, int numeroBase)
    {
        Nome = nome;
        NumeroBase = numeroBase;
        Energia = EnergiaInicial;
        Agua = AguaInicial;
        Metal = MetalInicial;
        Colonos = 0;
        ConstrucoesNoTurno = 0;
        Ativo = true;
    }

    // ---------- Construção (CM) ----------

    /// <summary>Indica se o jogador ainda pode construir neste turno (erro 6 do CM).</summary>
    public bool PodeConstruirMais()
    {
        return ConstrucoesNoTurno < MaximoConstrucoesPorTurno;
    }

    /// <summary>Indica se o jogador tem a energia e o metal de um custo (erro 10 do CM).</summary>
    public bool TemRecursosPara(int custoEnergia, int custoMetal)
    {
        return Energia >= custoEnergia && Metal >= custoMetal;
    }

    /// <summary>
    /// Paga o custo de um módulo e conta mais uma construção no turno.
    /// Só é chamado depois de todas as verificações do CM passarem,
    /// por isso os recursos nunca ficam negativos.
    /// </summary>
    public void RegistarConstrucao(int custoEnergia, int custoMetal)
    {
        Energia -= custoEnergia;
        Metal -= custoMetal;
        ConstrucoesNoTurno++;
    }

    /// <summary>Volta a pôr as construções a 0, quando a vez passa para este jogador.</summary>
    public void ReiniciarConstrucoes()
    {
        ConstrucoesNoTurno = 0;
    }

    // ---------- Recursos e colonos usados por outras instruções ----------

    /// <summary>
    /// Soma (ou subtrai, com valores negativos) energia, água e metal.
    /// Usado no DM (+1 metal), no TR (-3 de um recurso, +1 de outro) e no TT (produção).
    /// </summary>
    public void AlterarRecursos(int energia, int agua, int metal)
    {
        Energia += energia;
        Agua += agua;
        Metal += metal;
    }

    /// <summary>Mais um colono: um Habitat foi abastecido no TT.</summary>
    public void AdicionarColono()
    {
        Colonos++;
    }

    // ---------- Desistência (DS) ----------

    /// <summary>
    /// Marca o jogador como desistente. Deixa de participar no jogo (erro E2)
    /// e de receber a vez. Os módulos e a Base são retirados do mapa no ServicoAcoes.
    /// </summary>
    public void Desistir()
    {
        Ativo = false;
    }
}
