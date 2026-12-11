namespace ColoniaEmMarte.Modelos;

/// <summary>
/// Tipos de módulo que um jogador pode construir com CM.
/// No texto das instruções e no mapa são representados pelas letras S, X e H.
/// </summary>
public enum TipoModulo
{
    PainelSolar, // S
    Extrator,    // X
    Habitat      // H
}

/// <summary>
/// Recursos do jogo. Nas instruções são representados pelas letras E, A e M.
/// </summary>
public enum Recurso
{
    Energia, // E
    Agua,    // A
    Metal    // M
}
