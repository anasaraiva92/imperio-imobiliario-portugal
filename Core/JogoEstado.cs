namespace MonopolioPortugalFinal.Core;

/// <summary>
/// Guarda todo o estado atual de uma partida.
/// Este objeto é usado para guardar e carregar o jogo em JSON.
/// </summary>
public class EstadoJogo
{
    /// <summary>
    /// Lista de casas do tabuleiro.
    /// </summary>
    public List<Casa> Tabuleiro { get; set; } = new();

    /// <summary>
    /// Cartas de sorte disponíveis no jogo.
    /// </summary>
    public List<Carta> CartasSorte { get; set; } = new();

    /// <summary>
    /// Cartas de caixa da comunidade disponíveis no jogo.
    /// </summary>
    public List<Carta> CartasCaixa { get; set; } = new();

    /// <summary>
    /// Lista de jogadores.
    /// </summary>
    public List<Jogador> Jogadores { get; set; } = new();

    /// <summary>
    /// Histórico textual das ações do jogo.
    /// </summary>
    public List<string> Historico { get; set; } = new();

    /// <summary>
    /// Log técnico interno.
    /// </summary>
    public List<string> LogTecnico { get; set; } = new();

    /// <summary>
    /// Índice do jogador atual na lista de jogadores.
    /// </summary>
    public int JogadorAtual { get; set; }

    /// <summary>
    /// Número do turno atual.
    /// </summary>
    public int Turno { get; set; } = 1;

    /// <summary>
    /// Dinheiro disponível no banco.
    /// </summary>
    public int Banco { get; set; } = 50000;

    /// <summary>
    /// Número de casas disponíveis no banco.
    /// </summary>
    public int CasasBanco { get; set; } = 32;

    /// <summary>
    /// Número de hotéis disponíveis no banco.
    /// </summary>
    public int HoteisBanco { get; set; } = 12;

    /// <summary>
    /// Indica se existe uma compra pendente.
    /// </summary>
    public bool CompraPendente { get; set; }

    /// <summary>
    /// Indica se existe uma dívida pendente.
    /// </summary>
    public bool DividaPendente { get; set; }

    /// <summary>
    /// Indica se o jogo terminou.
    /// </summary>
    public bool JogoTerminado { get; set; }

    /// <summary>
    /// Nome do vencedor, quando o jogo termina.
    /// </summary>
    public string Vencedor { get; set; } = string.Empty;

    /// <summary>
    /// Perfil ativo do jogador principal.
    /// </summary>
    public Perfil Perfil { get; set; } = new();

    /// <summary>
    /// Configuração ativa da partida.
    /// </summary>
    public ConfiguracaoJogo Configuracao { get; set; } = new();

    /// <summary>
    /// Devolve o jogador atual.
    /// </summary>
    public Jogador ObterJogadorAtual()
    {
        if (Jogadores.Count == 0)
            throw new InvalidOperationException("Não existem jogadores no jogo.");

        if (JogadorAtual < 0 || JogadorAtual >= Jogadores.Count)
            JogadorAtual = 0;

        return Jogadores[JogadorAtual];
    }

    /// <summary>
    /// Devolve a casa onde está o jogador atual.
    /// </summary>
    public Casa ObterCasaAtual()
    {
        Jogador jogador = ObterJogadorAtual();

        if (Tabuleiro.Count == 0)
            throw new InvalidOperationException("O tabuleiro está vazio.");

        if (jogador.Posicao < 0 || jogador.Posicao >= Tabuleiro.Count)
            jogador.Posicao = 0;

        return Tabuleiro[jogador.Posicao];
    }

    /// <summary>
    /// Adiciona uma linha ao histórico.
    /// </summary>
    public void AdicionarHistorico(string mensagem)
    {
        string linha = $"{DateTime.Now:HH:mm:ss} - {mensagem}";
        Historico.Add(linha);
    }

    /// <summary>
    /// Adiciona uma linha ao log técnico.
    /// </summary>
    public void AdicionarLogTecnico(string mensagem)
    {
        string linha = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {mensagem}";
        LogTecnico.Add(linha);
    }

    /// <summary>
    /// Avança para o próximo jogador.
    /// </summary>
    public void AvancarJogador()
    {
        if (Jogadores.Count == 0 || JogoTerminado)
            return;
        if (!Jogadores.Any(j => !j.Falido))
            return;
        for (int tentativa = 0; tentativa < Jogadores.Count; tentativa++)
        {
            JogadorAtual++;
            if (JogadorAtual >= Jogadores.Count)
            {
                JogadorAtual = 0;
                Turno++;
            }
            if (!Jogadores[JogadorAtual].Falido)
                return;
        }
    }

    /// <summary>
    /// Calcula o património de um jogador.
    /// </summary>
    public int CalcularPatrimonioJogador(int indiceJogador)
    {
        if (indiceJogador < 0 || indiceJogador >= Jogadores.Count)
            return 0;

        return Jogadores[indiceJogador].CalcularPatrimonio(Tabuleiro, indiceJogador);
    }

    /// <summary>
    /// Calcula o índice do jogador com maior património.
    /// </summary>
    public int ObterIndiceMaiorPatrimonio()
    {
        return MotorRegras.ObterVencedorPorPatrimonio(this);
    }
}