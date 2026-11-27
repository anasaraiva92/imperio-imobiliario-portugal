using System.Collections.Generic;
namespace MonopolioPortugalFinal.Core;
/// <summary>
/// Representa uma proposta de troca entre dois jogadores.
/// </summary>
public class PropostaTroca
{
    /// <summary>
    /// Indice do jogador que apresenta a proposta.
    /// </summary>
    public int JogadorOrigem { get; set; } = -1;
    /// <summary>
    /// Indice do jogador que recebe a proposta.
    /// </summary>
    public int JogadorDestino { get; set; } = -1;
    /// <summary>
    /// Dinheiro oferecido pelo jogador de origem.
    /// </summary>
    public int DinheiroOrigem { get; set; }
    /// <summary>
    /// Dinheiro oferecido pelo jogador de destino.
    /// </summary>
    public int DinheiroDestino { get; set; }
    /// <summary>
    /// Indices das propriedades oferecidas pela origem.
    /// </summary>
    public List<int> PropriedadesOrigem { get; set; } = new();
    /// <summary>
    /// Indices das propriedades oferecidas pelo destino.
    /// </summary>
    public List<int> PropriedadesDestino { get; set; } = new();
}
