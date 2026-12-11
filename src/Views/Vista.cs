// VIEW - Classe Vista: é a única parte do programa que escreve no ecrã.
class Vista
{
    // ---------- Mensagens comuns ----------
    public const string InstrucaoInvalida = "Instrução inválida.";
    public const string SemJogo = "Não existe jogo em curso.";                     // E1
    public const string NaoParticipa = "Jogador não participa no jogo em curso.";  // E2
    public const string NaoEAVez = "Não é a vez do jogador.";                      // E3
    public const string CoordenadaInvalida = "Coordenada inválida.";
    public const string RecursosInsuficientes = "Recursos insuficientes.";

    // ---------- RJ / LJ / IJ ----------
    public const string JogadorRegistado = "Jogador registado com sucesso.";
    public const string JogadorExistente = "Jogador existente.";
    public const string SemJogadores = "Sem jogadores registados.";
    public const string JogoIniciado = "Jogo iniciado com sucesso.";
    public const string JogoEmCurso = "Existe um jogo em curso.";
    public const string JogadorInexistente = "Jogador inexistente.";
    public const string JogadorRepetido = "Jogador repetido.";

    // ---------- CM / DM ----------
    public const string ModuloConstruido = "Módulo construído.";
    public const string TipoInexistente = "Tipo de módulo inexistente.";
    public const string LimiteConstrucoes = "Limite de construções do turno atingido.";
    public const string EspacoOcupado = "Espaço ocupado.";
    public const string TerrenoIncompativel = "Terreno incompatível.";
    public const string EspacoNaoLigado = "Espaço não ligado à colónia.";
    public const string ModuloDemolido = "Módulo demolido.";
    public const string SemModuloDoJogador = "Não existe módulo do jogador nesse espaço.";
    public const string ModulosIsolados = "A demolição deixaria módulos isolados.";

    // ---------- TR / DS ----------
    public const string TrocaEfetuada = "Troca efetuada.";
    public const string RecursoInexistente = "Recurso inexistente.";
    public const string RecursosIguais = "Os recursos têm de ser diferentes.";
    public const string JogadorDesistiu = "Jogador desistiu.";

    // Escreve uma mensagem simples
    public void Mostrar(string mensagem)
    {
        Console.WriteLine(mensagem);
    }

    // LJ - uma linha por jogador
    public void MostrarJogadores(Jogador[] jogadores)
    {
        foreach (Jogador j in jogadores)
        {
            Console.WriteLine($"{j.Nome} {j.Jogos} {j.Vitorias} {j.Empates} {j.Derrotas}");
        }
    }

    // DJ - mapa, ronda, jogador da vez e estado dos jogadores ativos
    public void MostrarDetalhes(Jogo jogo)
    {
        for (int l = 0; l < 8; l++)
        {
            string texto = (l + 1).ToString();
            for (int c = 0; c < 8; c++)
            {
                texto += " " + jogo.Mapa.Celula(l, c);
            }
            Console.WriteLine(texto);
        }

        if (jogo.Tempestade)
        {
            Console.WriteLine($"Ronda {jogo.Ronda} (tempestade) - Vez: {jogo.JogadorDaVez.Nome}");
        }
        else
        {
            Console.WriteLine($"Ronda {jogo.Ronda} - Vez: {jogo.JogadorDaVez.Nome}");
        }

        for (int i = 0; i < jogo.NumParticipantes; i++)
        {
            Jogador j = jogo.ObterParticipante(i);
            if (j.Ativo)
            {
                Console.WriteLine($"J{j.NumeroBase} {j.Nome} - E:{j.Energia} A:{j.Agua} M:{j.Metal} - Colonos: {j.Colonos}");
            }
        }
    }

    // TT - producao = { energia, agua, metal, habitatsAtivos, totalHabitats }
    public void MostrarTurnoTerminado(int[] producao, string nomeProximo)
    {
        Console.WriteLine(TextoProducao(producao) + $" Novo turno do jogador {nomeProximo}.");
    }

    // TT quando a produção dá a vitória
    public void MostrarTurnoComVitoria(int[] producao, string vencedor)
    {
        Console.WriteLine(TextoProducao(producao) + $" Jogo terminado. Vencedor: {vencedor}.");
    }

    private string TextoProducao(int[] p)
    {
        return $"Turno terminado. Produção: E+{p[0]} A+{p[1]} M+{p[2]}. Habitats ativos: {p[3]} de {p[4]}.";
    }

    // DS quando só resta um jogador
    public void MostrarDesistenciaComVitoria(string vencedor)
    {
        Console.WriteLine($"{JogadorDesistiu} Jogo terminado. Vencedor: {vencedor}.");
    }

    // TJ - um vencedor ou empate (nomes pela ordem de jogo)
    public void MostrarFimDeJogo(Jogador[] vencedores)
    {
        if (vencedores.Length == 1)
        {
            Console.WriteLine($"Jogo terminado. Vencedor: {vencedores[0].Nome}.");
            return;
        }
        string nomes = vencedores[0].Nome;
        for (int i = 1; i < vencedores.Length; i++)
        {
            nomes += ", " + vencedores[i].Nome;
        }
        Console.WriteLine($"Jogo terminado. Empate: {nomes}.");
    }
}
