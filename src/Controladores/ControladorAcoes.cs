using ColoniaEmMarte.Modelos;
using ColoniaEmMarte.Servicos;

namespace ColoniaEmMarte.Controladores;

/// <summary>
/// Entrada das instruções CM e DS: confirma o número de argumentos,
/// chama o ServicoAcoes e devolve a mensagem a escrever.
///
/// Recebe os argumentos já separados, sem o código da instrução.
/// Exemplo: para "CM Ana S C2" recebe { "Ana", "S", "C2" }.
/// </summary>
public static class ControladorAcoes
{
    public const string InstrucaoInvalida = "Instrução inválida.";

    /// <summary>CM Nome Tipo Coordenada</summary>
    public static string ConstruirModulo(string[] argumentos)
    {
        if (argumentos.Length != 3)
        {
            return InstrucaoInvalida;
        }
        return ServicoAcoes.ConstruirModulo(argumentos[0], argumentos[1], argumentos[2]);
    }

    /// <summary>DS Nome</summary>
    public static string Desistir(string[] argumentos)
    {
        if (argumentos.Length != 1)
        {
            return InstrucaoInvalida;
        }

        ServicoAcoes.ResultadoDesistencia resultado = ServicoAcoes.Desistir(argumentos[0]);

        if (resultado.JogoTerminou)
        {
            // Fim do jogo: deixa de haver jogo em curso.
            // Falta, quando se juntar a parte do Marco: atualizar o historial
            // (jogos, vitórias, derrotas) com ControladorJogador.FinalizarJogo,
            // tal como no TJ. O vencedor é resultado.Vencedor.
            EstadoJogo.Atual = null;
        }

        return resultado.Mensagem;
    }
}
