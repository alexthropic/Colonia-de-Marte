// Colónia em Marte - ponto de entrada do programa.
// O projeto segue o padrão MVC:
//   Models/      -> dados e regras do jogo (Jogador, Mapa, Jogo)
//   Views/       -> tudo o que é escrito no ecrã (Vista)
//   Controllers/ -> lê as instruções e liga o Model à View (JogoController)

// Garante que os acentos (ex.: "Instrução") aparecem bem na consola
Console.OutputEncoding = System.Text.Encoding.UTF8;

JogoController controller = new JogoController();
controller.Executar();
