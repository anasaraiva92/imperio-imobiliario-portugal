using System.Reflection;
using MonopolioPortugalFinal.Core;
using MonopolioPortugalFinal.Services;
int aprovados = 0;
int falhados = 0;
void Testar(string nome, bool resultado)
{
    if (resultado)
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
JogoEngine motor = new();
EstadoJogo estado = new();
Jogador bot = new();
Jogador humano = new();
List<string> mensagens = new();
int prisao = 0;
int bancoInicial = 0;
int turnoInicial = 0;
var decisao = typeof(JogoEngine).GetMethod(
    "TentarLibertacaoBot",
    BindingFlags.Instance | BindingFlags.NonPublic
) ?? throw new Exception("Metodo de decisao inexistente.");
var processamento = typeof(JogoEngine).GetMethod(
    "ProcessarTurnoPrisao",
    BindingFlags.Instance | BindingFlags.NonPublic
) ?? throw new Exception("Metodo de processamento inexistente.");
void Preparar(
    TipoJogador tipo = TipoJogador.BotConservador,
    int dinheiro = 1500,
    int cartas = 0,
    int tentativas = 0)
{
    motor = new JogoEngine();
    estado = new EstadoJogo();
    estado.Tabuleiro = DataService.CarregarTabuleiro();
    prisao = estado.Tabuleiro.FindIndex(
        c => c.Tipo == TipoCasa.Prisao);
    if (prisao < 0)
        throw new Exception("Prisao inexistente.");
    humano = new Jogador
    {
        Nome = "HumanoTeste",
        Tipo = TipoJogador.Humano,
        Dinheiro = 1500
    };
    bot = new Jogador
    {
        Nome = "BotTeste",
        Tipo = tipo,
        Dinheiro = dinheiro,
        CartasSairPrisao = cartas,
        Preso = true,
        TurnosPreso = tentativas,
        Posicao = prisao
    };
    estado.Jogadores.Add(humano);
    estado.Jogadores.Add(bot);
    estado.JogadorAtual = 1;
    motor.AplicarEstado(estado);
    bancoInicial = estado.Banco;
    turnoInicial = estado.Turno;
    mensagens = new List<string>();
    motor.MensagemGerada += m => mensagens.Add(m);
}
bool Decidir()
{
    return (bool)decisao.Invoke(
        motor, new object[] { bot })!;
}
bool Processar(int dado1, int dado2)
{
    return (bool)processamento.Invoke(
        motor, new object[] { bot, dado1, dado2 })!;
}
Preparar(cartas: 2, tentativas: 1);
Testar("01 - Conservador utiliza carta", Decidir());
Testar("02 - Conservador libertado", !bot.Preso);
Testar("03 - Apenas uma carta consumida", bot.CartasSairPrisao == 1);
Testar("04 - Dinheiro preservado", bot.Dinheiro == 1500);
Testar("05 - Banco preservado", estado.Banco == bancoInicial);
Testar("06 - Tentativas repostas", bot.TurnosPreso == 0);
Testar("07 - Posicao preservada", bot.Posicao == prisao);
Testar("08 - Turno preservado", estado.Turno == turnoInicial);
Testar("09 - Jogador atual preservado", estado.JogadorAtual == 1);
Testar("10 - Historico da carta",
    estado.Historico.Any(m => m.Contains("utilizou uma carta")));
Testar("11 - Mensagem da carta",
    mensagens.Any(m => m.Contains("utilizou uma carta")));
Testar("12 - Segunda utilizacao bloqueada",
    !Decidir() && bot.CartasSairPrisao == 1);
Preparar(TipoJogador.BotAgressivo, cartas: 1);
Testar("13 - Agressivo prefere carta", Decidir());
Testar("14 - Carta consumida", bot.CartasSairPrisao == 0);
Testar("15 - Agressivo conserva dinheiro", bot.Dinheiro == 1500);
Testar("16 - Banco sem pagamento", estado.Banco == bancoInicial);
Preparar(TipoJogador.BotAgressivo, dinheiro: 500, tentativas: 2);
Testar("17 - Agressivo paga com 500 euros", Decidir());
Testar("18 - Agressivo libertado", !bot.Preso);
Testar("19 - Desconto de 50 euros", bot.Dinheiro == 450);
Testar("20 - Banco recebe multa", estado.Banco == bancoInicial + 50);
Testar("21 - Tentativas repostas", bot.TurnosPreso == 0);
Testar("22 - Historico do pagamento",
    estado.Historico.Any(m => m.Contains("pagou voluntariamente")));
Testar("23 - Mensagem do pagamento",
    mensagens.Any(m => m.Contains("pagou voluntariamente")));
Preparar(TipoJogador.BotAgressivo, dinheiro: 499);
Testar("24 - Agressivo nao paga com 499 euros",
    !Decidir() && bot.Preso && bot.Dinheiro == 499);
Preparar(dinheiro: 5000);
Testar("25 - Conservador nao paga voluntariamente",
    !Decidir() && bot.Preso && bot.Dinheiro == 5000);
Preparar(dinheiro: 0, cartas: 1);
Testar("26 - Carta utilizavel sem dinheiro",
    Decidir() && !bot.Preso && bot.Dinheiro == 0);
Preparar(TipoJogador.Humano, cartas: 2);
Testar("27 - Decisao automatica humana bloqueada",
    !Decidir() && bot.Preso && bot.CartasSairPrisao == 2);
Preparar(cartas: 2);
bot.Falido = true;
Testar("28 - Bot falido bloqueado",
    !Decidir() && bot.CartasSairPrisao == 2);
Preparar(cartas: 2);
estado.JogoTerminado = true;
Testar("29 - Partida terminada bloqueada",
    !Decidir() && bot.CartasSairPrisao == 2);
Preparar(cartas: 2);
estado.CompraPendente = true;
Testar("30 - Compra pendente bloqueada",
    !Decidir() && bot.CartasSairPrisao == 2);
Preparar(cartas: 2);
estado.DividaPendente = true;
Testar("31 - Divida pendente bloqueada",
    !Decidir() && bot.CartasSairPrisao == 2);
Preparar(cartas: 2);
bot.Preso = false;
Testar("32 - Bot livre nao consome carta",
    !Decidir() && bot.CartasSairPrisao == 2);
Preparar();
Testar("33 - Conservador falha primeira tentativa",
    !Processar(1, 2) && bot.Preso && bot.TurnosPreso == 1);
Testar("34 - Conservador falha segunda tentativa",
    !Processar(2, 3) && bot.Preso && bot.TurnosPreso == 2);
Testar("35 - Terceira tentativa aplica multa obrigatoria",
    Processar(3, 4) && !bot.Preso && bot.Dinheiro == 1450);
Testar("36 - Banco recebe multa obrigatoria",
    estado.Banco == bancoInicial + 50);
Preparar();
Testar("37 - Dados iguais libertam conservador",
    Processar(3, 3) && !bot.Preso && bot.Dinheiro == 1500);
Preparar(TipoJogador.BotAgressivo, dinheiro: 499);
Testar("38 - Agressivo sem saldo minimo tenta dados",
    !Processar(1, 2) && bot.Preso && bot.TurnosPreso == 1);
Preparar(TipoJogador.BotAgressivo, dinheiro: 500);
Testar("39 - Pagamento integrado no processamento",
    Processar(1, 2) && !bot.Preso && bot.Dinheiro == 450);
Preparar(cartas: 1);
Testar("40 - Carta integrada no processamento",
    Processar(1, 2) && !bot.Preso && bot.CartasSairPrisao == 0);
Testar("41 - Jogador humano preservado",
    humano.Dinheiro == 1500 &&
    humano.CartasSairPrisao == 0 &&
    !humano.Preso);
Console.WriteLine();
Console.WriteLine($"Testes aprovados: {aprovados}");
Console.WriteLine($"Testes falhados: {falhados}");
Console.WriteLine($"Total de testes: {aprovados + falhados}");
return falhados == 0 ? 0 : 1;