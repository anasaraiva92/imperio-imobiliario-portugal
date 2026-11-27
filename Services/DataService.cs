using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using MonopolioPortugalFinal.Core;
namespace MonopolioPortugalFinal.Services;
/// <summary>
/// Servico de carregamento e persistencia dos dados do jogo.
/// </summary>
public static class DataService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };
    public static List<Casa> CarregarTabuleiro()
    {
        return CarregarLista<Casa>(
            "Tabuleiros",
            "portugal.json");
    }
    public static List<Carta> CarregarCartasSorte()
    {
        return CarregarLista<Carta>(
            "Cartas",
            "sorte.json");
    }
    public static List<Carta> CarregarCartasCaixa()
    {
        return CarregarLista<Carta>(
            "Cartas",
            "caixa.json");
    }
    public static void GuardarJogo(EstadoJogo estado)
    {
        SaveService.GuardarJogo(estado);
    }
    public static EstadoJogo? CarregarJogo()
    {
        return SaveService.CarregarJogo();
    }
    public static SaveService.ResultadoCarregamento CarregarJogoDetalhado(
        out EstadoJogo? estado)
    {
        return SaveService.CarregarJogoDetalhado(
            out estado);
    }

    public static void Log(string mensagem)
    {
        SaveService.Log(mensagem);
    }
    public static void LogDecisaoIa(string mensagem)
    {
        SaveService.LogDecisaoIa(mensagem);
    }
    private static List<T> CarregarLista<T>(
        string pasta,
        string ficheiro)
    {
        string caminho = Path.Combine(
            AppContext.BaseDirectory,
            "Data",
            pasta,
            ficheiro);
        if (!File.Exists(caminho))
        {
            throw new FileNotFoundException(
                $"Ficheiro de dados em falta: {ficheiro}",
                caminho);
        }
        string json = File.ReadAllText(caminho);
        List<T>? dados =
            JsonSerializer.Deserialize<List<T>>(
                json,
                JsonOptions);
        if (dados == null || dados.Count == 0)
        {
            throw new InvalidDataException(
                $"O ficheiro {ficheiro} nao contem dados validos.");
        }
        return dados;
    }
}
