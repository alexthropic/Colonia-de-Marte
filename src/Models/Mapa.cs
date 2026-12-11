// MODEL - Classe Mapa: representa a grelha 8x8 do vale marciano.
// Linhas e colunas vão de 0 a 7 (A1 é a posição [0,0], H8 é a posição [7,7]).
class Mapa
{
    // Terreno de cada espaço: 'P' Planície, 'G' Gelo, 'M' Minério, 'C' Cratera
    private char[,] terreno;
    // O que está construído: ' ' vazio, 'B' Base, 'S' Painel solar, 'X' Extrator, 'H' Habitat
    private char[,] modulo;
    // Dono do espaço: número da Base do jogador (1 a 4), ou 0 se não tiver dono
    private int[,] dono;

    // Posições das Bases 1 a 4 (B2, G7, G2, B7)
    private int[] baseLinha = { 1, 6, 1, 6 };
    private int[] baseColuna = { 1, 6, 6, 1 };

    // Construtor: cria o mapa sem módulos. As Bases contam como Planície até serem atribuídas.
    public Mapa()
    {
        char[,] linhas = {
            { 'P', 'G', 'P', 'M', 'M', 'P', 'G', 'P' },
            { 'M', 'P', 'P', 'P', 'C', 'P', 'P', 'M' },
            { 'P', 'P', 'G', 'P', 'P', 'G', 'P', 'P' },
            { 'C', 'P', 'M', 'P', 'G', 'M', 'P', 'C' },
            { 'C', 'P', 'M', 'G', 'P', 'M', 'P', 'C' },
            { 'P', 'P', 'G', 'P', 'P', 'G', 'P', 'P' },
            { 'M', 'P', 'P', 'C', 'P', 'P', 'P', 'M' },
            { 'P', 'G', 'P', 'M', 'M', 'P', 'G', 'P' }
        };
        terreno = new char[8, 8];
        modulo = new char[8, 8];
        dono = new int[8, 8];
        for (int l = 0; l < 8; l++)
        {
            for (int c = 0; c < 8; c++)
            {
                terreno[l, c] = linhas[l, c];
                modulo[l, c] = ' ';
                dono[l, c] = 0;
            }
        }
    }

    // Coloca a Base do jogador com o número indicado (1 a 4)
    public void ColocarBase(int numeroBase)
    {
        int l = baseLinha[numeroBase - 1];
        int c = baseColuna[numeroBase - 1];
        modulo[l, c] = 'B';
        dono[l, c] = numeroBase;
    }

    public char ObterModulo(int l, int c)
    {
        return modulo[l, c];
    }

    public int ObterDono(int l, int c)
    {
        return dono[l, c];
    }

    // Um espaço está vazio se não tiver Base atribuída nem módulo
    public bool EstaVazio(int l, int c)
    {
        return modulo[l, c] == ' ';
    }

    // Verifica se o terreno aceita o tipo de módulo (S e H na Planície, X no Gelo ou Minério)
    public bool TerrenoPermite(int l, int c, char tipo)
    {
        if (tipo == 'S' || tipo == 'H')
        {
            return terreno[l, c] == 'P';
        }
        return terreno[l, c] == 'G' || terreno[l, c] == 'M';
    }

    public void Colocar(int l, int c, char tipo, int numeroBase)
    {
        modulo[l, c] = tipo;
        dono[l, c] = numeroBase;
    }

    public void Remover(int l, int c)
    {
        modulo[l, c] = ' ';
        dono[l, c] = 0;
    }

    // Remove a Base e todos os módulos de um jogador (usado quando desiste)
    public void RemoverJogador(int numeroBase)
    {
        for (int l = 0; l < 8; l++)
        {
            for (int c = 0; c < 8; c++)
            {
                if (dono[l, c] == numeroBase)
                {
                    Remover(l, c);
                }
            }
        }
    }

    // Indica se o espaço (l, c) pertence ao jogador. Fora do mapa devolve false.
    private bool PertenceA(int l, int c, int numeroBase)
    {
        if (l < 0 || l > 7 || c < 0 || c > 7)
        {
            return false;
        }
        return dono[l, c] == numeroBase;
    }

    // Verifica se o espaço toca (em cima, em baixo, esquerda ou direita) num espaço do jogador
    public bool AdjacenteAColonia(int l, int c, int numeroBase)
    {
        return PertenceA(l - 1, c, numeroBase) || PertenceA(l + 1, c, numeroBase)
            || PertenceA(l, c - 1, numeroBase) || PertenceA(l, c + 1, numeroBase);
    }

    // Verifica se todos os módulos do jogador chegam à Base por espaços adjacentes do jogador.
    // Começa pela Base e vai marcando os módulos vizinhos de espaços já marcados,
    // até não haver mais alterações. No fim, nenhum módulo do jogador pode ficar por marcar.
    public bool ColoniaLigada(int numeroBase)
    {
        bool[,] ligado = new bool[8, 8];
        ligado[baseLinha[numeroBase - 1], baseColuna[numeroBase - 1]] = true;

        bool mudou = true;
        while (mudou)
        {
            mudou = false;
            for (int l = 0; l < 8; l++)
            {
                for (int c = 0; c < 8; c++)
                {
                    if (dono[l, c] == numeroBase && !ligado[l, c] && TemVizinhoLigado(ligado, l, c))
                    {
                        ligado[l, c] = true;
                        mudou = true;
                    }
                }
            }
        }

        for (int l = 0; l < 8; l++)
        {
            for (int c = 0; c < 8; c++)
            {
                if (dono[l, c] == numeroBase && !ligado[l, c])
                {
                    return false;
                }
            }
        }
        return true;
    }

    // Verifica se algum vizinho de (l, c) já está marcado como ligado
    private bool TemVizinhoLigado(bool[,] ligado, int l, int c)
    {
        if (l > 0 && ligado[l - 1, c]) return true;
        if (l < 7 && ligado[l + 1, c]) return true;
        if (c > 0 && ligado[l, c - 1]) return true;
        if (c < 7 && ligado[l, c + 1]) return true;
        return false;
    }

    // Conta os módulos de um tipo que pertencem ao jogador
    public int ContarModulos(int numeroBase, char tipo)
    {
        int total = 0;
        for (int l = 0; l < 8; l++)
        {
            for (int c = 0; c < 8; c++)
            {
                if (dono[l, c] == numeroBase && modulo[l, c] == tipo)
                {
                    total++;
                }
            }
        }
        return total;
    }

    // Conta os Extratores do jogador num certo terreno ('G' Gelo ou 'M' Minério)
    public int ContarExtratores(int numeroBase, char tipoTerreno)
    {
        int total = 0;
        for (int l = 0; l < 8; l++)
        {
            for (int c = 0; c < 8; c++)
            {
                if (dono[l, c] == numeroBase && modulo[l, c] == 'X' && terreno[l, c] == tipoTerreno)
                {
                    total++;
                }
            }
        }
        return total;
    }

    // Devolve o texto de 2 caracteres de um espaço, para a instrução DJ
    public string Celula(int l, int c)
    {
        if (modulo[l, c] != ' ')
        {
            // Base ("B1") ou módulo ("S1", "X2", "H3")
            return modulo[l, c].ToString() + dono[l, c];
        }
        switch (terreno[l, c])
        {
            case 'G': return "~~";
            case 'M': return "^^";
            case 'C': return "##";
            default: return "--";
        }
    }
}
