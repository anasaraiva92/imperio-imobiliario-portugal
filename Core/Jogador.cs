namespace MonopolioPortugalFinal.Core;

/// <summary>
/// Define o tipo de jogador (humano ou diferentes tipos de IA)
/// </summary>
public enum TipoJogador
{
    Humano,
    BotConservador,
    BotAgressivo,
    BotEstrategico
}

/// <summary>
/// Guarda estatísticas do jogador
/// </summary>
public class EstatisticasJogador
{
    public int Jogadas { get; set; }
    public int Compras { get; set; }
    public int RendasPagas { get; set; }
    public int RendasRecebidas { get; set; }
    public int CartasRecebidas { get; set; }
    public int Emprestimos { get; set; }
    public int JurosPagos { get; set; }
    public int Trocas { get; set; }
}

/// <summary>
/// Representa um empréstimo ativo
/// </summary>
public class Emprestimo
{
    public int ValorInicial { get; set; }
    public int ValorEmDivida { get; set; }
    public int JurosPercentagem { get; set; } = 10;
    public int IntervaloTurnos { get; set; } = 5;
    public int UltimoTurnoJuros { get; set; }
}

/// <summary>
/// Representa um jogador do jogo
/// </summary>
public class Jogador
{
    /// <summary>
    /// Nome do jogador
    /// </summary>
    public string Nome { get; set; } = string.Empty;

    /// <summary>
    /// Tipo de jogador (humano ou bot)
    /// </summary>
    public TipoJogador Tipo { get; set; } = TipoJogador.Humano;

    /// <summary>
    /// Dinheiro atual
    /// </summary>
    public int Dinheiro { get; set; } = 1500;

    /// <summary>
    /// Posição atual no tabuleiro
    /// </summary>
    public int Posicao { get; set; }

    /// <summary>
    /// Indica se está falido
    /// </summary>
    public bool Falido { get; set; }

    /// <summary>
    /// Indica se está preso
    /// </summary>
    public bool Preso { get; set; }

    /// <summary>
    /// Número de turnos restantes na prisão
    /// </summary>
    public int TurnosPreso { get; set; }

    /// <summary>
    /// Número de cartas "Sair da prisão"
    /// </summary>
    public int CartasSairPrisao { get; set; }

    /// <summary>
    /// Lista de empréstimos ativos
    /// </summary>
    public List<Emprestimo> Emprestimos { get; set; } = new();

    /// <summary>
    /// Estatísticas do jogador
    /// </summary>
    public EstatisticasJogador Estatisticas { get; set; } = new();

    /// <summary>
    /// Indica se é um bot
    /// </summary>
    public bool IsBot => Tipo != TipoJogador.Humano;

    /// <summary>
    /// Calcula o património total (dinheiro + propriedades + construções)
    /// </summary>
    public int CalcularPatrimonio(List<Casa> tabuleiro, int indiceJogador)
    {
        if (Falido)
            return 0;
        int total = Dinheiro;
        foreach (Casa casa in tabuleiro.Where(c => c.Dono == indiceJogador))
        {
            total += casa.Preco;
            int precoConstrucao = MotorRegras.PrecoConstrucao(casa);
            if (casa.Hotel)
                total += precoConstrucao * 5;
            else
                total += casa.Casas * precoConstrucao;
            if (casa.Hipotecada)
                total -= MotorRegras.ValorHipoteca(casa);
        }
        total -= Emprestimos.Sum(e => Math.Max(0, e.ValorEmDivida));
        return total;
    }

    /// <summary>
    /// Devolve lista de propriedades do jogador
    /// </summary>
    public List<Casa> ObterPropriedades(List<Casa> tabuleiro, int indiceJogador)
    {
        return tabuleiro
            .Where(c => c.Dono == indiceJogador)
            .ToList();
    }

    /// <summary>
    /// Descrição completa do jogador (acessível para NVDA)
    /// </summary>
    public string DescricaoCompleta(List<Casa> tabuleiro, int indiceJogador)
    {
        var propriedades = ObterPropriedades(tabuleiro, indiceJogador);

        return
            $"Jogador: {Nome}." + Environment.NewLine +
            $"Tipo: {Tipo}." + Environment.NewLine +
            $"Dinheiro: {Dinheiro} euros." + Environment.NewLine +
            $"Posição: {Posicao}." + Environment.NewLine +
            $"Estado: {(Falido ? "Falido" : Preso ? "Preso" : "Ativo")}." + Environment.NewLine +
            $"Propriedades: {propriedades.Count}." + Environment.NewLine +
            $"Cartas sair da prisão: {CartasSairPrisao}." + Environment.NewLine +
            $"Empréstimos ativos: {Emprestimos.Count}.";
    }
}