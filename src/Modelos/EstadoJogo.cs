namespace ColoniaEmMarte.Modelos;

/// <summary>
/// Estado do jogo em curso: o mapa, os jogadores pela ordem de jogo, a ronda
/// e de quem é a vez. Só existe um jogo de cada vez, guardado em Atual.
///
/// É usado por todas as instruções que precisam do jogo (CM, DS, DM, TR, TT, DJ):
///   - o IJ cria-o:            EstadoJogo.Atual = new EstadoJogo(nomes);
///   - o TJ (e o TT/DS que dão vencedor) apaga-o:  EstadoJogo.Atual = null;
/// </summary>
public class EstadoJogo
{
    /// <summary>Jogo em curso, ou null se não houver (erro E1).</summary>
    public static EstadoJogo? Atual { get; set; }

    public MapaMarte Mapa { get; }

    /// <summary>
    /// Jogadores pela ordem do IJ, incluindo os que desistiram (Ativo = false).
    /// O 1.º fica com a Base 1, o 2.º com a Base 2, etc.
    /// </summary>
    public List<EstadoJogador> Jogadores { get; }

    /// <summary>Ronda atual, começa em 1. As rondas múltiplas de 4 são de tempestade.</summary>
    public int Ronda { get; private set; }

    /// <summary>Posição, na lista Jogadores, do jogador da vez.</summary>
    private int indiceDaVez;

    /// <summary>
    /// Começa um jogo: cria o estado de cada jogador (recursos iniciais) e atribui-lhe
    /// a Base no mapa. A vez é do 1.º jogador e a ronda é a 1.
    /// </summary>
    public EstadoJogo(List<string> nomesPorOrdem)
    {
        Mapa = new MapaMarte();
        Jogadores = new List<EstadoJogador>();
        for (int i = 0; i < nomesPorOrdem.Count; i++)
        {
            int numeroBase = i + 1;
            Jogadores.Add(new EstadoJogador(nomesPorOrdem[i], numeroBase));
            Mapa.AtribuirBase(numeroBase);
        }
        Ronda = 1;
        indiceDaVez = 0;
    }

    /// <summary>Jogador a quem pertence a vez.</summary>
    public EstadoJogador JogadorDaVez
    {
        get { return Jogadores[indiceDaVez]; }
    }

    /// <summary>As rondas múltiplas de 4 (4, 8, 12, ...) são rondas de tempestade.</summary>
    public bool EmTempestade
    {
        get { return Ronda % 4 == 0; }
    }

    /// <summary>Jogador que ainda não desistiu, com esse nome; null se não existir (erro E2).</summary>
    public EstadoJogador? ProcurarAtivo(string nome)
    {
        foreach (EstadoJogador jogador in Jogadores)
        {
            if (jogador.Ativo && jogador.Nome == nome)
            {
                return jogador;
            }
        }
        return null;
    }

    /// <summary>Jogadores que ainda não desistiram, pela ordem de jogo.</summary>
    public List<EstadoJogador> JogadoresAtivos()
    {
        List<EstadoJogador> ativos = new List<EstadoJogador>();
        foreach (EstadoJogador jogador in Jogadores)
        {
            if (jogador.Ativo)
            {
                ativos.Add(jogador);
            }
        }
        return ativos;
    }

    /// <summary>
    /// Passa a vez ao jogador ativo seguinte (salta os desistentes).
    /// Se a vez der a volta, do último ativo para o primeiro ativo, a ronda aumenta 1.
    /// O jogador que recebe a vez começa o turno com 0 construções.
    /// Usado no fim do TT e no DS do jogador da vez.
    /// </summary>
    public void PassarVez()
    {
        int anterior = indiceDaVez;
        int proximo = IndiceDoProximoAtivo();

        if (proximo <= anterior)
        {
            Ronda++;
        }

        indiceDaVez = proximo;
        JogadorDaVez.ReiniciarConstrucoes();
    }

    /// <summary>
    /// Jogador ativo que recebe a vez a seguir ao jogador da vez, sem passar a vez.
    /// O TT precisa dele para escrever "Novo turno do jogador ...".
    /// </summary>
    public EstadoJogador ProximoJogadorAtivo()
    {
        return Jogadores[IndiceDoProximoAtivo()];
    }

    /// <summary>Posição do jogador ativo seguinte na ordem de jogo (salta os desistentes).</summary>
    private int IndiceDoProximoAtivo()
    {
        int proximo = indiceDaVez;
        do
        {
            proximo = (proximo + 1) % Jogadores.Count;
        }
        while (!Jogadores[proximo].Ativo);
        return proximo;
    }
}
