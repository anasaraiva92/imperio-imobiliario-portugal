using MonopolioPortugalFinal.Core;
internal static class Program
{
    private static readonly string Raiz =
        Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
    private static int executados;
    private static int aprovados;
    private static int falhados;
    private static string pastaExecucao = "";
    private static int Main()
    {
        string pastaBin = Path.Combine(
            Raiz, "bin", "Debug", "net8.0-windows");
        if (!string.Equals(
            Path.GetFullPath(AppContext.BaseDirectory)
                .TrimEnd(Path.DirectorySeparatorChar),
            Path.GetFullPath(pastaBin)
                .TrimEnd(Path.DirectorySeparatorChar),
            StringComparison.OrdinalIgnoreCase))
        {
            Console.Error.WriteLine(
                "Ambiente de execucao incorreto.");
            return 2;
        }
        pastaExecucao = Path.Combine(
            Raiz, "Execucoes",
            Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(pastaExecucao);
        Testar(1,
            "Turnos normais dos dois bots",
            Teste01);
        Testar(2,
            "Recuperacao de divida por hipoteca",
            Teste02);
        Testar(3,
            "Falencia do primeiro bot e continuidade do segundo",
            Teste03);
        Testar(4,
            "Falencia dos dois bots e vitoria humana",
            Teste04);
        Testar(5,
            "Recuperacao consecutiva dos dois bots",
            Teste05);
        Testar(6,
            "Bloqueio perante divida humana",
            Teste06);
        Testar(7,
            "Bloqueio perante compra pendente",
            Teste07);
        Testar(8,
            "Bloqueio apos fim do jogo",
            Teste08);
        Console.WriteLine();
        Console.WriteLine(
            $"Testes executados: {executados}");
        Console.WriteLine(
            $"Testes aprovados: {aprovados}");
        Console.WriteLine(
            $"Testes falhados: {falhados}");
        Console.WriteLine(
            $"Dados de teste: {pastaExecucao}");
        return executados == 8 &&
               aprovados == 8 &&
               falhados == 0 ? 0 : 1;
    }
    private static void Testar(
        int numero, string nome, Action teste)
    {
        executados++;
        string anterior =
            Directory.GetCurrentDirectory();
        string pasta = Path.Combine(
            pastaExecucao,
            $"Teste-{numero:00}");
        Console.WriteLine(
            $"INICIO: {numero:00} - {nome}");
        try
        {
            Directory.CreateDirectory(pasta);
            foreach (string relativo in new[]
            {
                @"Data\Cartas\caixa.json",
                @"Data\Cartas\sorte.json",
                @"Data\Tabuleiros\portugal.json"
            })
            {
                string destino =
                    Path.Combine(pasta, relativo);
                Directory.CreateDirectory(
                    Path.GetDirectoryName(destino)!);
                File.Copy(
                    Path.Combine(Raiz, relativo),
                    destino);
            }
            Directory.SetCurrentDirectory(pasta);
            teste();
            aprovados++;
            Console.WriteLine(
                $"PASS: {numero:00} - {nome}");
        }
        catch (Exception ex)
        {
            falhados++;
            Console.WriteLine(
                $"FAIL: {numero:00} - {nome}");
            Console.WriteLine(
                $"{ex.GetType().Name}: {ex.Message}");
            Console.WriteLine(ex.StackTrace);
        }
        finally
        {
            Directory.SetCurrentDirectory(anterior);
        }
    }
    private static void Exigir(
        bool condicao, string mensagem)
    {
        if (!condicao)
            throw new InvalidOperationException(
                mensagem);
    }
    private static JogoEngine NovoMotor(
        bool impostos)
    {
        var motor = new JogoEngine();
        var perfil = new Perfil();
        perfil.Nome = "Humano Teste";
        perfil.NomeJogador2 = "Bot Um";
        perfil.NomeJogador3 = "Bot Dois";
        motor.NovoJogo(perfil.Nome, perfil);
        var estado = motor.Estado;
        estado.Configuracao.PermitirHipotecas = true;
        estado.Configuracao.PermitirEmprestimos = false;
        estado.JogadorAtual = 1;
        estado.Turno = 1;
        estado.CompraPendente = false;
        estado.DividaPendente = false;
        estado.JogoTerminado = false;
        Exigir(
            estado.Tabuleiro.Count == 30,
            "Tabuleiro original inesperado.");
        Exigir(
            estado.Jogadores.Count == 3,
            "Numero de jogadores incorreto.");
        foreach (var jogador in estado.Jogadores)
        {
            jogador.Dinheiro = 1500;
            jogador.Posicao = 0;
            jogador.Falido = false;
            jogador.Preso = false;
            jogador.TurnosPreso = 0;
            jogador.Emprestimos.Clear();
        }
        // Os dados permitem movimentos de 2 a 12.
        // Todas essas posicoes ficam controladas.
        // As restantes propriedades permanecem
        // disponiveis para os cenarios de hipoteca.
        for (int i = 2; i <= 12; i++)
        {
            var casa = estado.Tabuleiro[i];
            casa.Tipo = impostos
                ? TipoCasa.Imposto
                : TipoCasa.ParqueGratis;
            casa.Nome = impostos
                ? $"Imposto Teste {i}"
                : $"Parque Teste {i}";
            casa.Dono = null;
            casa.Hipotecada = false;
            casa.Casas = 0;
            casa.Hotel = false;
            Exigir(
                !casa.Compravel,
                "Casa controlada continua compravel.");
        }
        return motor;
    }
    private static Casa DarPropriedade(
        JogoEngine motor, int jogador)
    {
        var casa = motor.Estado.Tabuleiro
            .Skip(13)
            .First(c =>
                c.Compravel &&
                c.Dono == null &&
                c.Preco >= 100);
        casa.Dono = jogador;
        casa.Hipotecada = false;
        casa.Casas = 0;
        casa.Hotel = false;
        return casa;
    }
    private static void ConfirmarRegressoHumano(
        JogoEngine motor)
    {
        var estado = motor.Estado;
        Exigir(
            estado.JogadorAtual == 0,
            "O turno nao regressou ao humano.");
        Exigir(
            estado.Turno == 2,
            "Numero de turno incorreto.");
        Exigir(
            !estado.DividaPendente,
            "Ficou uma divida pendente.");
        Exigir(
            !estado.CompraPendente,
            "Ficou uma compra pendente.");
        Exigir(
            !estado.JogoTerminado,
            "O jogo terminou indevidamente.");
        Exigir(
            estado.Jogadores[0]
                .Estatisticas.Jogadas == 0,
            "O humano jogou automaticamente.");
        Exigir(
            estado.Jogadores[1]
                .Estatisticas.Jogadas == 1,
            "Primeiro bot nao jogou exatamente uma vez.");
        Exigir(
            estado.Jogadores[2]
                .Estatisticas.Jogadas == 1,
            "Segundo bot nao jogou exatamente uma vez.");
    }
    private static void Teste01()
    {
        var motor = NovoMotor(false);
        var estado = motor.Estado;
        motor.LancarDados();
        ConfirmarRegressoHumano(motor);
        Exigir(
            estado.Jogadores.All(j => !j.Falido),
            "Jogador falido inesperadamente.");
        Exigir(
            estado.Jogadores.All(j => j.Dinheiro == 1500),
            "Saldo alterado em casas neutras.");
        Exigir(
            estado.Jogadores[1].Posicao >= 2 &&
            estado.Jogadores[1].Posicao <= 12,
            "Primeiro bot nao se movimentou.");
        Exigir(
            estado.Jogadores[2].Posicao >= 2 &&
            estado.Jogadores[2].Posicao <= 12,
            "Segundo bot nao se movimentou.");
    }
    private static void Teste02()
    {
        var motor = NovoMotor(true);
        var estado = motor.Estado;
        var bot = estado.Jogadores[1];
        var propriedade = DarPropriedade(motor, 1);
        bot.Dinheiro = 50;
        int valor =
            MotorRegras.ValorHipoteca(propriedade);
        motor.LancarDados();
        ConfirmarRegressoHumano(motor);
        Exigir(!bot.Falido,
            "Bot recuperavel ficou falido.");
        Exigir(propriedade.Hipotecada,
            "Hipoteca nao realizada.");
        Exigir(bot.Dinheiro == valor - 50,
            "Saldo recuperado incorreto.");
        Exigir(bot.Emprestimos.Count == 0,
            "Emprestimo automatico inesperado.");
        Exigir(
            estado.Jogadores[2].Dinheiro == 1400,
            "Segundo bot nao pagou o imposto.");
    }
    private static void Teste03()
    {
        var motor = NovoMotor(true);
        var estado = motor.Estado;
        estado.Jogadores[1].Dinheiro = 0;
        motor.LancarDados();
        ConfirmarRegressoHumano(motor);
        Exigir(
            estado.Jogadores[1].Falido,
            "Primeiro bot devia estar falido.");
        Exigir(
            estado.Jogadores[1].Dinheiro == 0,
            "Saldo do bot falido incorreto.");
        Exigir(
            !estado.Jogadores[2].Falido,
            "Segundo bot ficou falido indevidamente.");
        Exigir(
            estado.Jogadores[2].Dinheiro == 1400,
            "Segundo bot nao concluiu o turno.");
    }
    private static void Teste04()
    {
        var motor = NovoMotor(true);
        var estado = motor.Estado;
        estado.Jogadores[1].Dinheiro = 0;
        estado.Jogadores[2].Dinheiro = 0;
        motor.LancarDados();
        Exigir(
            estado.Jogadores[1].Falido &&
            estado.Jogadores[2].Falido,
            "Os dois bots deviam estar falidos.");
        Exigir(
            estado.JogoTerminado,
            "O jogo devia ter terminado.");
        Exigir(
            estado.Vencedor ==
                estado.Jogadores[0].Nome,
            "Vencedor incorreto.");
        Exigir(
            !estado.DividaPendente &&
            !estado.CompraPendente,
            "Ficaram operacoes pendentes.");
        Exigir(
            estado.Jogadores[0]
                .Estatisticas.Jogadas == 0,
            "Humano jogou indevidamente.");
        Exigir(
            estado.Jogadores[1]
                .Estatisticas.Jogadas == 1 &&
            estado.Jogadores[2]
                .Estatisticas.Jogadas == 1,
            "Numero incorreto de turnos dos bots.");
    }
    private static void Teste05()
    {
        var motor = NovoMotor(true);
        var estado = motor.Estado;
        var p1 = DarPropriedade(motor, 1);
        var p2 = DarPropriedade(motor, 2);
        estado.Jogadores[1].Dinheiro = 50;
        estado.Jogadores[2].Dinheiro = 50;
        int saldo1 =
            MotorRegras.ValorHipoteca(p1) - 50;
        int saldo2 =
            MotorRegras.ValorHipoteca(p2) - 50;
        motor.LancarDados();
        ConfirmarRegressoHumano(motor);
        Exigir(
            p1.Hipotecada && p2.Hipotecada,
            "Os dois bots deviam hipotecar.");
        Exigir(
            p1.Dono == 1 && p2.Dono == 2,
            "Propriedade mudou de dono.");
        Exigir(
            estado.Jogadores[1].Dinheiro == saldo1 &&
            estado.Jogadores[2].Dinheiro == saldo2,
            "Saldos recuperados incorretos.");
        Exigir(
            estado.Jogadores.All(j => !j.Falido),
            "Falencia inesperada.");
    }
    private static void Teste06()
    {
        var motor = NovoMotor(false);
        var estado = motor.Estado;
        estado.JogadorAtual = 0;
        estado.Jogadores[0].Dinheiro = -100;
        estado.DividaPendente = true;
        motor.LancarDados();
        Exigir(
            estado.DividaPendente,
            "Divida humana eliminada indevidamente.");
        Exigir(
            estado.Jogadores[0].Dinheiro == -100,
            "Saldo humano alterado.");
        ConfirmarSemJogadas(estado, 0);
    }
    private static void Teste07()
    {
        var motor = NovoMotor(false);
        var estado = motor.Estado;
        estado.JogadorAtual = 0;
        estado.CompraPendente = true;
        var casa = estado.Tabuleiro
            .Skip(13)
            .First(c => c.Compravel);
        estado.Jogadores[0].Posicao =
            estado.Tabuleiro.IndexOf(casa);
        motor.LancarDados();
        Exigir(
            estado.CompraPendente,
            "Compra pendente eliminada.");
        Exigir(
            casa.Dono == null,
            "Compra realizada automaticamente.");
        Exigir(
            estado.Jogadores[0].Dinheiro == 1500,
            "Saldo humano alterado.");
        ConfirmarSemJogadas(estado, 0);
    }
    private static void Teste08()
    {
        var motor = NovoMotor(false);
        var estado = motor.Estado;
        estado.JogadorAtual = 1;
        estado.JogoTerminado = true;
        estado.Vencedor = estado.Jogadores[0].Nome;
        motor.LancarDados();
        Exigir(
            estado.JogoTerminado,
            "Jogo terminado foi reaberto.");
        Exigir(
            estado.Vencedor ==
                estado.Jogadores[0].Nome,
            "Vencedor alterado.");
        ConfirmarSemJogadas(estado, 1);
    }
    private static void ConfirmarSemJogadas(
        EstadoJogo estado, int indice)
    {
        Exigir(
            estado.JogadorAtual == indice,
            "Jogador atual alterado.");
        Exigir(
            estado.Turno == 1,
            "Turno avancou indevidamente.");
        Exigir(
            estado.Jogadores.All(
                j => j.Estatisticas.Jogadas == 0),
            "Foram executadas jogadas indevidas.");
    }
}