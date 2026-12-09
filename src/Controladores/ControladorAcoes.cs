using ColoniaEmMarte.Comum;
using ColoniaEmMarte.Modelos;
using ColoniaEmMarte.Servicos;
using ColoniaEmMarte.Vistas;

namespace ColoniaEmMarte.Controladores;

/// <summary>
/// Entrada das instruções CM, DM, TR, TT, DJ e DS: confirma o número de argumentos,
/// chama o serviço certo e devolve a mensagem a escrever.
///
/// Recebe os argumentos já separados, sem o código da instrução.
/// Exemplo: para "CM Ana S C2" recebe { "Ana", "S", "C2" }.
/// </summary>
public static class ControladorAcoes
{
    /// <summary>CM Nome Tipo Coordenada</summary>
    public static string ConstruirModulo(string[] argumentos)
    {
        if (argumentos.Length != 3)
        {
            return Mensagens.InstrucaoInvalida;
        }
        return ServicoAcoes.ConstruirModulo(argumentos[0], argumentos[1], argumentos[2]);
    }

    /// <summary>DM Nome Coordenada</summary>
    public static string DemolirModulo(string[] argumentos)
    {
        if (argumentos.Length != 2)
        {
            return Mensagens.InstrucaoInvalida;
        }
        return ServicoAcoes.DemolirModulo(argumentos[0], argumentos[1]);
    }

    /// <summary>TR Nome RecursoEntregue RecursoRecebido</summary>
    public static string TrocarRecursos(string[] argumentos)
    {
        if (argumentos.Length != 3)
        {
            return Mensagens.InstrucaoInvalida;
        }
        return ServicoAcoes.TrocarRecursos(argumentos[0], argumentos[1], argumentos[2]);
    }

    /// <summary>
    /// TT Nome. Se o jogador chegar aos 15 colonos, termina o jogo e atualiza
    /// o historial de todos os participantes (como no TJ e no DS).
    /// </summary>
    public static string TerminarTurno(string[] argumentos)
    {
        if (argumentos.Length != 1)
        {
            return Mensagens.InstrucaoInvalida;
        }

        ServicoProducao.ResultadoTurno resultado = ServicoProducao.TerminarTurno(argumentos[0]);

        if (resultado.Vencedor != null)
        {
            TerminarJogoComVencedor(resultado.Vencedor.Nome);
        }

        return resultado.Mensagem;
    }

    /// <summary>
    /// DJ. Ao contrário das outras instruções, escreve várias linhas,
    /// por isso escreve diretamente na consola em vez de devolver a mensagem.
    /// </summary>
    public static void DetalhesJogo(string[] argumentos)
    {
        if (argumentos.Length != 0)
        {
            Console.WriteLine(Mensagens.InstrucaoInvalida);
        }
        else if (EstadoJogo.Atual == null)
        {
            Console.WriteLine(Mensagens.E1_SemJogo);
        }
        else
        {
            VistaTabuleiro.MostrarJogo(EstadoJogo.Atual);
        }
    }

    /// <summary>
    /// DS Nome. As regras estão no ServicoAcoes.Desistir; aqui, se só sobrar
    /// um jogador, termina-se o jogo e atualiza-se o historial, como no TJ.
    /// </summary>
    public static string Desistir(string[] argumentos)
    {
        if (argumentos.Length != 1)
        {
            return Mensagens.InstrucaoInvalida;
        }

        string mensagem = ServicoAcoes.Desistir(argumentos[0], out EstadoJogador? vencedor);

        if (vencedor != null)
        {
            TerminarJogoComVencedor(vencedor.Nome);
        }

        return mensagem;
    }

    /// <summary>
    /// Fim do jogo com um vencedor (pelo TT, aos 15 colonos, ou pelo DS, quando só
    /// sobra um jogador). Atualiza o historial de todos os participantes, incluindo
    /// os que desistiram: +1 jogo, +1 vitória para o vencedor e +1 derrota para os
    /// outros. Depois deixa de haver jogo em curso.
    /// </summary>
    private static void TerminarJogoComVencedor(string nomeVencedor)
    {
        Jogador? vencedor = ControladorJogador.jogadoresEmJogo.Find(j => j.Nome == nomeVencedor);
        if (vencedor != null)
        {
            ControladorJogador.FinalizarJogo(new List<Jogador> { vencedor });
        }

        // O jogo acaba sempre, mesmo que o historial não pudesse ser atualizado
        EstadoJogo.Atual = null;
    }
}
