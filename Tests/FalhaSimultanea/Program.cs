using System;
using System.IO;
using System.Security.Cryptography;
using MonopolioPortugalFinal.Core;
using MonopolioPortugalFinal.Services;
internal static class Program
{
    private static int aprovados;
    private static void Verificar(
        bool condicao,
        string mensagem)
    {
        if (!condicao)
            throw new InvalidOperationException(mensagem);
        aprovados++;
        Console.WriteLine("PASS: " + mensagem);
    }
    private static string Hash(string ficheiro)
    {
        return Convert.ToHexString(
            SHA256.HashData(File.ReadAllBytes(ficheiro)));
    }
    private static Exception? TentarGuardar(
        EstadoJogo estado)
    {
        try
        {
            SaveService.GuardarJogo(estado);
            return null;
        }
        catch (Exception ex)
        {
            return ex;
        }
    }
    private static int Main()
    {
        string anterior = Environment.CurrentDirectory;
        try
        {
            string raiz = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
            string binEsperado = Path.Combine(
                raiz, "bin", "Debug", "net8.0-windows");
            string binAtual = Path.GetFullPath(
                AppContext.BaseDirectory)
                .TrimEnd(Path.DirectorySeparatorChar);
            if (!string.Equals(
                binAtual,
                binEsperado,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Localizacao do executavel inesperada.");
            }
            string execucao = Path.Combine(
                raiz,
                "Execucoes",
                Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(execucao);
            Environment.CurrentDirectory = execucao;
            Console.WriteLine(
                "Ambiente isolado: " + execucao);
            var perfil = new Perfil
            {
                Nome = "Jogador Teste",
                VozAutomatica = false,
                NarracaoAutomatica = false
            };
            var motor = new JogoEngine();
            motor.NovoJogo("Jogador Teste", perfil);
            EstadoJogo estado = motor.Estado;
            estado.Jogadores[0].Dinheiro = 4321;
            SaveService.GuardarJogo(estado);
            string ficheiro = Path.GetFullPath(
                Path.Combine(
                    "Data",
                    "Guardados",
                    "jogo_guardado.json"));
            Verificar(
                File.Exists(ficheiro),
                "01 - Gravacao inicial criada");
            string hashOriginal = Hash(ficheiro);
            estado.Jogadores[0].Dinheiro = 9876;
            Exception? erroReferencia;
            using (var bloqueio = new FileStream(
                ficheiro,
                FileMode.Open,
                FileAccess.ReadWrite,
                FileShare.None))
            {
                erroReferencia = TentarGuardar(estado);
            }
            Verificar(
                erroReferencia is IOException,
                "02 - Falha de gravacao de referencia");
            string pastaLogs = Path.GetFullPath(
                SaveService.PastaLogs);
            string logsPreservados = Path.Combine(
                execucao,
                "LogsReferencia");
            Directory.Move(
                pastaLogs,
                logsPreservados);
            File.WriteAllText(
                pastaLogs,
                "Bloqueio ficticio dos logs.");
            Verificar(
                File.Exists(pastaLogs) &&
                !Directory.Exists(pastaLogs),
                "03 - Sistema de logs indisponivel");
            Exception? erroSimultaneo;
            using (var bloqueio = new FileStream(
                ficheiro,
                FileMode.Open,
                FileAccess.ReadWrite,
                FileShare.None))
            {
                erroSimultaneo = TentarGuardar(estado);
            }
            Verificar(
                erroSimultaneo is IOException,
                "04 - Excecao de gravacao preservada");
            Verificar(
                erroReferencia!.GetType() ==
                erroSimultaneo!.GetType(),
                "05 - Tipo da excecao original preservado");
            Verificar(
                erroReferencia.HResult ==
                erroSimultaneo.HResult,
                "06 - Codigo da excecao preservado");
            Verificar(
                erroReferencia.Message ==
                erroSimultaneo.Message,
                "07 - Mensagem da excecao preservada");
            Console.WriteLine(
                "Tipo: " +
                erroSimultaneo.GetType().FullName);
            Console.WriteLine(
                "HResult: " +
                erroSimultaneo.HResult);
            Console.WriteLine(
                "Mensagem: " +
                erroSimultaneo.Message);
            Verificar(
                Hash(ficheiro) == hashOriginal,
                "08 - Gravacao original intacta");
            Verificar(
                Directory.GetFiles(
                    Path.GetDirectoryName(ficheiro)!,
                    "*.tmp").Length == 0,
                "09 - Sem ficheiros temporarios");
            Verificar(
                File.ReadAllText(pastaLogs) ==
                "Bloqueio ficticio dos logs.",
                "10 - Bloqueio dos logs preservado");
            var resultado =
                SaveService.CarregarJogoDetalhado(
                    out EstadoJogo? recuperado);
            Verificar(
                resultado ==
                SaveService.ResultadoCarregamento.Sucesso &&
                recuperado != null &&
                recuperado.Jogadores[0].Dinheiro == 4321,
                "11 - Partida original recuperavel");
            File.Move(
                pastaLogs,
                Path.Combine(
                    execucao,
                    "BloqueioLogs.txt"));
            Directory.Move(
                logsPreservados,
                pastaLogs);
            SaveService.GuardarJogo(estado);
            Verificar(
                Hash(ficheiro) != hashOriginal,
                "12 - Gravacao recuperada apos desbloqueio");
            resultado =
                SaveService.CarregarJogoDetalhado(
                    out EstadoJogo? atualizado);
            Verificar(
                resultado ==
                SaveService.ResultadoCarregamento.Sucesso &&
                atualizado != null &&
                atualizado.Jogadores[0].Dinheiro == 9876,
                "13 - Nova gravacao carregada corretamente");
            Verificar(
                Directory.GetFiles(
                    execucao,
                    "*.tmp",
                    SearchOption.AllDirectories).Length == 0,
                "14 - Sem temporarios apos recuperacao");
            Console.WriteLine("");
            Console.WriteLine(
                "Verificacoes aprovadas: " + aprovados);
            Console.WriteLine(
                "FALHA SIMULTANEA VALIDADA.");
            return aprovados == 14 ? 0 : 1;
        }
        catch (Exception ex)
        {
            Console.WriteLine(
                "FAIL: " + ex.Message);
            Console.WriteLine(
                "Tipo: " + ex.GetType().FullName);
            Console.WriteLine(
                "Verificacoes aprovadas: " + aprovados);
            return 1;
        }
        finally
        {
            Environment.CurrentDirectory = anterior;
        }
    }
}