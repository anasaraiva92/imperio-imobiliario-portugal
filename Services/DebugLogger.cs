using System.Text;

namespace MonopolioPortugalFinal.Services;

/// <summary>
/// Sistema de logs técnicos para debug do jogo.
/// Guarda eventos, erros, decisões da IA e desempenho.
/// </summary>
public static class DebugLogger
{
    private static readonly object _lock = new();

    private const string Pasta = "Data\\Logs";

    private static string FicheiroGeral =>
        Path.Combine(Pasta, "debug.log");

    private static string FicheiroErros =>
        Path.Combine(Pasta, "erros.log");

    private static string FicheiroIA =>
        Path.Combine(Pasta, "ia.log");

    private static string FicheiroPerformance =>
        Path.Combine(Pasta, "performance.log");

    static DebugLogger()
    {
        Preparar();
    }

    private static void Preparar()
    {
        if (!Directory.Exists(Pasta))
            Directory.CreateDirectory(Pasta);
    }

    // =========================
    // LOG GERAL
    // =========================

    public static void Log(string mensagem)
    {
        Escrever(FicheiroGeral, "INFO", mensagem);
    }

    // =========================
    // LOG DE ERROS
    // =========================

    public static void LogErro(string mensagem, Exception? ex = null)
    {
        StringBuilder sb = new();

        sb.AppendLine(mensagem);

        if (ex != null)
        {
            sb.AppendLine("Exceção: " + ex.Message);
            sb.AppendLine(ex.StackTrace);
        }

        Escrever(FicheiroErros, "ERRO", sb.ToString());
    }

    // =========================
    // LOG IA
    // =========================

    public static void LogIA(string mensagem)
    {
        Escrever(FicheiroIA, "IA", mensagem);
    }

    // =========================
    // LOG PERFORMANCE
    // =========================

    public static void LogPerformance(string operacao, TimeSpan tempo)
    {
        string msg = $"{operacao} demorou {tempo.TotalMilliseconds} ms";
        Escrever(FicheiroPerformance, "PERF", msg);
    }

    // =========================
    // CRONÓMETRO SIMPLES
    // =========================

    public static IDisposable Medir(string operacao)
    {
        return new MedidorTempo(operacao);
    }

    private class MedidorTempo : IDisposable
    {
        private readonly string _operacao;
        private readonly DateTime _inicio;

        public MedidorTempo(string operacao)
        {
            _operacao = operacao;
            _inicio = DateTime.Now;
        }

        public void Dispose()
        {
            TimeSpan tempo = DateTime.Now - _inicio;
            LogPerformance(_operacao, tempo);
        }
    }

    // =========================
    // ESCRITA BASE
    // =========================

    private static void Escrever(string ficheiro, string tipo, string mensagem)
    {
        lock (_lock)
        {
            try
            {
                string linha =
                    $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{tipo}] {mensagem}{Environment.NewLine}";

                File.AppendAllText(ficheiro, linha);
            }
            catch
            {
                // Nunca deixar o jogo falhar por causa de logs
            }
        }
    }
}