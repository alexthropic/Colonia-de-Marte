using ColoniaEmMarte.Comum;
using ColoniaEmMarte.Modelos;

namespace ColoniaEmMarte.Servicos;

public class ServicoProducao
{
    /// <summary>
    /// Guarda os dados de cada módulo no tabuleiro que pertencem ao jogador.
    /// </summary>
    public class ModuloInfo
    {
        public char Tipo { get; set; }        // 'S', 'X', 'H' ou 'B' (Base)
        public string Terreno { get; set; } = "";   // "Gelo", "Minério", "Planície"
        public int Linha { get; set; }        // 0 a 7
        public int Coluna { get; set; }       // 0 a 7
    }

    /// <summary>Resultado do TT: a mensagem e, se o jogador chegou aos 15 colonos, o vencedor.</summary>
    public class ResultadoTurno
    {
        public string Mensagem { get; }

        /// <summary>Jogador que venceu com este TT; null se o jogo continua.</summary>
        public EstadoJogador? Vencedor { get; }

        public ResultadoTurno(string mensagem, EstadoJogador? vencedor)
        {
            Mensagem = mensagem;
            Vencedor = vencedor;
        }
    }

    /// <summary>Colonos necessários para ganhar o jogo.</summary>
    public const int ColonosParaVencer = 15;

    /// <summary>
    /// TT Nome. Verifica E1, E2 e E3; depois faz a produção da colónia do jogador
    /// (com o ExecutarFimDeTurno), guarda os novos recursos e colonos no EstadoJogador
    /// e passa a vez ao jogador ativo seguinte. Se o jogador chegar aos 15 colonos,
    /// a vez não passa: o jogo termina e o vencedor vem no resultado.
    /// </summary>
    public static ResultadoTurno TerminarTurno(string nome)
    {
        // E1, E2, E3 — a mesma validação do CM, DM e TR
        string? erro = ServicoAcoes.ValidarJogador(nome, true, out EstadoJogador? encontrado);
        if (erro != null)
        {
            return new ResultadoTurno(erro, null);
        }
        EstadoJogador jogador = encontrado!;
        EstadoJogo jogo = EstadoJogo.Atual!;

        // Cópias dos valores atuais, que o ExecutarFimDeTurno vai alterar
        int energia = jogador.Energia;
        int agua = jogador.Agua;
        int metal = jogador.Metal;
        int colonos = jogador.Colonos;

        string mensagem = ExecutarFimDeTurno(
            jogador.Nome,
            jogo.ProximoJogadorAtivo().Nome,
            jogo.Ronda,
            ref energia,
            ref agua,
            ref metal,
            ref colonos,
            ModulosDoJogador(jogo.Mapa, jogador.NumeroBase));

        // Guarda o resultado da produção no estado do jogador
        jogador.AlterarRecursos(energia - jogador.Energia, agua - jogador.Agua, metal - jogador.Metal);
        while (jogador.Colonos < colonos)
        {
            jogador.AdicionarColono();
        }

        if (jogador.Colonos >= ColonosParaVencer)
        {
            return new ResultadoTurno(mensagem, jogador);
        }

        jogo.PassarVez();
        return new ResultadoTurno(mensagem, null);
    }

    /// <summary>
    /// Módulos do jogador no mapa, pela ordem de leitura (A1, B1, ..., H8).
    /// A Base não entra aqui: a sua produção é somada à parte no ExecutarFimDeTurno.
    /// </summary>
    private static List<ModuloInfo> ModulosDoJogador(MapaMarte mapa, int numeroJogador)
    {
        List<ModuloInfo> modulos = new List<ModuloInfo>();
        for (int linha = 0; linha < Coordenada.Tamanho; linha++)
        {
            for (int coluna = 0; coluna < Coordenada.Tamanho; coluna++)
            {
                Celula celula = mapa.Obter(new Coordenada(coluna, linha));
                if (celula.DonoModulo == numeroJogador)
                {
                    modulos.Add(new ModuloInfo
                    {
                        Tipo = celula.TipoModulo,
                        Terreno = celula.Terreno,
                        Linha = linha,
                        Coluna = coluna
                    });
                }
            }
        }
        return modulos;
    }

    /// <summary>
    /// Executa a produção completa do turno de um jogador.
    /// </summary>
    public static string ExecutarFimDeTurno(
        string nomeJogador,
        string proximoJogador,
        int ronda,
        ref int energia,
        ref int agua,
        ref int metal,
        ref int colonos,
        List<ModuloInfo> modulosDoJogador)
    {
        // -------------------------------------------------------------
        // PASSO 1: RECOLHA
        // -------------------------------------------------------------
        int energiaRecolhida = 0;
        int aguaRecolhida = 0;
        int metalRecolhido = 0;

        // A Base produz sempre 1 de cada
        energiaRecolhida += 1;
        aguaRecolhida += 1;
        metalRecolhido += 1;

        // Verificamos se é ronda de tempestade (múltiplos de 4)
        bool ehTempestade = (ronda % 4 == 0);

        foreach (var mod in modulosDoJogador)
        {
            if (mod.Tipo == 'S') // Painel Solar
            {
                // Dá 1 na tempestade, ou 2 fora dela
                energiaRecolhida += ehTempestade ? 1 : 2;
            }
            else if (mod.Tipo == 'X') // Extrator
            {
                if (mod.Terreno == "Gelo")
                {
                    aguaRecolhida += 2;
                }
                else if (mod.Terreno == "Minério")
                {
                    metalRecolhido += 2;
                }
            }
        }

        // Somamos a recolha às reservas do jogador
        energia += energiaRecolhida;
        agua += aguaRecolhida;
        metal += metalRecolhido;

        // -------------------------------------------------------------
        // PASSO 2: ABASTECIMENTO DOS HABITATS
        // -------------------------------------------------------------
        // Filtramos apenas os habitats
        var habitats = modulosDoJogador
            .Where(m => m.Tipo == 'H')
            // REGRA: Ordenar na ordem de leitura do mapa (linha a linha, depois coluna)
            .OrderBy(m => m.Linha)
            .ThenBy(m => m.Coluna)
            .ToList();

        int totalHabitats = habitats.Count;
        int habitatsAtivos = 0;

        foreach (var habitat in habitats)
        {
            // O habitat só consome se houver pelo menos 1 energia E 1 água
            if (energia >= 1 && agua >= 1)
            {
                energia -= 1;
                agua -= 1;
                habitatsAtivos += 1;
                colonos += 1; // Cada habitat ativo acolhe 1 colono
            }
            // Se faltar algum recurso, o habitat não faz nada neste turno
        }

        // -------------------------------------------------------------
        // PASSO 3: MENSAGEM FINAL E VITÓRIA
        // -------------------------------------------------------------
        string cabecalho = $"Turno terminado. Produção: E+{energiaRecolhida} A+{aguaRecolhida} M+{metalRecolhido}. " +
                           $"Habitats ativos: {habitatsAtivos} de {totalHabitats}.";

        // Se o jogador chegou aos 15 colonos, ganha o jogo imediatamente!
        if (colonos >= ColonosParaVencer)
        {
            return $"{cabecalho} Jogo terminado. Vencedor: {nomeJogador}.";
        }

        // Caso contrário, passa ao próximo jogador
        return $"{cabecalho} Novo turno do jogador {proximoJogador}.";
    }
}