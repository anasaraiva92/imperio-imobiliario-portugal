using System.Reflection;
using System.Text.Json;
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
var sorte = DataService.CarregarCartasSorte();
var caixa = DataService.CarregarCartasCaixa();
Testar("01 - Cinco cartas de Sorte", sorte.Count == 5);
Testar("02 - Cinco cartas de Caixa", caixa.Count == 5);
Testar("03 - Oito cartas originais", sorte.Concat(caixa).Count(c => (int)c.Tipo < 4) == 8);
Testar("04 - Libertacao na Sorte", sorte.Count(c => c.Tipo == TipoCarta.SairPrisao) == 1);
Testar("05 - Libertacao na Caixa", caixa.Count(c => c.Tipo == TipoCarta.SairPrisao) == 1);
Testar("06 - Cartas gratuitas", sorte.Concat(caixa).Where(c => c.Tipo == TipoCarta.SairPrisao).All(c => c.Valor == 0));
Testar("07 - Identificador numerico", (int)TipoCarta.SairPrisao == 4);
var motor = new JogoEngine();
var estado = new EstadoJogo();
var humano = new Jogador
{
    Nome = "HumanoTeste",
    Tipo = TipoJogador.Humano,
    Dinheiro = 1500,
    Posicao = 5
};
var bot = new Jogador
{
    Nome = "BotTeste",
    Tipo = TipoJogador.BotConservador,
    Dinheiro = 1500,
    Posicao = 8
};
estado.Jogadores.Add(humano);
estado.Jogadores.Add(bot);
estado.Tabuleiro = DataService.CarregarTabuleiro();
motor.AplicarEstado(estado);
var mensagens = new List<string>();
motor.MensagemGerada += mensagem => mensagens.Add(mensagem);
var metodo = typeof(JogoEngine).GetMethod(
    "AplicarCarta",
    BindingFlags.Instance | BindingFlags.NonPublic
) ?? throw new Exception("Metodo AplicarCarta inexistente.");
var carta = new Carta
{
    Texto = "Carta de libertacao para teste.",
    Tipo = TipoCarta.SairPrisao,
    Valor = 0
};
var baralho = new List<Carta> { carta };
void Receber()
{
    metodo.Invoke(motor, new object[] { baralho, "Teste" });
}
int bancoInicial = estado.Banco;
Testar("08 - Humano inicia sem cartas", humano.CartasSairPrisao == 0);
Receber();
Testar("09 - Humano recebe uma carta", humano.CartasSairPrisao == 1);
Testar("10 - Estatistica incrementada", humano.Estatisticas.CartasRecebidas == 1);
Testar("11 - Dinheiro preservado", humano.Dinheiro == 1500);
Testar("12 - Posicao preservada", humano.Posicao == 5);
Testar("13 - Banco preservado", estado.Banco == bancoInicial);
Testar("14 - Estado livre preservado", !humano.Preso);
Testar("15 - Historico atualizado", estado.Historico.Any(m => m.Contains("Cartas dispon")));
Testar("16 - Evento de mensagem", mensagens.Any(m => m.Contains("Cartas dispon")));
Receber();
Testar("17 - Acumulacao de cartas", humano.CartasSairPrisao == 2);
Testar("18 - Estatistica acumulada", humano.Estatisticas.CartasRecebidas == 2);
estado.JogadorAtual = 1;
Receber();
Testar("19 - Bot recebe carta", bot.CartasSairPrisao == 1);
Testar("20 - Cartas do humano preservadas", humano.CartasSairPrisao == 2);
Testar("21 - Saldo do bot preservado", bot.Dinheiro == 1500);
Testar("22 - Posicao do bot preservada", bot.Posicao == 8);
Testar("23 - Estatistica do bot", bot.Estatisticas.CartasRecebidas == 1);
metodo.Invoke(motor, new object[]
{
    new List<Carta>(),
    "Baralho vazio"
});
Testar("24 - Baralho vazio nao atribui carta", bot.CartasSairPrisao == 1);
string json = JsonSerializer.Serialize(estado);
var recuperado = JsonSerializer.Deserialize<EstadoJogo>(json);
Testar("25 - Cartas preservadas na serializacao",
    recuperado != null &&
    recuperado.Jogadores[0].CartasSairPrisao == 2 &&
    recuperado.Jogadores[1].CartasSairPrisao == 1);
Console.WriteLine();
Console.WriteLine($"Testes aprovados: {aprovados}");
Console.WriteLine($"Testes falhados: {falhados}");
Console.WriteLine($"Total de testes: {aprovados + falhados}");
return falhados == 0 ? 0 : 1;