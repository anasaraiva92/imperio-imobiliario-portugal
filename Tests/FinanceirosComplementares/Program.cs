using MonopolioPortugalFinal.Core;
internal static class Program
{
    private static int aprovados;
    private static int falhados;
    private static readonly string Raiz =
        Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
    private static void Igual<T>(
        T esperado, T obtido, string campo)
    {
        if (!EqualityComparer<T>.Default.Equals(
            esperado, obtido))
        {
            throw new Exception(
                $"{campo}: esperado {esperado}; obtido {obtido}.");
        }
    }
    private static void Verdade(
        bool condicao, string mensagem)
    {
        if (!condicao)
            throw new Exception(mensagem);
    }
    private static JogoEngine Criar(
        int banco = 50000,
        bool limitado = true)
    {
        var estado = new EstadoJogo();
        estado.Configuracao.BancoLimitado = limitado;
        estado.Configuracao.PermitirHipotecas = true;
        estado.Configuracao.PermitirEmprestimos = true;
        estado.Configuracao.ConstrucaoEquilibradaObrigatoria = false;
        estado.Banco = banco;
        estado.CasasBanco = 32;
        estado.HoteisBanco = 12;
        estado.JogadorAtual = 0;
        estado.Turno = 1;
        estado.Jogadores.Add(new Jogador
        {
            Nome = "Jogador Teste",
            Tipo = TipoJogador.Humano,
            Dinheiro = 1500
        });
        estado.Jogadores.Add(new Jogador
        {
            Nome = "Bot Teste",
            Tipo = TipoJogador.BotConservador,
            Dinheiro = 1500
        });
        estado.Jogadores.Add(new Jogador
        {
            Nome = "Bot Teste 2",
            Tipo = TipoJogador.BotAgressivo,
            Dinheiro = 1500
        });
        estado.Tabuleiro.Add(new Casa
        {
            Nome = "Partida",
            Tipo = TipoCasa.Inicio
        });
        var motor = new JogoEngine();
        motor.AplicarEstado(estado);
        return motor;
    }
    private static Casa Propriedade(
        JogoEngine motor,
        int preco = 200,
        int casas = 0,
        bool hotel = false)
    {
        var casa = new Casa
        {
            Nome = "Propriedade Teste " +
                motor.Estado.Tabuleiro.Count,
            Tipo = TipoCasa.Propriedade,
            Grupo = GrupoCor.Castanho,
            Preco = preco,
            Renda = 20,
            Dono = 0,
            Casas = casas,
            Hotel = hotel
        };
        motor.Estado.Tabuleiro.Add(casa);
        motor.Estado.CasasBanco -= casas;
        if (hotel)
            motor.Estado.HoteisBanco--;
        return casa;
    }
    private static void Saldos(
        JogoEngine motor,
        int jogador,
        int banco)
    {
        Igual(jogador,
            motor.JogadorAtual.Dinheiro,
            "Saldo jogador");
        Igual(banco,
            motor.Estado.Banco,
            "Saldo banco");
    }
    private static void MensagemFundos(
        List<string> mensagens)
    {
        Verdade(
            mensagens.Any(m =>
                m.Contains("fundos suficientes",
                    StringComparison.OrdinalIgnoreCase)),
            "Mensagem de insuficiencia de fundos ausente.");
    }
    private static void Teste(
        int numero,
        string nome,
        string execucao,
        Action acao)
    {
        string identificador = $"{numero:D2} - {nome}";
        Console.WriteLine("INICIO: " + identificador);
        try
        {
            string pasta = Path.Combine(
                execucao, $"Teste-{numero:D2}");
            Directory.CreateDirectory(pasta);
            Directory.SetCurrentDirectory(pasta);
            acao();
            aprovados++;
            Console.WriteLine("PASS: " + identificador);
        }
        catch (Exception ex)
        {
            falhados++;
            Console.WriteLine("FAIL: " + identificador);
            Console.WriteLine("Motivo: " + ex.Message);
        }
    }
    private static int Main()
    {
        string executavel = Path.GetFullPath(
            AppContext.BaseDirectory);
        if (!executavel.StartsWith(
            Raiz + Path.DirectorySeparatorChar,
            StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine(
                "Ambiente de execucao incorreto.");
            return 2;
        }
        string execucao = Path.Combine(
            Raiz, "Execucoes",
            Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(execucao);
        Teste(1, "Hipoteca e movimento bancario",
            execucao, () =>
        {
            var m = Criar(500);
            var c = Propriedade(m);
            Verdade(m.Hipotecar(), "Hipoteca recusada.");
            Igual(true, c.Hipotecada, "Hipoteca");
            Saldos(m, 1600, 400);
        });
        Teste(2, "Hipoteca sem fundos suficientes",
            execucao, () =>
        {
            var m = Criar(99);
            var c = Propriedade(m);
            var mensagens = new List<string>();
            m.MensagemGerada += mensagens.Add;
            Igual(false, m.Hipotecar(), "Resultado");
            Igual(false, c.Hipotecada, "Hipoteca");
            Saldos(m, 1500, 99);
            MensagemFundos(mensagens);
        });
        Teste(3, "Hipoteca com fundos exatos",
            execucao, () =>
        {
            var m = Criar(100);
            var c = Propriedade(m);
            Verdade(m.Hipotecar(), "Hipoteca recusada.");
            Igual(true, c.Hipotecada, "Hipoteca");
            Saldos(m, 1600, 0);
        });
        Teste(4, "Hipoteca com banco ilimitado",
            execucao, () =>
        {
            var m = Criar(0, false);
            var c = Propriedade(m);
            Verdade(m.Hipotecar(), "Hipoteca recusada.");
            Igual(true, c.Hipotecada, "Hipoteca");
            Saldos(m, 1600, -100);
        });
        Teste(5, "Selecao de hipoteca acessivel ao banco",
            execucao, () =>
        {
            var m = Criar(50);
            var cara = Propriedade(m, 400);
            var barata = Propriedade(m, 100);
            Verdade(m.Hipotecar(), "Hipoteca recusada.");
            Igual(false, cara.Hipotecada,
                "Propriedade cara");
            Igual(true, barata.Hipotecada,
                "Propriedade barata");
            Saldos(m, 1550, 0);
        });
        Teste(6, "Hipotecas desativadas",
            execucao, () =>
        {
            var m = Criar();
            var c = Propriedade(m);
            m.Estado.Configuracao.PermitirHipotecas = false;
            Igual(false, m.Hipotecar(), "Resultado");
            Igual(false, c.Hipotecada, "Hipoteca");
            Saldos(m, 1500, 50000);
        });
        Teste(7, "Venda de casa e movimento bancario",
            execucao, () =>
        {
            var m = Criar(500);
            var c = Propriedade(m, casas: 1);
            int valor = MotorRegras.ValorVendaConstrucao(c);
            Verdade(m.VenderConstrucao(), "Venda recusada.");
            Igual(0, c.Casas, "Casas");
            Igual(32, m.Estado.CasasBanco, "Stock");
            Saldos(m, 1500 + valor, 500 - valor);
        });
        Teste(8, "Venda de casa sem fundos",
            execucao, () =>
        {
            var m = Criar(0);
            var c = Propriedade(m, casas: 1);
            var mensagens = new List<string>();
            m.MensagemGerada += mensagens.Add;
            Igual(false, m.VenderConstrucao(), "Resultado");
            Igual(1, c.Casas, "Casas");
            Igual(31, m.Estado.CasasBanco, "Stock");
            Saldos(m, 1500, 0);
            MensagemFundos(mensagens);
        });
        Teste(9, "Venda de casa com fundos exatos",
            execucao, () =>
        {
            var m = Criar();
            var c = Propriedade(m, casas: 1);
            int valor = MotorRegras.ValorVendaConstrucao(c);
            m.Estado.Banco = valor;
            Verdade(m.VenderConstrucao(), "Venda recusada.");
            Igual(0, c.Casas, "Casas");
            Saldos(m, 1500 + valor, 0);
        });
        Teste(10, "Venda com banco ilimitado",
            execucao, () =>
        {
            var m = Criar(0, false);
            var c = Propriedade(m, casas: 1);
            int valor = MotorRegras.ValorVendaConstrucao(c);
            Verdade(m.VenderConstrucao(), "Venda recusada.");
            Igual(0, c.Casas, "Casas");
            Saldos(m, 1500 + valor, -valor);
        });
        Teste(11, "Venda de hotel e reposicao de stock",
            execucao, () =>
        {
            var m = Criar(500);
            var c = Propriedade(m, hotel: true);
            int valor = MotorRegras.ValorVendaConstrucao(c);
            Verdade(m.VenderConstrucao(), "Venda recusada.");
            Igual(false, c.Hotel, "Hotel");
            Igual(4, c.Casas, "Casas");
            Igual(28, m.Estado.CasasBanco, "Stock casas");
            Igual(12, m.Estado.HoteisBanco, "Stock hoteis");
            Saldos(m, 1500 + valor, 500 - valor);
        });
        Teste(12, "Hotel sem casas disponiveis no banco",
            execucao, () =>
        {
            var m = Criar();
            var c = Propriedade(m, hotel: true);
            m.Estado.CasasBanco = 3;
            Igual(false, m.VenderConstrucao(), "Resultado");
            Igual(true, c.Hotel, "Hotel");
            Igual(0, c.Casas, "Casas");
            Igual(3, m.Estado.CasasBanco, "Stock casas");
            Igual(11, m.Estado.HoteisBanco, "Stock hoteis");
            Saldos(m, 1500, 50000);
        });
        Teste(13, "Hipoteca protege limite do jogador",
            execucao, () =>
        {
            var m = Criar(500);
            var c = Propriedade(m);
            m.JogadorAtual.Dinheiro = int.MaxValue - 10;
            bool resultado = m.Hipotecar();
            Saldos(m, int.MaxValue - 10, 500);
            Igual(false, c.Hipotecada, "Hipoteca");
            Igual(false, resultado, "Resultado");
        });
        Teste(14, "Hipoteca protege limite do banco",
            execucao, () =>
        {
            var m = Criar(int.MinValue + 10, false);
            var c = Propriedade(m);
            bool resultado = m.Hipotecar();
            Saldos(m, 1500, int.MinValue + 10);
            Igual(false, c.Hipotecada, "Hipoteca");
            Igual(false, resultado, "Resultado");
        });
        Teste(15, "Venda protege limite do jogador",
            execucao, () =>
        {
            var m = Criar(500);
            var c = Propriedade(m, casas: 1);
            m.JogadorAtual.Dinheiro = int.MaxValue - 1;
            bool resultado = m.VenderConstrucao();
            Saldos(m, int.MaxValue - 1, 500);
            Igual(1, c.Casas, "Casas");
            Igual(31, m.Estado.CasasBanco, "Stock");
            Igual(false, resultado, "Resultado");
        });
        Teste(16, "Venda protege limite do banco",
            execucao, () =>
        {
            var m = Criar(int.MinValue + 1, false);
            var c = Propriedade(m, casas: 1);
            bool resultado = m.VenderConstrucao();
            Saldos(m, 1500, int.MinValue + 1);
            Igual(1, c.Casas, "Casas");
            Igual(31, m.Estado.CasasBanco, "Stock");
            Igual(false, resultado, "Resultado");
        });
        Directory.SetCurrentDirectory(Raiz);
        Console.WriteLine();
        Console.WriteLine(
            $"Testes executados: {aprovados + falhados}");
        Console.WriteLine(
            $"Testes aprovados: {aprovados}");
        Console.WriteLine(
            $"Testes falhados: {falhados}");
        Console.WriteLine(
            $"Dados de teste: {execucao}");
        return falhados == 0 && aprovados == 16
            ? 0 : 1;
    }
}