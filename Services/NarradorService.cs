namespace MonopolioPortugalFinal.Services;

/// <summary>
/// Serviço de narração automática.
/// Tenta usar uma voz SAPI instalada no Windows.
/// Se falhar, o NVDA continua a conseguir ler a caixa "Última mensagem".
/// </summary>
public static class NarradorService
{
    /// <summary>
    /// Idioma preferido da voz.
    /// Valores recomendados:
    /// pt-PT = Português de Portugal
    /// pt-BR = Português do Brasil
    /// </summary>
    public static string IdiomaVoz { get; set; } = "pt-PT";

    /// <summary>
    /// Ativa ou desativa a narração automática.
    /// </summary>
    public static bool Ativo { get; set; } = true;

    /// <summary>
    /// Velocidade da voz SAPI.
    /// Valor normal: 0.
    /// Pode ir aproximadamente de -10 a 10.
    /// </summary>
    public static int Velocidade { get; set; } = 0;

    /// <summary>
    /// Volume da voz SAPI.
    /// Vai de 0 a 100.
    /// </summary>
    public static int Volume { get; set; } = 100;

    public static void Falar(string texto)
    {
        if (!Ativo)
            return;

        if (string.IsNullOrWhiteSpace(texto))
            return;

        try
        {
            Type? tipo = Type.GetTypeFromProgID("SAPI.SpVoice");

            if (tipo == null)
                return;

            dynamic? voz = Activator.CreateInstance(tipo);

            if (voz == null)
                return;

            EscolherVoz(voz);

            voz.Rate = Velocidade;
            voz.Volume = Volume;

            // 1 = falar de forma assíncrona, para não bloquear o jogo.
            voz.Speak(texto, 1);
        }
        catch
        {
            // Não lançar erro para não impedir o jogo.
            // O NVDA continuará a ler os controlos acessíveis da interface.
        }
    }

    public static void Parar()
    {
        try
        {
            Type? tipo = Type.GetTypeFromProgID("SAPI.SpVoice");

            if (tipo == null)
                return;

            dynamic? voz = Activator.CreateInstance(tipo);

            if (voz == null)
                return;

            // 2 = limpar fila de fala.
            voz.Speak(string.Empty, 2);
        }
        catch
        {
            // Ignorar erros de voz.
        }
    }

    private static void EscolherVoz(dynamic voz)
    {
        try
        {
            foreach (dynamic v in voz.GetVoices())
            {
                string descricao = v.GetDescription().ToString().ToLowerInvariant();

                if (IdiomaVoz == "pt-PT" && EhPortuguesPortugal(descricao))
                {
                    voz.Voice = v;
                    return;
                }

                if (IdiomaVoz == "pt-BR" && EhPortuguesBrasil(descricao))
                {
                    voz.Voice = v;
                    return;
                }
            }
        }
        catch
        {
            // Se não conseguir escolher voz, usa a voz padrão do Windows.
        }
    }

    private static bool EhPortuguesPortugal(string descricao)
    {
        return
            descricao.Contains("portugal") ||
            descricao.Contains("pt-pt") ||
            descricao.Contains("portuguese portugal") ||
            descricao.Contains("português portugal");
    }

    private static bool EhPortuguesBrasil(string descricao)
    {
        return
            descricao.Contains("brasil") ||
            descricao.Contains("brazil") ||
            descricao.Contains("pt-br") ||
            descricao.Contains("portuguese brazil") ||
            descricao.Contains("português brasil");
    }
}