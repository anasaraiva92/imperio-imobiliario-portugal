namespace MonopolioPortugalFinal.UI;

/// <summary>
/// Funções auxiliares para melhorar a acessibilidade visual da interface.
/// Aplica fonte, alto contraste, tamanhos maiores e propriedades acessíveis.
/// </summary>
public static class AccessibleUiHelper
{
    public static void AplicarAcessibilidade(
        Control controlo,
        bool altoContraste,
        float tamanhoFonte = 12f)
    {
        if (controlo == null)
            return;

        AplicarEstilo(controlo, altoContraste, tamanhoFonte);

        foreach (Control filho in controlo.Controls)
            AplicarAcessibilidade(filho, altoContraste, tamanhoFonte);
    }

    private static void AplicarEstilo(
        Control controlo,
        bool altoContraste,
        float tamanhoFonte)
    {
        try
        {
            controlo.Font = new Font("Segoe UI", tamanhoFonte, FontStyle.Regular);

            if (altoContraste)
            {
                controlo.BackColor = Color.Black;
                controlo.ForeColor = Color.White;

                if (controlo is Button)
                {
                    controlo.BackColor = Color.Black;
                    controlo.ForeColor = Color.White;
                }

                if (controlo is TextBox textBox)
                {
                    textBox.BackColor = Color.Black;
                    textBox.ForeColor = Color.White;
                    textBox.BorderStyle = BorderStyle.FixedSingle;
                }

                if (controlo is GroupBox)
                {
                    controlo.BackColor = Color.Black;
                    controlo.ForeColor = Color.White;
                }
            }
            else
            {
                if (controlo is TextBox textBox)
                {
                    textBox.BackColor = Color.White;
                    textBox.ForeColor = Color.Black;
                }
            }

            if (controlo is Button botao)
            {
                botao.Height = Math.Max(botao.Height, 45);
                botao.Width = Math.Max(botao.Width, 110);
                botao.TabStop = true;
                botao.AccessibleRole = AccessibleRole.PushButton;

                if (string.IsNullOrWhiteSpace(botao.AccessibleName))
                    botao.AccessibleName = botao.Text;
            }

            if (controlo is TextBox caixa)
            {
                caixa.TabStop = true;

                if (string.IsNullOrWhiteSpace(caixa.AccessibleName))
                    caixa.AccessibleName = "Campo de texto";

                if (string.IsNullOrWhiteSpace(caixa.AccessibleDescription))
                    caixa.AccessibleDescription = caixa.Text;
            }

            if (controlo is ListBox lista)
            {
                lista.TabStop = true;

                if (string.IsNullOrWhiteSpace(lista.AccessibleName))
                    lista.AccessibleName = "Lista de opções";
            }

            if (controlo is ComboBox combo)
            {
                combo.TabStop = true;

                if (string.IsNullOrWhiteSpace(combo.AccessibleName))
                    combo.AccessibleName = "Lista suspensa";
            }
        }
        catch
        {
            // Nunca deixar a aplicação falhar por causa de estilo visual.
        }
    }

    public static TextBox CriarTextBoxAcessivel(
        string nomeAcessivel,
        string descricaoAcessivel,
        bool multilinha = true)
    {
        TextBox caixa = new()
        {
            Multiline = multilinha,
            ReadOnly = true,
            Dock = DockStyle.Fill,
            ScrollBars = multilinha ? ScrollBars.Vertical : ScrollBars.None,
            TabStop = true,
            AccessibleName = nomeAcessivel,
            AccessibleDescription = descricaoAcessivel
        };

        return caixa;
    }

    public static Button CriarBotaoAcessivel(
        string texto,
        string descricao,
        EventHandler acao)
    {
        Button botao = new()
        {
            Text = texto,
            Width = 130,
            Height = 50,
            Margin = new Padding(4),
            TabStop = true,
            AccessibleName = texto,
            AccessibleDescription = descricao,
            AccessibleRole = AccessibleRole.PushButton
        };

        botao.Click += acao;

        return botao;
    }

    public static GroupBox CriarGrupoAcessivel(
        string titulo,
        Control conteudo)
    {
        GroupBox grupo = new()
        {
            Text = titulo,
            Dock = DockStyle.Fill,
            AccessibleName = titulo,
            AccessibleDescription = titulo
        };

        conteudo.Dock = DockStyle.Fill;
        grupo.Controls.Add(conteudo);

        return grupo;
    }

    public static void FocarESelecionarTexto(TextBox caixa)
    {
        if (caixa == null)
            return;

        caixa.Focus();
        caixa.SelectionStart = 0;
        caixa.SelectionLength = caixa.Text.Length;
    }

    public static void AtualizarDescricaoAcessivel(TextBox caixa)
    {
        if (caixa == null)
            return;

        caixa.AccessibleDescription = caixa.Text.Replace(Environment.NewLine, " ");
    }

    public static void AtualizarDescricaoAcessivel(Control controlo, string texto)
    {
        if (controlo == null)
            return;

        controlo.AccessibleDescription = texto.Replace(Environment.NewLine, " ");
    }
}