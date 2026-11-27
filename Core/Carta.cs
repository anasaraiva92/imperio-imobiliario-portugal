namespace MonopolioPortugalFinal.Core;
/// <summary>
/// Representa uma carta de sorte ou de caixa da comunidade.
/// </summary>
public class Carta
{
    /// <summary>
    /// Mensagem apresentada ao jogador.
    /// </summary>
    public string Texto { get; set; } = string.Empty;
    /// <summary>
    /// Tipo de acao associada a carta.
    /// </summary>
    public TipoCarta Tipo { get; set; }
    /// <summary>
    /// Valor monetario associado a carta.
    /// </summary>
    public int Valor { get; set; }
}
