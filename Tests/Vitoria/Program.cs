using MonopolioPortugalFinal.Core;
int aprovados = 0;
int falhados = 0;
void Testar(string nome, Func<bool> teste)
{
    try
    {
        if (teste())
        {
            aprovados++;
            Console.WriteLine("PASS: " + nome);
        }
        else
        {
            falhados++;
            Console.WriteLine("FAIL: " + nome);
        }
    }
    catch (Exception ex)
    {
        falhados++;
        Console.WriteLine("FAIL: " + nome);
        Console.WriteLine(ex.Message);
    }
}
EstadoJogo Criar(ModoJogo modo)
{
    return new EstadoJogo
    {
        Configuracao = new ConfiguracaoJogo
        {
            Modo = modo,
            TurnosMaximos = 30
        },
        Jogadores = new List<Jogador>
        {
            new Jogador
            {
                Nome = "Jogador A",
                Dinheiro = 1500
            },
            new Jogador
            {
                Nome = "Jogador B",
                Dinheiro = 1500,
                Tipo = TipoJogador.BotConservador
            },
            new Jogador
            {
                Nome = "Jogador C",
                Dinheiro = 1500,
                Tipo = TipoJogador.BotAgressivo
            }
        }
    };
}
Testar("01 - Classico nao termina no inicio", () =>
{
    var e = Criar(ModoJogo.Classico);
    return !MotorRegras.VerificarFimPorModo(e, out _)
        && !e.JogoTerminado;
});
Testar("02 - Classico sem limite de rondas", () =>
{
    var e = Criar(ModoJogo.Classico);
    e.Turno = 500;
    return !MotorRegras.VerificarFimPorModo(e, out _);
});
Testar("03 - Classico com ultimo jogador ativo", () =>
{
    var e = Criar(ModoJogo.Classico);
    e.Jogadores[0].Falido = true;
    e.Jogadores[1].Falido = true;
    return MotorRegras.VerificarFimPorModo(e, out _)
        && e.JogoTerminado
        && e.Vencedor == "Jogador C";
});
Testar("04 - Rapido antes do limite", () =>
{
    var e = Criar(ModoJogo.Rapido);
    e.Turno = 29;
    return !MotorRegras.VerificarFimPorModo(e, out _);
});
Testar("05 - Rapido permite completar ronda 30", () =>
{
    var e = Criar(ModoJogo.Rapido);
    e.Turno = 30;
    return !MotorRegras.VerificarFimPorModo(e, out _);
});
Testar("06 - Rapido termina depois da ronda 30", () =>
{
    var e = Criar(ModoJogo.Rapido);
    e.Turno = 31;
    e.Jogadores[1].Dinheiro = 3000;
    return MotorRegras.VerificarFimPorModo(e, out _)
        && e.Vencedor == "Jogador B";
});
Testar("07 - Rapido com ultimo jogador ativo", () =>
{
    var e = Criar(ModoJogo.Rapido);
    e.Jogadores[1].Falido = true;
    e.Jogadores[2].Falido = true;
    return MotorRegras.VerificarFimPorModo(e, out _)
        && e.Vencedor == "Jogador A";
});
Testar("08 - Patrimonio nao termina no inicio", () =>
{
    var e = Criar(ModoJogo.Patrimonio);
    return !MotorRegras.VerificarFimPorModo(e, out _);
});
Testar("09 - Patrimonio de 9999 euros nao vence", () =>
{
    var e = Criar(ModoJogo.Patrimonio);
    e.Jogadores[0].Dinheiro = 9999;
    return !MotorRegras.VerificarFimPorModo(e, out _);
});
Testar("10 - Patrimonio de 10000 euros vence", () =>
{
    var e = Criar(ModoJogo.Patrimonio);
    e.Jogadores[0].Dinheiro = 10000;
    return MotorRegras.VerificarFimPorModo(e, out _)
        && e.Vencedor == "Jogador A";
});
Testar("11 - Patrimonio com ultimo jogador ativo", () =>
{
    var e = Criar(ModoJogo.Patrimonio);
    e.Jogadores[0].Falido = true;
    e.Jogadores[2].Falido = true;
    return MotorRegras.VerificarFimPorModo(e, out _)
        && e.Vencedor == "Jogador B";
});
Testar("12 - Emprestimo nao aumenta patrimonio", () =>
{
    var e = Criar(ModoJogo.Classico);
    e.Jogadores[0].Dinheiro = 2000;
    e.Jogadores[0].Emprestimos.Add(new Emprestimo
    {
        ValorInicial = 500,
        ValorEmDivida = 500
    });
    return MotorRegras.CalcularPatrimonio(e, 0) == 1500;
});
Testar("13 - Emprestimo nao permite vitoria artificial", () =>
{
    var e = Criar(ModoJogo.Patrimonio);
    e.Jogadores[0].Dinheiro = 10500;
    e.Jogadores[0].Emprestimos.Add(new Emprestimo
    {
        ValorInicial = 1000,
        ValorEmDivida = 1000
    });
    return !MotorRegras.VerificarFimPorModo(e, out _);
});
Testar("14 - Hipoteca descontada do patrimonio", () =>
{
    var e = Criar(ModoJogo.Classico);
    e.Tabuleiro.Add(new Casa
    {
        Preco = 200,
        Dono = 0,
        Hipotecada = true
    });
    return MotorRegras.CalcularPatrimonio(e, 0) == 1600;
});
Testar("15 - Valor das casas conforme o grupo", () =>
{
    var e = Criar(ModoJogo.Classico);
    e.Tabuleiro.Add(new Casa
    {
        Preco = 200,
        Dono = 0,
        Grupo = GrupoCor.Verde,
        Casas = 2
    });
    return MotorRegras.CalcularPatrimonio(e, 0) == 2100;
});
Testar("16 - Hotel sem dupla contabilizacao", () =>
{
    var e = Criar(ModoJogo.Classico);
    e.Tabuleiro.Add(new Casa
    {
        Preco = 200,
        Dono = 0,
        Grupo = GrupoCor.Verde,
        Casas = 4,
        Hotel = true
    });
    return MotorRegras.CalcularPatrimonio(e, 0) == 2700;
});
Testar("17 - Falido com patrimonio zero", () =>
{
    var e = Criar(ModoJogo.Classico);
    e.Jogadores[0].Falido = true;
    e.Jogadores[0].Dinheiro = 5000;
    return MotorRegras.CalcularPatrimonio(e, 0) == 0;
});
Testar("18 - Falido excluido da classificacao", () =>
{
    var e = Criar(ModoJogo.Rapido);
    e.Turno = 31;
    e.Jogadores[0].Falido = true;
    e.Jogadores[0].Dinheiro = 50000;
    e.Jogadores[1].Dinheiro = 3000;
    return MotorRegras.VerificarFimPorModo(e, out _)
        && e.Vencedor == "Jogador B";
});
Testar("19 - Compra pendente impede vitoria por patrimonio", () =>
{
    var e = Criar(ModoJogo.Patrimonio);
    e.Jogadores[0].Dinheiro = 10000;
    e.CompraPendente = true;
    return !MotorRegras.VerificarFimPorModo(e, out _);
});
Testar("20 - Divida pendente impede fim do modo rapido", () =>
{
    var e = Criar(ModoJogo.Rapido);
    e.Turno = 31;
    e.DividaPendente = true;
    return !MotorRegras.VerificarFimPorModo(e, out _);
});
Testar("21 - Todos falidos sem vencedor", () =>
{
    var e = Criar(ModoJogo.Classico);
    foreach (var j in e.Jogadores)
        j.Falido = true;
    return MotorRegras.VerificarFimPorModo(e, out _)
        && e.Vencedor == "Sem vencedor";
});
Testar("22 - Calculo centralizado do patrimonio", () =>
{
    var e = Criar(ModoJogo.Classico);
    e.Jogadores[0].Dinheiro = 2500;
    int a = MotorRegras.CalcularPatrimonio(e, 0);
    int b = e.CalcularPatrimonioJogador(0);
    int c = e.Jogadores[0].CalcularPatrimonio(e.Tabuleiro, 0);
    return a == b && b == c && c == 2500;
});
Testar("23 - Jogo terminado preserva vencedor", () =>
{
    var e = Criar(ModoJogo.Classico);
    e.JogoTerminado = true;
    e.Vencedor = "Jogador A";
    return MotorRegras.VerificarFimPorModo(e, out _)
        && e.Vencedor == "Jogador A";
});
Testar("24 - Empate mantem primeiro jogador elegivel", () =>
{
    var e = Criar(ModoJogo.Rapido);
    e.Turno = 31;
    return MotorRegras.VerificarFimPorModo(e, out _)
        && e.Vencedor == "Jogador A";
});
Testar("25 - Partida vazia nao termina", () =>
{
    var e = new EstadoJogo();
    return !MotorRegras.VerificarFimPorModo(e, out _);
});
Console.WriteLine();
Console.WriteLine("===== RESULTADO DOS TESTES =====");
Console.WriteLine($"Total: {aprovados + falhados}");
Console.WriteLine($"Aprovados: {aprovados}");
Console.WriteLine($"Falhados: {falhados}");
return falhados == 0 ? 0 : 1;