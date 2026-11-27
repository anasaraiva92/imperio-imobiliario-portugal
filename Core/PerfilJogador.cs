namespace MonopolioPortugalFinal.Core;



/// <summary>
/// Define o modo de resumo usado nas mensagens acessíveis.
/// </summary>
public enum ModoResumo
{
    Curto,
    Detalhado
}

/// <summary>
/// Define a quantidade de informação lida ao jogador.
/// </summary>
public enum PrioridadeLeitura
{
    Importante,
    Tudo
}


/// <summary>
/// Perfil do jogador, incluindo preferências de acessibilidade e modo de jogo.
/// </summary>
public class Perfil
{
    public string Nome { get; set; } = "Jogador 1";
    public string NomeJogador2 { get; set; } = "Bot Conservador";
    public string NomeJogador3 { get; set; } = "Bot Agressivo";

    public string IdiomaVoz { get; set; } = "pt-PT";

    public bool AltoContraste { get; set; }
    public bool Som { get; set; }
    public bool NarracaoAutomatica { get; set; } = true;
    public bool VozAutomatica { get; set; } = true;

    public ModoResumo ModoResumo { get; set; } = ModoResumo.Detalhado;
    public PrioridadeLeitura PrioridadeLeitura { get; set; } = PrioridadeLeitura.Tudo;

    public ConfiguracaoJogo Config { get; set; } = new();
}