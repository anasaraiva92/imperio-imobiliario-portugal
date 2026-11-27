using MonopolioPortugalFinal.Services;

namespace MonopolioPortugalFinal.Core;

/// <summary>
/// Motor principal do jogo.
/// Controla turnos, dados, compras, rendas, cartas, construção,
/// demolição, hipotecas, empréstimos, dívida, falência, bots e vitória.
/// </summary>
public class JogoEngine
{
    private readonly Random _random = new();

    public EstadoJogo Estado { get; private set; } = new();

    public event Action? EstadoAlterado;
    public event Action<string>? MensagemGerada;

    public Jogador JogadorAtual => Estado.ObterJogadorAtual();
    public Casa CasaAtual => Estado.ObterCasaAtual();

    public void NovoJogo(string nomeJogador, Perfil perfil)
    {
        Estado = new EstadoJogo
        {
            Perfil = perfil,
            Configuracao = perfil.Config,
            Tabuleiro = DataService.CarregarTabuleiro(),
            CartasSorte = DataService.CarregarCartasSorte(),
            CartasCaixa = DataService.CarregarCartasCaixa(),
            Jogadores =
            {
                new Jogador
                {
                    Nome = perfil.Nome,
                    Tipo = TipoJogador.Humano,
                    Dinheiro = perfil.Config.DinheiroInicial
                },
                new Jogador
                {
                    Nome = perfil.NomeJogador2,
                    Tipo = TipoJogador.BotConservador,
                    Dinheiro = perfil.Config.DinheiroInicial
                },
                new Jogador
                {
                    Nome = perfil.NomeJogador3,
                    Tipo = TipoJogador.BotAgressivo,
                    Dinheiro = perfil.Config.DinheiroInicial
                }
            }
        };

        RegistarImportante("Novo jogo iniciado.");
        RegistarImportante($"Modo de jogo: {Estado.Configuracao.Modo}.");
        RegistarImportante($"Desafio: {Estado.Configuracao.Desafio}.");
        RegistarImportante("Prima F9 para lançar os dados.");

        EstadoAlterado?.Invoke();
    }

    public void AplicarEstado(EstadoJogo estado)
    {
        Estado = estado;
        EstadoAlterado?.Invoke();
    }

    public void LancarDados()
    {
        if (Estado.JogoTerminado)
        {
            RegistarImportante($"O jogo já terminou. Vencedor: {Estado.Vencedor}.");
            EstadoAlterado?.Invoke();
            return;
        }

        if (Estado.DividaPendente)
        {
            RegistarImportante(MotorRegras.MensagemDivida(JogadorAtual));
            EstadoAlterado?.Invoke();
            return;
        }

        if (Estado.CompraPendente)
        {
            RegistarImportante("Existe uma compra pendente. Responda Y para comprar ou N para não comprar.");
            EstadoAlterado?.Invoke();
            return;
        }

        VerificarFimDeJogo();
        if (Estado.JogoTerminado)
        {
            EstadoAlterado?.Invoke();
            return;
        }
        if (JogadorAtual.Falido)
        {
            Estado.AvancarJogador();
            VerificarFimDeJogo();
        }
        if (Estado.JogoTerminado)
        {
            EstadoAlterado?.Invoke();
            return;
        }
        if (JogadorAtual.IsBot)
        {
            JogarBotsAteHumano();
            EstadoAlterado?.Invoke();
            return;
        }
        JogarTurnoAtual();
        VerificarFimDeJogo();
        if (!Estado.CompraPendente &&
            !Estado.DividaPendente &&
            !Estado.JogoTerminado)
        {
            Estado.AvancarJogador();
            VerificarFimDeJogo();
            if (!Estado.JogoTerminado)
                JogarBotsAteHumano();
        }
        EstadoAlterado?.Invoke();
    }

    private void JogarTurnoAtual()
    {
        Jogador jogador = JogadorAtual;

        if (jogador.Falido)
        {
            Registar($"{jogador.Nome} está falido e não joga.");
            return;
        }

        AplicarJuros(jogador);

        if (jogador.Falido || Estado.DividaPendente || Estado.JogoTerminado)
            return;

        jogador.Estatisticas.Jogadas++;

        int dado1 = _random.Next(1, 7);
        int dado2 = _random.Next(1, 7);
        int total = dado1 + dado2;

        RegistarImportante($"{jogador.Nome} lançou os dados: {dado1} e {dado2}. Total: {total}.");

        if (jogador.Preso)
        {
            if (!ProcessarTurnoPrisao(jogador, dado1, dado2))
                return;
        }
        int posicaoAnterior = jogador.Posicao;
        jogador.Posicao = (jogador.Posicao + total) % Estado.Tabuleiro.Count;

        if (jogador.Posicao < posicaoAnterior)
        {
            int premio = PagarPremioBanco(jogador, 200);
            RegistarImportante($"{jogador.Nome} passou pela Partida e recebeu {premio} euros.");
        }

        Casa casa = CasaAtual;

        RegistarImportante($"{jogador.Nome} caiu em {casa.Nome}.");

        if (Estado.Perfil.ModoResumo == ModoResumo.Detalhado)
            Registar(DescreverCasa(jogador.Posicao));

        TratarCasa(casa);
    }

    private void TratarCasa(Casa casa)
    {
        Jogador jogador = JogadorAtual;

        if (casa.Compravel)
        {
            TratarPropriedade(casa, jogador);
            return;
        }

        switch (casa.Tipo)
        {
            case TipoCasa.Inicio:
                Registar("Casa Partida. Nada adicional acontece.");
                break;

            case TipoCasa.Imposto:
                PagarImposto(casa, jogador);
                break;

            case TipoCasa.Sorte:
                AplicarCarta(Estado.CartasSorte, "Sorte");
                break;

            case TipoCasa.Caixa:
                AplicarCarta(Estado.CartasCaixa, "Caixa da Comunidade");
                break;

            case TipoCasa.Prisao:
                Registar("Está apenas de visita à prisão.");
                break;

            case TipoCasa.VaiParaPrisao:
                EnviarParaPrisao(jogador);
                break;

            case TipoCasa.ParqueGratis:
                Registar("Parque grátis. Nada acontece.");
                break;

            default:
                Registar("Nada especial aconteceu.");
                break;
        }
    }

    private void TratarPropriedade(Casa casa, Jogador jogador)
    {
        if (casa.Dono == null)
        {
            if (jogador.IsBot)
            {
                bool comprar = BotQuerComprar(jogador, casa);
                ResponderCompraInterna(comprar);
                return;
            }

            Estado.CompraPendente = true;

            RegistarImportante(
                $"{casa.Nome} está sem dono. " +
                $"Preço: {casa.Preco} euros. " +
                $"Renda: {casa.Renda} euros. " +
                "Deseja comprar? Use Y para sim ou N para não.");

            return;
        }

        if (casa.Dono == Estado.JogadorAtual)
        {
            Registar("Esta propriedade já pertence ao jogador atual.");
            return;
        }

        if (casa.Hipotecada)
        {
            Registar($"{casa.Nome} está hipotecada. Não cobra renda.");
            return;
        }

        int renda = MotorRegras.CalcularRenda(casa);

        jogador.Dinheiro -= renda;
        jogador.Estatisticas.RendasPagas += renda;

        Jogador dono = Estado.Jogadores[casa.Dono.Value];
        dono.Dinheiro += renda;
        dono.Estatisticas.RendasRecebidas += renda;

        casa.RendaRecebidaTotal += renda;

        RegistarImportante($"{jogador.Nome} pagou {renda} euros de renda a {dono.Nome}.");

        VerificarDivida(jogador);
    }

    private void PagarImposto(Casa casa, Jogador jogador)
    {
        int valor = casa.Nome.Contains("Luxo", StringComparison.OrdinalIgnoreCase) ? 150 : 100;

        TransferirParaBanco(jogador, valor);

        RegistarImportante($"{jogador.Nome} pagou {valor} euros de imposto.");

        VerificarDivida(jogador);
    }

    private void AplicarCarta(List<Carta> cartas, string nomeBaralho)
    {
        Jogador jogador = JogadorAtual;

        if (cartas.Count == 0)
        {
            Registar($"O baralho {nomeBaralho} está vazio.");
            return;
        }

        Carta carta = cartas[_random.Next(cartas.Count)];
        jogador.Estatisticas.CartasRecebidas++;

        RegistarImportante($"{nomeBaralho}: {carta.Texto}");

        switch (carta.Tipo)
        {
            case TipoCarta.Receber:
                PagarPremioBanco(jogador, carta.Valor);
                break;

            case TipoCarta.Pagar:
                TransferirParaBanco(jogador, carta.Valor);
                break;

            case TipoCarta.Prisao:
                EnviarParaPrisao(jogador);
                break;

            case TipoCarta.SairPrisao:
                jogador.CartasSairPrisao++;
                RegistarImportante(
                    $"{jogador.Nome} recebeu uma carta de liberta\u00e7\u00e3o da pris\u00e3o. " +
                    $"Cartas dispon\u00edveis: {jogador.CartasSairPrisao}.");
                break;
            case TipoCarta.Partida:
                jogador.Posicao = 0;
                PagarPremioBanco(jogador, 200);
                break;
        }

        VerificarDivida(jogador);
    }

    public void ResponderCompra(bool comprar)
    {
        if (!PodeExecutarAcaoHumana())
            return;
        ResponderCompraInterna(comprar);
    }
    private void ResponderCompraInterna(bool comprar)
    {
        if (Estado.JogoTerminado || JogadorAtual.Falido)
            return;
        if (!Estado.CompraPendente && !JogadorAtual.IsBot)
        {
            Registar("Não existe compra pendente.");
            EstadoAlterado?.Invoke();
            return;
        }

        Jogador jogador = JogadorAtual;
        Casa casa = CasaAtual;

        Estado.CompraPendente = false;

        if (!casa.Compravel || casa.Dono != null)
        {
            Registar("Esta casa já não está disponível para compra.");
        }
        else if (!comprar)
        {
            RegistarImportante($"{jogador.Nome} decidiu não comprar {casa.Nome}.");
        }
        else if (Estado.Configuracao.Desafio == Desafio.SemHoteis && false)
        {
            Registar("Desafio sem hotéis não afeta compras.");
        }
        else if (Estado.Perfil.Config.Modo == ModoJogo.Rapido && false)
        {
            Registar("Modo rápido não bloqueia compras.");
        }
        else if (jogador.Dinheiro < casa.Preco)
        {
            RegistarImportante($"{jogador.Nome} não tem dinheiro suficiente para comprar {casa.Nome}.");
        }
        else
        {
            TransferirParaBanco(jogador, casa.Preco);

            casa.Dono = Estado.JogadorAtual;
            jogador.Estatisticas.Compras++;

            RegistarImportante($"{jogador.Nome} comprou {casa.Nome} por {casa.Preco} euros.");
        }

        VerificarDivida(jogador);

        if (!jogador.IsBot)
        {
            VerificarFimDeJogo();
            if (!Estado.DividaPendente && !Estado.JogoTerminado)
            {
                Estado.AvancarJogador();
                VerificarFimDeJogo();
                if (!Estado.JogoTerminado)
                    JogarBotsAteHumano();
            }
            EstadoAlterado?.Invoke();
        }
    }

    private bool BotQuerComprar(Jogador bot, Casa casa)
    {
        DataService.LogDecisaoIa($"{bot.Nome} avaliou {casa.Nome}. Preço: {casa.Preco}.");

        if (bot.Dinheiro < casa.Preco)
            return false;

        if (bot.Tipo == TipoJogador.BotAgressivo)
            return bot.Dinheiro - casa.Preco >= 100;

        if (bot.Tipo == TipoJogador.BotConservador)
            return casa.Preco <= 180 && bot.Dinheiro - casa.Preco >= 600;

        if (bot.Tipo == TipoJogador.BotEstrategico)
            return casa.Preco <= 250 && bot.Dinheiro - casa.Preco >= 300;

        return false;
    }

    private void JogarBotsAteHumano()
    {
        int seguranca = 0;
        VerificarFimDeJogo();
        while (!Estado.JogoTerminado &&
               JogadorAtual.IsBot &&
               seguranca < 20)
        {
            seguranca++;
            if (JogadorAtual.Falido)
            {
                Estado.AvancarJogador();
                VerificarFimDeJogo();
                continue;
            }
            int indiceAntes = Estado.JogadorAtual;
            RegistarImportante(
                $"Turno autom\u00e1tico de {JogadorAtual.Nome}.");
            JogarTurnoAtual();
            VerificarFimDeJogo();
            if (Estado.JogoTerminado)
                break;
            if (Estado.DividaPendente &&
                Estado.JogadorAtual == indiceAntes)
            {
                ResolverDividaBot();
            }
            VerificarFimDeJogo();
            if (Estado.JogoTerminado)
                break;
            if (Estado.CompraPendente ||
                Estado.DividaPendente)
            {
                break;
            }
            if (Estado.JogadorAtual == indiceAntes)
                Estado.AvancarJogador();
            VerificarFimDeJogo();
        }
    }

    private bool _aResolverDividaBot;
    private void ResolverDividaBot()
    {
        Jogador bot = JogadorAtual;
        if (!bot.IsBot ||
            bot.Falido ||
            Estado.JogoTerminado ||
            _aResolverDividaBot)
        {
            return;
        }
        if (bot.Dinheiro >= 0)
        {
            Estado.DividaPendente = false;
            return;
        }
        _aResolverDividaBot = true;
        try
        {
            Estado.DividaPendente = true;
            RegistarImportante(
                $"{bot.Nome} iniciou a resolu\u00e7\u00e3o autom\u00e1tica da d\u00edvida.");
            while (bot.Dinheiro < 0)
            {
                int saldoAnterior = bot.Dinheiro;
                bool vendeu = false;
                bool hipotecou = false;
                bool temConstrucoes = Estado.Tabuleiro.Any(c =>
                    c.Dono == Estado.JogadorAtual &&
                    (c.Casas > 0 || c.Hotel));
                if (temConstrucoes)
                {
                    vendeu = VenderConstrucaoInterna();
                }
                if (bot.Dinheiro >= 0)
                    break;
                bool temPropriedades = Estado.Tabuleiro.Any(c =>
                    c.Dono == Estado.JogadorAtual &&
                    c.Compravel &&
                    !c.Hipotecada &&
                    c.Casas == 0 &&
                    !c.Hotel);
                if (Estado.Configuracao.PermitirHipotecas &&
                    temPropriedades)
                {
                    hipotecou = HipotecarInterna();
                }
                if (bot.Dinheiro >= 0)
                    break;
                if ((!vendeu && !hipotecou) ||
                    bot.Dinheiro <= saldoAnterior)
                {
                    break;
                }
            }
            if (bot.Dinheiro < 0)
            {
                LiquidarJogadorFalido(bot);
                RegistarImportante(
                    $"{bot.Nome} ficou falido.");
            }
            else
            {
                Estado.DividaPendente = false;
                RegistarImportante(
                    $"{bot.Nome} resolveu a d\u00edvida. " +
                    $"Saldo dispon\u00edvel: {bot.Dinheiro} euros.");
            }
        }
        finally
        {
            _aResolverDividaBot = false;
        }
    }

    private bool PodeExecutarAcaoHumana()
    {
        if (Estado.Jogadores.Count == 0)
        {
            RegistarImportante("N\u00e3o existe uma partida iniciada.");
            return false;
        }
        if (Estado.JogoTerminado)
        {
            RegistarImportante("O jogo ja terminou.");
            EstadoAlterado?.Invoke();
            return false;
        }
        if (JogadorAtual.Falido || JogadorAtual.IsBot)
        {
            RegistarImportante(
                "Acao indisponivel. Apenas um jogador humano ativo pode executar esta operacao.");
            EstadoAlterado?.Invoke();
            return false;
        }
        return true;
    }
    public bool Construir()
    {
        if (!PodeExecutarAcaoHumana())
            return false;
        Jogador jogador = JogadorAtual;

        Casa? casa = Estado.Tabuleiro
            .Where(c => c.Dono == Estado.JogadorAtual &&
                MotorRegras.PodeConstruir(
                    Estado, Estado.JogadorAtual, c, out _) &&
                jogador.Dinheiro >= MotorRegras.PrecoConstrucao(c))
            .OrderBy(c => c.Casas)
            .FirstOrDefault();

        if (casa == null)
        {
            List<string> motivosConstrucao = new();
            var propriedadesConstrucao = Estado.Tabuleiro
                .Where(c => c.Dono == Estado.JogadorAtual)
                .ToList();
            if (propriedadesConstrucao.Count == 0)
            {
                motivosConstrucao.Add(
                    "Ainda n\u00e3o possui propriedades onde possa construir.");
            }
            else
            {
                foreach (Casa propriedadeConstrucao in propriedadesConstrucao)
                {
                    if (!MotorRegras.PodeConstruir(
                        Estado,
                        Estado.JogadorAtual,
                        propriedadeConstrucao,
                        out string motivoConstrucao))
                    {
                        if (!string.IsNullOrWhiteSpace(motivoConstrucao))
                            motivosConstrucao.Add(motivoConstrucao);
                    }
                    else if (jogador.Dinheiro <
                        MotorRegras.PrecoConstrucao(propriedadeConstrucao))
                    {
                        motivosConstrucao.Add(
                            "Dinheiro insuficiente para construir.");
                    }
                }
            }
            string explicacaoConstrucao = string.Join(
                " ",
                motivosConstrucao.Distinct());
            if (string.IsNullOrWhiteSpace(explicacaoConstrucao))
                explicacaoConstrucao =
                    "Nenhuma propriedade cumpre as condi\u00e7\u00f5es necess\u00e1rias.";
            RegistarImportante(
                "N\u00e3o foi poss\u00edvel construir. " +
                explicacaoConstrucao);
            EstadoAlterado?.Invoke();
            return false;
        }

        if (!MotorRegras.PodeConstruir(Estado, Estado.JogadorAtual, casa, out string motivo))
        {
            RegistarImportante(motivo);
            EstadoAlterado?.Invoke();
            return false;
        }

        int preco = MotorRegras.PrecoConstrucao(casa);

        if (jogador.Dinheiro < preco)
        {
            RegistarImportante("Dinheiro insuficiente para construir.");
            EstadoAlterado?.Invoke();
            return false;
        }

        if (casa.Casas < 4)
        {
            casa.Casas++;
            Estado.CasasBanco--;
            TransferirParaBanco(jogador, preco);

            RegistarImportante($"Foi construída uma casa em {casa.Nome}. Casas restantes no banco: {Estado.CasasBanco}.");
        }
        else
        {
            casa.Casas = 0;
            casa.Hotel = true;
            Estado.CasasBanco += 4;
            Estado.HoteisBanco--;
            TransferirParaBanco(jogador, preco);

            RegistarImportante($"Foi construído um hotel em {casa.Nome}. Hotéis restantes no banco: {Estado.HoteisBanco}.");
        }

        EstadoAlterado?.Invoke();
        return true;
    }

    public bool VenderConstrucao()
    {
        if (!PodeExecutarAcaoHumana())
            return false;
        return VenderConstrucaoInterna();
    }
    private bool VenderConstrucaoInterna()
    {
        Casa? casa = Estado.Tabuleiro
            .Where(c => MotorRegras.PodeVenderConstrucao(c, Estado.JogadorAtual))
            .Where(c => !c.Hotel || Estado.CasasBanco >= 4)
            .Where(c =>
                !Estado.Configuracao.ConstrucaoEquilibradaObrigatoria ||
                !Estado.Tabuleiro.Any(outra =>
                    outra.Compravel &&
                    outra.Grupo == c.Grupo &&
                    (outra.Hotel ? 5 : outra.Casas) >
                    (c.Hotel ? 5 : c.Casas)))
            .Where(c => PodeTransferirDoBanco(JogadorAtual, MotorRegras.ValorVendaConstrucao(c)))
            .OrderByDescending(c => c.Hotel)
            .ThenByDescending(c => c.Casas)
            .FirstOrDefault();

        if (casa == null)
        {
            var propriedadesVenda = Estado.Tabuleiro
                .Where(c => c.Dono == Estado.JogadorAtual)
                .ToList();
            var construcoesVenda = propriedadesVenda
                .Where(c => MotorRegras.PodeVenderConstrucao(
                    c, Estado.JogadorAtual))
                .ToList();
            if (propriedadesVenda.Count == 0)
            {
                RegistarImportante(
                    "Ainda n\u00e3o possui propriedades.");
            }
            else if (construcoesVenda.Count == 0)
            {
                RegistarImportante(
                    "N\u00e3o possui casas nem hot\u00e9is para vender.");
            }
            else
            {
                List<string> motivosVenda = new();
                if (construcoesVenda.Any(c =>
                    c.Hotel && Estado.CasasBanco < 4))
                {
                    motivosVenda.Add(
                        "O banco precisa de quatro casas dispon\u00edveis para permitir a venda de um hotel.");
                }
                var construcoesElegiveis = construcoesVenda
                    .Where(c => !c.Hotel || Estado.CasasBanco >= 4)
                    .Where(c =>
                        !Estado.Configuracao.ConstrucaoEquilibradaObrigatoria ||
                        !Estado.Tabuleiro.Any(outra =>
                            outra.Compravel &&
                            outra.Grupo == c.Grupo &&
                            (outra.Hotel ? 5 : outra.Casas) >
                            (c.Hotel ? 5 : c.Casas)))
                    .ToList();
                if (construcoesElegiveis.Count > 0 &&
                    construcoesElegiveis.All(c =>
                        !BancoPodePagar(MotorRegras.ValorVendaConstrucao(c))))
                {
                    motivosVenda.Add(
                        "O banco n\u00e3o possui fundos suficientes para comprar as constru\u00e7\u00f5es eleg\u00edveis.");
                }
                else if (construcoesElegiveis.Count > 0 &&
                    construcoesElegiveis.Any(c =>
                        BancoPodePagar(MotorRegras.ValorVendaConstrucao(c))) &&
                    construcoesElegiveis.All(c =>
                        !PodeTransferirDoBanco(
                            JogadorAtual,
                            MotorRegras.ValorVendaConstrucao(c))))
                {
                    motivosVenda.Add(
                        "A venda excederia os limites financeiros permitidos.");
                }
                else if (Estado.Configuracao.ConstrucaoEquilibradaObrigatoria &&
                    construcoesElegiveis.Count == 0 &&
                    construcoesVenda.Any(c =>
                        !c.Hotel || Estado.CasasBanco >= 4))
                {
                    motivosVenda.Add(
                        "\u00c9 necess\u00e1rio respeitar as regras de venda equilibrada.");
                }
                if (motivosVenda.Count == 0)
                {
                    motivosVenda.Add(
                        "Nenhuma constru\u00e7\u00e3o cumpre as condi\u00e7\u00f5es necess\u00e1rias.");
                }
                RegistarImportante(
                    "N\u00e3o foi poss\u00edvel vender. " +
                    string.Join(" ", motivosVenda.Distinct()));
            }
            EstadoAlterado?.Invoke();
            return false;
        }

        int valor = MotorRegras.ValorVendaConstrucao(casa);
        if (!BancoPodePagar(valor))
        {
            RegistarImportante(
                $"O banco n\u00e3o possui {valor} euros para comprar a constru\u00e7\u00e3o.");
            EstadoAlterado?.Invoke();
            return false;
        }

        if (casa.Hotel)
        {
            casa.Hotel = false;
            casa.Casas = 4;
            Estado.HoteisBanco++;
            Estado.CasasBanco -= 4;
            RegistarImportante($"Hotel vendido em {casa.Nome}. Recebeu {valor} euros.");
        }
        else
        {
            casa.Casas--;
            Estado.CasasBanco++;
            RegistarImportante($"Casa vendida em {casa.Nome}. Recebeu {valor} euros.");
        }

        TransferirDoBanco(JogadorAtual, valor);

        VerificarDivida(JogadorAtual);

        EstadoAlterado?.Invoke();
        return true;
    }

    public bool Demolir()
    {
        return VenderConstrucao();
    }

    public bool Hipotecar()
    {
        if (!PodeExecutarAcaoHumana())
            return false;
        return HipotecarInterna();
    }
    private bool HipotecarInterna()
    {
        if (!Estado.Configuracao.PermitirHipotecas)
        {
            RegistarImportante("As hipotecas não estão permitidas nesta configuração.");
            EstadoAlterado?.Invoke();
            return false;
        }

        Casa? casa = Estado.Tabuleiro.FirstOrDefault(c =>
            c.Dono == Estado.JogadorAtual &&
            !c.Hipotecada &&
            c.Casas == 0 &&
            !c.Hotel &&
            c.Compravel &&
            PodeTransferirDoBanco(JogadorAtual, MotorRegras.ValorHipoteca(c)) &&
            (c.Grupo == GrupoCor.Nenhum ||
                !Estado.Tabuleiro.Any(outra =>
                    outra.Compravel &&
                    outra.Grupo == c.Grupo &&
                    (outra.Casas > 0 || outra.Hotel))));

        if (casa == null)
        {
            var propriedadesHipoteca = Estado.Tabuleiro
                .Where(c => c.Dono == Estado.JogadorAtual)
                .ToList();
            if (propriedadesHipoteca.Count == 0)
            {
                RegistarImportante(
                    "Ainda n\u00e3o possui propriedades para hipotecar.");
            }
            else if (propriedadesHipoteca.All(c => c.Hipotecada))
            {
                RegistarImportante(
                    "Todas as suas propriedades j\u00e1 est\u00e3o hipotecadas.");
            }
            else
            {
                var propriedadesElegiveis = propriedadesHipoteca
                    .Where(c =>
                        c.Compravel &&
                        !c.Hipotecada &&
                        c.Casas == 0 &&
                        !c.Hotel &&
                        (c.Grupo == GrupoCor.Nenhum ||
                            !Estado.Tabuleiro.Any(outra =>
                                outra.Compravel &&
                                outra.Grupo == c.Grupo &&
                                (outra.Casas > 0 || outra.Hotel))))
                    .ToList();
                if (propriedadesElegiveis.Count > 0 &&
                    propriedadesElegiveis.All(c =>
                        !BancoPodePagar(MotorRegras.ValorHipoteca(c))))
                {
                    RegistarImportante(
                        "O banco n\u00e3o possui fundos suficientes para as hipotecas eleg\u00edveis.");
                }
                else if (propriedadesElegiveis.Count > 0 &&
                    propriedadesElegiveis.Any(c =>
                        BancoPodePagar(MotorRegras.ValorHipoteca(c))) &&
                    propriedadesElegiveis.All(c =>
                        !PodeTransferirDoBanco(
                            JogadorAtual,
                            MotorRegras.ValorHipoteca(c))))
                {
                    RegistarImportante(
                        "A hipoteca excederia os limites financeiros permitidos.");
                }
                else
                {
                    RegistarImportante(
                        "Nenhuma propriedade eleg\u00edvel para hipotecar. " +
                        "Venda primeiro as constru\u00e7\u00f5es do respetivo grupo.");
                }
            }
            EstadoAlterado?.Invoke();
            return false;
        }

        int valor = MotorRegras.ValorHipoteca(casa);
        if (!BancoPodePagar(valor))
        {
            RegistarImportante(
                $"O banco n\u00e3o possui {valor} euros para esta hipoteca.");
            EstadoAlterado?.Invoke();
            return false;
        }

        casa.Hipotecada = true;
        TransferirDoBanco(JogadorAtual, valor);

        RegistarImportante($"{casa.Nome} foi hipotecada por {valor} euros.");

        VerificarDivida(JogadorAtual);

        EstadoAlterado?.Invoke();
        return true;
    }

    private bool PodeTransferirDoBanco(Jogador jogador, int valor)
    {
        if (!BancoPodePagar(valor))
            return false;
        long novoSaldoJogador =
            (long)jogador.Dinheiro + valor;
        long novoSaldoBanco =
            (long)Estado.Banco - valor;
        return novoSaldoJogador >= int.MinValue &&
               novoSaldoJogador <= int.MaxValue &&
               novoSaldoBanco >= int.MinValue &&
               novoSaldoBanco <= int.MaxValue;
    }
    private bool BancoPodePagar(int valor)
    {
        return valor >= 0 &&
            (!Estado.Configuracao.BancoLimitado ||
             Estado.Banco >= valor);
    }
    private int PagarPremioBanco(Jogador jogador, int valor)
    {
        int pagamento = Estado.Configuracao.BancoLimitado
            ? Math.Min(Math.Max(0, Estado.Banco), valor)
            : valor;
        TransferirDoBanco(jogador, pagamento);
        if (pagamento < valor)
        {
            RegistarImportante(
                $"Banco sem fundos suficientes. {jogador.Nome} " +
                $"recebeu {pagamento} de {valor} euros.");
        }
        return pagamento;
    }
    private void TransferirDoBanco(Jogador jogador, int valor)
    {
        jogador.Dinheiro += valor;
        Estado.Banco -= valor;
    }
    private void TransferirParaBanco(Jogador jogador, int valor)
    {
        jogador.Dinheiro -= valor;
        Estado.Banco += valor;
    }
    public void PedirEmprestimo(int valor)
    {
        if (!PodeExecutarAcaoHumana())
            return;
        if (valor <= 0)
        {
            RegistarImportante("O valor do empr\u00e9stimo deve ser positivo.");
            EstadoAlterado?.Invoke();
            return;
        }
        if (!Estado.Configuracao.PermitirEmprestimos)
        {
            RegistarImportante("Os empréstimos não estão permitidos nesta configuração.");
            EstadoAlterado?.Invoke();
            return;
        }

        Jogador jogador = JogadorAtual;

        if (!BancoPodePagar(valor))
        {
            RegistarImportante(
                $"O banco n\u00e3o possui {valor} euros para conceder este empr\u00e9stimo.");
            EstadoAlterado?.Invoke();
            return;
        }
        long novoSaldoJogador = (long)jogador.Dinheiro + valor;
        long novoSaldoBanco = (long)Estado.Banco - valor;
        if (novoSaldoJogador > int.MaxValue ||
            novoSaldoJogador < int.MinValue ||
            novoSaldoBanco > int.MaxValue ||
            novoSaldoBanco < int.MinValue ||
            jogador.Estatisticas.Emprestimos == int.MaxValue)
        {
            RegistarImportante(
                "O empr\u00e9stimo excederia os limites financeiros permitidos.");
            EstadoAlterado?.Invoke();
            return;
        }
        TransferirDoBanco(jogador, valor);

        jogador.Emprestimos.Add(new Emprestimo
        {
            ValorInicial = valor,
            ValorEmDivida = valor,
            JurosPercentagem = 10,
            IntervaloTurnos = 5,
            UltimoTurnoJuros = Estado.Turno
        });

        jogador.Estatisticas.Emprestimos++;

        RegistarImportante($"{jogador.Nome} pediu empréstimo de {valor} euros com juros de 10%.");

        VerificarDivida(jogador);

        EstadoAlterado?.Invoke();
    }

    public bool AmortizarEmprestimo(int indice, int valor)
    {
        if (!PodeExecutarAcaoHumana())
            return false;
        return ReembolsarEmprestimoInterno(indice, valor, false);
    }
    public bool LiquidarEmprestimo(int indice)
    {
        if (!PodeExecutarAcaoHumana())
            return false;
        return ReembolsarEmprestimoInterno(indice, 0, true);
    }
    private bool ReembolsarEmprestimoInterno(
        int indice, int valor, bool liquidacaoIntegral)
    {
        Jogador jogador = JogadorAtual;
        if (jogador.Emprestimos.Count == 0)
        {
            RegistarImportante(
                "N\u00e3o possui empr\u00e9stimos ativos.");
            EstadoAlterado?.Invoke();
            return false;
        }
        if (indice < 0 || indice >= jogador.Emprestimos.Count)
        {
            RegistarImportante(
                "O empr\u00e9stimo selecionado n\u00e3o existe.");
            EstadoAlterado?.Invoke();
            return false;
        }
        Emprestimo emprestimo = jogador.Emprestimos[indice];
        if (liquidacaoIntegral)
            valor = emprestimo.ValorEmDivida;
        if (valor <= 0)
        {
            RegistarImportante(
                "O valor do reembolso deve ser positivo.");
            EstadoAlterado?.Invoke();
            return false;
        }
        if (valor > emprestimo.ValorEmDivida)
        {
            RegistarImportante(
                $"O capital em d\u00edvida \u00e9 de " +
                $"{emprestimo.ValorEmDivida} euros. " +
                "O reembolso n\u00e3o pode ultrapassar esse valor.");
            EstadoAlterado?.Invoke();
            return false;
        }
        if (jogador.Dinheiro < valor)
        {
            RegistarImportante(
                $"Saldo insuficiente para reembolsar {valor} euros.");
            EstadoAlterado?.Invoke();
            return false;
        }
        if ((long)Estado.Banco + valor > int.MaxValue)
        {
            RegistarImportante(
                "O saldo do banco excederia o limite permitido.");
            EstadoAlterado?.Invoke();
            return false;
        }
        TransferirParaBanco(jogador, valor);
        emprestimo.ValorEmDivida -= valor;
        if (emprestimo.ValorEmDivida == 0)
        {
            jogador.Emprestimos.RemoveAt(indice);
            RegistarImportante(
                $"{jogador.Nome} liquidou um empr\u00e9stimo " +
                $"com o pagamento de {valor} euros.");
        }
        else
        {
            RegistarImportante(
                $"{jogador.Nome} amortizou {valor} euros. " +
                $"Capital em d\u00edvida: " +
                $"{emprestimo.ValorEmDivida} euros.");
        }
        VerificarDivida(jogador);
        EstadoAlterado?.Invoke();
        return true;
    }
    private void AplicarJuros(Jogador jogador)
    {
        foreach (Emprestimo emprestimo in jogador.Emprestimos)
        {
            if (Estado.Turno - emprestimo.UltimoTurnoJuros >= emprestimo.IntervaloTurnos)
            {
                long jurosCalculados =
                    (long)emprestimo.ValorEmDivida *
                    emprestimo.JurosPercentagem / 100;
                long novoSaldoJogador =
                    (long)jogador.Dinheiro - jurosCalculados;
                long novoSaldoBanco =
                    (long)Estado.Banco + jurosCalculados;
                long novosJurosPagos =
                    (long)jogador.Estatisticas.JurosPagos +
                    jurosCalculados;
                if (jurosCalculados < 0 ||
                    jurosCalculados > int.MaxValue ||
                    novoSaldoJogador < int.MinValue ||
                    novoSaldoJogador > int.MaxValue ||
                    novoSaldoBanco < int.MinValue ||
                    novoSaldoBanco > int.MaxValue ||
                    novosJurosPagos < 0 ||
                    novosJurosPagos > int.MaxValue)
                {
                    RegistarImportante(
                        "N\u00e3o foi poss\u00edvel cobrar os juros: " +
                        "limite financeiro atingido.");
                    return;
                }
                int juros = (int)jurosCalculados;

                TransferirParaBanco(jogador, juros);
                jogador.Estatisticas.JurosPagos += juros;

                emprestimo.UltimoTurnoJuros = Estado.Turno;

                RegistarImportante($"{jogador.Nome} pagou {juros} euros de juros.");

                VerificarDivida(jogador);
                if (jogador.Falido || Estado.JogoTerminado)
                    return;
            }
        }
    }

    public bool ExecutarTroca(PropostaTroca proposta)
    {
        if (!PodeExecutarAcaoHumana())
            return false;
        if (proposta == null ||
            proposta.JogadorOrigem != Estado.JogadorAtual ||
            proposta.JogadorOrigem == proposta.JogadorDestino ||
            proposta.DinheiroOrigem < 0 ||
            proposta.DinheiroDestino < 0)
        {
            RegistarImportante("Proposta de troca invalida.");
            EstadoAlterado?.Invoke();
            return false;
        }
        if (proposta.JogadorOrigem < 0 || proposta.JogadorOrigem >= Estado.Jogadores.Count)
            return false;

        if (proposta.JogadorDestino < 0 || proposta.JogadorDestino >= Estado.Jogadores.Count)
            return false;

        Jogador origem = Estado.Jogadores[proposta.JogadorOrigem];
        Jogador destino = Estado.Jogadores[proposta.JogadorDestino];
        if (origem.Falido || destino.Falido)
        {
            RegistarImportante("Nao sao permitidas trocas com jogadores falidos.");
            EstadoAlterado?.Invoke();
            return false;
        }

        if (origem.Dinheiro < proposta.DinheiroOrigem || destino.Dinheiro < proposta.DinheiroDestino)
        {
            RegistarImportante("Troca impossível: dinheiro insuficiente.");
            EstadoAlterado?.Invoke();
            return false;
        }

        origem.Dinheiro -= proposta.DinheiroOrigem;
        destino.Dinheiro += proposta.DinheiroOrigem;

        destino.Dinheiro -= proposta.DinheiroDestino;
        origem.Dinheiro += proposta.DinheiroDestino;

        foreach (int indiceCasa in proposta.PropriedadesOrigem)
        {
            if (indiceCasa >= 0 &&
                indiceCasa < Estado.Tabuleiro.Count &&
                Estado.Tabuleiro[indiceCasa].Dono == proposta.JogadorOrigem)
            {
                Estado.Tabuleiro[indiceCasa].Dono = proposta.JogadorDestino;
            }
        }

        foreach (int indiceCasa in proposta.PropriedadesDestino)
        {
            if (indiceCasa >= 0 &&
                indiceCasa < Estado.Tabuleiro.Count &&
                Estado.Tabuleiro[indiceCasa].Dono == proposta.JogadorDestino)
            {
                Estado.Tabuleiro[indiceCasa].Dono = proposta.JogadorOrigem;
            }
        }

        origem.Estatisticas.Trocas++;
        destino.Estatisticas.Trocas++;

        RegistarImportante($"Troca realizada entre {origem.Nome} e {destino.Nome}.");

        VerificarDivida(origem);
        VerificarDivida(destino);

        EstadoAlterado?.Invoke();
        return true;
    }

    public void DeclararFalencia()
    {
        if (!PodeExecutarAcaoHumana())
            return;
        DeclararFalenciaInterna();
    }
    private void DeclararFalenciaInterna()
    {
        if (Estado.JogoTerminado || JogadorAtual.Falido)
            return;
        Jogador jogador = JogadorAtual;
        LiquidarJogadorFalido(jogador);
        RegistarImportante($"{jogador.Nome} declarou falência.");
        VerificarFimDeJogo();
        if (!Estado.JogoTerminado)
        {
            Estado.AvancarJogador();
            VerificarFimDeJogo();
        }
        EstadoAlterado?.Invoke();
    }
    private void LiquidarJogadorFalido(Jogador jogador)
    {
        int indice = Estado.Jogadores.IndexOf(jogador);
        if (indice < 0 || jogador.Falido)
            return;
        long saldoBanco = (long)Estado.Banco + jogador.Dinheiro;
        if (saldoBanco < int.MinValue || saldoBanco > int.MaxValue)
        {
            throw new InvalidOperationException(
                "O saldo banc\u00e1rio excederia os limites contabil\u00edsticos.");
        }
        jogador.Falido = true;
        Estado.Banco = (int)saldoBanco;
        if (jogador.Dinheiro < 0)
        {
            long perda = -(long)jogador.Dinheiro;
            RegistarImportante(
                $"O banco assumiu uma perda de {perda} euros " +
                $"resultante da fal\u00eancia de {jogador.Nome}.");
        }
        jogador.Dinheiro = 0;
        jogador.Emprestimos.Clear();
        jogador.CartasSairPrisao = 0;
        jogador.Preso = false;
        jogador.TurnosPreso = 0;
        foreach (Casa casa in Estado.Tabuleiro.Where(c => c.Dono == indice))
        {
            Estado.CasasBanco += casa.Casas;
            if (casa.Hotel)
                Estado.HoteisBanco++;
            casa.Dono = null;
            casa.Casas = 0;
            casa.Hotel = false;
            casa.Hipotecada = false;
        }
        if (indice == Estado.JogadorAtual)
        {
            Estado.CompraPendente = false;
            Estado.DividaPendente = false;
        }
    }

    private void VerificarDivida(Jogador jogador)
    {
        if (jogador.Dinheiro >= 0)
        {
            if (ReferenceEquals(jogador, JogadorAtual))
                Estado.DividaPendente = false;
            return;
        }
        if (jogador.IsBot)
        {
            if (jogador.Falido)
                return;
            if (_aResolverDividaBot)
                return;
            if (ReferenceEquals(jogador, JogadorAtual))
            {
                Estado.DividaPendente = true;
                ResolverDividaBot();
            }
            else
            {
                LiquidarJogadorFalido(jogador);
                RegistarImportante(
                    $"{jogador.Nome} ficou falido.");
            }
            return;
        }
        Estado.DividaPendente = true;
        RegistarImportante(MotorRegras.MensagemDivida(jogador));
    }

    private void VerificarFimDeJogo()
    {
        if (MotorRegras.VerificarFimPorModo(Estado, out string mensagem))
        {
            if (!string.IsNullOrWhiteSpace(mensagem))
                RegistarImportante(mensagem);
        }
    }

    private const int MultaPrisao = 50;
    private const int MaximoTurnosPrisao = 3;
    private void EnviarParaPrisao(Jogador jogador)
    {
        if (jogador.Falido || Estado.JogoTerminado)
            return;
        jogador.Posicao = EncontrarIndicePrisao();
        jogador.Preso = true;
        jogador.TurnosPreso = 0;
        RegistarImportante(
            $"{jogador.Nome} foi enviado para a pris\u00e3o.");
    }
    private void LibertarDaPrisao(Jogador jogador)
    {
        jogador.Preso = false;
        jogador.TurnosPreso = 0;
    }
    private bool PodeEscolherLibertacao()
    {
        if (!PodeExecutarAcaoHumana())
            return false;
        if (Estado.CompraPendente || Estado.DividaPendente)
        {
            RegistarImportante(
                "Resolva primeiro a decis\u00e3o pendente.");
            EstadoAlterado?.Invoke();
            return false;
        }
        if (!JogadorAtual.Preso)
        {
            RegistarImportante(
                "O jogador n\u00e3o est\u00e1 preso.");
            EstadoAlterado?.Invoke();
            return false;
        }
        return true;
    }
    public bool UsarCartaSairPrisao()
    {
        if (!PodeEscolherLibertacao())
            return false;
        Jogador jogador = JogadorAtual;
        if (jogador.CartasSairPrisao <= 0)
        {
            RegistarImportante(
                "N\u00e3o existem cartas de liberta\u00e7\u00e3o dispon\u00edveis.");
            EstadoAlterado?.Invoke();
            return false;
        }
        jogador.CartasSairPrisao--;
        jogador.Posicao = EncontrarIndicePrisao();
        LibertarDaPrisao(jogador);
        RegistarImportante(
            $"{jogador.Nome} utilizou uma carta e saiu gratuitamente da pris\u00e3o. " +
            $"Cartas restantes: {jogador.CartasSairPrisao}.");
        EstadoAlterado?.Invoke();
        return true;
    }
    public bool PagarMultaPrisao()
    {
        if (!PodeEscolherLibertacao())
            return false;
        Jogador jogador = JogadorAtual;
        if (jogador.Dinheiro < MultaPrisao)
        {
            RegistarImportante(
                $"Dinheiro insuficiente. A multa custa {MultaPrisao} euros.");
            EstadoAlterado?.Invoke();
            return false;
        }
        TransferirParaBanco(jogador, MultaPrisao);
        jogador.Posicao = EncontrarIndicePrisao();
        LibertarDaPrisao(jogador);
        RegistarImportante(
            $"{jogador.Nome} pagou {MultaPrisao} euros " +
            "e saiu voluntariamente da pris\u00e3o.");
        EstadoAlterado?.Invoke();
        return true;
    }
    private const int SaldoMinimoLibertacaoBotAgressivo = 500;
    private bool TentarLibertacaoBot(Jogador jogador)
    {
        if (jogador.Falido ||
            !jogador.Preso ||
            Estado.JogoTerminado ||
            Estado.CompraPendente ||
            Estado.DividaPendente ||
            jogador.Tipo == TipoJogador.Humano)
        {
            return false;
        }
        if (jogador.CartasSairPrisao > 0)
        {
            jogador.CartasSairPrisao--;
            jogador.Posicao = EncontrarIndicePrisao();
            LibertarDaPrisao(jogador);
            RegistarImportante(
                $"{jogador.Nome} utilizou uma carta " +
                "e saiu gratuitamente da pris\u00e3o.");
            return true;
        }
        if (jogador.Tipo == TipoJogador.BotAgressivo &&
            jogador.Dinheiro >= SaldoMinimoLibertacaoBotAgressivo &&
            jogador.Dinheiro >= MultaPrisao)
        {
            TransferirParaBanco(jogador, MultaPrisao);
            jogador.Posicao = EncontrarIndicePrisao();
            LibertarDaPrisao(jogador);
            RegistarImportante(
                $"{jogador.Nome} pagou voluntariamente " +
                $"{MultaPrisao} euros para sair da pris\u00e3o.");
            return true;
        }
        return false;
    }
    private bool ProcessarTurnoPrisao(
        Jogador jogador,
        int dado1,
        int dado2)
    {
        if (jogador.Falido || Estado.JogoTerminado)
            return false;
        if (!jogador.Preso)
            return true;

        if (TentarLibertacaoBot(jogador))
            return true;
        jogador.Posicao = EncontrarIndicePrisao();
        jogador.TurnosPreso++;
        RegistarImportante(
            $"{jogador.Nome}: tentativa de sa\u00edda da pris\u00e3o " +
            $"{jogador.TurnosPreso} de {MaximoTurnosPrisao}.");
        if (dado1 == dado2)
        {
            LibertarDaPrisao(jogador);
            RegistarImportante(
                $"{jogador.Nome} obteve dados iguais " +
                "e saiu da pris\u00e3o.");
            return true;
        }
        if (jogador.TurnosPreso < MaximoTurnosPrisao)
        {
            RegistarImportante(
                $"{jogador.Nome} permanece na pris\u00e3o.");
            return false;
        }
        TransferirParaBanco(jogador, MultaPrisao);
        LibertarDaPrisao(jogador);
        RegistarImportante(
            $"{jogador.Nome} saiu da pris\u00e3o " +
            $"com uma multa de {MultaPrisao} euros.");
        VerificarDivida(jogador);
        return !jogador.Falido &&
               !Estado.DividaPendente &&
               !Estado.JogoTerminado;
    }
    private int EncontrarIndicePrisao()
    {
        int indice = Estado.Tabuleiro.FindIndex(c => c.Tipo == TipoCasa.Prisao);
        return indice >= 0 ? indice : 0;
    }

    public string EstatisticasAvancadas()
    {
        Jogador? melhorRendas = Estado.Jogadores
            .OrderByDescending(j => j.Estatisticas.RendasRecebidas)
            .FirstOrDefault();

        Casa? maisLucrativa = Estado.Tabuleiro
            .OrderByDescending(c => c.RendaRecebidaTotal)
            .FirstOrDefault();

        return
            "Estatísticas avançadas:" + Environment.NewLine +
            $"Mais rendas recebidas: {melhorRendas?.Nome ?? "nenhum"}." + Environment.NewLine +
            $"Propriedade mais lucrativa: {maisLucrativa?.Nome ?? "nenhuma"}, {maisLucrativa?.RendaRecebidaTotal ?? 0} euros.";
    }

    public string DescreverCasa(int indice)
    {
        if (indice < 0 || indice >= Estado.Tabuleiro.Count)
            return "Casa inválida.";

        Casa casa = Estado.Tabuleiro[indice];

        string dono = casa.Dono == null
            ? "Sem dono"
            : Estado.Jogadores[casa.Dono.Value].Nome;

        return casa.DescricaoCompleta(dono);
    }

    public string EstadoTexto()
    {
        List<string> linhas = new();

        linhas.Add($"Turno: {Estado.Turno}.");
        linhas.Add($"Jogador atual: {JogadorAtual.Nome}.");
        linhas.Add($"Modo de jogo: {Estado.Configuracao.Modo}.");
        linhas.Add($"Desafio: {Estado.Configuracao.Desafio}.");
        linhas.Add($"Casas restantes no banco: {Estado.CasasBanco}.");
        linhas.Add($"Hotéis restantes no banco: {Estado.HoteisBanco}.");

        foreach (Jogador jogador in Estado.Jogadores)
        {
            int indice = Estado.Jogadores.IndexOf(jogador);

            linhas.Add(jogador.DescricaoCompleta(Estado.Tabuleiro, indice));
            linhas.Add($"Património: {MotorRegras.CalcularPatrimonio(Estado, indice)} euros.");
            linhas.Add($"Rendas pagas: {jogador.Estatisticas.RendasPagas}.");
            linhas.Add($"Rendas recebidas: {jogador.Estatisticas.RendasRecebidas}.");
            linhas.Add($"Juros pagos: {jogador.Estatisticas.JurosPagos}.");
        }

        return string.Join(Environment.NewLine, linhas);
    }

    public void Guardar()
    {
        string mensagem;
        try
        {
            DataService.GuardarJogo(Estado);
            mensagem = "Jogo guardado com sucesso.";
        }
        catch (UnauthorizedAccessException)
        {
            mensagem =
                "N\u00e3o foi poss\u00edvel guardar o jogo. " +
                "Acesso ao ficheiro recusado.";
        }
        catch (System.Security.SecurityException)
        {
            mensagem =
                "N\u00e3o foi poss\u00edvel guardar o jogo. " +
                "Permiss\u00f5es insuficientes.";
        }
        catch (System.IO.IOException)
        {
            mensagem =
                "N\u00e3o foi poss\u00edvel guardar o jogo. " +
                "Erro de escrita no ficheiro.";
        }
        catch (Exception)
        {
            mensagem =
                "N\u00e3o foi poss\u00edvel guardar o jogo. " +
                "Ocorreu um erro inesperado.";
        }
        RegistarResultadoPersistencia(mensagem);
        EstadoAlterado?.Invoke();
    }
    public void Carregar()
    {
        SaveService.ResultadoCarregamento resultado =
            DataService.CarregarJogoDetalhado(
                out EstadoJogo? carregado);
        string mensagem;
        switch (resultado)
        {
            case SaveService.ResultadoCarregamento.Sucesso
                when carregado != null:
                Estado = carregado;
                mensagem =
                    "Jogo carregado com sucesso.";
                break;
            case SaveService.ResultadoCarregamento.Inexistente:
                mensagem =
                    "N\u00e3o existe jogo guardado.";
                break;
            case SaveService.ResultadoCarregamento.Invalido:
                mensagem =
                    "A partida guardada est\u00e1 danificada " +
                    "ou cont\u00e9m dados inv\u00e1lidos.";
                break;
            case SaveService.ResultadoCarregamento.ErroAcesso:
                mensagem =
                    "N\u00e3o foi poss\u00edvel carregar o jogo. " +
                    "Acesso ao ficheiro recusado.";
                break;
            default:
                mensagem =
                    "N\u00e3o foi poss\u00edvel ler a partida guardada.";
                break;
        }
        RegistarResultadoPersistencia(mensagem);
        EstadoAlterado?.Invoke();
    }
    private void RegistarResultadoPersistencia(
        string mensagem)
    {
        string linha =
            $"{DateTime.Now:HH:mm:ss} - {mensagem}";
        Estado.Historico.Add(linha);
        MensagemGerada?.Invoke(linha);
        try
        {
            DataService.Log(mensagem);
        }
        catch
        {
            // Uma falha no log nao altera o resultado.
        }
    }

    private void Registar(string mensagem)
    {
        if (Estado.Perfil.PrioridadeLeitura == PrioridadeLeitura.Importante)
        {
            DataService.Log(mensagem);
            return;
        }

        string linha = $"{DateTime.Now:HH:mm:ss} - {mensagem}";
        Estado.Historico.Add(linha);
        MensagemGerada?.Invoke(linha);
        DataService.Log(mensagem);
    }

    private void RegistarImportante(string mensagem)
    {
        string linha = $"{DateTime.Now:HH:mm:ss} - {mensagem}";
        Estado.Historico.Add(linha);
        MensagemGerada?.Invoke(linha);
        DataService.Log(mensagem);
    }
}