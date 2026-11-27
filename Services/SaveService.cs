using System.Text.Json;
using MonopolioPortugalFinal.Core;

namespace MonopolioPortugalFinal.Services;

/// <summary>
/// Serviço responsável por guardar e carregar o jogo, perfis, relatórios e logs.
/// </summary>
public static class SaveService
{
    public const string PastaDados = "Data";
    public const string PastaPerfis = "Data\\Perfis";
    public const string PastaGuardados = "Data\\Guardados";
    public const string PastaRelatorios = "Data\\Relatorios";
    public const string PastaLogs = "Data\\Logs";

    public const string FicheiroJogo = "Data\\Guardados\\jogo_guardado.json";
    public const string FicheiroLog = "Data\\Logs\\log_debug.txt";
    public const string FicheiroLogErro = "Data\\Logs\\log_erros.txt";
    public const string FicheiroLogIa = "Data\\Logs\\log_ia.txt";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    public static void PrepararPastas()
    {
        Directory.CreateDirectory(PastaDados);
        Directory.CreateDirectory(PastaPerfis);
        Directory.CreateDirectory(PastaGuardados);
        Directory.CreateDirectory(PastaRelatorios);
        Directory.CreateDirectory(PastaLogs);
    }

    public enum ResultadoCarregamento
    {
        Sucesso,
        Inexistente,
        Invalido,
        ErroAcesso,
        ErroLeitura
    }
    public static void GuardarJogo(EstadoJogo estado)
    {
        try
        {
            GuardarJogoInterno(estado);
        }
        catch (Exception ex)
        {
            RegistarPersistenciaSeguro(
                "Erro ao guardar jogo: " +
                ex.GetType().Name +
                " - " +
                ex.Message,
                true);
            throw;
        }
    }

    private static void GuardarJogoInterno(EstadoJogo estado)
    {
        ArgumentNullException.ThrowIfNull(estado);
        string destino = Path.GetFullPath(FicheiroJogo);
        string pasta = Path.GetDirectoryName(destino)!;
        Directory.CreateDirectory(pasta);
        string temporario = Path.Combine(
            pasta,
            "jogo_guardado_" +
            Guid.NewGuid().ToString("N") +
            ".tmp");
        try
        {
            string json = JsonSerializer.Serialize(
                estado,
                JsonOptions);
            byte[] dados = System.Text.Encoding.UTF8.GetBytes(json);
            using (FileStream fluxo = new(
                temporario,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None))
            {
                fluxo.Write(dados, 0, dados.Length);
                fluxo.Flush(true);
            }
            if (File.Exists(destino))
            {
                File.Replace(
                    temporario,
                    destino,
                    null);
            }
            else
            {
                File.Move(
                    temporario,
                    destino);
            }
        }
        finally
        {
            try
            {
                if (File.Exists(temporario))
                    File.Delete(temporario);
            }
            catch (Exception ex)
            {
                RegistarPersistenciaSeguro(
                    "Erro ao eliminar ficheiro tempor\u00e1rio: " +
                    ex.Message,
                    true);
            }
        }
        RegistarPersistenciaSeguro(
            "Jogo guardado.",
            false);
    }
    public static EstadoJogo? CarregarJogo()
    {
        CarregarJogoDetalhado(out EstadoJogo? estado);
        return estado;
    }
    public static ResultadoCarregamento CarregarJogoDetalhado(
        out EstadoJogo? estado)
    {
        estado = null;
        try
        {
            string json = File.ReadAllText(FicheiroJogo);
            EstadoJogo? candidato =
                JsonSerializer.Deserialize<EstadoJogo>(json);
            if (!EstadoCarregadoValido(candidato))
            {
                RegistarPersistenciaSeguro(
                    "O ficheiro guardado cont\u00e9m um estado inv\u00e1lido.",
                    true);
                return ResultadoCarregamento.Invalido;
            }
            estado = candidato;
            RegistarPersistenciaSeguro(
                "Jogo carregado.",
                false);
            return ResultadoCarregamento.Sucesso;
        }
        catch (FileNotFoundException)
        {
            return ResultadoCarregamento.Inexistente;
        }
        catch (DirectoryNotFoundException)
        {
            return ResultadoCarregamento.Inexistente;
        }
        catch (JsonException ex)
        {
            RegistarPersistenciaSeguro(
                "Ficheiro guardado inv\u00e1lido: " +
                ex.Message,
                true);
            return ResultadoCarregamento.Invalido;
        }
        catch (UnauthorizedAccessException ex)
        {
            RegistarPersistenciaSeguro(
                "Acesso ao ficheiro recusado: " +
                ex.Message,
                true);
            return ResultadoCarregamento.ErroAcesso;
        }
        catch (System.Security.SecurityException ex)
        {
            RegistarPersistenciaSeguro(
                "Erro de permiss\u00f5es: " +
                ex.Message,
                true);
            return ResultadoCarregamento.ErroAcesso;
        }
        catch (IOException ex)
        {
            RegistarPersistenciaSeguro(
                "Erro de leitura do ficheiro: " +
                ex.Message,
                true);
            return ResultadoCarregamento.ErroLeitura;
        }
        catch (Exception ex)
        {
            RegistarPersistenciaSeguro(
                "Erro ao carregar jogo: " +
                ex.Message,
                true);
            return ResultadoCarregamento.ErroLeitura;
        }
    }
    private static bool EstadoCarregadoValido(
        EstadoJogo? estado)
    {
        if (estado == null ||
            estado.Tabuleiro == null ||
            estado.Tabuleiro.Count == 0 ||
            estado.Jogadores == null ||
            estado.Jogadores.Count == 0 ||
            estado.CartasSorte == null ||
            estado.CartasCaixa == null ||
            estado.Historico == null ||
            estado.LogTecnico == null ||
            estado.Perfil == null ||
            estado.Configuracao == null ||
            estado.Perfil.Config == null)
        {
            return false;
        }
        if (estado.JogadorAtual < 0 ||
            estado.JogadorAtual >= estado.Jogadores.Count)
        {
            return false;
        }
        foreach (Jogador jogador in estado.Jogadores)
        {
            if (jogador == null ||
                jogador.Posicao < 0 ||
                jogador.Posicao >= estado.Tabuleiro.Count ||
                jogador.Emprestimos == null ||
                jogador.Estatisticas == null ||
                jogador.Emprestimos.Any(e => e == null))
            {
                return false;
            }
        }
        foreach (Casa casa in estado.Tabuleiro)
        {
            if (casa == null)
                return false;
            if (casa.Dono.HasValue &&
                (casa.Dono.Value < 0 ||
                 casa.Dono.Value >= estado.Jogadores.Count))
            {
                return false;
            }
        }
        if (estado.CartasSorte.Any(c => c == null) ||
            estado.CartasCaixa.Any(c => c == null))
        {
            return false;
        }
        return true;
    }
    private static void RegistarPersistenciaSeguro(
        string mensagem,
        bool erro)
    {
        try
        {
            if (erro)
                LogErro(mensagem);
            else
                Log(mensagem);
        }
        catch
        {
            // Uma falha no log nao altera o resultado da persistencia.
        }
    }

    public static void GuardarPerfil(Perfil perfil)
    {
        PrepararPastas();

        string nomeSeguro = LimparNomeFicheiro(perfil.Nome);

        if (string.IsNullOrWhiteSpace(nomeSeguro))
            nomeSeguro = "perfil";

        string caminho = Path.Combine(PastaPerfis, nomeSeguro + ".json");

        string json = JsonSerializer.Serialize(perfil, JsonOptions);
        File.WriteAllText(caminho, json);

        Log($"Perfil guardado: {perfil.Nome}.");
    }

    public static List<Perfil> CarregarPerfis()
    {
        PrepararPastas();

        List<Perfil> perfis = new();

        foreach (string ficheiro in Directory.GetFiles(PastaPerfis, "*.json"))
        {
            try
            {
                string json = File.ReadAllText(ficheiro);
                Perfil? perfil = JsonSerializer.Deserialize<Perfil>(json);

                if (perfil != null)
                    perfis.Add(perfil);
            }
            catch (Exception ex)
            {
                LogErro("Erro ao carregar perfil: " + ficheiro + " - " + ex.Message);
            }
        }

        return perfis;
    }

    public static Perfil? CarregarPerfilPorNome(string nome)
    {
        PrepararPastas();

        string nomeSeguro = LimparNomeFicheiro(nome);
        string caminho = Path.Combine(PastaPerfis, nomeSeguro + ".json");

        if (!File.Exists(caminho))
            return null;

        try
        {
            string json = File.ReadAllText(caminho);
            return JsonSerializer.Deserialize<Perfil>(json);
        }
        catch (Exception ex)
        {
            LogErro("Erro ao carregar perfil por nome: " + ex.Message);
            return null;
        }
    }

    public static void GuardarRelatorioFinal(EstadoJogo estado)
    {
        PrepararPastas();

        string caminho = Path.Combine(
            PastaRelatorios,
            $"relatorio_final_{DateTime.Now:yyyyMMdd_HHmmss}.txt");

        List<string> linhas = new()
        {
            "Relatório Final - Império Imobiliário Portugal",
            "Data: " + DateTime.Now,
            "",
            "Vencedor: " + (string.IsNullOrWhiteSpace(estado.Vencedor) ? "Ainda não definido" : estado.Vencedor),
            "Modo de jogo: " + estado.Configuracao.Modo,
            "Desafio: " + estado.Configuracao.Desafio,
            "",
            "Resumo dos jogadores:"
        };

        for (int i = 0; i < estado.Jogadores.Count; i++)
        {
            Jogador jogador = estado.Jogadores[i];

            linhas.Add("");
            linhas.Add("Jogador: " + jogador.Nome);
            linhas.Add("Tipo: " + jogador.Tipo);
            linhas.Add("Dinheiro: " + jogador.Dinheiro + " euros");
            linhas.Add("Património: " + MotorRegras.CalcularPatrimonio(estado, i) + " euros");
            linhas.Add("Estado: " + (jogador.Falido ? "Falido" : jogador.Preso ? "Preso" : "Ativo"));
            linhas.Add("Jogadas: " + jogador.Estatisticas.Jogadas);
            linhas.Add("Compras: " + jogador.Estatisticas.Compras);
            linhas.Add("Rendas pagas: " + jogador.Estatisticas.RendasPagas);
            linhas.Add("Rendas recebidas: " + jogador.Estatisticas.RendasRecebidas);
            linhas.Add("Cartas recebidas: " + jogador.Estatisticas.CartasRecebidas);
            linhas.Add("Empréstimos: " + jogador.Estatisticas.Emprestimos);
            linhas.Add("Juros pagos: " + jogador.Estatisticas.JurosPagos);
            linhas.Add("Trocas: " + jogador.Estatisticas.Trocas);
        }

        linhas.Add("");
        linhas.Add("Histórico do jogo:");
        linhas.AddRange(estado.Historico);

        File.WriteAllLines(caminho, linhas);

        Log("Relatório final guardado: " + caminho);
    }

    public static void Log(string texto)
    {
        PrepararPastas();

        File.AppendAllText(
            FicheiroLog,
            $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {texto}{Environment.NewLine}");
    }

    public static void LogErro(string texto)
    {
        PrepararPastas();

        File.AppendAllText(
            FicheiroLogErro,
            $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - ERRO - {texto}{Environment.NewLine}");
    }

    public static void LogDecisaoIa(string texto)
    {
        PrepararPastas();

        File.AppendAllText(
            FicheiroLogIa,
            $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - IA - {texto}{Environment.NewLine}");
    }

    private static string LimparNomeFicheiro(string nome)
    {
        foreach (char c in Path.GetInvalidFileNameChars())
            nome = nome.Replace(c, '_');

        return nome.Trim();
    }
}