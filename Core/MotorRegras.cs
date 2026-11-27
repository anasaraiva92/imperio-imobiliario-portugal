namespace MonopolioPortugalFinal.Core;

/// <summary>
/// Contém regras gerais do Império Imobiliário Portugal.
/// Este ficheiro concentra cálculos e validações importantes do jogo.
/// </summary>
public static class MotorRegras
{
    /// <summary>
    /// Calcula a renda de uma casa, considerando hipoteca, casas e hotel.
    /// </summary>
    public static int CalcularRenda(Casa casa)
    {
        if (casa.Hipotecada)
            return 0;

        int renda = casa.Renda;

        if (casa.Casas > 0)
            renda *= casa.Casas + 1;

        if (casa.Hotel)
            renda *= 8;

        return renda;
    }

    /// <summary>
    /// Devolve o valor recebido ao hipotecar uma propriedade.
    /// </summary>
    public static int ValorHipoteca(Casa casa)
    {
        return casa.Preco / 2;
    }

    /// <summary>
    /// Devolve o preço de construção conforme o grupo da casa.
    /// </summary>
    public static int PrecoConstrucao(Casa casa)
    {
        return casa.Grupo switch
        {
            GrupoCor.Castanho or GrupoCor.AzulClaro => 50,
            GrupoCor.Rosa or GrupoCor.Laranja => 100,
            GrupoCor.Vermelho or GrupoCor.Amarelo => 150,
            GrupoCor.Verde or GrupoCor.AzulEscuro => 200,
            _ => 100
        };
    }

    /// <summary>
    /// Verifica se um jogador possui todas as propriedades de um grupo.
    /// </summary>
    public static bool GrupoCompleto(List<Casa> tabuleiro, int jogadorIndice, GrupoCor grupo)
    {
        if (grupo == GrupoCor.Nenhum)
            return false;

        var casasDoGrupo = tabuleiro
            .Where(c => c.Compravel && c.Grupo == grupo)
            .ToList();

        if (casasDoGrupo.Count == 0)
            return false;

        return casasDoGrupo.All(c => c.Dono == jogadorIndice);
    }

    /// <summary>
    /// Verifica se é permitido construir de forma equilibrada.
    /// Não deixa uma propriedade ficar muito mais desenvolvida que as outras do mesmo grupo.
    /// </summary>
    public static bool ConstrucaoEquilibradaPermitida(List<Casa> tabuleiro, Casa casa)
    {
        var grupo = tabuleiro
            .Where(c => c.Compravel && c.Grupo == casa.Grupo && !c.Hotel)
            .ToList();

        if (grupo.Count == 0)
            return true;

        int minimoCasas = grupo.Min(c => c.Casas);

        return casa.Casas <= minimoCasas;
    }

    /// <summary>
    /// Verifica se o jogador pode construir numa casa.
    /// </summary>
    public static bool PodeConstruir(
        EstadoJogo estado,
        int jogadorIndice,
        Casa casa,
        out string motivo)
    {
        motivo = string.Empty;

        if (!casa.Compravel)
        {
            motivo = "Esta casa não é uma propriedade.";
            return false;
        }

        if (casa.Dono != jogadorIndice)
        {
            motivo = "Esta propriedade não pertence ao jogador atual.";
            return false;
        }

        if (casa.Hipotecada)
        {
            motivo = "Não é possível construir numa propriedade hipotecada.";
            return false;
        }

        if (casa.Hotel)
        {
            motivo = "Esta propriedade já tem hotel.";
            return false;
        }

        if (!GrupoCompleto(estado.Tabuleiro, jogadorIndice, casa.Grupo))
        {
            motivo = "Só é possível construir depois de possuir o grupo completo.";
            return false;
        }

        if (estado.Tabuleiro.Any(c =>
            c.Compravel &&
            c.Grupo == casa.Grupo &&
            c.Hipotecada))
        {
            motivo = "N\u00e3o \u00e9 poss\u00edvel construir enquanto existirem propriedades hipotecadas no grupo.";
            return false;
        }

        if (estado.Configuracao.Desafio == Desafio.SemHoteis && casa.Casas >= 4)
        {
            motivo = "O desafio sem hotéis está ativo. Não é permitido construir hotéis.";
            return false;
        }

        if (estado.Configuracao.ConstrucaoEquilibradaObrigatoria &&
            !ConstrucaoEquilibradaPermitida(estado.Tabuleiro, casa))
        {
            motivo = "A construção tem de ser equilibrada entre as propriedades do mesmo grupo.";
            return false;
        }

        if (casa.Casas < 4 && estado.CasasBanco <= 0)
        {
            motivo = "Não existem casas disponíveis no banco.";
            return false;
        }

        if (casa.Casas >= 4 && estado.HoteisBanco <= 0)
        {
            motivo = "Não existem hotéis disponíveis no banco.";
            return false;
        }

        motivo = "Construção permitida.";
        return true;
    }

    /// <summary>
    /// Verifica se o jogador pode vender construção.
    /// </summary>
    public static bool PodeVenderConstrucao(Casa casa, int jogadorIndice)
    {
        return casa.Dono == jogadorIndice && (casa.Casas > 0 || casa.Hotel);
    }

    /// <summary>
    /// Calcula o valor recebido ao vender uma construção.
    /// </summary>
    public static int ValorVendaConstrucao(Casa casa)
    {
        return PrecoConstrucao(casa) / 2;
    }

    /// <summary>
    /// Calcula o património total de um jogador.
    /// </summary>
    public static int CalcularPatrimonio(EstadoJogo estado, int jogadorIndice)
    {
        if (jogadorIndice < 0 || jogadorIndice >= estado.Jogadores.Count)
            return 0;
        return estado.Jogadores[jogadorIndice]
            .CalcularPatrimonio(estado.Tabuleiro, jogadorIndice);
    }

    /// <summary>
    /// Determina o índice do jogador com maior património.
    /// </summary>
    public static int ObterVencedorPorPatrimonio(EstadoJogo estado)
    {
        int melhorIndice = -1;
        int melhorValor = int.MinValue;
        for (int i = 0; i < estado.Jogadores.Count; i++)
        {
            if (estado.Jogadores[i].Falido)
                continue;
            int patrimonio = CalcularPatrimonio(estado, i);
            if (melhorIndice < 0 || patrimonio > melhorValor)
            {
                melhorValor = patrimonio;
                melhorIndice = i;
            }
        }
        return melhorIndice;
    }

    /// <summary>
    /// Verifica se o jogo terminou por modo rápido ou património.
    /// </summary>
    public static bool VerificarFimPorModo(EstadoJogo estado, out string mensagem)
    {
        mensagem = string.Empty;
        if (estado.JogoTerminado)
            return true;
        if (estado.Jogadores.Count == 0)
            return false;
        var ativos = estado.Jogadores
            .Where(j => !j.Falido)
            .ToList();
        if (ativos.Count == 0)
        {
            estado.Vencedor = "Sem vencedor";
            estado.JogoTerminado = true;
            mensagem = "Fim do jogo. Todos os jogadores faliram. Sem vencedor.";
            return true;
        }
        if (ativos.Count == 1)
        {
            estado.Vencedor = ativos[0].Nome;
            estado.JogoTerminado = true;
            mensagem = $"Fim do jogo. Vencedor: {estado.Vencedor}. \u00daltimo jogador ativo.";
            return true;
        }
        if (estado.CompraPendente || estado.DividaPendente)
            return false;
        if (estado.Configuracao.Modo == ModoJogo.Rapido &&
            estado.Turno > Math.Max(1, estado.Configuracao.TurnosMaximos))
        {
            int vencedorIndice = ObterVencedorPorPatrimonio(estado);
            if (vencedorIndice < 0)
                return false;
            estado.Vencedor = estado.Jogadores[vencedorIndice].Nome;
            estado.JogoTerminado = true;
            mensagem =
                $"Fim do modo r\u00e1pido. Vencedor: {estado.Vencedor}, " +
                $"com patrim\u00f3nio l\u00edquido de " +
                $"{CalcularPatrimonio(estado, vencedorIndice)} euros.";
            return true;
        }
        if (estado.Configuracao.Modo == ModoJogo.Patrimonio)
        {
            const int objetivoPatrimonio = 10000;
            int vencedorIndice = ObterVencedorPorPatrimonio(estado);
            if (vencedorIndice < 0)
                return false;
            int patrimonio = CalcularPatrimonio(estado, vencedorIndice);
            if (patrimonio < objetivoPatrimonio)
                return false;
            estado.Vencedor = estado.Jogadores[vencedorIndice].Nome;
            estado.JogoTerminado = true;
            mensagem =
                $"Vit\u00f3ria por patrim\u00f3nio. Vencedor: {estado.Vencedor}, " +
                $"com patrim\u00f3nio l\u00edquido de {patrimonio} euros. " +
                $"Objetivo de {objetivoPatrimonio} euros atingido.";
            return true;
        }
        return false;
    }

    /// <summary>
    /// Verifica se o jogador está em dívida.
    /// </summary>
    public static bool JogadorEmDivida(Jogador jogador)
    {
        return jogador.Dinheiro < 0;
    }

    /// <summary>
    /// Devolve uma mensagem acessível com opções para resolver dívida.
    /// </summary>
    public static string MensagemDivida(Jogador jogador)
    {
        return
            $"{jogador.Nome} está em dívida de {Math.Abs(jogador.Dinheiro)} euros." + Environment.NewLine +
            "Opções disponíveis:" + Environment.NewLine +
            "1 - Vender casas ou hotéis." + Environment.NewLine +
            "2 - Hipotecar propriedades." + Environment.NewLine +
            "3 - Pedir empréstimo." + Environment.NewLine +
            "4 - Negociar troca." + Environment.NewLine +
            "5 - Declarar falência.";
    }

    /// <summary>
    /// Devolve uma descrição resumida do tipo de casa.
    /// </summary>
    public static string NomeTipoCasa(TipoCasa tipo)
    {
        return tipo switch
        {
            TipoCasa.Inicio => "Partida",
            TipoCasa.Propriedade => "Propriedade",
            TipoCasa.Imposto => "Imposto",
            TipoCasa.Sorte => "Sorte",
            TipoCasa.Caixa => "Caixa da Comunidade",
            TipoCasa.Prisao => "Prisão ou visitante",
            TipoCasa.VaiParaPrisao => "Vai para a prisão",
            TipoCasa.ParqueGratis => "Parque grátis",
            _ => "Desconhecido"
        };
    }

    /// <summary>
    /// Devolve o nome textual do grupo de cor.
    /// </summary>
    public static string NomeGrupo(GrupoCor grupo)
    {
        return grupo switch
        {
            GrupoCor.Castanho => "Castanho",
            GrupoCor.AzulClaro => "Azul claro",
            GrupoCor.Rosa => "Rosa",
            GrupoCor.Laranja => "Laranja",
            GrupoCor.Vermelho => "Vermelho",
            GrupoCor.Amarelo => "Amarelo",
            GrupoCor.Verde => "Verde",
            GrupoCor.AzulEscuro => "Azul escuro",
            _ => "Nenhum"
        };
    }
}