// CONTROLLER - Classe JogoController: lê as instruções do utilizador, valida-as
// (pela ordem dos erros do enunciado), pede ao Model (Jogo) para as executar
// e pede à View (Vista) para mostrar o resultado.
class JogoController {
    private Jogo jogo;
    private Vista vista;

    public JogoController() {
        jogo = new Jogo();
        vista = new Vista();
    }

    // Ciclo principal: lê uma instrução por linha até aparecer uma linha em branco
    public void Executar() {
        string linha = Console.ReadLine();
        while (!string.IsNullOrWhiteSpace(linha)) {
            // Os argumentos são separados por um ou mais espaços
            string[] partes = linha.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            ExecutarInstrucao(partes);
            linha = Console.ReadLine();
        }
    }

    // Escolhe a instrução a executar e confirma o número de argumentos
    private void ExecutarInstrucao(string[] partes) {
        int n = partes.Length;
        switch (partes[0]) {
            case "RJ":
                if (n == 2) RegistarJogador(partes[1]); else vista.Mostrar(Vista.InstrucaoInvalida);
                break;
            case "LJ":
                if (n == 1) ListarJogadores(); else vista.Mostrar(Vista.InstrucaoInvalida);
                break;
            case "IJ":
                if (n >= 3 && n <= 5) IniciarJogo(partes); else vista.Mostrar(Vista.InstrucaoInvalida);
                break;
            case "CM":
                if (n == 4) ConstruirModulo(partes[1], partes[2], partes[3]); else vista.Mostrar(Vista.InstrucaoInvalida);
                break;
            case "DM":
                if (n == 3) DemolirModulo(partes[1], partes[2]); else vista.Mostrar(Vista.InstrucaoInvalida);
                break;
            case "TR":
                if (n == 4) TrocarRecursos(partes[1], partes[2], partes[3]); else vista.Mostrar(Vista.InstrucaoInvalida);
                break;
            case "DJ":
                if (n == 1) DetalhesJogo(); else vista.Mostrar(Vista.InstrucaoInvalida);
                break;
            case "TT":
                if (n == 2) TerminarTurno(partes[1]); else vista.Mostrar(Vista.InstrucaoInvalida);
                break;
            case "DS":
                if (n == 2) Desistir(partes[1]); else vista.Mostrar(Vista.InstrucaoInvalida);
                break;
            case "TJ":
                if (n == 1) TerminarJogo(); else vista.Mostrar(Vista.InstrucaoInvalida);
                break;
            default:
                vista.Mostrar(Vista.InstrucaoInvalida);
                break;
        }
    }

    // ================= Validações auxiliares =================

    // Verifica os erros E1, E2 e E3. Devolve a mensagem de erro, ou "" se estiver tudo bem.
    private string ErroDeTurno(string nome) {
        if (!jogo.EmCurso) {
            return Vista.SemJogo;
        }
        Jogador jogador = jogo.ProcurarAtivo(nome);
        if (jogador == null) {
            return Vista.NaoParticipa;
        }
        if (jogo.JogadorDaVez != jogador) {
            return Vista.NaoEAVez;
        }
        return "";
    }

    // Uma coordenada válida tem 2 caracteres: letra de A a H e algarismo de 1 a 8
    private bool CoordenadaValida(string coordenada) {
        if (coordenada.Length != 2) {
            return false;
        }
        char letra = coordenada[0];
        char numero = coordenada[1];
        return letra >= 'A' && letra <= 'H' && numero >= '1' && numero <= '8';
    }

    // Converte a coordenada (ex.: "C2") em linha e coluna da matriz (começam em 0)
    private int Linha(string coordenada) {
        return coordenada[1] - '1';
    }

    private int Coluna(string coordenada) {
        return coordenada[0] - 'A';
    }

    private bool RecursoValido(string recurso) {
        return recurso == "E" || recurso == "A" || recurso == "M";
    }

    // ================= Instruções =================

    // RJ NomeJogador
    private void RegistarJogador(string nome) {
        if (jogo.ProcurarRegistado(nome) != null) {
            vista.Mostrar(Vista.JogadorExistente);
            return;
        }
        jogo.RegistarJogador(nome);
        vista.Mostrar(Vista.JogadorRegistado);
    }

    // LJ
    private void ListarJogadores() {
        if (jogo.NumRegistados == 0) {
            vista.Mostrar(Vista.SemJogadores);
            return;
        }
        vista.MostrarJogadores(jogo.JogadoresOrdenados());
    }

    // IJ NomeA NomeB [NomeC] [NomeD]
    private void IniciarJogo(string[] partes) {
        if (jogo.EmCurso) {
            vista.Mostrar(Vista.JogoEmCurso);
            return;
        }

        // Os nomes estão nas posições 1 em diante
        string[] nomes = new string[partes.Length - 1];
        for (int i = 0; i < nomes.Length; i++) {
            nomes[i] = partes[i + 1];
        }

        foreach (string nome in nomes) {
            if (jogo.ProcurarRegistado(nome) == null) {
                vista.Mostrar(Vista.JogadorInexistente);
                return;
            }
        }
        for (int i = 0; i < nomes.Length; i++) {
            for (int k = i + 1; k < nomes.Length; k++) {
                if (nomes[i] == nomes[k]) {
                    vista.Mostrar(Vista.JogadorRepetido);
                    return;
                }
            }
        }

        jogo.IniciarJogo(nomes);
        vista.Mostrar(Vista.JogoIniciado);
    }

    // CM NomeJogador Tipo Coordenada
    private void ConstruirModulo(string nome, string tipo, string coordenada) {
        string erro = ErroDeTurno(nome);
        if (erro != "") {
            vista.Mostrar(erro);
            return;
        }
        Jogador jogador = jogo.ProcurarAtivo(nome);

        if (tipo != "S" && tipo != "X" && tipo != "H") {
            vista.Mostrar(Vista.TipoInexistente);
            return;
        }
        if (!CoordenadaValida(coordenada)) {
            vista.Mostrar(Vista.CoordenadaInvalida);
            return;
        }
        if (jogador.ConstrucoesNoTurno >= 2) {
            vista.Mostrar(Vista.LimiteConstrucoes);
            return;
        }

        int l = Linha(coordenada);
        int c = Coluna(coordenada);
        char letra = tipo[0];

        if (!jogo.Mapa.EstaVazio(l, c)) {
            vista.Mostrar(Vista.EspacoOcupado);
            return;
        }
        if (!jogo.Mapa.TerrenoPermite(l, c, letra)) {
            vista.Mostrar(Vista.TerrenoIncompativel);
            return;
        }
        if (!jogo.Mapa.AdjacenteAColonia(l, c, jogador.NumeroBase)) {
            vista.Mostrar(Vista.EspacoNaoLigado);
            return;
        }
        if (!jogo.TemRecursosPara(jogador, letra)) {
            vista.Mostrar(Vista.RecursosInsuficientes);
            return;
        }

        jogo.ConstruirModulo(jogador, letra, l, c);
        vista.Mostrar(Vista.ModuloConstruido);
    }

    // DM NomeJogador Coordenada
    private void DemolirModulo(string nome, string coordenada) {
        string erro = ErroDeTurno(nome);
        if (erro != "") {
            vista.Mostrar(erro);
            return;
        }
        Jogador jogador = jogo.ProcurarAtivo(nome);

        if (!CoordenadaValida(coordenada)) {
            vista.Mostrar(Vista.CoordenadaInvalida);
            return;
        }

        int l = Linha(coordenada);
        int c = Coluna(coordenada);

        // Tem de ser um módulo do jogador (a Base não pode ser demolida)
        if (jogo.Mapa.ObterDono(l, c) != jogador.NumeroBase || jogo.Mapa.ObterModulo(l, c) == 'B') {
            vista.Mostrar(Vista.SemModuloDoJogador);
            return;
        }

        if (!jogo.DemolirModulo(jogador, l, c)) {
            vista.Mostrar(Vista.ModulosIsolados);
            return;
        }
        vista.Mostrar(Vista.ModuloDemolido);
    }

    // TR NomeJogador RecursoEntregue RecursoRecebido
    private void TrocarRecursos(string nome, string entregue, string recebido) {
        string erro = ErroDeTurno(nome);
        if (erro != "") {
            vista.Mostrar(erro);
            return;
        }
        Jogador jogador = jogo.ProcurarAtivo(nome);

        if (!RecursoValido(entregue) || !RecursoValido(recebido)) {
            vista.Mostrar(Vista.RecursoInexistente);
            return;
        }
        if (entregue == recebido) {
            vista.Mostrar(Vista.RecursosIguais);
            return;
        }
        if (jogador.ObterRecurso(entregue) < 3) {
            vista.Mostrar(Vista.RecursosInsuficientes);
            return;
        }

        jogo.TrocarRecursos(jogador, entregue, recebido);
        vista.Mostrar(Vista.TrocaEfetuada);
    }

    // DJ
    private void DetalhesJogo() {
        if (!jogo.EmCurso) {
            vista.Mostrar(Vista.SemJogo);
            return;
        }
        vista.MostrarDetalhes(jogo);
    }

    // TT NomeJogador
    private void TerminarTurno(string nome) {
        string erro = ErroDeTurno(nome);
        if (erro != "") {
            vista.Mostrar(erro);
            return;
        }
        Jogador jogador = jogo.ProcurarAtivo(nome);

        int[] producao = jogo.ProduzirColonia(jogador);

        if (jogo.Venceu(jogador)) {
            jogo.TerminarComVencedor(jogador);
            vista.MostrarTurnoComVitoria(producao, jogador.Nome);
            return;
        }

        jogo.PassarVez();
        vista.MostrarTurnoTerminado(producao, jogo.JogadorDaVez.Nome);
    }

    // DS NomeJogador (pode ser feita a qualquer momento)
    private void Desistir(string nome) {
        if (!jogo.EmCurso) {
            vista.Mostrar(Vista.SemJogo);
            return;
        }
        Jogador jogador = jogo.ProcurarAtivo(nome);
        if (jogador == null) {
            vista.Mostrar(Vista.NaoParticipa);
            return;
        }

        jogo.Desistir(jogador);

        // Se só resta um jogador ativo, esse jogador vence
        if (jogo.ContarAtivos() == 1) {
            Jogador vencedor = jogo.PrimeiroAtivo();
            jogo.TerminarComVencedor(vencedor);
            vista.MostrarDesistenciaComVitoria(vencedor.Nome);
            return;
        }
        vista.Mostrar(Vista.JogadorDesistiu);
    }

    // TJ
    private void TerminarJogo() {
        if (!jogo.EmCurso) {
            vista.Mostrar(Vista.SemJogo);
            return;
        }
        Jogador[] vencedores = jogo.JogadoresComMaisColonos();
        jogo.Terminar(vencedores);
        vista.MostrarFimDeJogo(vencedores);
    }
}
