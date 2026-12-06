namespace ColoniaEmMarte.Comum;

public static class Mensagens
{
    // Mensagens de Sucesso
    public const string JogadorRegistado = "Jogador registado com sucesso.";
    public const string JogoIniciado = "Jogo iniciado com sucesso.";
    public const string ModuloConstruido = "Módulo construído.";
    public const string ModuloDemolido = "Módulo demolido.";
    public const string TrocaEfetuada = "Troca efetuada.";
    public const string JogadorDesistiu = "Jogador desistiu.";

    // Erros Globais
    public const string InstrucaoInvalida = "Instrução inválida.";
    public const string E1_SemJogo = "Não existe jogo em curso.";
    public const string E2_NaoParticipa = "Jogador não participa no jogo em curso.";
    public const string E3_NaoEVez = "Não é a vez do jogador.";

    // Erros do CM (por esta ordem de verificação, depois de E1, E2 e E3)
    public const string CM_TipoInexistente = "Tipo de módulo inexistente.";
    public const string CM_CoordenadaInvalida = "Coordenada inválida.";
    public const string CM_LimiteConstrucoes = "Limite de construções do turno atingido.";
    public const string CM_EspacoOcupado = "Espaço ocupado.";
    public const string CM_TerrenoIncompativel = "Terreno incompatível.";
    public const string CM_NaoLigado = "Espaço não ligado à colónia.";
    public const string RecursosInsuficientes = "Recursos insuficientes.";

    // Erros do DM (depois de E1, E2, E3 e da coordenada inválida)
    public const string DM_SemModulo = "Não existe módulo do jogador nesse espaço.";
    public const string DM_IsolaModulos = "A demolição deixaria módulos isolados.";

    // Erros do TR (depois de E1, E2 e E3)
    public const string TR_RecursoInexistente = "Recurso inexistente.";
    public const string TR_RecursosIguais = "Os recursos têm de ser diferentes.";
}
