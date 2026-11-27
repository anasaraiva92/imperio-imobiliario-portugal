using System.Reflection;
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
        Console.WriteLine(ex.GetBaseException().Message);
    }
}
JogoEngine Criar()
{
    var motor = new JogoEngine();
    var estado = new EstadoJogo
    {
        Configuracao = new ConfiguracaoJogo
        {
            Modo = ModoJogo.Classico
        },
        Jogadores = new List<Jogador>
        {
            new Jogador
            {
                Nome = "Humano Teste",
                Tipo = TipoJogador.Humano,
                Dinheiro = 1500
            },
            new Jogador
            {
                Nome = "Bot Teste",
                Tipo = TipoJogador.BotConservador,
                Dinheiro = 1500
            }
        }
    };
    for (int i = 0; i < 30; i++)
        estado.Tabuleiro.Add(new Casa());
    estado.Tabuleiro[9].Tipo = TipoCasa.Prisao;
    motor.AplicarEstado(estado);
    return motor;
}
object? Invocar(
    JogoEngine motor,
    string nome,
    params object[] argumentos)
{
    var metodo = typeof(JogoEngine).GetMethod(
        nome,
        BindingFlags.Instance |
        BindingFlags.NonPublic);
    if (metodo == null)
        throw new Exception("Metodo inexistente: " + nome);
    return metodo.Invoke(motor, argumentos);
}
void Prender(JogoEngine motor, Jogador jogador)
{
    Invocar(motor, "EnviarParaPrisao", jogador);
}
bool Tentar(
    JogoEngine motor,
    Jogador jogador,
    int dado1,
    int dado2)
{
    return (bool)Invocar(
        motor,
        "ProcessarTurnoPrisao",
        jogador,
        dado1,
        dado2)!;
}
Testar("01 - Envio para a casa da prisao", () =>
{
    var m = Criar();
    var j = m.Estado.Jogadores[0];
    j.Posicao = 25;
    Prender(m, j);
    return j.Preso && j.Posicao == 9;
});
Testar("02 - Contador inicial igual a zero", () =>
{
    var m = Criar();
    var j = m.Estado.Jogadores[0];
    j.TurnosPreso = 2;
    Prender(m, j);
    return j.TurnosPreso == 0;
});
Testar("03 - Envio sem premio de partida", () =>
{
    var m = Criar();
    var j = m.Estado.Jogadores[0];
    j.Posicao = 29;
    Prender(m, j);
    return j.Dinheiro == 1500;
});
Testar("04 - Primeira tentativa falhada", () =>
{
    var m = Criar();
    var j = m.Estado.Jogadores[0];
    Prender(m, j);
    return !Tentar(m, j, 2, 3)
        && j.Preso
        && j.TurnosPreso == 1
        && j.Posicao == 9
        && j.Dinheiro == 1500;
});
Testar("05 - Segunda tentativa falhada", () =>
{
    var m = Criar();
    var j = m.Estado.Jogadores[0];
    Prender(m, j);
    Tentar(m, j, 1, 2);
    return !Tentar(m, j, 3, 4)
        && j.Preso
        && j.TurnosPreso == 2
        && j.Posicao == 9;
});
Testar("06 - Libertacao por dados iguais", () =>
{
    var m = Criar();
    var j = m.Estado.Jogadores[0];
    Prender(m, j);
    return Tentar(m, j, 4, 4)
        && !j.Preso
        && j.TurnosPreso == 0
        && j.Dinheiro == 1500;
});
Testar("07 - Dados iguais na segunda tentativa", () =>
{
    var m = Criar();
    var j = m.Estado.Jogadores[0];
    Prender(m, j);
    Tentar(m, j, 1, 2);
    return Tentar(m, j, 5, 5)
        && !j.Preso
        && j.TurnosPreso == 0;
});
Testar("08 - Multa na terceira tentativa", () =>
{
    var m = Criar();
    var j = m.Estado.Jogadores[0];
    Prender(m, j);
    Tentar(m, j, 1, 2);
    Tentar(m, j, 2, 3);
    return Tentar(m, j, 3, 4)
        && !j.Preso
        && j.Dinheiro == 1450
        && j.TurnosPreso == 0;
});
Testar("09 - Banco recebe a multa", () =>
{
    var m = Criar();
    var j = m.Estado.Jogadores[0];
    var bancoInicial = m.Estado.Banco;
    Prender(m, j);
    Tentar(m, j, 1, 2);
    Tentar(m, j, 2, 3);
    Tentar(m, j, 3, 4);
    return m.Estado.Banco == bancoInicial + 50;
});
Testar("10 - Dados iguais na terceira tentativa sem multa", () =>
{
    var m = Criar();
    var j = m.Estado.Jogadores[0];
    Prender(m, j);
    Tentar(m, j, 1, 2);
    Tentar(m, j, 2, 3);
    return Tentar(m, j, 6, 6)
        && !j.Preso
        && j.Dinheiro == 1500;
});
Testar("11 - Jogador livre pode continuar", () =>
{
    var m = Criar();
    var j = m.Estado.Jogadores[0];
    j.Posicao = 15;
    return Tentar(m, j, 2, 3)
        && !j.Preso
        && j.Posicao == 15;
});
Testar("12 - Jogador falido nao pode ser preso", () =>
{
    var m = Criar();
    var j = m.Estado.Jogadores[0];
    j.Falido = true;
    Prender(m, j);
    return !j.Preso;
});
Testar("13 - Jogador falido nao pode tentar sair", () =>
{
    var m = Criar();
    var j = m.Estado.Jogadores[0];
    Prender(m, j);
    j.Falido = true;
    return !Tentar(m, j, 4, 4)
        && j.Dinheiro == 1500;
});
Testar("14 - Partida terminada bloqueia envio", () =>
{
    var m = Criar();
    var j = m.Estado.Jogadores[0];
    m.Estado.JogoTerminado = true;
    Prender(m, j);
    return !j.Preso;
});
Testar("15 - Partida terminada bloqueia tentativa", () =>
{
    var m = Criar();
    var j = m.Estado.Jogadores[0];
    Prender(m, j);
    m.Estado.JogoTerminado = true;
    return !Tentar(m, j, 3, 3);
});
Testar("16 - Bot permanece preso na tentativa falhada", () =>
{
    var m = Criar();
    var j = m.Estado.Jogadores[1];
    Prender(m, j);
    return !Tentar(m, j, 2, 3)
        && j.Preso
        && j.Posicao == 9;
});
Testar("17 - Bot sai com dados iguais", () =>
{
    var m = Criar();
    var j = m.Estado.Jogadores[1];
    Prender(m, j);
    return Tentar(m, j, 5, 5)
        && !j.Preso;
});
Testar("18 - Bot paga multa obrigatoria", () =>
{
    var m = Criar();
    var j = m.Estado.Jogadores[1];
    Prender(m, j);
    Tentar(m, j, 1, 2);
    Tentar(m, j, 2, 3);
    return Tentar(m, j, 3, 4)
        && !j.Preso
        && j.Dinheiro == 1450;
});
Testar("19 - Multa sem saldo suficiente cria divida", () =>
{
    var m = Criar();
    var j = m.Estado.Jogadores[0];
    j.Dinheiro = 20;
    Prender(m, j);
    Tentar(m, j, 1, 2);
    Tentar(m, j, 2, 3);
    return !Tentar(m, j, 3, 4)
        && m.Estado.DividaPendente
        && j.Dinheiro == -30;
});
Testar("20 - Bot sem saldo suficiente fica falido", () =>
{
    var m = Criar();
    var j = m.Estado.Jogadores[1];
    m.Estado.JogadorAtual = 1;
    j.Dinheiro = 20;
    Prender(m, j);
    Tentar(m, j, 1, 2);
    Tentar(m, j, 2, 3);
    return !Tentar(m, j, 3, 4)
        && j.Falido
        && !j.Preso
        && j.Dinheiro == 0;
});
Testar("21 - Historico regista envio para prisao", () =>
{
    var m = Criar();
    var j = m.Estado.Jogadores[0];
    int antes = m.Estado.Historico.Count;
    Prender(m, j);
    return m.Estado.Historico.Count > antes;
});
Testar("22 - Evento de mensagem gerado", () =>
{
    var m = Criar();
    var j = m.Estado.Jogadores[0];
    int mensagens = 0;
    m.MensagemGerada += _ => mensagens++;
    Prender(m, j);
    return mensagens > 0;
});
Testar("23 - Corrige posicao incorreta de jogador preso", () =>
{
    var m = Criar();
    var j = m.Estado.Jogadores[0];
    j.Preso = true;
    j.Posicao = 27;
    return !Tentar(m, j, 2, 3)
        && j.Posicao == 9;
});
Testar("24 - Nova prisao reinicia tentativas", () =>
{
    var m = Criar();
    var j = m.Estado.Jogadores[0];
    Prender(m, j);
    Tentar(m, j, 1, 2);
    Tentar(m, j, 2, 2);
    Prender(m, j);
    return j.Preso && j.TurnosPreso == 0;
});
Console.WriteLine();
Console.WriteLine("===== RESULTADO DOS TESTES =====");
Console.WriteLine($"Total: {aprovados + falhados}");
Console.WriteLine($"Aprovados: {aprovados}");
Console.WriteLine($"Falhados: {falhados}");
return falhados == 0 ? 0 : 1;