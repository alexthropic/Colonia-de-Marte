using ColoniaEmMarte.Controladores;

public partial class Program
{
    static void Main()
    {
        // Para os acentos aparecerem bem, nas mensagens e nos nomes lidos (ex.: "Zé")
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        while (true)
        {
            string? linha = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(linha))
                break;

            // null = separa por qualquer espaço em branco (espaços e tabs)
            string[] partes = linha.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);

            string comando = partes[0];

            switch (comando)
            {
                case "RJ":
                    if (partes.Length != 2)
                        Console.WriteLine("Instrução inválida.");
                    else
                        Console.WriteLine(ControladorJogador.RegistarJogador(partes[1]));
                    break;

                case "LJ":
                    if (partes.Length != 1)
                        Console.WriteLine("Instrução inválida.");
                    else
                        Console.WriteLine(ControladorJogador.ListarJogadores());
                    break;

                case "IJ":
                    // IJ + 2 a 4 nomes
                    if (partes.Length < 3 || partes.Length > 5)
                        Console.WriteLine("Instrução inválida.");
                    else
                        Console.WriteLine(ControladorJogador.IniciarJogo(partes[1..]));
                    break;

                case "TJ":
                    if (partes.Length != 1)
                        Console.WriteLine("Instrução inválida.");
                    else
                        Console.WriteLine(ControladorJogador.TerminarJogo());
                    break;

                case "CM":
                    // O ControladorAcoes confirma o número de argumentos
                    Console.WriteLine(ControladorAcoes.ConstruirModulo(partes[1..]));
                    break;

                case "DS":
                    Console.WriteLine(ControladorAcoes.Desistir(partes[1..]));
                    break;

                case "DM":
                    Console.WriteLine(ControladorAcoes.DemolirModulo(partes[1..]));
                    break;

                case "TR":
                    Console.WriteLine(ControladorAcoes.TrocarRecursos(partes[1..]));
                    break;

                case "TT":
                    Console.WriteLine(ControladorAcoes.TerminarTurno(partes[1..]));
                    break;

                case "DJ":
                    // O DJ escreve várias linhas, por isso escreve ele próprio
                    ControladorAcoes.DetalhesJogo(partes[1..]);
                    break;


                default:
                    Console.WriteLine("Instrução inválida.");
                    break;
            }
        }
    }
}
