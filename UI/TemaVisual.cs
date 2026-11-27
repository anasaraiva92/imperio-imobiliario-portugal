using System.Drawing;
using System.Windows.Forms;
namespace MonopolioPortugalFinal.UI;
/// <summary>
/// Centraliza a identidade visual da aplicacao.
/// Preserva as propriedades acessiveis dos controlos.
/// </summary>
public static class TemaVisual
{
    public static bool AltoContraste =>
        SystemInformation.HighContrast;
    public static Color Cabecalho =>
        AltoContraste
            ? SystemColors.Control
            : Color.FromArgb(20, 40, 63);
    public static Color Acao =>
        AltoContraste
            ? SystemColors.Control
            : Color.FromArgb(36, 75, 112);
    public static Color Positivo =>
        AltoContraste
            ? SystemColors.Control
            : Color.FromArgb(22, 101, 52);
    public static Color Critico =>
        AltoContraste
            ? SystemColors.Control
            : Color.FromArgb(153, 27, 27);
    public static Color Fundo =>
        AltoContraste
            ? SystemColors.Control
            : Color.FromArgb(241, 245, 249);
    public static Color Painel =>
        AltoContraste
            ? SystemColors.Window
            : Color.White;
    public static Color Destaque =>
        AltoContraste
            ? SystemColors.Highlight
            : Color.FromArgb(219, 234, 254);
    public static Color Texto =>
        AltoContraste
            ? SystemColors.WindowText
            : Color.FromArgb(23, 43, 64);
    public static Color TextoClaro =>
        AltoContraste
            ? SystemColors.ControlText
            : Color.White;
    public static Color Contorno =>
        AltoContraste
            ? SystemColors.WindowText
            : Color.FromArgb(148, 163, 184);
    public static Color TextoDestaque =>
        AltoContraste
            ? SystemColors.HighlightText
            : Texto;
    public static Font CriarFonte(
        float tamanho = 11f,
        bool negrito = false)
    {
        return new Font(
            "Segoe UI",
            tamanho,
            negrito
                ? FontStyle.Bold
                : FontStyle.Regular);
    }
    public static void AplicarFormulario(Form formulario)
    {
        formulario.BackColor = Fundo;
        formulario.ForeColor = Texto;
        formulario.Font = CriarFonte();
    }
    public static void AplicarCabecalho(Control controlo)
    {
        controlo.BackColor = Cabecalho;
        controlo.ForeColor = TextoClaro;
    }
    public static void AplicarPainel(Control controlo)
    {
        controlo.BackColor = Painel;
        controlo.ForeColor = Texto;
    }
    public static void AplicarGrupo(GroupBox grupo)
    {
        grupo.BackColor = Painel;
        grupo.ForeColor = Texto;
        grupo.Font = CriarFonte(11f, true);
        grupo.Padding = new Padding(8);
    }
    public static void AplicarCaixaTexto(TextBox caixa)
    {
        caixa.BackColor = Painel;
        caixa.ForeColor = Texto;
        caixa.Font = CriarFonte(11f);
        caixa.BorderStyle = BorderStyle.FixedSingle;
    }
    public static Color FundoDesativado =>
        AltoContraste
            ? SystemColors.Control
            : Color.FromArgb(226, 232, 240);
    public static Color TextoDesativado =>
        AltoContraste
            ? SystemColors.GrayText
            : Color.FromArgb(71, 85, 105);
    public static void AplicarBotao(
        Button botao,
        string categoria = "normal")
    {
        botao.Font = CriarFonte(10f, true);
        AtualizarEstadoVisualBotao(
            botao,
            categoria);
        botao.EnabledChanged += (_, _) =>
            AtualizarEstadoVisualBotao(
                botao,
                categoria);
    }
    private static void AtualizarEstadoVisualBotao(
        Button botao,
        string categoria)
    {
        if (AltoContraste)
        {
            botao.FlatStyle = FlatStyle.Standard;
            botao.BackColor = SystemColors.Control;
            botao.ForeColor = botao.Enabled
                ? SystemColors.ControlText
                : SystemColors.GrayText;
            botao.UseVisualStyleBackColor = true;
            return;
        }
        botao.FlatStyle = FlatStyle.Flat;
        botao.UseVisualStyleBackColor = false;
        botao.FlatAppearance.BorderSize = 1;
        botao.FlatAppearance.BorderColor = Contorno;
        if (!botao.Enabled)
        {
            botao.BackColor = FundoDesativado;
            botao.ForeColor = TextoDesativado;
            botao.FlatAppearance.MouseOverBackColor =
                FundoDesativado;
            botao.FlatAppearance.MouseDownBackColor =
                FundoDesativado;
            botao.Invalidate();
            return;
        }
        Color cor = categoria switch
        {
            "positivo" => Positivo,
            "critico" => Critico,
            _ => Acao
        };
        botao.BackColor = cor;
        botao.ForeColor = TextoClaro;
        botao.FlatAppearance.MouseOverBackColor =
            ControlPaint.Light(cor, 0.1f);
        botao.FlatAppearance.MouseDownBackColor =
            ControlPaint.Dark(cor, 0.1f);
        botao.Invalidate();
    }
    public static void AplicarCasa(
        Button botao,
        Color corGrupo,
        bool posicaoAtual)
    {
        if (AltoContraste)
        {
            botao.FlatStyle = FlatStyle.Standard;
            botao.UseVisualStyleBackColor = true;
            botao.BackColor = SystemColors.Control;
            botao.ForeColor = SystemColors.ControlText;
            return;
        }
        botao.FlatStyle = FlatStyle.Flat;
        botao.UseVisualStyleBackColor = false;
        botao.BackColor = posicaoAtual
            ? Destaque
            : Painel;
        botao.ForeColor = Texto;
        botao.FlatAppearance.BorderSize =
            posicaoAtual ? 4 : 2;
        botao.FlatAppearance.BorderColor =
            posicaoAtual ? Acao : corGrupo;
        botao.FlatAppearance.MouseOverBackColor =
            Destaque;
        botao.FlatAppearance.MouseDownBackColor =
            Destaque;
    }
}