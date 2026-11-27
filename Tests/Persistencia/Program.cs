using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text.Json;
using MonopolioPortugalFinal.Core;
using MonopolioPortugalFinal.Services;
using Resultado = MonopolioPortugalFinal.Services.SaveService.ResultadoCarregamento;
internal static class Program
{
    private static int aprovados;
    private static int falhados;
    private static string raiz = "";
    private static string pastaExecucao = "";
    private static readonly string Ficheiro =
        SaveService.FicheiroJogo;
    private static int Main()
    {
        string baseEsperada = Path.GetFullPath(
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..")));
        string binEsperado = Path.Combine(
            baseEsperada,
            "bin",
            "Debug",
            "net8.0-windows");
        string baseAtual = Path.GetFullPath(
            AppContext.BaseDirectory)
            .TrimEnd(Path.DirectorySeparatorChar);
        if (!string.Equals(
            baseAtual,
            binEsperado,
            StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine(
                "ERRO: Localizacao do executavel inesperada.");
            return 2;
        }
        raiz = Path.Combine(
            baseEsperada,
            "Execucoes");
        Directory.CreateDirectory(raiz);
        pastaExecucao = Path.Combine(
            raiz,
            Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(pastaExecucao);
        Environment.CurrentDirectory = pastaExecucao;
        Console.WriteLine(
            "===== TESTES DE PERSISTENCIA =====");
        Console.WriteLine(
            "Ambiente isolado: " + pastaExecucao);
        Console.WriteLine();
        Teste("01 - Criar primeira gravacao", () =>
        {
            var estado = NovoEstado();
            SaveService.GuardarJogo(estado);
            Exigir(
                File.Exists(Ficheiro),
                "Ficheiro nao criado.");
            Exigir(
                new FileInfo(Ficheiro).Length > 0,
                "Ficheiro vazio.");
        });
        Teste("02 - Carregar partida valida", () =>
        {
            SaveService.GuardarJogo(NovoEstado());
            var resultado =
                SaveService.CarregarJogoDetalhado(
                    out var estado);
            Exigir(
                resultado == Resultado.Sucesso,
                "Carregamento sem sucesso.");
            Exigir(
                estado != null,
                "Estado carregado nulo.");
            Exigir(
                estado!.Jogadores[0].Nome ==
                "Jogador Teste",
                "Nome incorreto.");
        });
        Teste("03 - Preservar dinheiro", () =>
        {
            var estado = NovoEstado();
            estado.Jogadores[0].Dinheiro = 4321;
            SaveService.GuardarJogo(estado);
            var carregado = CarregarValido();
            Exigir(
                carregado.Jogadores[0].Dinheiro == 4321,
                "Dinheiro alterado.");
        });
        Teste("04 - Preservar propriedades", () =>
        {
            var estado = NovoEstado();
            var casa = estado.Tabuleiro.First(
                c => c.Preco > 0);
            int indice = estado.Tabuleiro.IndexOf(casa);
            casa.Dono = 0;
            SaveService.GuardarJogo(estado);
            var carregado = CarregarValido();
            Exigir(
                carregado.Tabuleiro[indice].Dono == 0,
                "Proprietario alterado.");
            Exigir(
                carregado.Tabuleiro[indice].Nome ==
                casa.Nome,
                "Propriedade alterada.");
        });
        Teste("05 - Substituir gravacao anterior", () =>
        {
            var estado = NovoEstado();
            estado.Jogadores[0].Dinheiro = 1000;
            SaveService.GuardarJogo(estado);
            string anterior = HashFicheiro();
            estado.Jogadores[0].Dinheiro = 2000;
            SaveService.GuardarJogo(estado);
            Exigir(
                HashFicheiro() != anterior,
                "Gravacao nao substituida.");
            Exigir(
                CarregarValido().Jogadores[0].Dinheiro
                == 2000,
                "Gravacao anterior recuperada.");
        });
        Teste("06 - Preservar tabuleiro e cartas", () =>
        {
            var estado = NovoEstado();
            SaveService.GuardarJogo(estado);
            var carregado = CarregarValido();
            Exigir(
                carregado.Tabuleiro.Count == 30,
                "Tabuleiro incompleto.");
            Exigir(
                carregado.CartasSorte.Count ==
                estado.CartasSorte.Count,
                "Cartas de sorte alteradas.");
            Exigir(
                carregado.CartasCaixa.Count ==
                estado.CartasCaixa.Count,
                "Cartas de caixa alteradas.");
            Exigir(
                carregado.Jogadores.Count ==
                estado.Jogadores.Count,
                "Jogadores alterados.");
        });
        Teste("07 - Ficheiro inexistente", () =>
        {
            VerificarResultado(
                Resultado.Inexistente);
        });
        Teste("08 - JSON danificado", () =>
        {
            EscreverJson("{ dados invalidos");
            VerificarResultado(
                Resultado.Invalido);
        });
        Teste("09 - Ficheiro vazio", () =>
        {
            EscreverJson("");
            VerificarResultado(
                Resultado.Invalido);
        });
        Teste("10 - Estado JSON nulo", () =>
        {
            EscreverJson("null");
            VerificarResultado(
                Resultado.Invalido);
        });
        Teste("11 - Objeto JSON vazio", () =>
        {
            EscreverJson("{}");
            VerificarResultado(
                Resultado.Invalido);
        });
        Teste("12 - Tabuleiro vazio", () =>
        {
            var estado = NovoEstado();
            estado.Tabuleiro.Clear();
            EscreverJson(
                JsonSerializer.Serialize(estado));
            VerificarResultado(
                Resultado.Invalido);
        });
        Teste("13 - Jogador atual invalido", () =>
        {
            var estado = NovoEstado();
            estado.JogadorAtual =
                estado.Jogadores.Count;
            EscreverJson(
                JsonSerializer.Serialize(estado));
            VerificarResultado(
                Resultado.Invalido);
        });
        Teste("14 - Posicao de jogador invalida", () =>
        {
            var estado = NovoEstado();
            estado.Jogadores[0].Posicao =
                estado.Tabuleiro.Count;
            EscreverJson(
                JsonSerializer.Serialize(estado));
            VerificarResultado(
                Resultado.Invalido);
        });
        Teste("15 - Ficheiro bloqueado para leitura", () =>
        {
            SaveService.GuardarJogo(NovoEstado());
            using var bloqueio = new FileStream(
                Ficheiro,
                FileMode.Open,
                FileAccess.ReadWrite,
                FileShare.None);
            VerificarResultado(
                Resultado.ErroLeitura);
        });
        Teste("16 - Ficheiro bloqueado para gravacao", () =>
        {
            var estado = NovoEstado();
            SaveService.GuardarJogo(estado);
            bool falhou = false;
            using (var bloqueio = new FileStream(
                Ficheiro,
                FileMode.Open,
                FileAccess.ReadWrite,
                FileShare.None))
            {
                try
                {
                    SaveService.GuardarJogo(estado);
                }
                catch (IOException)
                {
                    falhou = true;
                }
                catch (UnauthorizedAccessException)
                {
                    falhou = true;
                }
            }
            Exigir(
                falhou,
                "Gravacao bloqueada nao detetada.");
        });
        Teste("17 - Preservar gravacao apos falha", () =>
        {
            var estado = NovoEstado();
            estado.Jogadores[0].Dinheiro = 1234;
            SaveService.GuardarJogo(estado);
            string anterior = HashFicheiro();
            estado.Jogadores[0].Dinheiro = 9876;
            bool falhou = false;
            using (var bloqueio = new FileStream(
                Ficheiro,
                FileMode.Open,
                FileAccess.ReadWrite,
                FileShare.None))
            {
                try
                {
                    SaveService.GuardarJogo(estado);
                }
                catch (IOException)
                {
                    falhou = true;
                }
                catch (UnauthorizedAccessException)
                {
                    falhou = true;
                }
            }
            Exigir(
                falhou,
                "Falha de escrita nao detetada.");
            Exigir(
                HashFicheiro() == anterior,
                "Gravacao anterior modificada.");
            Exigir(
                CarregarValido().Jogadores[0].Dinheiro
                == 1234,
                "Dados anteriores perdidos.");
        });
        Teste("18 - Limpeza de ficheiros temporarios", () =>
        {
            var estado = NovoEstado();
            SaveService.GuardarJogo(estado);
            SaveService.GuardarJogo(estado);
            bool falhou = false;
            using (var bloqueio = new FileStream(
                Ficheiro,
                FileMode.Open,
                FileAccess.ReadWrite,
                FileShare.None))
            {
                try
                {
                    SaveService.GuardarJogo(estado);
                }
                catch (IOException)
                {
                    falhou = true;
                }
                catch (UnauthorizedAccessException)
                {
                    falhou = true;
                }
            }
            Exigir(
                falhou,
                "Falha esperada nao ocorreu.");
            Exigir(
                !Directory.EnumerateFiles(
                    SaveService.PastaGuardados,
                    "*.tmp").Any(),
                "Ficheiro temporario abandonado.");
        });
        Teste("19 - Motor confirma gravacao real", () =>
        {
            var motor = NovoMotor();
            var mensagens = new List<string>();
            int atualizacoes = 0;
            motor.MensagemGerada += mensagens.Add;
            motor.EstadoAlterado +=
                () => atualizacoes++;
            motor.Guardar();
            Exigir(
                File.Exists(Ficheiro),
                "Motor nao guardou.");
            Exigir(
                mensagens.Count == 1,
                "Mensagem duplicada ou inexistente.");
            Exigir(
                mensagens[0].Contains(
                    "Jogo guardado com sucesso."),
                "Mensagem incorreta.");
            Exigir(
                atualizacoes == 1,
                "Evento de atualizacao incorreto.");
        });
        Teste("20 - Motor informa ficheiro inexistente", () =>
        {
            var motor = NovoMotor();
            var anterior = motor.Estado;
            var mensagens = new List<string>();
            motor.MensagemGerada += mensagens.Add;
            motor.Carregar();
            Exigir(
                ReferenceEquals(
                    anterior,
                    motor.Estado),
                "Estado substituido.");
            Exigir(
                mensagens.Count == 1 &&
                mensagens[0].Contains(
                    "N\u00e3o existe jogo guardado."),
                "Mensagem incorreta.");
        });
        Teste("21 - Motor preserva partida com JSON invalido", () =>
        {
            var motor = NovoMotor();
            var anterior = motor.Estado;
            anterior.Jogadores[0].Dinheiro = 7654;
            EscreverJson("{ invalido");
            var mensagens = new List<string>();
            motor.MensagemGerada += mensagens.Add;
            motor.Carregar();
            Exigir(
                ReferenceEquals(
                    anterior,
                    motor.Estado),
                "Partida substituida.");
            Exigir(
                motor.Estado.Jogadores[0].Dinheiro
                == 7654,
                "Dinheiro alterado.");
            Exigir(
                mensagens.Count == 1 &&
                mensagens[0].Contains(
                    "dados inv\u00e1lidos"),
                "Mensagem incorreta.");
        });
        Teste("22 - Motor confirma carregamento valido", () =>
        {
            var motor = NovoMotor();
            motor.Estado.Jogadores[0].Dinheiro = 5555;
            motor.Guardar();
            motor.Estado.Jogadores[0].Dinheiro = 1111;
            var anterior = motor.Estado;
            var mensagens = new List<string>();
            int atualizacoes = 0;
            motor.MensagemGerada += mensagens.Add;
            motor.EstadoAlterado +=
                () => atualizacoes++;
            motor.Carregar();
            Exigir(
                !ReferenceEquals(
                    anterior,
                    motor.Estado),
                "Estado nao substituido.");
            Exigir(
                motor.Estado.Jogadores[0].Dinheiro
                == 5555,
                "Dinheiro nao recuperado.");
            Exigir(
                mensagens.Count == 1 &&
                mensagens[0].Contains(
                    "Jogo carregado com sucesso."),
                "Mensagem incorreta.");
            Exigir(
                atualizacoes == 1,
                "Evento de atualizacao incorreto.");
        });
        Teste("23 - Motor nao anuncia sucesso falso", () =>
        {
            var motor = NovoMotor();
            motor.Guardar();
            string anterior = HashFicheiro();
            var mensagens = new List<string>();
            motor.MensagemGerada += mensagens.Add;
            using (var bloqueio = new FileStream(
                Ficheiro,
                FileMode.Open,
                FileAccess.ReadWrite,
                FileShare.None))
            {
                motor.Guardar();
            }
            Exigir(
                mensagens.Count == 1,
                "Quantidade de mensagens incorreta.");
            Exigir(
                mensagens[0].Contains(
                    "N\u00e3o foi poss\u00edvel guardar"),
                "Erro de gravacao nao comunicado.");
            Exigir(
                !mensagens[0].Contains(
                    "guardado com sucesso"),
                "Sucesso falso comunicado.");
            Exigir(
                HashFicheiro() == anterior,
                "Gravacao anterior modificada.");
        });
        Teste("24 - Gravar mesmo com falha nos logs", () =>
        {
            var motor = NovoMotor();
            BloquearPastaLogs();
            var mensagens = new List<string>();
            motor.MensagemGerada += mensagens.Add;
            motor.Guardar();
            Exigir(
                File.Exists(Ficheiro),
                "Falha nos logs impediu gravacao.");
            Exigir(
                mensagens.Count == 1 &&
                mensagens[0].Contains(
                    "Jogo guardado com sucesso."),
                "Resultado incorreto.");
        });
        Teste("25 - Carregar mesmo com falha nos logs", () =>
        {
            var motor = NovoMotor();
            motor.Estado.Jogadores[0].Dinheiro = 2468;
            motor.Guardar();
            motor.Estado.Jogadores[0].Dinheiro = 100;
            BloquearPastaLogs();
            var mensagens = new List<string>();
            motor.MensagemGerada += mensagens.Add;
            motor.Carregar();
            Exigir(
                motor.Estado.Jogadores[0].Dinheiro
                == 2468,
                "Falha nos logs impediu carregamento.");
            Exigir(
                mensagens.Count == 1 &&
                mensagens[0].Contains(
                    "Jogo carregado com sucesso."),
                "Resultado incorreto.");
        });
        Environment.CurrentDirectory = pastaExecucao;
        Console.WriteLine();
        Console.WriteLine("===== RESUMO FINAL =====");
        Console.WriteLine(
            "Testes executados: " +
            (aprovados + falhados));
        Console.WriteLine(
            "Testes aprovados: " + aprovados);
        Console.WriteLine(
            "Testes falhados: " + falhados);
        Console.WriteLine(
            "Dados de teste: " + pastaExecucao);
        if (falhados == 0 && aprovados == 25)
        {
            Console.WriteLine(
                "TODOS OS TESTES APROVADOS.");
            return 0;
        }
        Console.WriteLine(
            "EXISTEM TESTES POR VALIDAR.");
        return 1;
    }
    private static void Teste(
        string nome,
        Action acao)
    {
        string pasta = Path.Combine(
            pastaExecucao,
            "Teste-" +
            (aprovados + falhados + 1)
            .ToString("D2"));
        try
        {
            Directory.CreateDirectory(pasta);
            Environment.CurrentDirectory = pasta;
            acao();
            aprovados++;
            Console.WriteLine(
                "PASS: " + nome);
        }
        catch (Exception ex)
        {
            falhados++;
            Console.WriteLine(
                "FAIL: " + nome);
            Console.WriteLine(
                "Motivo: " + ex.Message);
            Console.WriteLine(
                "Tipo: " + ex.GetType().FullName);
        }
        finally
        {
            Environment.CurrentDirectory =
                pastaExecucao;
        }
    }
    private static void Exigir(
        bool condicao,
        string mensagem)
    {
        if (!condicao)
            throw new InvalidOperationException(
                mensagem);
    }
    private static JogoEngine NovoMotor()
    {
        var perfil = new Perfil
        {
            Nome = "Jogador Teste",
            VozAutomatica = false,
            NarracaoAutomatica = false
        };
        var motor = new JogoEngine();
        motor.NovoJogo(
            "Jogador Teste",
            perfil);
        return motor;
    }
    private static EstadoJogo NovoEstado()
    {
        return NovoMotor().Estado;
    }
    private static EstadoJogo CarregarValido()
    {
        var resultado =
            SaveService.CarregarJogoDetalhado(
                out var estado);
        Exigir(
            resultado == Resultado.Sucesso,
            "Resultado: " + resultado);
        Exigir(
            estado != null,
            "Estado nulo.");
        return estado!;
    }
    private static void VerificarResultado(
        Resultado esperado)
    {
        var resultado =
            SaveService.CarregarJogoDetalhado(
                out var estado);
        Exigir(
            resultado == esperado,
            "Esperado: " + esperado +
            "; recebido: " + resultado);
        Exigir(
            estado == null,
            "Estado invalido devolvido.");
    }
    private static void EscreverJson(string json)
    {
        Directory.CreateDirectory(
            SaveService.PastaGuardados);
        File.WriteAllText(
            Ficheiro,
            json);
    }
    private static string HashFicheiro()
    {
        return Convert.ToHexString(
            SHA256.HashData(
                File.ReadAllBytes(Ficheiro)));
    }
    private static void BloquearPastaLogs()
    {
        string pasta = Path.GetFullPath(
            SaveService.PastaLogs);
        if (Directory.Exists(pasta))
        {
            Directory.Delete(
                pasta,
                recursive: true);
        }
        File.WriteAllText(
            pasta,
            "Bloqueio ficticio dos logs.");
    }
}