using MonopolioPortugalFinal.Core;
namespace MonopolioPortugalFinal.UI;
public sealed class GestaoEmprestimosForm : Form
{
    private readonly JogoEngine _engine;
    private readonly TextBox _resumo = new();
    private readonly ListBox _emprestimos = new();
    private readonly NumericUpDown _valor = new();
    private readonly TextBox _resultado = new();
    private readonly Button _pedir = new();
    private readonly Button _amortizar = new();
    private readonly Button _liquidar = new();
    private readonly Button _fechar = new();
    public GestaoEmprestimosForm(JogoEngine engine)
    {
        _engine = engine;
        Text = "Gest\u00e3o de empr\u00e9stimos";
        AccessibleName = Text;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(760, 620);
        MinimumSize = new Size(580, 520);
        ShowInTaskbar = false;
        MinimizeBox = false;
        MaximizeBox = true;
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = SystemColors.Window;
        ForeColor = SystemColors.WindowText;
        Font = SystemFonts.MessageBoxFont;
        var painel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 10,
            Padding = new Padding(16),
            AutoScroll = true
        };
        painel.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 100));
        painel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        painel.RowStyles.Add(new RowStyle(SizeType.Absolute, 90));
        painel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        painel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        painel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        painel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        painel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        painel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        painel.RowStyles.Add(new RowStyle(SizeType.Absolute, 90));
        painel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        Controls.Add(painel);
        painel.Controls.Add(
            CriarEtiqueta("Resumo financeiro"), 0, 0);
        PrepararTexto(_resumo, "Resumo financeiro", 0);
        painel.Controls.Add(_resumo, 0, 1);
        painel.Controls.Add(
            CriarEtiqueta("Empr\u00e9stimos ativos"), 0, 2);
        _emprestimos.Dock = DockStyle.Fill;
        _emprestimos.AccessibleName = "Empr\u00e9stimos ativos";
        _emprestimos.AccessibleDescription =
            "Utilize as setas para selecionar um empr\u00e9stimo.";
        _emprestimos.TabIndex = 1;
        _emprestimos.HorizontalScrollbar = true;
        painel.Controls.Add(_emprestimos, 0, 3);
        painel.Controls.Add(
            CriarEtiqueta("&Valor em euros"), 0, 4);
        _valor.Minimum = 1;
        _valor.Maximum = int.MaxValue;
        _valor.Value = 500;
        _valor.DecimalPlaces = 0;
        _valor.ThousandsSeparator = true;
        _valor.Dock = DockStyle.Top;
        _valor.AccessibleName = "Valor em euros";
        _valor.AccessibleDescription =
            "Valor a pedir ou a amortizar.";
        _valor.TabIndex = 2;
        painel.Controls.Add(_valor, 0, 5);
        var botoes = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            WrapContents = true,
            TabIndex = 3
        };
        PrepararBotao(
            _pedir,
            "&Pedir empr\u00e9stimo",
            "Pede o valor indicado.",
            0);
        PrepararBotao(
            _amortizar,
            "&Amortizar",
            "Reembolsa o valor indicado no empr\u00e9stimo selecionado.",
            1);
        PrepararBotao(
            _liquidar,
            "&Liquidar",
            "Reembolsa todo o capital do empr\u00e9stimo selecionado.",
            2);
        botoes.Controls.AddRange(
            new Control[] { _pedir, _amortizar, _liquidar });
        painel.Controls.Add(botoes, 0, 6);
        painel.Controls.Add(
            CriarEtiqueta("Resultado da opera\u00e7\u00e3o"), 0, 7);
        PrepararTexto(
            _resultado,
            "Resultado da opera\u00e7\u00e3o",
            4);
        painel.Controls.Add(_resultado, 0, 8);
        PrepararBotao(
            _fechar,
            "&Fechar",
            "Regressa ao jogo.",
            5);
        _fechar.DialogResult = DialogResult.Cancel;
        painel.Controls.Add(_fechar, 0, 9);
        CancelButton = _fechar;
        _pedir.Click += (_, _) => Pedir();
        _amortizar.Click += (_, _) => Amortizar();
        _liquidar.Click += (_, _) => Liquidar();
        _emprestimos.SelectedIndexChanged +=
            (_, _) => AtualizarBotoes();
        AtualizarDados();
        _resultado.Text =
            "Selecione uma opera\u00e7\u00e3o financeira.";
        Shown += (_, _) => _resumo.Focus();
    }
    private static Label CriarEtiqueta(string texto)
    {
        return new Label
        {
            Text = texto,
            AutoSize = true,
            Dock = DockStyle.Fill,
            Margin = new Padding(3, 8, 3, 3)
        };
    }
    private static void PrepararTexto(
        TextBox caixa, string nome, int indice)
    {
        caixa.Multiline = true;
        caixa.ReadOnly = true;
        caixa.ScrollBars = ScrollBars.Vertical;
        caixa.Dock = DockStyle.Fill;
        caixa.AccessibleName = nome;
        caixa.TabIndex = indice;
        caixa.TabStop = true;
        caixa.BackColor = SystemColors.Window;
        caixa.ForeColor = SystemColors.WindowText;
    }
    private static void PrepararBotao(
        Button botao,
        string texto,
        string descricao,
        int indice)
    {
        botao.Text = texto;
        botao.AccessibleName = texto.Replace("&", "");
        botao.AccessibleDescription = descricao;
        botao.TabIndex = indice;
        botao.AutoSize = true;
        botao.MinimumSize = new Size(130, 36);
        botao.UseVisualStyleBackColor = true;
    }
    private bool JogadorDisponivel()
    {
        return _engine.Estado.Jogadores.Count > 0 &&
            !_engine.Estado.JogoTerminado &&
            !_engine.JogadorAtual.Falido &&
            !_engine.JogadorAtual.IsBot;
    }
    private void AtualizarDados()
    {
        int selecionado = _emprestimos.SelectedIndex;
        _emprestimos.BeginUpdate();
        try
        {
            _emprestimos.Items.Clear();
            if (!JogadorDisponivel())
            {
                _resumo.Text =
                    "Gest\u00e3o financeira indispon\u00edvel.";
                return;
            }
            Jogador jogador = _engine.JogadorAtual;
            long total = jogador.Emprestimos.Sum(
                e => (long)e.ValorEmDivida);
            string tipoBanco =
                _engine.Estado.Configuracao.BancoLimitado
                ? "Limitado"
                : "Ilimitado";
            _resumo.Text =
                $"Jogador: {jogador.Nome}" + Environment.NewLine +
                $"Saldo: {jogador.Dinheiro} euros." + Environment.NewLine +
                $"Banco: {_engine.Estado.Banco} euros. {tipoBanco}." +
                Environment.NewLine +
                $"Capital total em d\u00edvida: {total} euros.";
            for (int i = 0; i < jogador.Emprestimos.Count; i++)
            {
                Emprestimo e = jogador.Emprestimos[i];
                long juros =
                    (long)e.ValorEmDivida *
                    e.JurosPercentagem / 100;
                _emprestimos.Items.Add(
                    $"Empr\u00e9stimo {i + 1}: " +
                    $"Inicial {e.ValorInicial} euros; " +
                    $"d\u00edvida {e.ValorEmDivida} euros; " +
                    $"juros {e.JurosPercentagem}%, " +
                    $"{juros} euros a cada " +
                    $"{e.IntervaloTurnos} turnos.");
            }
            if (_emprestimos.Items.Count > 0)
            {
                _emprestimos.SelectedIndex = Math.Clamp(
                    selecionado,
                    0,
                    _emprestimos.Items.Count - 1);
            }
        }
        finally
        {
            _emprestimos.EndUpdate();
            AtualizarBotoes();
        }
    }
    private void AtualizarBotoes()
    {
        bool disponivel = JogadorDisponivel();
        _pedir.Enabled = disponivel &&
            _engine.Estado.Configuracao.PermitirEmprestimos;
        bool selecionado = disponivel &&
            _emprestimos.SelectedIndex >= 0;
        _amortizar.Enabled = selecionado;
        _liquidar.Enabled = selecionado;
        _valor.Enabled = disponivel;
    }
    private void ExecutarOperacao(Action acao)
    {
        if (!JogadorDisponivel())
            return;
        var mensagens = new List<string>();
        void ReceberMensagem(string mensagem)
        {
            mensagens.Add(mensagem);
        }
        _engine.MensagemGerada += ReceberMensagem;
        try
        {
            acao();
        }
        finally
        {
            _engine.MensagemGerada -= ReceberMensagem;
        }
        AtualizarDados();
        _resultado.Text = mensagens.Count > 0
            ? string.Join(Environment.NewLine, mensagens)
            : "Opera\u00e7\u00e3o sem mensagem de confirma\u00e7\u00e3o.";
        _resultado.Focus();
        _resultado.Select(0, 0);
    }
    private void Pedir()
    {
        int valor = decimal.ToInt32(_valor.Value);
        ExecutarOperacao(
            () => _engine.PedirEmprestimo(valor));
    }
    private void Amortizar()
    {
        int indice = _emprestimos.SelectedIndex;
        int valor = decimal.ToInt32(_valor.Value);
        if (indice < 0)
            return;
        ExecutarOperacao(
            () => _engine.AmortizarEmprestimo(indice, valor));
    }
    private void Liquidar()
    {
        if (!JogadorDisponivel())
            return;
        int indice = _emprestimos.SelectedIndex;
        if (indice < 0 ||
            indice >= _engine.JogadorAtual.Emprestimos.Count)
            return;
        int valor = _engine.JogadorAtual
            .Emprestimos[indice].ValorEmDivida;
        DialogResult resposta = MessageBox.Show(
            this,
            $"Confirma a liquida\u00e7\u00e3o de {valor} euros?",
            "Confirmar liquida\u00e7\u00e3o",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);
        if (resposta != DialogResult.Yes)
            return;
        ExecutarOperacao(
            () => _engine.LiquidarEmprestimo(indice));
    }
}