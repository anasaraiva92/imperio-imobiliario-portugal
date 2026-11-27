namespace MonopolioPortugalFinal.Core;

/// <summary>
/// Define as formas de vitória no jogo.
/// </summary>
public enum ModoVitoria
{
    /// <summary>
    /// Vitória clássica: último jogador não falido.
    /// </summary>
    UltimoNaoFalido,

    /// <summary>
    /// Vitória por património total (dinheiro + propriedades).
    /// </summary>
    PorPatrimonio,

    /// <summary>
    /// Vitória ao fim de um número limitado de turnos.
    /// </summary>
    PorTurnos
}