using ColoniaEmMarte.Modelos;

namespace ColoniaEmMarte.Controladores;

/// <summary>Instruções dos jogadores: RJ, LJ, IJ e TJ.</summary>
public class ControladorJogador
{
    public static List<Jogador> jogadores = new();
    public static List<EstadoJogador> jogadoresEmJogo = new(); // pela ordem de jogo (inclui desistentes)
    public static bool JogoEmCurso = false;

    /// <summary>Procura um jogador registado pelo nome (null se não existir).</summary>
    public static Jogador? ObterJogador(string nome)
    {
        return jogadores.Find(j => j.Nome == nome);
    }

    /// <summary>RJ — Registar jogador.</summary>
    public static string RegistarJogador(string nome)
    {
        if (ObterJogador(nome) != null)
            return "Jogador existente.";

        jogadores.Add(new Jogador(nome));
        return "Jogador registado com sucesso.";
    }

    /// <summary>LJ — Listar jogadores (por vitórias e depois por nome).</summary>
    public static string ListarJogadores()
    {
        if (!jogadores.Any())
            return "Sem jogadores registados.";

        var ordenados = jogadores
            .OrderByDescending(j => j.Vitorias)
            .ThenBy(j => j.Nome, StringComparer.Ordinal)
            .ToList();

        string resultado = "";
        foreach (var j in ordenados)
            resultado += $"{j.Nome} {j.Jogos} {j.Vitorias} {j.Empates} {j.Derrotas}\n";

        return resultado.TrimEnd();
    }

    /// <summary>IJ — Iniciar jogo (2 a 4 jogadores).</summary>
    public static string IniciarJogo(string[] nomes)
    {
        if (JogoEmCurso)
            return "Existe um jogo em curso.";

        foreach (string nome in nomes)
            if (ObterJogador(nome) == null)
                return "Jogador inexistente.";

        if (nomes.Distinct().Count() != nomes.Length)
            return "Jogador repetido.";

        // O 1.º jogador fica com a Base 1, o 2.º com a Base 2, ...
        // O EstadoJogador já começa com 3 energia, 2 água, 6 metal e 0 colonos.
        jogadoresEmJogo.Clear();
        for (int i = 0; i < nomes.Length; i++)
            jogadoresEmJogo.Add(new EstadoJogador(nomes[i], i + 1));

        JogoEmCurso = true;
        return "Jogo iniciado com sucesso.";
    }

    /// <summary>TJ — Terminar jogo (vence o jogador ativo com mais colonos).</summary>
    public static string TerminarJogo()
    {
        if (!JogoEmCurso)
            return "Não existe jogo em curso.";

        List<EstadoJogador> ativos = jogadoresEmJogo.Where(p => p.Ativo).ToList();
        int maxColonos = ativos.Max(p => p.Colonos);
        List<EstadoJogador> melhores = ativos.Where(p => p.Colonos == maxColonos).ToList();

        FinalizarJogo(melhores);

        if (melhores.Count == 1)
            return $"Jogo terminado. Vencedor: {melhores[0].Nome}.";

        return $"Jogo terminado. Empate: {string.Join(", ", melhores.Select(p => p.Nome))}.";
    }

    /// <summary>Atualiza o historial e termina o jogo. Também usado pelo TT e pelo DS.</summary>
    public static void FinalizarJogo(List<EstadoJogador> vencedores)
    {
        bool empate = vencedores.Count > 1;

        foreach (EstadoJogador participante in jogadoresEmJogo) // inclui desistentes
        {
            Jogador jogador = ObterJogador(participante.Nome)!;
            jogador.Jogos++;

            if (!vencedores.Contains(participante))
                jogador.Derrotas++;
            else if (empate)
                jogador.Empates++;
            else
                jogador.Vitorias++;
        }

        JogoEmCurso = false;
    }
}
