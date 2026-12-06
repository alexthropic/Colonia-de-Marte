using ColoniaEmMarte.Comum;
using ColoniaEmMarte.Modelos;

namespace ColoniaEmMarte.Vistas;

public static class VistaTabuleiro
{
    /// <summary>
    /// DJ — mostra o jogo em curso: as 8 linhas do mapa, a linha da ronda e,
    /// pela ordem de jogo, uma linha por cada jogador ativo.
    /// </summary>
    public static void MostrarJogo(EstadoJogo jogo)
    {
        string[,] grelha = new string[Coordenada.Tamanho, Coordenada.Tamanho];
        for (int linha = 0; linha < Coordenada.Tamanho; linha++)
        {
            for (int coluna = 0; coluna < Coordenada.Tamanho; coluna++)
            {
                grelha[linha, coluna] = SimboloDaCelula(jogo.Mapa.Obter(new Coordenada(coluna, linha)));
            }
        }

        DesenharGrelha(grelha);
        DesenharRondaETurno(jogo.Ronda, jogo.JogadorDaVez.Nome);

        foreach (EstadoJogador jogador in jogo.JogadoresAtivos())
        {
            DesenharInfoJogador(jogador.NumeroBase, jogador.Nome,
                jogador.Energia, jogador.Agua, jogador.Metal, jogador.Colonos);
        }
    }

    /// <summary>
    /// Os 2 caracteres de um espaço do mapa (tabela do DJ no enunciado):
    /// Base "B1", módulo "S1"/"X2"/"H3", ou o terreno vazio "--", "~~", "^^", "##".
    /// Uma Base sem jogador é tratada como Planície vazia ("--").
    /// </summary>
    private static string SimboloDaCelula(Celula celula)
    {
        if (celula.TemBase())
        {
            return "B" + celula.BaseDoJogador;
        }
        if (celula.TemModulo())
        {
            return "" + celula.TipoModulo + celula.DonoModulo;
        }

        switch (celula.Terreno)
        {
            case Celula.Gelo: return "~~";
            case Celula.Minerio: return "^^";
            case Celula.Cratera: return "##";
            default: return "--"; // Planície
        }
    }


    /// Imprime a grelha 8x8 exatamente como pedido no enunciado.
    /// Cada linha começa com o número (1 a 8) e tem 8 células separadas por espaço.
  
    public static void DesenharGrelha(string[,] grelha)
    {
        for (int linha = 0; linha < 8; linha++)
        {
            // Número da linha de 1 a 8 seguido de espaço
            Console.Write((linha + 1) + " ");

            for (int col = 0; col < 8; col++)
            {
                Console.Write(grelha[linha, col]);

                // Adiciona espaço entre colunas, mas não no final da linha
                if (col < 7)
                {
                    Console.Write(" ");
                }
            }
            // Muda para a linha seguinte
            Console.WriteLine();
        }
    }


    /// Imprime a linha da ronda:
    /// "Ronda R - Vez: Nome" ou "Ronda R (tempestade) - Vez: Nome"

    public static void DesenharRondaETurno(int ronda, string nomeJogadorVez)
    {
        bool ehTempestade = (ronda % 4 == 0);

        if (ehTempestade)
        {
            Console.WriteLine($"Ronda {ronda} (tempestade) - Vez: {nomeJogadorVez}");
        }
        else
        {
            Console.WriteLine($"Ronda {ronda} - Vez: {nomeJogadorVez}");
        }
    }


    /// Imprime a linha de estado de um jogador:
    /// "Jn NomeJogador - E:e A:a M:m - Colonos: c"
    public static void DesenharInfoJogador(int numeroBase, string nome, int energia, int agua, int metal, int colonos)
    {
        Console.WriteLine($"J{numeroBase} {nome} - E:{energia} A:{agua} M:{metal} - Colonos: {colonos}");
    }
}