namespace MonopolioPortugalFinal.Core;

/// <summary>
/// Define os modos possíveis de jogo.
/// </summary>
public enum ModoJogo
{
    /// <summary>
    /// Modo clássico: vence o último jogador não falido.
    /// </summary>
    Classico,

    /// <summary>
    /// Modo rápido: o jogo termina após um número limitado de turnos.
    /// </summary>
    Rapido,

    /// <summary>
    /// Modo património: vence quem tiver maior património.
    /// </summary>
    Patrimonio
}

/// <summary>
/// Define desafios opcionais do jogo.
/// </summary>
public enum Desafio
{
    /// <summary>
    /// Sem desafio adicional.
    /// </summary>
    Nenhum,

    /// <summary>
    /// Não é permitido construir hotéis.
    /// </summary>
    SemHoteis
}

/// <summary>
/// Contém todas as configurações de jogo escolhidas pelo jogador.
/// </summary>
public class ConfiguracaoJogo
{
    /// <summary>
    /// Modo de jogo selecionado.
    /// </summary>
    public ModoJogo Modo { get; set; } = ModoJogo.Classico;

    /// <summary>
    /// Número máximo de turnos (usado no modo rápido).
    /// </summary>
    public int TurnosMaximos { get; set; } = 30;

    /// <summary>
    /// Desafio ativo no jogo.
    /// </summary>
    public Desafio Desafio { get; set; } = Desafio.Nenhum;

    /// <summary>
    /// Dinheiro inicial por jogador (permite variar dificuldade).
    /// </summary>
    public int DinheiroInicial { get; set; } = 1500;

    /// <summary>
    /// Indica se o banco tem limite de dinheiro.
    /// </summary>
    public bool BancoLimitado { get; set; } = false;

    /// <summary>
    /// Indica se empréstimos estão permitidos.
    /// </summary>
    public bool PermitirEmprestimos { get; set; } = true;

    /// <summary>
    /// Indica se hipotecas estão permitidas.
    /// </summary>
    public bool PermitirHipotecas { get; set; } = true;

    /// <summary>
    /// Indica se construção equilibrada é obrigatória.
    /// </summary>
    public bool ConstrucaoEquilibradaObrigatoria { get; set; } = true;
}