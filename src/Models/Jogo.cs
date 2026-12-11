// MODEL - Classe Jogo: guarda os jogadores registados e o estado do jogo em curso,
// e aplica as regras do jogo (construir, demolir, trocar, produzir, passar a vez, terminar).
class Jogo
{
    // ---------- Jogadores registados ----------
    private Jogador[] registados = new Jogador[10];
    private int numRegistados = 0;

    // ---------- Jogo em curso ----------
    private Jogador[] participantes = new Jogador[4]; // pela ordem de jogo (inclui desistentes)
    private int numParticipantes = 0;
    private int vez = 0;                              // índice do jogador da vez

    public bool EmCurso { get; private set; } = false;
    public int Ronda { get; private set; } = 1;
    public Mapa Mapa { get; private set; } = new Mapa();

    public int NumRegistados { get { return numRegistados; } }
    public int NumParticipantes { get { return numParticipantes; } }
    public Jogador JogadorDaVez { get { return participantes[vez]; } }

    // As rondas múltiplas de 4 são rondas de tempestade
    public bool Tempestade { get { return Ronda % 4 == 0; } }

    public Jogador ObterParticipante(int indice)
    {
        return participantes[indice];
    }

    // ================= Jogadores =================

    // Procura um jogador registado pelo nome (devolve null se não existir)
    public Jogador ProcurarRegistado(string nome)
    {
        for (int i = 0; i < numRegistados; i++)
        {
            if (registados[i].Nome == nome)
            {
                return registados[i];
            }
        }
        return null;
    }

    // Procura um jogador ativo no jogo em curso (devolve null se não existir)
    public Jogador ProcurarAtivo(string nome)
    {
        for (int i = 0; i < numParticipantes; i++)
        {
            if (participantes[i].Nome == nome && participantes[i].Ativo)
            {
                return participantes[i];
            }
        }
        return null;
    }

    public void RegistarJogador(string nome)
    {
        // Se o array estiver cheio, cria um maior e copia os jogadores
        if (numRegistados == registados.Length)
        {
            Jogador[] maior = new Jogador[registados.Length * 2];
            for (int i = 0; i < numRegistados; i++)
            {
                maior[i] = registados[i];
            }
            registados = maior;
        }
        registados[numRegistados] = new Jogador(nome);
        numRegistados++;
    }

    // Devolve os jogadores ordenados por vitórias (decrescente) e, em empate, por nome
    public Jogador[] JogadoresOrdenados()
    {
        // Cópia do array para não alterar a ordem de registo
        Jogador[] ordenados = new Jogador[numRegistados];
        for (int i = 0; i < numRegistados; i++)
        {
            ordenados[i] = registados[i];
        }

        // Bubble sort
        for (int i = 0; i < numRegistados - 1; i++)
        {
            for (int j = 0; j < numRegistados - 1 - i; j++)
            {
                if (VemAntes(ordenados[j + 1], ordenados[j]))
                {
                    Jogador temp = ordenados[j];
                    ordenados[j] = ordenados[j + 1];
                    ordenados[j + 1] = temp;
                }
            }
        }
        return ordenados;
    }

    // Indica se o jogador a deve aparecer antes do jogador b na listagem
    private bool VemAntes(Jogador a, Jogador b)
    {
        if (a.Vitorias != b.Vitorias)
        {
            return a.Vitorias > b.Vitorias;
        }
        // CompareOrdinal compara os nomes letra a letra (< 0 quer dizer que a vem antes)
        return string.CompareOrdinal(a.Nome, b.Nome) < 0;
    }

    // ================= Início e turnos =================

    // Inicia o jogo: mapa novo e cada jogador recebe a Base pela ordem dos nomes
    public void IniciarJogo(string[] nomes)
    {
        Mapa = new Mapa();
        numParticipantes = nomes.Length;
        for (int i = 0; i < numParticipantes; i++)
        {
            participantes[i] = ProcurarRegistado(nomes[i]);
            participantes[i].PrepararParaJogo(i + 1);
            Mapa.ColocarBase(i + 1);
        }
        vez = 0;
        Ronda = 1;
        EmCurso = true;
    }

    // Passa a vez ao próximo jogador ativo. Se voltar ao início da ordem, a ronda aumenta.
    public void PassarVez()
    {
        int anterior = vez;
        int proximo = (vez + 1) % numParticipantes;
        while (!participantes[proximo].Ativo)
        {
            proximo = (proximo + 1) % numParticipantes;
        }
        if (proximo <= anterior)
        {
            Ronda++;
        }
        vez = proximo;
        participantes[vez].ConstrucoesNoTurno = 0;
    }

    // ================= Ações do jogador =================

    // Custo em metal de cada módulo
    public int CustoMetal(char tipo)
    {
        if (tipo == 'H')
        {
            return 3;
        }
        return 2; // S e X
    }

    // Custo em energia de cada módulo
    public int CustoEnergia(char tipo)
    {
        if (tipo == 'S')
        {
            return 0;
        }
        return 1; // X e H
    }

    public bool TemRecursosPara(Jogador jogador, char tipo)
    {
        return jogador.Metal >= CustoMetal(tipo) && jogador.Energia >= CustoEnergia(tipo);
    }

    // Constrói o módulo (as validações já foram feitas pelo Controller)
    public void ConstruirModulo(Jogador jogador, char tipo, int l, int c)
    {
        jogador.Metal -= CustoMetal(tipo);
        jogador.Energia -= CustoEnergia(tipo);
        Mapa.Colocar(l, c, tipo, jogador.NumeroBase);
        jogador.ConstrucoesNoTurno++;
    }

    // Tenta demolir. Devolve false (e não altera nada) se deixasse módulos isolados.
    public bool DemolirModulo(Jogador jogador, int l, int c)
    {
        char modulo = Mapa.ObterModulo(l, c);
        Mapa.Remover(l, c);
        if (!Mapa.ColoniaLigada(jogador.NumeroBase))
        {
            Mapa.Colocar(l, c, modulo, jogador.NumeroBase); // volta a colocar o módulo
            return false;
        }
        jogador.Metal += 1;
        return true;
    }

    // Troca 3 unidades de um recurso por 1 de outro
    public void TrocarRecursos(Jogador jogador, string entregue, string recebido)
    {
        jogador.AlterarRecurso(entregue, -3);
        jogador.AlterarRecurso(recebido, 1);
    }

    // Produção da colónia (TT). Devolve { energia, agua, metal, habitatsAtivos, totalHabitats }.
    public int[] ProduzirColonia(Jogador jogador)
    {
        int numBase = jogador.NumeroBase;

        // 1. Recolha: Base (1 de cada) + Painéis + Extratores
        int energiaPorPainel = 2;
        if (Tempestade)
        {
            energiaPorPainel = 1;
        }
        int energia = 1 + Mapa.ContarModulos(numBase, 'S') * energiaPorPainel;
        int agua = 1 + Mapa.ContarExtratores(numBase, 'G') * 2;
        int metal = 1 + Mapa.ContarExtratores(numBase, 'M') * 2;

        jogador.Energia += energia;
        jogador.Agua += agua;
        jogador.Metal += metal;

        // 2. Abastecimento: cada Habitat (pela ordem de leitura) consome 1 energia e 1 água.
        // Como todos os Habitats consomem o mesmo, basta percorrê-los um a um.
        int totalHabitats = Mapa.ContarModulos(numBase, 'H');
        int habitatsAtivos = 0;
        for (int i = 0; i < totalHabitats; i++)
        {
            if (jogador.Energia >= 1 && jogador.Agua >= 1)
            {
                jogador.Energia--;
                jogador.Agua--;
                jogador.Colonos++;
                habitatsAtivos++;
            }
        }

        int[] resultado = { energia, agua, metal, habitatsAtivos, totalHabitats };
        return resultado;
    }

    // 3. Vitória: 15 ou mais colonos
    public bool Venceu(Jogador jogador)
    {
        return jogador.Colonos >= 15;
    }

    // Remove o jogador do jogo. Se era a vez dele (e o jogo continua), passa a vez.
    public void Desistir(Jogador jogador)
    {
        bool eraAVez = participantes[vez] == jogador;
        jogador.Ativo = false;
        Mapa.RemoverJogador(jogador.NumeroBase); // a Base passa a ser Planície vazia

        if (eraAVez && ContarAtivos() > 1)
        {
            PassarVez();
        }
    }

    public int ContarAtivos()
    {
        int total = 0;
        for (int i = 0; i < numParticipantes; i++)
        {
            if (participantes[i].Ativo)
            {
                total++;
            }
        }
        return total;
    }

    // Devolve o primeiro jogador ativo (usado quando só resta um)
    public Jogador PrimeiroAtivo()
    {
        for (int i = 0; i < numParticipantes; i++)
        {
            if (participantes[i].Ativo)
            {
                return participantes[i];
            }
        }
        return null;
    }

    // Devolve os jogadores ativos com mais colonos, pela ordem de jogo (para o TJ)
    public Jogador[] JogadoresComMaisColonos()
    {
        int maximo = -1;
        int quantos = 0;
        for (int i = 0; i < numParticipantes; i++)
        {
            Jogador p = participantes[i];
            if (p.Ativo && p.Colonos > maximo)
            {
                maximo = p.Colonos;
                quantos = 1;
            }
            else if (p.Ativo && p.Colonos == maximo)
            {
                quantos++;
            }
        }

        Jogador[] melhores = new Jogador[quantos];
        int k = 0;
        for (int i = 0; i < numParticipantes; i++)
        {
            if (participantes[i].Ativo && participantes[i].Colonos == maximo)
            {
                melhores[k] = participantes[i];
                k++;
            }
        }
        return melhores;
    }

    // ================= Fim do jogo =================

    // Termina o jogo e atualiza o historial de todos os participantes (incluindo desistentes).
    // Com 1 vencedor: vitória. Com vários: empate para cada um. Os restantes: derrota.
    public void Terminar(Jogador[] vencedores)
    {
        for (int i = 0; i < numParticipantes; i++)
        {
            Jogador p = participantes[i];
            p.Jogos++;

            bool venceu = false;
            foreach (Jogador v in vencedores)
            {
                if (v == p)
                {
                    venceu = true;
                }
            }

            if (venceu && vencedores.Length == 1)
            {
                p.Vitorias++;
            }
            else if (venceu)
            {
                p.Empates++;
            }
            else
            {
                p.Derrotas++;
            }
            p.Ativo = false;
        }
        EmCurso = false;
    }

    // Atalho para terminar com um único vencedor
    public void TerminarComVencedor(Jogador vencedor)
    {
        Jogador[] vencedores = { vencedor };
        Terminar(vencedores);
    }
}
