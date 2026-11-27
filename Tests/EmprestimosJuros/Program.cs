using System;
using System.IO;
using System.Linq;
using System.Reflection;
using MonopolioPortugalFinal.Core;
internal static class Program
{
    private static readonly string Raiz =
        Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
    private static int executados;
    private static int aprovados;
    private static int falhados;
    private static string PastaExecucao = "";
    private static readonly MethodInfo MetodoJuros =
        typeof(JogoEngine).GetMethod(
            "AplicarJuros",
            BindingFlags.Instance | BindingFlags.NonPublic,
            null,
            new[] { typeof(Jogador) },
            null
        ) ?? throw new InvalidOperationException(
            "Metodo AplicarJuros inexistente.");
    private static void Igual<T>(
        T esperado,
        T atual,
        string mensagem)
    {
        if (!EqualityComparer<T>.Default.Equals(esperado, atual))
        {
            throw new Exception(
                $"{mensagem} Esperado: {esperado}. Atual: {atual}.");
        }
    }
    private static void Confirmar(
        bool condicao,
        string mensagem)
    {
        if (!condicao)
            throw new Exception(mensagem);
    }
    private static JogoEngine CriarMotor(
        int indice = 0,
        int saldo = 1000,
        int turno = 6)
    {
        var estado = new EstadoJogo
        {
            JogadorAtual = indice,
            Turno = turno,
            Banco = 50000,
            CasasBanco = 32,
            HoteisBanco = 12,
            Configuracao = new ConfiguracaoJogo
            {
                Modo = ModoJogo.Classico,
                PermitirEmprestimos = true,
                PermitirHipotecas = true,
                ConstrucaoEquilibradaObrigatoria = true
            }
        };
        estado.Jogadores.Add(new Jogador
        {
            Nome = "Humano Teste",
            Tipo = TipoJogador.Humano,
            Dinheiro = 1000
        });
        estado.Jogadores.Add(new Jogador
        {
            Nome = "Bot Conservador Teste",
            Tipo = TipoJogador.BotConservador,
            Dinheiro = 1000
        });
        estado.Jogadores.Add(new Jogador
        {
            Nome = "Bot Agressivo Teste",
            Tipo = TipoJogador.BotAgressivo,
            Dinheiro = 1000
        });
        estado.Jogadores[indice].Dinheiro = saldo;
        for (int i = 0; i < 30; i++)
        {
            estado.Tabuleiro.Add(new Casa
            {
                Nome = $"Casa neutra {i}",
                Tipo = TipoCasa.Inicio
            });
        }
        var motor = new JogoEngine();
        motor.AplicarEstado(estado);
        return motor;
    }
    private static Emprestimo AdicionarEmprestimo(
        Jogador jogador,
        int capital = 300,
        int taxa = 10,
        int intervalo = 5,
        int ultimo = 1)
    {
        var emprestimo = new Emprestimo
        {
            ValorInicial = capital,
            ValorEmDivida = capital,
            JurosPercentagem = taxa,
            IntervaloTurnos = intervalo,
            UltimoTurnoJuros = ultimo
        };
        jogador.Emprestimos.Add(emprestimo);
        return emprestimo;
    }
    private static Casa AdicionarPropriedade(
        JogoEngine motor,
        int posicao,
        int dono,
        int preco,
        int casas = 0)
    {
        var propriedade = new Casa
        {
            Nome = $"Propriedade Teste {posicao}",
            Tipo = TipoCasa.Propriedade,
            Grupo = GrupoCor.Nenhum,
            Dono = dono,
            Preco = preco,
            Renda = 20,
            Casas = casas
        };
        motor.Estado.Tabuleiro[posicao] = propriedade;
        motor.Estado.CasasBanco -= casas;
        return propriedade;
    }
    private static void Cobrar(
        JogoEngine motor,
        Jogador? jogador = null)
    {
        try
        {
            MetodoJuros.Invoke(
                motor,
                new object[]
                {
                    jogador ?? motor.JogadorAtual
                });
        }
        catch (TargetInvocationException ex)
        {
            throw ex.InnerException ?? ex;
        }
    }
    private static void Testar(
        string nome,
        Action teste)
    {
        executados++;
        string numero = executados.ToString("00");
        string pasta = Path.Combine(
            PastaExecucao,
            "Teste-" + numero);
        Directory.CreateDirectory(pasta);
        string anterior = Directory.GetCurrentDirectory();
        Console.WriteLine($"INICIO: {numero} - {nome}");
        try
        {
            Directory.SetCurrentDirectory(pasta);
            teste();
            aprovados++;
            Console.WriteLine($"PASS: {numero} - {nome}");
        }
        catch (Exception ex)
        {
            falhados++;
            Console.WriteLine($"FAIL: {numero} - {nome}");
            Console.WriteLine(ex.GetType().Name + ": " + ex.Message);
        }
        finally
        {
            Directory.SetCurrentDirectory(anterior);
        }
    }
    private static int Main()
    {
        string executavel = Path.GetFullPath(
            AppContext.BaseDirectory);
        string binEsperado = Path.GetFullPath(
            Path.Combine(
                Raiz,
                "bin",
                "Debug",
                "net8.0-windows"));
        Igual(
            binEsperado.TrimEnd(Path.DirectorySeparatorChar),
            executavel.TrimEnd(Path.DirectorySeparatorChar),
            "Executavel fora do ambiente isolado.");
        PastaExecucao = Path.Combine(
            Raiz,
            "Execucoes",
            Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(PastaExecucao);
        Testar("Jogador sem emprestimos", () =>
        {
            var m = CriarMotor();
            Cobrar(m);
            Igual(1000, m.JogadorAtual.Dinheiro, "Saldo alterado.");
            Igual(0, m.JogadorAtual.Estatisticas.JurosPagos,
                "Juros indevidos.");
            Igual(0, m.JogadorAtual.Emprestimos.Count,
                "Emprestimo inesperado.");
        });
        Testar("Antes do prazo de cobranca", () =>
        {
            var m = CriarMotor(turno: 5);
            var e = AdicionarEmprestimo(m.JogadorAtual);
            Cobrar(m);
            Igual(1000, m.JogadorAtual.Dinheiro, "Saldo alterado.");
            Igual(300, e.ValorEmDivida, "Capital alterado.");
            Igual(1, e.UltimoTurnoJuros, "Prazo alterado.");
        });
        Testar("Cobranca apos cinco turnos", () =>
        {
            var m = CriarMotor();
            AdicionarEmprestimo(m.JogadorAtual);
            Cobrar(m);
            Igual(970, m.JogadorAtual.Dinheiro,
                "Cobranca incorreta.");
        });
        Testar("Preservacao do capital em divida", () =>
        {
            var m = CriarMotor();
            var e = AdicionarEmprestimo(m.JogadorAtual);
            Cobrar(m);
            Igual(300, e.ValorInicial, "Capital inicial alterado.");
            Igual(300, e.ValorEmDivida, "Juros cobrados duas vezes.");
        });
        Testar("Atualizacao das estatisticas", () =>
        {
            var m = CriarMotor();
            AdicionarEmprestimo(m.JogadorAtual);
            m.JogadorAtual.Estatisticas.JurosPagos = 20;
            Cobrar(m);
            Igual(50, m.JogadorAtual.Estatisticas.JurosPagos,
                "Estatisticas incorretas.");
        });
        Testar("Atualizacao do ultimo turno", () =>
        {
            var m = CriarMotor();
            var e = AdicionarEmprestimo(m.JogadorAtual);
            Cobrar(m);
            Igual(6, e.UltimoTurnoJuros,
                "Ultimo turno incorreto.");
        });
        Testar("Sem cobranca repetida no mesmo turno", () =>
        {
            var m = CriarMotor();
            var e = AdicionarEmprestimo(m.JogadorAtual);
            Cobrar(m);
            Cobrar(m);
            Igual(970, m.JogadorAtual.Dinheiro,
                "Cobranca repetida.");
            Igual(30, m.JogadorAtual.Estatisticas.JurosPagos,
                "Estatisticas duplicadas.");
            Igual(300, e.ValorEmDivida, "Capital alterado.");
        });
        Testar("Segunda cobranca periodica", () =>
        {
            var m = CriarMotor();
            var e = AdicionarEmprestimo(m.JogadorAtual);
            Cobrar(m);
            m.Estado.Turno = 11;
            Cobrar(m);
            Igual(940, m.JogadorAtual.Dinheiro,
                "Segunda cobranca incorreta.");
            Igual(60, m.JogadorAtual.Estatisticas.JurosPagos,
                "Total de juros incorreto.");
            Igual(300, e.ValorEmDivida, "Capital alterado.");
            Igual(11, e.UltimoTurnoJuros, "Turno incorreto.");
        });
        Testar("Emprestimos multiplos", () =>
        {
            var m = CriarMotor();
            var a = AdicionarEmprestimo(m.JogadorAtual, 300);
            var b = AdicionarEmprestimo(m.JogadorAtual, 500);
            Cobrar(m);
            Igual(920, m.JogadorAtual.Dinheiro,
                "Total cobrado incorreto.");
            Igual(80, m.JogadorAtual.Estatisticas.JurosPagos,
                "Estatisticas incorretas.");
            Igual(300, a.ValorEmDivida, "Capital A alterado.");
            Igual(500, b.ValorEmDivida, "Capital B alterado.");
        });
        Testar("Emprestimos com prazos diferentes", () =>
        {
            var m = CriarMotor();
            var a = AdicionarEmprestimo(
                m.JogadorAtual, 300, 10, 5, 1);
            var b = AdicionarEmprestimo(
                m.JogadorAtual, 500, 10, 10, 1);
            Cobrar(m);
            Igual(970, m.JogadorAtual.Dinheiro,
                "Cobranca antecipada.");
            Igual(6, a.UltimoTurnoJuros, "Prazo A incorreto.");
            Igual(1, b.UltimoTurnoJuros, "Prazo B incorreto.");
            Igual(500, b.ValorEmDivida, "Capital B alterado.");
        });
        Testar("Saldo suficiente para juros", () =>
        {
            var m = CriarMotor(saldo: 100);
            AdicionarEmprestimo(m.JogadorAtual);
            Cobrar(m);
            Igual(70, m.JogadorAtual.Dinheiro, "Saldo incorreto.");
            Confirmar(!m.Estado.DividaPendente,
                "Divida pendente indevida.");
            Confirmar(!m.JogadorAtual.Falido,
                "Falencia indevida.");
        });
        Testar("Saldo exatamente igual aos juros", () =>
        {
            var m = CriarMotor(saldo: 30);
            AdicionarEmprestimo(m.JogadorAtual);
            Cobrar(m);
            Igual(0, m.JogadorAtual.Dinheiro, "Saldo incorreto.");
            Confirmar(!m.Estado.DividaPendente,
                "Saldo zero considerado divida.");
            Confirmar(!m.JogadorAtual.Falido,
                "Saldo zero considerado falencia.");
        });
        Testar("Divida pendente de jogador humano", () =>
        {
            var m = CriarMotor(saldo: 10);
            var e = AdicionarEmprestimo(m.JogadorAtual);
            Cobrar(m);
            Igual(-20, m.JogadorAtual.Dinheiro, "Saldo incorreto.");
            Confirmar(m.Estado.DividaPendente,
                "Divida humana nao sinalizada.");
            Confirmar(!m.JogadorAtual.Falido,
                "Falencia humana automatica indevida.");
            Igual(300, e.ValorEmDivida, "Capital alterado.");
            Igual(0, m.Estado.JogadorAtual, "Jogador alterado.");
        });
        Testar("Recuperacao automatica por hipoteca", () =>
        {
            var m = CriarMotor(indice: 1, saldo: 10);
            var e = AdicionarEmprestimo(m.JogadorAtual);
            var p = AdicionarPropriedade(m, 29, 1, 400);
            Cobrar(m);
            Igual(180, m.JogadorAtual.Dinheiro, "Saldo incorreto.");
            Confirmar(p.Hipotecada, "Hipoteca nao realizada.");
            Igual(300, e.ValorEmDivida, "Capital alterado.");
            Confirmar(!m.Estado.DividaPendente,
                "Divida nao resolvida.");
            Confirmar(!m.JogadorAtual.Falido,
                "Bot falido indevidamente.");
        });
        Testar("Recuperacao por venda de construcao", () =>
        {
            var m = CriarMotor(indice: 1, saldo: 29);
            var e = AdicionarEmprestimo(m.JogadorAtual);
            var p = AdicionarPropriedade(m, 29, 1, 400, 1);
            m.Estado.Configuracao.PermitirHipotecas = false;
            int valorVenda = MotorRegras.ValorVendaConstrucao(p);
            Confirmar(valorVenda > 0, "Valor de venda invalido.");
            Cobrar(m);
            Igual(valorVenda - 1, m.JogadorAtual.Dinheiro,
                "Saldo apos venda incorreto.");
            Igual(0, p.Casas, "Construcao nao vendida.");
            Igual(32, m.Estado.CasasBanco,
                "Stock de casas incorreto.");
            Igual(300, e.ValorEmDivida, "Capital alterado.");
            Confirmar(!m.Estado.DividaPendente,
                "Divida nao resolvida.");
        });
        Testar("Falencia de bot sem recursos", () =>
        {
            var m = CriarMotor(indice: 1, saldo: 10);
            AdicionarEmprestimo(m.JogadorAtual);
            Cobrar(m);
            Confirmar(m.JogadorAtual.Falido,
                "Falencia nao declarada.");
            Igual(0, m.JogadorAtual.Dinheiro,
                "Saldo de falido incorreto.");
            Igual(0, m.JogadorAtual.Emprestimos.Count,
                "Emprestimos de falido nao liquidados.");
            Confirmar(!m.Estado.DividaPendente,
                "Divida pendente de falido.");
        });
        Testar("Falencia durante emprestimos multiplos", () =>
        {
            var m = CriarMotor(indice: 1, saldo: 10);
            AdicionarEmprestimo(m.JogadorAtual, 300);
            AdicionarEmprestimo(m.JogadorAtual, 500);
            Cobrar(m);
            Confirmar(m.JogadorAtual.Falido,
                "Falencia nao declarada.");
            Igual(0, m.JogadorAtual.Emprestimos.Count,
                "Emprestimos nao liquidados.");
            Igual(30, m.JogadorAtual.Estatisticas.JurosPagos,
                "Cobranca continuou depois da falencia.");
        });
        Testar("Preservacao dos outros jogadores", () =>
        {
            var m = CriarMotor();
            AdicionarEmprestimo(m.JogadorAtual, 300);
            var outro = m.Estado.Jogadores[1];
            var e = AdicionarEmprestimo(outro, 500);
            Cobrar(m);
            Igual(1000, outro.Dinheiro, "Saldo de outro alterado.");
            Igual(500, e.ValorEmDivida, "Capital de outro alterado.");
            Igual(1, e.UltimoTurnoJuros, "Prazo de outro alterado.");
            Igual(0, outro.Estatisticas.JurosPagos,
                "Estatisticas de outro alteradas.");
        });
        Testar("Patrimonio apos pagamento dos juros", () =>
        {
            var m = CriarMotor();
            AdicionarEmprestimo(m.JogadorAtual, 300);
            Igual(700, m.Estado.CalcularPatrimonioJogador(0),
                "Patrimonio inicial incorreto.");
            Cobrar(m);
            Igual(670, m.Estado.CalcularPatrimonioJogador(0),
                "Patrimonio final incorreto.");
        });
        Testar("Integracao dos turnos apos recuperacao", () =>
        {
            var m = CriarMotor(indice: 1, saldo: 10);
            var bot = m.Estado.Jogadores[1];
            var e = AdicionarEmprestimo(bot);
            var p = AdicionarPropriedade(m, 29, 1, 400);
            m.LancarDados();
            Igual(180, bot.Dinheiro, "Saldo final incorreto.");
            Igual(300, e.ValorEmDivida, "Capital alterado.");
            Confirmar(p.Hipotecada, "Hipoteca nao realizada.");
            Confirmar(!bot.Falido, "Bot falido indevidamente.");
            Igual(1, bot.Estatisticas.Jogadas,
                "Bot nao executou o turno.");
            Igual(1, m.Estado.Jogadores[2].Estatisticas.Jogadas,
                "Segundo bot nao executou o turno.");
            Igual(0, m.Estado.JogadorAtual,
                "Controlo nao devolvido ao humano.");
            Igual(7, m.Estado.Turno, "Turno final incorreto.");
            Confirmar(!m.Estado.DividaPendente,
                "Divida pendente apos recuperacao.");
            Confirmar(!m.Estado.CompraPendente,
                "Compra pendente inesperada.");
            Confirmar(!m.Estado.JogoTerminado,
                "Jogo terminou indevidamente.");
        });
        Console.WriteLine();
        Console.WriteLine("===== RESULTADO FINAL =====");
        Console.WriteLine($"Testes executados: {executados}");
        Console.WriteLine($"Testes aprovados: {aprovados}");
        Console.WriteLine($"Testes falhados: {falhados}");
        Console.WriteLine($"Dados de teste: {PastaExecucao}");
        return executados == 20 && falhados == 0 ? 0 : 1;
    }
}