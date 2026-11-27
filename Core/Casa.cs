namespace MonopolioPortugalFinal.Core;

/// <summary>
/// Representa uma casa do tabuleiro (propriedade, imposto, sorte, etc.)
/// </summary>
public class Casa
{
    /// <summary>
    /// Nome da casa (ex: Braga, Lisboa, Imposto de luxo)
    /// </summary>
    public string Nome { get; set; } = string.Empty;

    /// <summary>
    /// Tipo da casa (propriedade, sorte, imposto, etc.)
    /// </summary>
    public TipoCasa Tipo { get; set; }

    /// <summary>
    /// Grupo de cor (apenas para propriedades)
    /// </summary>
    public GrupoCor Grupo { get; set; } = GrupoCor.Nenhum;

    /// <summary>
    /// Preço de compra
    /// </summary>
    public int Preco { get; set; }

    /// <summary>
    /// Renda base
    /// </summary>
    public int Renda { get; set; }

    /// <summary>
    /// Índice do dono na lista de jogadores (null = sem dono)
    /// </summary>
    public int? Dono { get; set; }

    /// <summary>
    /// Número de casas construídas (0 a 4)
    /// </summary>
    public int Casas { get; set; }

    /// <summary>
    /// Indica se tem hotel
    /// </summary>
    public bool Hotel { get; set; }

    /// <summary>
    /// Indica se está hipotecada
    /// </summary>
    public bool Hipotecada { get; set; }

    /// <summary>
    /// Total de renda gerada (estatísticas)
    /// </summary>
    public int RendaRecebidaTotal { get; set; }

    /// <summary>
    /// Indica se pode ser comprada
    /// </summary>
    public bool Compravel => Tipo == TipoCasa.Propriedade;

    /// <summary>
    /// Calcula a renda atual (com casas/hotel)
    /// </summary>
    public int CalcularRenda()
    {
        if (Hipotecada)
            return 0;

        int renda = Renda;

        if (Casas > 0)
            renda *= (Casas + 1);

        if (Hotel)
            renda *= 8;

        return renda;
    }

    /// <summary>
    /// Descrição detalhada da casa (acessível para NVDA)
    /// </summary>
    public string DescricaoCompleta(string nomeDono)
    {
        if (!Compravel)
        {
            string descricao = Tipo switch
            {
                TipoCasa.Inicio =>
                    "Casa de partida. Pr\u00e9mio normal de 200 euros ao passar.",
                TipoCasa.Imposto =>
                    "Casa de pagamento de imposto.",
                TipoCasa.Sorte =>
                    "Retira uma carta de Sorte.",
                TipoCasa.Caixa =>
                    "Retira uma carta da Caixa da Comunidade.",
                TipoCasa.Prisao =>
                    "Casa de pris\u00e3o ou visita.",
                TipoCasa.VaiParaPrisao =>
                    "Envia o jogador diretamente para a pris\u00e3o.",
                TipoCasa.ParqueGratis =>
                    "Casa de descanso sem pagamento ou pr\u00e9mio.",
                _ => "Casa especial do tabuleiro."
            };
            return $"Casa: {Nome}." + Environment.NewLine +
                descricao + Environment.NewLine +
                "Esta casa n\u00e3o pode ser comprada, hipotecada ou receber constru\u00e7\u00f5es.";
        }
        return
            $"Casa: {Nome}." + Environment.NewLine +
            $"Tipo: {Tipo}." + Environment.NewLine +
            $"Grupo: {Grupo}." + Environment.NewLine +
            $"Preço: {(Preco > 0 ? Preco + " euros" : "não aplicável")}." + Environment.NewLine +
            $"Renda base: {(Renda > 0 ? Renda + " euros" : "não aplicável")}." + Environment.NewLine +
            $"Dono: {nomeDono}." + Environment.NewLine +
            $"Casas: {Casas}." + Environment.NewLine +
            $"Hotel: {(Hotel ? "sim" : "não")}." + Environment.NewLine +
            $"Hipotecada: {(Hipotecada ? "sim" : "não")}.";
    }
}