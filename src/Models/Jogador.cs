// MODEL - Classe Jogador: guarda o historial do jogador (jogos, vitórias, empates, derrotas)
// e o seu estado no jogo em curso (Base, recursos, colonos, se está ativo).
class Jogador {
    // ---------- Historial ----------
    public string Nome { get; }
    public int Jogos { get; set; }
    public int Vitorias { get; set; }
    public int Empates { get; set; }
    public int Derrotas { get; set; }

    // ---------- Estado no jogo em curso ----------
    public int NumeroBase { get; set; }          // 1 a 4 (identifica o jogador no mapa)
    public int Energia { get; set; }
    public int Agua { get; set; }
    public int Metal { get; set; }
    public int Colonos { get; set; }
    public int ConstrucoesNoTurno { get; set; }  // máximo 2 por turno
    public bool Ativo { get; set; }              // false se desistiu

    // Construtor: um jogador novo começa sem historial
    public Jogador(string nome) {
        this.Nome = nome;
        Jogos = 0;
        Vitorias = 0;
        Empates = 0;
        Derrotas = 0;
        Ativo = false;
    }

    // Prepara o jogador para um novo jogo: recursos iniciais e 0 colonos
    public void PrepararParaJogo(int numeroBase) {
        NumeroBase = numeroBase;
        Energia = 3;
        Agua = 2;
        Metal = 6;
        Colonos = 0;
        ConstrucoesNoTurno = 0;
        Ativo = true;
    }

    // Devolve a quantidade de um recurso ("E", "A" ou "M")
    public int ObterRecurso(string recurso) {
        switch (recurso) {
            case "E": return Energia;
            case "A": return Agua;
            default: return Metal;
        }
    }

    // Soma (ou subtrai, se negativo) uma quantidade a um recurso
    public void AlterarRecurso(string recurso, int quantidade) {
        switch (recurso) {
            case "E": Energia += quantidade; break;
            case "A": Agua += quantidade; break;
            default: Metal += quantidade; break;
        }
    }
}
