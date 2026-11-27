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
Jogador humano = new();
Jogador bot = new();
List<string> mensagens = new();
int prisao = 0;
int bancoInicial = 0;
int eventos = 0;
void Preparar(int dinheiro = 1500, int cartas = 2)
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
        Dinheiro = dinheiro,
        CartasSairPrisao = cartas,
        Preso = true,
        TurnosPreso = 2,
        Posicao = prisao
    };
    bot = new Jogador
    {
        Nome = "BotTeste",
        Tipo = TipoJogador.BotConservador,
        Dinheiro = 1500,
        CartasSairPrisao = 2,
        Preso = true,
        TurnosPreso = 1,
        Posicao = prisao
    };
    estado.Jogadores.Add(humano);
    estado.Jogadores.Add(bot);
    motor.AplicarEstado(estado);
    bancoInicial = estado.Banco;
    mensagens = new List<string>();
    eventos = 0;
    motor.MensagemGerada += m => mensagens.Add(m);
    motor.EstadoAlterado += () => eventos++;
}
Preparar();
int turnoInicial = estado.Turno;
Testar("01 - Utilizacao da carta autorizada",
    motor.UsarCartaSairPrisao());
Testar("02 - Jogador libertado", !humano.Preso);
Testar("03 - Consumo de uma carta", humano.CartasSairPrisao == 1);
Testar("04 - Tentativas repostas", humano.TurnosPreso == 0);
Testar("05 - Dinheiro preservado", humano.Dinheiro == 1500);
Testar("06 - Banco preservado", estado.Banco == bancoInicial);
Testar("07 - Posicao preservada", humano.Posicao == prisao);
Testar("08 - Jogador atual preservado", estado.JogadorAtual == 0);
Testar("09 - Turno preservado", estado.Turno == turnoInicial);
Testar("10 - Historico atualizado",
    estado.Historico.Any(m => m.Contains("utilizou uma carta")));
Testar("11 - Evento de mensagem",
    mensagens.Any(m => m.Contains("utilizou uma carta")));
Testar("12 - Evento de estado", eventos > 0);
Testar("13 - Segunda utilizacao bloqueada",
    !motor.UsarCartaSairPrisao() &&
    humano.CartasSairPrisao == 1);
Preparar(cartas: 0);
Testar("14 - Bloqueio sem cartas",
    !motor.UsarCartaSairPrisao() &&
    humano.Preso &&
    humano.CartasSairPrisao == 0);
Preparar();
Testar("15 - Pagamento autorizado",
    motor.PagarMultaPrisao());
Testar("16 - Libertacao mediante pagamento", !humano.Preso);
Testar("17 - Desconto de 50 euros", humano.Dinheiro == 1450);
Testar("18 - Banco recebe 50 euros", estado.Banco == bancoInicial + 50);
Testar("19 - Cartas preservadas", humano.CartasSairPrisao == 2);
Testar("20 - Tentativas repostas", humano.TurnosPreso == 0);
Testar("21 - Posicao preservada", humano.Posicao == prisao);
Testar("22 - Jogador atual preservado", estado.JogadorAtual == 0);
Testar("23 - Historico do pagamento",
    estado.Historico.Any(m => m.Contains("pagou 50 euros")));
Testar("24 - Evento do pagamento",
    mensagens.Any(m => m.Contains("pagou 50 euros")));
Testar("25 - Evento de estado", eventos > 0);
Testar("26 - Segundo pagamento bloqueado",
    !motor.PagarMultaPrisao() &&
    humano.Dinheiro == 1450);
Preparar(dinheiro: 49);
Testar("27 - Saldo insuficiente",
    !motor.PagarMultaPrisao() &&
    humano.Preso &&
    humano.Dinheiro == 49 &&
    estado.Banco == bancoInicial);
Preparar(dinheiro: 50);
Testar("28 - Pagamento com saldo exato",
    motor.PagarMultaPrisao() &&
    humano.Dinheiro == 0 &&
    !humano.Preso);
Preparar(dinheiro: 0);
Testar("29 - Carta utilizavel sem dinheiro",
    motor.UsarCartaSairPrisao() &&
    humano.Dinheiro == 0 &&
    !humano.Preso);
Preparar();
humano.Falido = true;
Testar("30 - Jogador falido bloqueado",
    !motor.UsarCartaSairPrisao() &&
    !motor.PagarMultaPrisao());
Preparar();
estado.JogoTerminado = true;
Testar("31 - Partida terminada bloqueada",
    !motor.UsarCartaSairPrisao() &&
    !motor.PagarMultaPrisao());
Preparar();
estado.CompraPendente = true;
Testar("32 - Compra pendente bloqueia libertacao",
    !motor.UsarCartaSairPrisao() &&
    !motor.PagarMultaPrisao());
Preparar();
estado.DividaPendente = true;
Testar("33 - Divida pendente bloqueia libertacao",
    !motor.UsarCartaSairPrisao() &&
    !motor.PagarMultaPrisao());
Preparar();
estado.JogadorAtual = 1;
Testar("34 - Acoes humanas bloqueadas no turno do bot",
    !motor.UsarCartaSairPrisao() &&
    !motor.PagarMultaPrisao());
Testar("35 - Dados do bot preservados",
    bot.Preso &&
    bot.Dinheiro == 1500 &&
    bot.CartasSairPrisao == 2);
Preparar();
humano.Preso = false;
Testar("36 - Jogador livre nao pode pagar multa",
    !motor.PagarMultaPrisao() &&
    humano.Dinheiro == 1500);
Testar("37 - Jogador livre nao pode consumir carta",
    !motor.UsarCartaSairPrisao() &&
    humano.CartasSairPrisao == 2);
motor = new JogoEngine();
Testar("38 - Operacoes bloqueadas sem partida",
    !motor.UsarCartaSairPrisao() &&
    !motor.PagarMultaPrisao());
Console.WriteLine();
Console.WriteLine($"Testes aprovados: {aprovados}");
Console.WriteLine($"Testes falhados: {falhados}");
Console.WriteLine($"Total de testes: {aprovados + falhados}");
return falhados == 0 ? 0 : 1;