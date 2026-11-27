using System;
using System.IO;
using System.Linq;
using System.Reflection;
using MonopolioPortugalFinal.Core;
internal static class Program
{
    private static int aprovados;
    private static int falhados;
    private static int executados;
    private static string raiz = "";
    private static int Main()
    {
        string projeto = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
        string esperado = Path.GetFullPath(
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..")));
        if (!string.Equals(projeto, esperado,
            StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("ERRO: Ambiente inesperado.");
            return 2;
        }
        raiz = Path.Combine(
            projeto, "Execucoes", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(raiz);
        Teste("Bot sem divida permanece ativo", () =>
        {
            var m = NovoMotor();
            var bot = Bot(m);
            bot.Dinheiro = 100;
            Resolver(m);
            Exigir(!bot.Falido, "Bot declarado falido.");
            Exigir(bot.Dinheiro == 100, "Saldo alterado.");
        });
        Teste("Hipoteca resolve divida", () =>
        {
            var m = NovoMotor();
            var bot = Bot(m);
            var c = Propriedade(m);
            c.Dono = 1;
            bot.Dinheiro = -1;
            Verificar(m, bot);
            Exigir(c.Hipotecada, "Hipoteca nao realizada.");
            Exigir(bot.Dinheiro >= 0, "Divida nao resolvida.");
            Exigir(!bot.Falido, "Falencia prematura.");
        });
        Teste("Hipotecas desativadas", () =>
        {
            var m = NovoMotor();
            var bot = Bot(m);
            var c = Propriedade(m);
            m.Estado.Configuracao.PermitirHipotecas = false;
            c.Dono = 1;
            bot.Dinheiro = -1;
            Resolver(m);
            Exigir(bot.Falido, "Falencia nao processada.");
            Exigir(!c.Hipotecada, "Hipoteca indevida.");
        });
        Teste("Bot sem patrimonio", () =>
        {
            var m = NovoMotor();
            var bot = Bot(m);
            bot.Dinheiro = -100;
            Verificar(m, bot);
            Exigir(bot.Falido, "Falencia nao processada.");
            Exigir(bot.Dinheiro == 0, "Saldo final incorreto.");
        });
        Teste("Patrimonio insuficiente", () =>
        {
            var m = NovoMotor();
            var bot = Bot(m);
            var c = Propriedade(m);
            c.Dono = 1;
            bot.Dinheiro = -100000;
            Resolver(m);
            Exigir(bot.Falido, "Falencia nao processada.");
            Exigir(c.Dono == null, "Propriedade nao liquidada.");
            Exigir(bot.Dinheiro == 0, "Saldo final incorreto.");
        });
        Teste("Propriedade previamente hipotecada", () =>
        {
            var m = NovoMotor();
            var bot = Bot(m);
            var c = Propriedade(m);
            c.Dono = 1;
            c.Hipotecada = true;
            bot.Dinheiro = -10;
            Resolver(m);
            Exigir(bot.Falido, "Falencia nao processada.");
        });
        Teste("Hipoteca alternativa elegivel", () =>
        {
            var m = NovoMotor();
            var bot = Bot(m);
            var propriedades = m.Estado.Tabuleiro
                .Where(c => c.Compravel && c.Preco > 0)
                .Take(2).ToArray();
            propriedades[0].Dono = 1;
            propriedades[0].Hipotecada = true;
            propriedades[1].Dono = 1;
            bot.Dinheiro = -1;
            Resolver(m);
            Exigir(propriedades[1].Hipotecada,
                "Alternativa elegivel ignorada.");
            Exigir(!bot.Falido, "Falencia prematura.");
        });
        Teste("Venda de uma casa", () =>
        {
            var m = NovoMotor();
            var bot = Bot(m);
            var c = PrepararConstrucao(m, 1, false);
            m.Estado.Configuracao.PermitirHipotecas = false;
            bot.Dinheiro = -1;
            Verificar(m, bot);
            Exigir(c.Casas == 0, "Casa nao vendida.");
            Exigir(!bot.Falido, "Falencia prematura.");
            Exigir(bot.Dinheiro >= 0, "Divida nao resolvida.");
        });
        Teste("Venda de varias casas", () =>
        {
            var m = NovoMotor();
            var bot = Bot(m);
            var c = PrepararConstrucao(m, 3, false);
            m.Estado.Configuracao.PermitirHipotecas = false;
            bot.Dinheiro = -1;
            Resolver(m);
            int receita = bot.Dinheiro + 1;
            Exigir(receita > 0, "Receita da venda invalida.");
            Exigir(c.Casas == 2, "Primeira venda incorreta.");
            bot.Dinheiro = -(receita + 1);
            Resolver(m);
            Exigir(c.Casas == 0, "Vendas adicionais em falta.");
            Exigir(!bot.Falido, "Falencia prematura.");
        });
        Teste("Venda de hotel permitida", () =>
        {
            var m = NovoMotor();
            var bot = Bot(m);
            var c = PrepararConstrucao(m, 0, true);
            m.Estado.CasasBanco = 32;
            m.Estado.HoteisBanco = 11;
            bot.Dinheiro = -1;
            Resolver(m);
            Exigir(!c.Hotel, "Hotel nao vendido.");
            Exigir(c.Casas == 4, "Conversao do hotel incorreta.");
            Exigir(m.Estado.CasasBanco == 28,
                "Stock de casas incorreto.");
            Exigir(!bot.Falido, "Falencia prematura.");
        });
        Teste("Hotel sem casas disponiveis", () =>
        {
            var m = NovoMotor();
            var bot = Bot(m);
            PrepararConstrucao(m, 0, true);
            m.Estado.CasasBanco = 0;
            m.Estado.Configuracao.PermitirHipotecas = false;
            bot.Dinheiro = -1;
            Resolver(m);
            Exigir(bot.Falido, "Falencia nao processada.");
        });
        Teste("Recuperacao com saldo exatamente zero", () =>
        {
            var m = NovoMotor();
            var bot = Bot(m);
            var c = Propriedade(m);
            c.Dono = 1;
            bot.Dinheiro = -1;
            Resolver(m);
            int receita = bot.Dinheiro + 1;
            Exigir(receita > 0, "Receita invalida.");
            c.Hipotecada = false;
            bot.Dinheiro = -receita;
            Resolver(m);
            Exigir(bot.Dinheiro == 0, "Saldo diferente de zero.");
            Exigir(!bot.Falido, "Falencia indevida.");
            Exigir(!m.Estado.DividaPendente,
                "Divida continua pendente.");
        });
        Teste("Divida humana preservada", () =>
        {
            var m = NovoMotor();
            m.Estado.JogadorAtual = 0;
            var humano = m.Estado.Jogadores[0];
            humano.Dinheiro = -100;
            Verificar(m, humano);
            Exigir(!humano.Falido, "Falencia humana automatica.");
            Exigir(humano.Dinheiro == -100, "Saldo alterado.");
            Exigir(m.Estado.DividaPendente,
                "Divida humana nao sinalizada.");
        });
        Teste("Bot ja falido nao realiza operacoes", () =>
        {
            var m = NovoMotor();
            var bot = Bot(m);
            bot.Falido = true;
            bot.Dinheiro = 0;
            Resolver(m);
            Exigir(bot.Falido, "Bot reativado.");
            Exigir(bot.Dinheiro == 0, "Saldo alterado.");
        });
        Teste("Falencia nao altera diretamente o turno", () =>
        {
            var m = NovoMotor();
            var bot = Bot(m);
            int jogador = m.Estado.JogadorAtual;
            int turno = m.Estado.Turno;
            bot.Dinheiro = -100;
            Resolver(m);
            Exigir(bot.Falido, "Falencia nao processada.");
            Exigir(m.Estado.JogadorAtual == jogador,
                "Avanco direto do jogador.");
            Exigir(m.Estado.Turno == turno,
                "Avanco direto do turno.");
        });
        Teste("Divida de outro bot nao afeta jogador atual", () =>
        {
            var m = NovoMotor();
            var atual = Bot(m);
            var outro = m.Estado.Jogadores[2];
            var c = Propriedade(m);
            c.Dono = 1;
            int saldo = atual.Dinheiro;
            outro.Dinheiro = -100;
            Verificar(m, outro);
            Exigir(atual.Dinheiro == saldo,
                "Saldo do jogador atual alterado.");
            Exigir(c.Dono == 1 && !c.Hipotecada,
                "Patrimonio do jogador atual alterado.");
            Exigir(m.Estado.JogadorAtual == 1,
                "Jogador atual alterado.");
        });
        Console.WriteLine();
        Console.WriteLine($"Testes executados: {executados}");
        Console.WriteLine($"Testes aprovados: {aprovados}");
        Console.WriteLine($"Testes falhados: {falhados}");
        Console.WriteLine($"Dados de teste: {raiz}");
        return falhados == 0 && executados == 16 ? 0 : 1;
    }
    private static JogoEngine NovoMotor()
    {
        var perfil = new Perfil
        {
            Nome = "Jogador Teste",
            VozAutomatica = false,
            NarracaoAutomatica = false
        };
        var motor = new JogoEngine();
        motor.NovoJogo("Jogador Teste", perfil);
        Exigir(motor.Estado.Jogadores.Count >= 3,
            "Partida sem os dois bots esperados.");
        motor.Estado.JogadorAtual = 1;
        Exigir(motor.Estado.Jogadores[1].IsBot,
            "Jogador atual nao e bot.");
        return motor;
    }
    private static Jogador Bot(JogoEngine motor)
    {
        return motor.Estado.Jogadores[1];
    }
    private static Casa Propriedade(JogoEngine motor)
    {
        return motor.Estado.Tabuleiro.First(c =>
            c.Compravel && c.Preco > 0);
    }
    private static Casa PrepararConstrucao(
        JogoEngine motor, int casas, bool hotel)
    {
        var grupo = motor.Estado.Tabuleiro
            .Where(c => c.Compravel &&
                        c.Grupo != GrupoCor.Nenhum)
            .GroupBy(c => c.Grupo)
            .First(g => g.Count() >= 2)
            .ToArray();
        foreach (var c in grupo)
        {
            c.Dono = 1;
            c.Hipotecada = false;
        }
        motor.Estado.Configuracao
            .ConstrucaoEquilibradaObrigatoria = false;
        var alvo = grupo[0];
        alvo.Casas = casas;
        alvo.Hotel = hotel;
        motor.Estado.CasasBanco = 32 - casas;
        return alvo;
    }
    private static void Resolver(JogoEngine motor)
    {
        Invocar(motor, "ResolverDividaBot");
    }
    private static void Verificar(
        JogoEngine motor, Jogador jogador)
    {
        Invocar(motor, "VerificarDivida", jogador);
    }
    private static void Invocar(
        JogoEngine motor, string nome, params object[] argumentos)
    {
        var metodo = typeof(JogoEngine).GetMethod(
            nome, BindingFlags.Instance | BindingFlags.NonPublic);
        if (metodo == null)
            throw new InvalidOperationException(
                "Metodo nao encontrado: " + nome);
        metodo.Invoke(motor, argumentos);
    }
    private static void Exigir(bool condicao, string mensagem)
    {
        if (!condicao)
            throw new InvalidOperationException(mensagem);
    }
    private static void Teste(string nome, Action acao)
    {
        executados++;
        string pasta = Path.Combine(
            raiz, $"Teste-{executados:D2}");
        Directory.CreateDirectory(pasta);
        Environment.CurrentDirectory = pasta;
        Console.WriteLine($"INICIO: {executados:D2} - {nome}");
        try
        {
            acao();
            aprovados++;
            Console.WriteLine($"PASS: {executados:D2} - {nome}");
        }
        catch (Exception ex)
        {
            falhados++;
            Console.WriteLine($"FAIL: {executados:D2} - {nome}");
            Console.WriteLine("Motivo: " +
                ex.GetBaseException().Message);
        }
        finally
        {
            Environment.CurrentDirectory = raiz;
        }
    }
}