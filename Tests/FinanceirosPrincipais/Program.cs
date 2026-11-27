using System.Reflection;
using MonopolioPortugalFinal.Core;
internal static class Program
{
    private static int aprovados;
    private static int falhados;
    private static int executados;
    private static string raizExecucao = "";
    [STAThread]
    private static int Main()
    {
        string raiz = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
        string bin = Path.Combine(
            raiz, "bin", "Debug", "net8.0-windows");
        if (!string.Equals(
            Path.GetFullPath(AppContext.BaseDirectory)
                .TrimEnd(Path.DirectorySeparatorChar),
            Path.GetFullPath(bin),
            StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("ERRO: ambiente de testes incorreto.");
            return 2;
        }
        raizExecucao = Path.Combine(
            raiz, "Execucoes", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(raizExecucao);
        Testar("Pedido de emprestimo e movimento bancario", () =>
        {
            var e = Criar();
            e.PedirEmprestimo(500);
            Igual(2000, e.JogadorAtual.Dinheiro, "Saldo");
            Igual(49500, e.Estado.Banco, "Banco");
            Igual(1, e.JogadorAtual.Emprestimos.Count, "Quantidade");
            Igual(500, e.JogadorAtual.Emprestimos[0].ValorEmDivida, "Capital");
        });
        Testar("Recusa de emprestimo zero", () =>
        {
            var e = Criar();
            e.PedirEmprestimo(0);
            SemEmprestimo(e, 1500, 50000);
        });
        Testar("Recusa de emprestimo negativo", () =>
        {
            var e = Criar();
            e.PedirEmprestimo(-100);
            SemEmprestimo(e, 1500, 50000);
        });
        Testar("Emprestimos desativados", () =>
        {
            var e = Criar();
            e.Estado.Configuracao.PermitirEmprestimos = false;
            e.PedirEmprestimo(500);
            SemEmprestimo(e, 1500, 50000);
        });
        Testar("Banco limitado sem fundos", () =>
        {
            var e = Criar();
            e.Estado.Configuracao.BancoLimitado = true;
            e.Estado.Banco = 100;
            e.PedirEmprestimo(500);
            SemEmprestimo(e, 1500, 100);
        });
        Testar("Banco limitado com fundos exatos", () =>
        {
            var e = Criar();
            e.Estado.Configuracao.BancoLimitado = true;
            e.Estado.Banco = 500;
            e.PedirEmprestimo(500);
            Igual(2000, e.JogadorAtual.Dinheiro, "Saldo");
            Igual(0, e.Estado.Banco, "Banco");
            Igual(1, e.JogadorAtual.Emprestimos.Count, "Quantidade");
        });
        Testar("Banco ilimitado com saldo negativo", () =>
        {
            var e = Criar();
            e.Estado.Banco = 100;
            e.PedirEmprestimo(500);
            Igual(-400, e.Estado.Banco, "Banco");
            Igual(2000, e.JogadorAtual.Dinheiro, "Saldo");
        });
        Testar("Amortizacao parcial", () =>
        {
            var e = Criar();
            e.PedirEmprestimo(500);
            Verdade(e.AmortizarEmprestimo(0, 200), "Amortizacao recusada");
            Igual(1800, e.JogadorAtual.Dinheiro, "Saldo");
            Igual(49700, e.Estado.Banco, "Banco");
            Igual(300, e.JogadorAtual.Emprestimos[0].ValorEmDivida, "Capital");
            Igual(500, e.JogadorAtual.Emprestimos[0].ValorInicial, "Capital inicial");
        });
        Testar("Amortizacao integral remove emprestimo", () =>
        {
            var e = Criar();
            e.PedirEmprestimo(500);
            Verdade(e.AmortizarEmprestimo(0, 500), "Pagamento recusado");
            SemEmprestimo(e, 1500, 50000);
        });
        Testar("Liquidacao integral", () =>
        {
            var e = Criar();
            e.PedirEmprestimo(500);
            Verdade(e.LiquidarEmprestimo(0), "Liquidacao recusada");
            SemEmprestimo(e, 1500, 50000);
        });
        Testar("Indice de emprestimo invalido", () =>
        {
            var e = Criar();
            e.PedirEmprestimo(500);
            Verdade(!e.AmortizarEmprestimo(-1, 100), "Indice negativo aceite");
            Verdade(!e.LiquidarEmprestimo(1), "Indice inexistente aceite");
            Igual(2000, e.JogadorAtual.Dinheiro, "Saldo");
            Igual(49500, e.Estado.Banco, "Banco");
            Igual(500, e.JogadorAtual.Emprestimos[0].ValorEmDivida, "Capital");
        });
        Testar("Amortizacao com valores invalidos", () =>
        {
            var e = Criar();
            e.PedirEmprestimo(500);
            Verdade(!e.AmortizarEmprestimo(0, 0), "Zero aceite");
            Verdade(!e.AmortizarEmprestimo(0, -100), "Negativo aceite");
            Verdade(!e.AmortizarEmprestimo(0, 501), "Excesso aceite");
            Igual(500, e.JogadorAtual.Emprestimos[0].ValorEmDivida, "Capital");
            Igual(2000, e.JogadorAtual.Dinheiro, "Saldo");
            Igual(49500, e.Estado.Banco, "Banco");
        });
        Testar("Reembolso sem saldo suficiente", () =>
        {
            var e = Criar();
            e.PedirEmprestimo(500);
            e.JogadorAtual.Dinheiro = 50;
            Verdade(!e.AmortizarEmprestimo(0, 100), "Amortizacao aceite");
            Verdade(!e.LiquidarEmprestimo(0), "Liquidacao aceite");
            Igual(50, e.JogadorAtual.Dinheiro, "Saldo");
            Igual(500, e.JogadorAtual.Emprestimos[0].ValorEmDivida, "Capital");
            Igual(49500, e.Estado.Banco, "Banco");
        });
        Testar("Reembolso com novos emprestimos desativados", () =>
        {
            var e = Criar();
            e.PedirEmprestimo(500);
            e.Estado.Configuracao.PermitirEmprestimos = false;
            Verdade(e.LiquidarEmprestimo(0), "Reembolso recusado");
            SemEmprestimo(e, 1500, 50000);
        });
        Testar("Liquidacao preserva outros emprestimos", () =>
        {
            var e = Criar();
            e.PedirEmprestimo(500);
            e.PedirEmprestimo(300);
            Verdade(e.LiquidarEmprestimo(0), "Liquidacao recusada");
            Igual(1, e.JogadorAtual.Emprestimos.Count, "Quantidade");
            Igual(300, e.JogadorAtual.Emprestimos[0].ValorEmDivida, "Capital");
            Igual(1800, e.JogadorAtual.Dinheiro, "Saldo");
            Igual(49700, e.Estado.Banco, "Banco");
        });
        Testar("Juros antes do vencimento", () =>
        {
            var e = Criar();
            e.PedirEmprestimo(500);
            e.Estado.Turno = 5;
            Juros(e);
            Igual(2000, e.JogadorAtual.Dinheiro, "Saldo");
            Igual(49500, e.Estado.Banco, "Banco");
        });
        Testar("Juros no quinto turno decorrido", () =>
        {
            var e = Criar();
            e.PedirEmprestimo(500);
            e.Estado.Turno = 6;
            Juros(e);
            Igual(1950, e.JogadorAtual.Dinheiro, "Saldo");
            Igual(49550, e.Estado.Banco, "Banco");
            Igual(500, e.JogadorAtual.Emprestimos[0].ValorEmDivida, "Capital");
            Igual(50, e.JogadorAtual.Estatisticas.JurosPagos, "Estatisticas");
        });
        Testar("Juros sobre capital amortizado", () =>
        {
            var e = Criar();
            e.PedirEmprestimo(500);
            Verdade(e.AmortizarEmprestimo(0, 200), "Amortizacao recusada");
            e.Estado.Turno = 6;
            Juros(e);
            Igual(1770, e.JogadorAtual.Dinheiro, "Saldo");
            Igual(49730, e.Estado.Banco, "Banco");
            Igual(300, e.JogadorAtual.Emprestimos[0].ValorEmDivida, "Capital");
        });
        Testar("Juros nao repetidos no mesmo turno", () =>
        {
            var e = Criar();
            e.PedirEmprestimo(500);
            e.Estado.Turno = 6;
            Juros(e);
            Juros(e);
            Igual(1950, e.JogadorAtual.Dinheiro, "Saldo");
            Igual(49550, e.Estado.Banco, "Banco");
        });
        Testar("Premio parcial no banco limitado", () =>
        {
            var e = Criar();
            e.Estado.Configuracao.BancoLimitado = true;
            e.Estado.Banco = 80;
            int pago = (int)Interno(
                e, "PagarPremioBanco", e.JogadorAtual, 200)!;
            Igual(80, pago, "Premio");
            Igual(1580, e.JogadorAtual.Dinheiro, "Saldo");
            Igual(0, e.Estado.Banco, "Banco");
        });
        Testar("Premio com banco limitado negativo", () =>
        {
            var e = Criar();
            e.Estado.Configuracao.BancoLimitado = true;
            e.Estado.Banco = -80;
            int pago = (int)Interno(
                e, "PagarPremioBanco", e.JogadorAtual, 200)!;
            Igual(0, pago, "Premio");
            Igual(1500, e.JogadorAtual.Dinheiro, "Saldo");
            Igual(-80, e.Estado.Banco, "Banco");
        });
        Testar("Premio integral no banco ilimitado", () =>
        {
            var e = Criar();
            e.Estado.Banco = 80;
            int pago = (int)Interno(
                e, "PagarPremioBanco", e.JogadorAtual, 200)!;
            Igual(200, pago, "Premio");
            Igual(1700, e.JogadorAtual.Dinheiro, "Saldo");
            Igual(-120, e.Estado.Banco, "Banco");
        });
        Testar("Falencia com saldo positivo", () =>
        {
            var e = Criar();
            var j = e.JogadorAtual;
            j.Dinheiro = 500;
            Falencia(e, j);
            Verdade(j.Falido, "Jogador nao marcado como falido");
            Igual(0, j.Dinheiro, "Saldo");
            Igual(50500, e.Estado.Banco, "Banco");
        });
        Testar("Falencia com saldo negativo", () =>
        {
            var e = Criar();
            var j = e.JogadorAtual;
            j.Dinheiro = -80;
            Falencia(e, j);
            Verdade(j.Falido, "Jogador nao marcado como falido");
            Igual(0, j.Dinheiro, "Saldo");
            Igual(49920, e.Estado.Banco, "Banco");
        });
        Testar("Falencia com banco limitado insuficiente", () =>
        {
            var e = Criar();
            var j = e.JogadorAtual;
            e.Estado.Configuracao.BancoLimitado = true;
            e.Estado.Banco = 50;
            j.Dinheiro = -80;
            Falencia(e, j);
            Igual(-30, e.Estado.Banco, "Banco");
            Igual(0, j.Dinheiro, "Saldo");
            Verdade(
                !(bool)Interno(e, "BancoPodePagar", 1)!,
                "Banco negativo autorizou financiamento");
        });
        Testar("Falencia preserva dinheiro dos outros jogadores", () =>
        {
            var e = Criar();
            var j = e.JogadorAtual;
            var outro = e.Estado.Jogadores[1];
            outro.Dinheiro = 1600;
            j.Dinheiro = -80;
            Falencia(e, j);
            Igual(1600, outro.Dinheiro, "Saldo do outro jogador");
            Igual(49920, e.Estado.Banco, "Banco");
        });
        Testar("Falencia limpa emprestimos e nao duplica perdas", () =>
        {
            var e = Criar();
            var j = e.JogadorAtual;
            e.PedirEmprestimo(500);
            j.Dinheiro = -80;
            Falencia(e, j);
            Falencia(e, j);
            Igual(0, j.Emprestimos.Count, "Emprestimos");
            Igual(49420, e.Estado.Banco, "Banco");
            Igual(0, j.Dinheiro, "Saldo");
        });
        Testar("Protecao do limite numerico no reembolso", () =>
        {
            var e = Criar();
            e.PedirEmprestimo(500);
            e.Estado.Banco = int.MaxValue;
            Verdade(!e.AmortizarEmprestimo(0, 100), "Pagamento aceite");
            Igual(int.MaxValue, e.Estado.Banco, "Banco");
            Igual(2000, e.JogadorAtual.Dinheiro, "Saldo");
            Igual(500, e.JogadorAtual.Emprestimos[0].ValorEmDivida, "Capital");
        });
        Testar("Emprestimo nao pode provocar overflow do saldo", () =>
        {
            var e = Criar();
            e.JogadorAtual.Dinheiro = int.MaxValue - 10;
            e.PedirEmprestimo(100);
            SemEmprestimo(e, int.MaxValue - 10, 50000);
        });
        Testar("Juros elevados sem overflow na multiplicacao", () =>
        {
            var e = Criar();
            e.Estado.Banco = 1000000000;
            e.PedirEmprestimo(300000000);
            Igual(1, e.JogadorAtual.Emprestimos.Count, "Emprestimo");
            e.Estado.Turno = 6;
            Juros(e);
            Igual(270001500, e.JogadorAtual.Dinheiro, "Saldo");
            Igual(730000000, e.Estado.Banco, "Banco");
            Igual(30000000, e.JogadorAtual.Estatisticas.JurosPagos, "Juros");
            Igual(300000000, e.JogadorAtual.Emprestimos[0].ValorEmDivida, "Capital");
        });
        Console.WriteLine();
        Console.WriteLine($"Testes executados: {executados}");
        Console.WriteLine($"Testes aprovados: {aprovados}");
        Console.WriteLine($"Testes falhados: {falhados}");
        Console.WriteLine($"Dados de teste: {raizExecucao}");
        return falhados == 0 && executados == 30 ? 0 : 1;
    }
    private static JogoEngine Criar()
    {
        var e = new JogoEngine();
        e.Estado.Jogadores.Add(new Jogador
        {
            Nome = "Jogador Teste",
            Tipo = TipoJogador.Humano,
            Dinheiro = 1500
        });
        e.Estado.Jogadores.Add(new Jogador
        {
            Nome = "Adversario Teste",
            Tipo = TipoJogador.Humano,
            Dinheiro = 1500
        });
        e.Estado.Tabuleiro.Add(new Casa
        {
            Nome = "Partida",
            Tipo = TipoCasa.Inicio
        });
        e.Estado.JogadorAtual = 0;
        e.Estado.Turno = 1;
        e.Estado.Banco = 50000;
        e.Estado.Configuracao.PermitirEmprestimos = true;
        e.Estado.Configuracao.PermitirHipotecas = true;
        e.Estado.Configuracao.BancoLimitado = false;
        return e;
    }
    private static void Juros(JogoEngine e)
    {
        Interno(e, "AplicarJuros", e.JogadorAtual);
    }
    private static void Falencia(JogoEngine e, Jogador j)
    {
        Interno(e, "LiquidarJogadorFalido", j);
    }
    private static object? Interno(
        JogoEngine e, string nome, params object[] argumentos)
    {
        var metodo = typeof(JogoEngine).GetMethod(
            nome, BindingFlags.Instance | BindingFlags.NonPublic);
        if (metodo == null)
            throw new InvalidOperationException(
                $"Metodo interno inexistente: {nome}");
        try
        {
            return metodo.Invoke(e, argumentos);
        }
        catch (TargetInvocationException ex)
        {
            throw new InvalidOperationException(
                ex.InnerException?.Message ?? ex.Message, ex);
        }
    }
    private static void SemEmprestimo(
        JogoEngine e, int saldo, int banco)
    {
        Igual(saldo, e.JogadorAtual.Dinheiro, "Saldo");
        Igual(banco, e.Estado.Banco, "Banco");
        Igual(0, e.JogadorAtual.Emprestimos.Count, "Emprestimos");
    }
    private static void Igual<T>(
        T esperado, T obtido, string campo)
    {
        if (!EqualityComparer<T>.Default.Equals(esperado, obtido))
            throw new InvalidOperationException(
                $"{campo}: esperado {esperado}; obtido {obtido}.");
    }
    private static void Verdade(bool condicao, string mensagem)
    {
        if (!condicao)
            throw new InvalidOperationException(mensagem);
    }
    private static void Testar(string nome, Action teste)
    {
        executados++;
        string anterior = Directory.GetCurrentDirectory();
        string pasta = Path.Combine(
            raizExecucao, $"Teste-{executados:D2}");
        Console.WriteLine($"INICIO: {executados:D2} - {nome}");
        try
        {
            Directory.CreateDirectory(pasta);
            Directory.SetCurrentDirectory(pasta);
            teste();
            aprovados++;
            Console.WriteLine($"PASS: {executados:D2} - {nome}");
        }
        catch (Exception ex)
        {
            falhados++;
            Console.WriteLine($"FAIL: {executados:D2} - {nome}");
            Console.WriteLine($"Motivo: {ex.Message}");
        }
        finally
        {
            Directory.SetCurrentDirectory(anterior);
        }
    }
}