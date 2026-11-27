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
        Teste("Venda equilibrada respeita maior construcao", () =>
        {
            var m = NovoMotor();
            var bot = Bot(m);
            var c = PrepararConstrucao(m, 2, false);
            var outra = m.Estado.Tabuleiro.First(x =>
                x != c && x.Grupo == c.Grupo && x.Dono == 1);
            outra.Casas = 1;
            m.Estado.CasasBanco = 29;
            m.Estado.Configuracao.ConstrucaoEquilibradaObrigatoria = true;
            m.Estado.Configuracao.PermitirHipotecas = false;
            bot.Dinheiro = -1;
            Resolver(m);
            Exigir(c.Casas == 1, "Maior construcao nao vendida.");
            Exigir(outra.Casas == 1, "Venda desequilibrada.");
            Exigir(!bot.Falido, "Falencia prematura.");
            Exigir(m.Estado.CasasBanco == 30, "Stock incorreto.");
        });
        Teste("Venda equilibrada de varias construcoes", () =>
        {
            var m = NovoMotor();
            var bot = Bot(m);
            var c = PrepararConstrucao(m, 1, false);
            var grupo = m.Estado.Tabuleiro
                .Where(x => x.Grupo == c.Grupo && x.Dono == 1)
                .ToArray();
            foreach (var x in grupo)
                x.Casas = 1;
            m.Estado.CasasBanco = 32 - grupo.Length;
            m.Estado.Configuracao.ConstrucaoEquilibradaObrigatoria = true;
            m.Estado.Configuracao.PermitirHipotecas = false;
            int receita = grupo.Sum(x =>
                MotorRegras.ValorVendaConstrucao(x));
            Exigir(receita > 0, "Receita invalida.");
            bot.Dinheiro = -receita;
            Resolver(m);
            Exigir(grupo.All(x => x.Casas == 0),
                "Construcoes por vender.");
            Exigir(bot.Dinheiro == 0, "Saldo incorreto.");
            Exigir(!bot.Falido, "Falencia indevida.");
            Exigir(m.Estado.CasasBanco == 32, "Stock incorreto.");
        });
        Teste("Hotel bloqueado com outra construcao disponivel", () =>
        {
            var m = NovoMotor();
            var bot = Bot(m);
            var hotel = PrepararConstrucao(m, 0, true);
            var casa = m.Estado.Tabuleiro.First(x =>
                x.Compravel &&
                x.Grupo != GrupoCor.Nenhum &&
                x.Grupo != hotel.Grupo);
            foreach (var x in m.Estado.Tabuleiro.Where(x =>
                x.Compravel && x.Grupo == casa.Grupo))
                x.Dono = 1;
            casa.Casas = 1;
            m.Estado.CasasBanco = 0;
            m.Estado.HoteisBanco = 11;
            m.Estado.Configuracao.PermitirHipotecas = false;
            bot.Dinheiro = -1;
            Resolver(m);
            Exigir(hotel.Hotel, "Hotel bloqueado foi vendido.");
            Exigir(casa.Casas == 0, "Alternativa nao vendida.");
            Exigir(!bot.Falido, "Falencia prematura.");
        });
        Teste("Hotel bloqueado com hipoteca alternativa", () =>
        {
            var m = NovoMotor();
            var bot = Bot(m);
            var hotel = PrepararConstrucao(m, 0, true);
            var alternativa = m.Estado.Tabuleiro.First(x =>
                x.Compravel && x.Preco > 0 &&
                x.Grupo != hotel.Grupo);
            alternativa.Dono = 1;
            m.Estado.CasasBanco = 0;
            m.Estado.HoteisBanco = 11;
            bot.Dinheiro = -1;
            Resolver(m);
            Exigir(hotel.Hotel, "Hotel bloqueado foi vendido.");
            Exigir(alternativa.Hipotecada,
                "Hipoteca alternativa nao realizada.");
            Exigir(!bot.Falido, "Falencia prematura.");
        });
        Teste("Combinacao de venda e hipoteca", () =>
        {
            var m = NovoMotor();
            var bot = Bot(m);
            var c = PrepararConstrucao(m, 1, false);
            int venda = MotorRegras.ValorVendaConstrucao(c);
            Exigir(venda > 0, "Valor de venda invalido.");
            bot.Dinheiro = -(venda + 1);
            Resolver(m);
            Exigir(c.Casas == 0, "Construcao nao vendida.");
            Exigir(m.Estado.Tabuleiro.Any(x =>
                x.Dono == 1 && x.Hipotecada),
                "Hipoteca nao realizada.");
            Exigir(bot.Dinheiro >= 0, "Divida nao resolvida.");
            Exigir(!bot.Falido, "Falencia prematura.");
            Exigir(!m.Estado.DividaPendente, "Divida pendente.");
        });
        Teste("Grupo com construcoes protegido de hipoteca", () =>
        {
            var m = NovoMotor();
            var bot = Bot(m);
            var hotel = PrepararConstrucao(m, 0, true);
            var grupo = m.Estado.Tabuleiro
                .Where(x => x.Grupo == hotel.Grupo && x.Dono == 1)
                .ToArray();
            var alternativa = m.Estado.Tabuleiro.First(x =>
                x.Compravel && x.Preco > 0 &&
                x.Grupo != hotel.Grupo);
            alternativa.Dono = 1;
            m.Estado.CasasBanco = 0;
            m.Estado.HoteisBanco = 11;
            bot.Dinheiro = -1;
            Resolver(m);
            Exigir(grupo.All(x => !x.Hipotecada),
                "Hipoteca ilegal no grupo construido.");
            Exigir(alternativa.Hipotecada,
                "Alternativa legal ignorada.");
            Exigir(!bot.Falido, "Falencia prematura.");
        });
        Teste("Recuperacao sem emprestimos automaticos", () =>
        {
            var m = NovoMotor();
            var bot = Bot(m);
            var c = Propriedade(m);
            m.Estado.Configuracao.PermitirEmprestimos = true;
            c.Dono = 1;
            bot.Dinheiro = -1;
            Resolver(m);
            Exigir(!bot.Falido, "Falencia prematura.");
            Exigir(bot.Emprestimos.Count == 0,
                "Emprestimo automatico criado.");
            Exigir(bot.Estatisticas.Emprestimos == 0,
                "Estatistica de emprestimos alterada.");
        });
        Teste("Falencia sem emprestimos automaticos", () =>
        {
            var m = NovoMotor();
            var bot = Bot(m);
            m.Estado.Configuracao.PermitirEmprestimos = true;
            bot.Dinheiro = -100;
            Resolver(m);
            Exigir(bot.Falido, "Falencia nao processada.");
            Exigir(bot.Emprestimos.Count == 0,
                "Emprestimo automatico criado.");
            Exigir(bot.Estatisticas.Emprestimos == 0,
                "Estatistica de emprestimos alterada.");
        });
        Teste("Recuperacao preserva jogador e turno", () =>
        {
            var m = NovoMotor();
            var bot = Bot(m);
            var c = Propriedade(m);
            c.Dono = 1;
            int turno = m.Estado.Turno;
            bot.Dinheiro = -1;
            Verificar(m, bot);
            Exigir(!bot.Falido, "Falencia prematura.");
            Exigir(!m.Estado.DividaPendente, "Divida pendente.");
            Exigir(m.Estado.JogadorAtual == 1,
                "Jogador alterado durante recuperacao.");
            Exigir(m.Estado.Turno == turno,
                "Turno alterado durante recuperacao.");
            m.Estado.AvancarJogador();
            Exigir(m.Estado.JogadorAtual == 2,
                "Proximo jogador incorreto.");
        });
        Teste("Continuidade automatica apos falencia", () =>
        {
            var m = NovoMotor();
            var bot = Bot(m);
            bot.Dinheiro = -100;
            Resolver(m);
            Exigir(bot.Falido, "Falencia nao processada.");
            m.Estado.Jogadores[2].Falido = true;
            m.Estado.AvancarJogador();
            Exigir(m.Estado.JogadorAtual == 0,
                "Jogador falido nao ignorado.");
        });
        Teste("Divida humana preservada perante outro jogador solvente", () =>
        {
            var m = NovoMotor();
            m.Estado.JogadorAtual = 0;
            var humano = m.Estado.Jogadores[0];
            var outro = m.Estado.Jogadores[1];
            humano.Dinheiro = -100;
            outro.Dinheiro = 100;
            Verificar(m, humano);
            Exigir(m.Estado.DividaPendente,
                "Divida humana nao sinalizada.");
            Verificar(m, outro);
            Exigir(m.Estado.DividaPendente,
                "Divida humana apagada indevidamente.");
            Exigir(humano.Dinheiro == -100,
                "Saldo humano alterado.");
            Exigir(!humano.Falido, "Falencia humana indevida.");
        });
        Teste("Resolucao consecutiva de dois bots", () =>
        {
            var m = NovoMotor();
            var primeiro = m.Estado.Jogadores[1];
            var segundo = m.Estado.Jogadores[2];
            var propriedades = m.Estado.Tabuleiro
                .Where(x => x.Compravel && x.Preco > 0)
                .Take(2).ToArray();
            propriedades[0].Dono = 1;
            propriedades[1].Dono = 2;
            primeiro.Dinheiro = -1;
            Resolver(m);
            Exigir(!primeiro.Falido,
                "Primeiro bot falido.");
            Exigir(propriedades[0].Hipotecada,
                "Primeira hipoteca em falta.");
            int saldo = primeiro.Dinheiro;
            m.Estado.JogadorAtual = 2;
            segundo.Dinheiro = -1;
            Resolver(m);
            Exigir(!segundo.Falido,
                "Segundo bot falido.");
            Exigir(propriedades[1].Hipotecada,
                "Segunda hipoteca em falta.");
            Exigir(primeiro.Dinheiro == saldo,
                "Saldo do primeiro bot alterado.");
            Exigir(!m.Estado.DividaPendente,
                "Divida continua pendente.");
        });
        Console.WriteLine();
        Console.WriteLine($"Testes executados: {executados}");
        Console.WriteLine($"Testes aprovados: {aprovados}");
        Console.WriteLine($"Testes falhados: {falhados}");
        Console.WriteLine($"Dados de teste: {raiz}");
        return falhados == 0 && executados == 12 ? 0 : 1;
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