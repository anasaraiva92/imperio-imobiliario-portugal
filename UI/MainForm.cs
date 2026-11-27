using MonopolioPortugalFinal.Core;
using MonopolioPortugalFinal.Services;

namespace MonopolioPortugalFinal.UI;

public class MainForm : Form
{
    private readonly JogoEngine _engine = new();

    private Perfil _perfil = new();

    private readonly TextBox _ultimaMensagem = new();
    private readonly TextBox _estado = new();
    private readonly TextBox _descricao = new();
    private readonly TextBox _historico = new();
    private readonly TextBox _menu = new();

    private readonly FlowLayoutPanel _painelBotoes = new();
    private readonly FlowLayoutPanel _tabuleiro = new();
    private readonly List<Button> _botoesCasas = new();

    private readonly List<string> _ultimoTurno = new();

    public MainForm()
    {
        Text = "Império Imobiliário Portugal Acessível";
        Width = 1450;
        Height = 900;
        StartPosition = FormStartPosition.CenterScreen;
        KeyPreview = true;
        TemaVisual.AplicarFormulario(this);

        SaveService.PrepararPastas();

        CriarInterface();
        CriarAtalhos();

        _engine.EstadoAlterado += AtualizarTudo;
        _engine.MensagemGerada += ReceberMensagem;

        NovoJogo();
    }

    private void CriarInterface()
    {
        TableLayoutPanel raiz = new()
        {
            Dock = DockStyle.Fill,
            RowCount = 6,
            ColumnCount = 3
        };

        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 65));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 105));
        raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 82));
        raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 18));

        raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

        Controls.Add(raiz);
        TemaVisual.AplicarPainel(raiz);
        raiz.BackColor = TemaVisual.Fundo;
        Label cabecalho = new()
        {
            Text = "Império Imobiliário Portugal Acessível",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = TemaVisual.CriarFonte(18f, true),
            Padding = new Padding(18, 0, 0, 0),
            Margin = new Padding(0),
            AccessibleName = "Império Imobiliário Portugal Acessível",
            AccessibleRole = AccessibleRole.StaticText,
            TabStop = false
        };
        TemaVisual.AplicarCabecalho(cabecalho);
        raiz.Controls.Add(cabecalho, 0, 0);
        raiz.SetColumnSpan(cabecalho, 3);

        _painelBotoes.Dock = DockStyle.Fill;
        _painelBotoes.FlowDirection = FlowDirection.LeftToRight;
        _painelBotoes.WrapContents = true;
        _painelBotoes.AutoScroll = true;
        _painelBotoes.Padding = new Padding(4);
        _painelBotoes.BackColor = TemaVisual.Fundo;

        raiz.Controls.Add(_painelBotoes, 0, 1);
        raiz.SetColumnSpan(_painelBotoes, 3);

        AdicionarBotao("Novo jogo", "Cria um novo jogo e permite escolher perfil, modo e desafio.", NovoJogo);
        AdicionarBotao("Lançar dados", "F9. Lança os dados.", LancarDados);
        AdicionarBotao("Sim comprar", "Y. Compra a propriedade pendente.", () => ResponderCompra(true));
        AdicionarBotao("Não comprar", "N. Recusa a compra pendente.", () => ResponderCompra(false));
        AdicionarBotao("Construir", "Constrói casa ou hotel, respeitando as regras.", Construir);
        AdicionarBotao("Vender", "Demolição estratégica: vende casa ou hotel.", VenderConstrucao);
        AdicionarBotao("Hipotecar", "Hipoteca uma propriedade livre.", Hipotecar);
        AdicionarBotao("Empréstimo", "Abre a gestão de empréstimos.", PedirEmprestimo);
        AdicionarBotao("Falência", "Declara falência se estiver em dívida.", DeclararFalencia);
        AdicionarBotao("Guardar", "F5. Guarda o jogo atual.", GuardarJogo);
        AdicionarBotao("Carregar", "Carrega o jogo guardado.", CarregarJogo);
        AdicionarBotao("Estado", "F2. Lê o estado completo do jogo.", MostrarEstado);
        AdicionarBotao("Estatísticas", "Mostra estatísticas avançadas.", MostrarEstatisticasAvancadas);
        AdicionarBotao("Manual", "F1. Mostra o manual de ajuda.", MostrarManual);
        AdicionarBotao("Usar carta", "F11. Utiliza uma carta de liberta\u00e7\u00e3o da pris\u00e3o.", UsarCartaPrisao);
        AdicionarBotao("Pagar multa", "F12. Paga 50 euros para sair da pris\u00e3o.", PagarMultaPrisao);
        void AjustarAlturaBotoes()
        {
            int larguraDisponivel = Math.Max(
                1,
                _painelBotoes.ClientSize.Width -
                _painelBotoes.Padding.Horizontal - 8);
            int linhas = 1;
            int larguraUsada = 0;
            int alturaLinha = 0;
            foreach (Control controlo in _painelBotoes.Controls)
            {
                int largura = controlo.Width +
                    controlo.Margin.Horizontal;
                alturaLinha = Math.Max(
                    alturaLinha,
                    controlo.Height + controlo.Margin.Vertical);
                if (larguraUsada > 0 &&
                    larguraUsada + largura > larguraDisponivel)
                {
                    linhas++;
                    larguraUsada = 0;
                }
                larguraUsada += largura;
            }
            int altura = linhas * alturaLinha +
                _painelBotoes.Padding.Vertical + 4;
            if (raiz.RowStyles[1].Height != altura)
                raiz.RowStyles[1].Height = altura;
        }
        raiz.SizeChanged += (_, _) => AjustarAlturaBotoes();
        Shown += (_, _) => AjustarAlturaBotoes();

        ConfigurarTextBox(_ultimaMensagem, "Última mensagem", "Última mensagem importante do jogo.");
        raiz.Controls.Add(_ultimaMensagem, 0, 2);
        raiz.SetColumnSpan(_ultimaMensagem, 3);

        ConfigurarTextBox(_menu, "Menu de decisões", "Mostra as opções disponíveis para o jogador.");
        raiz.Controls.Add(_menu, 0, 3);
        raiz.SetColumnSpan(_menu, 3);

        GroupBox grupoTabuleiro = new()
        {
            Text = "Tabuleiro",
            Dock = DockStyle.Fill
        };

        _tabuleiro.Dock = DockStyle.Fill;
        _tabuleiro.FlowDirection = FlowDirection.LeftToRight;
        _tabuleiro.WrapContents = true;
        _tabuleiro.AutoScroll = true;
        _tabuleiro.BackColor = TemaVisual.Fundo;
        _tabuleiro.Padding = new Padding(4);
        _tabuleiro.SizeChanged += (_, _) =>
            UniformizarAlturasTabuleiro();

        TemaVisual.AplicarGrupo(grupoTabuleiro);
        grupoTabuleiro.AccessibleName = grupoTabuleiro.Text;
        grupoTabuleiro.AccessibleDescription = grupoTabuleiro.Text;
        grupoTabuleiro.Margin = new Padding(6);
        grupoTabuleiro.Controls.Add(_tabuleiro);
        raiz.Controls.Add(grupoTabuleiro, 0, 4);

        for (int i = 0; i < 40; i++)
        {
            Button botaoCasa = new()
            {
                Width = 174,
                Height = 160,
                Tag = i,
                TabStop = true,
                AccessibleName = $"Casa {i + 1}",
                AccessibleDescription = "Casa do tabuleiro."
            };

            botaoCasa.Enter += (_, _) => SelecionarCasa((int)botaoCasa.Tag);
            botaoCasa.Click += (_, _) =>
            {
                SelecionarCasa((int)botaoCasa.Tag);
                _descricao.Focus();
                _descricao.SelectAll();
            };

            _botoesCasas.Add(botaoCasa);
            _tabuleiro.Controls.Add(botaoCasa);
        }

        GroupBox grupoDescricao = new()
        {
            Text = "Descrição da casa",
            Dock = DockStyle.Fill
        };

        ConfigurarTextBox(_descricao, "Descrição da casa selecionada", "Informação detalhada da casa selecionada.");
        TemaVisual.AplicarGrupo(grupoDescricao);
        grupoDescricao.AccessibleName = grupoDescricao.Text;
        grupoDescricao.AccessibleDescription = grupoDescricao.Text;
        grupoDescricao.Margin = new Padding(6);
        grupoDescricao.Controls.Add(_descricao);
        raiz.Controls.Add(grupoDescricao, 1, 4);

        GroupBox grupoEstado = new()
        {
            Text = "Estado e estatísticas",
            Dock = DockStyle.Fill
        };

        ConfigurarTextBox(_estado, "Estado do jogo", "Informação completa sobre jogadores, dinheiro, património e estado.");
        TemaVisual.AplicarGrupo(grupoEstado);
        grupoEstado.AccessibleName = grupoEstado.Text;
        grupoEstado.AccessibleDescription = grupoEstado.Text;
        grupoEstado.Margin = new Padding(6);
        grupoEstado.Controls.Add(_estado);
        raiz.Controls.Add(grupoEstado, 2, 4);

        GroupBox grupoHistorico = new()
        {
            Text = "Histórico",
            Dock = DockStyle.Fill
        };

        ConfigurarTextBox(_historico, "Histórico do jogo", "Lista das últimas ações do jogo.");
        TemaVisual.AplicarGrupo(grupoHistorico);
        grupoHistorico.AccessibleName = grupoHistorico.Text;
        grupoHistorico.AccessibleDescription = grupoHistorico.Text;
        grupoHistorico.Margin = new Padding(6);
        grupoHistorico.Controls.Add(_historico);
        raiz.Controls.Add(grupoHistorico, 0, 5);
        raiz.SetColumnSpan(grupoHistorico, 3);
    }

    private void AdicionarBotao(string texto, string descricao, Action acao)
    {
        Button botao = new()
        {
            Text = texto,
            Width = 116,
            Height = 44,
            Margin = new Padding(2),
            AccessibleName = texto,
            AccessibleDescription = descricao,
            AccessibleRole = AccessibleRole.PushButton
        };

        string categoria = texto switch
        {
            "Lançar dados" => "positivo",
            "Sim comprar" => "positivo",
            "Falência" => "critico",
            _ => "normal"
        };
        TemaVisual.AplicarBotao(botao, categoria);
        int larguraTexto = TextRenderer.MeasureText(
            texto,
            botao.Font).Width;
        botao.Width = Math.Max(80, larguraTexto + 24);
        botao.AutoEllipsis = false;
        botao.Click += (_, _) => acao();
        _painelBotoes.Controls.Add(botao);
    }

    private static void ConfigurarTextBox(TextBox caixa, string nomeAcessivel, string descricaoAcessivel)
    {
        caixa.Multiline = true;
        caixa.ReadOnly = true;
        caixa.Dock = DockStyle.Fill;
        caixa.ScrollBars = ScrollBars.Vertical;
        caixa.TabStop = true;
        caixa.AccessibleName = nomeAcessivel;
        caixa.AccessibleDescription = descricaoAcessivel;
        TemaVisual.AplicarCaixaTexto(caixa);
        caixa.Margin = new Padding(6);
    }

    private void CriarAtalhos()
    {
        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.F1)
            {
                MostrarManual();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.F2)
            {
                MostrarEstado();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.F4)
            {
                FocarUltimaMensagem();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.F5)
            {
                GuardarJogo();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.F6)
            {
                _historico.Focus();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.F7)
            {
                if (_botoesCasas.Count > 0)
                    _botoesCasas[0].Focus();

                e.Handled = true;
            }
            else if (e.KeyCode == Keys.F8)
            {
                _descricao.Focus();
                _descricao.SelectAll();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.F9)
            {
                LancarDados();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.F10)
            {
                RepetirUltimoTurno();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.F11)
            {
                UsarCartaPrisao();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.F12)
            {
                PagarMultaPrisao();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Y)
            {
                ResponderCompra(true);
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.N)
            {
                ResponderCompra(false);
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.R)
            {
                RepetirUltimaMensagem();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                if (_painelBotoes.Controls.Count > 0)
                    _painelBotoes.Controls[0].Focus();

                e.Handled = true;
            }
        };
    }

    private void NovoJogo()
    {
        Perfil? perfilExistente = EscolherPerfilExistente();

        if (perfilExistente != null)
        {
            _perfil = perfilExistente;
        }
        else
        {
            CriarPerfilNovo();
        }

        NarradorService.IdiomaVoz = _perfil.IdiomaVoz;
        NarradorService.Ativo = _perfil.VozAutomatica;

        _engine.NovoJogo(_perfil.Nome, _perfil);

        DefinirUltimaMensagem(
            "Novo jogo iniciado." + Environment.NewLine +
            $"Jogador principal: {_perfil.Nome}." + Environment.NewLine +
            $"Jogador 2: {_perfil.NomeJogador2}." + Environment.NewLine +
            $"Jogador 3: {_perfil.NomeJogador3}." + Environment.NewLine +
            $"Modo de jogo: {_perfil.Config.Modo}." + Environment.NewLine +
            $"Desafio: {_perfil.Config.Desafio}." + Environment.NewLine +
            $"Idioma da voz: {_perfil.IdiomaVoz}." + Environment.NewLine +
            "Prima F9 para lançar os dados.");

        AtualizarTudo();
        FocarUltimaMensagem();
    }

    private Perfil? EscolherPerfilExistente()
    {
        List<Perfil> perfis = SaveService.CarregarPerfis();

        if (perfis.Count == 0)
            return null;

        DialogResult usarPerfil = MessageBox.Show(
            "Deseja carregar um perfil existente?",
            "Perfis",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (usarPerfil != DialogResult.Yes)
            return null;

        using Form janela = new()
        {
            Text = "Escolher perfil",
            Width = 500,
            Height = 300,
            StartPosition = FormStartPosition.CenterParent
        };

        ListBox lista = new()
        {
            Left = 20,
            Top = 20,
            Width = 430,
            Height = 170,
            AccessibleName = "Lista de perfis guardados"
        };

        foreach (Perfil perfil in perfis)
            lista.Items.Add(perfil.Nome);

        lista.SelectedIndex = 0;

        Button ok = new()
        {
            Text = "OK",
            Left = 260,
            Top = 210,
            Width = 90,
            DialogResult = DialogResult.OK,
            AccessibleName = "OK"
        };

        Button cancelar = new()
        {
            Text = "Cancelar",
            Left = 360,
            Top = 210,
            Width = 90,
            DialogResult = DialogResult.Cancel,
            AccessibleName = "Cancelar"
        };

        janela.Controls.Add(lista);
        janela.Controls.Add(ok);
        janela.Controls.Add(cancelar);

        janela.AcceptButton = ok;
        janela.CancelButton = cancelar;

        if (janela.ShowDialog(this) == DialogResult.OK && lista.SelectedIndex >= 0)
            return perfis[lista.SelectedIndex];

        return null;
    }

    private void CriarPerfilNovo()
    {
        _perfil = new Perfil();

        _perfil.Nome = PerguntarTexto("Nome do jogador principal:", "Jogador 1");
        _perfil.NomeJogador2 = PerguntarTexto("Nome do segundo jogador ou bot:", "Bot Conservador");
        _perfil.NomeJogador3 = PerguntarTexto("Nome do terceiro jogador ou bot:", "Bot Agressivo");

        _perfil.Config.Modo = EscolherModoJogo();
        _perfil.Config.Desafio = EscolherDesafio();
        _perfil.Config.TurnosMaximos = EscolherTurnosMaximos();

        _perfil.IdiomaVoz = EscolherIdiomaVoz();
        _perfil.VozAutomatica = EscolherSimNao("Deseja ativar narração automática por voz?", "Voz automática");
        _perfil.NarracaoAutomatica = true;

        SaveService.GuardarPerfil(_perfil);
    }

    private ModoJogo EscolherModoJogo()
    {
        DialogResult resultado = MessageBox.Show(
            "Escolha o modo de jogo:" + Environment.NewLine +
            "Sim = modo rápido." + Environment.NewLine +
            "Não = modo clássico." + Environment.NewLine +
            "Cancelar = vitória por património.",
            "Modo de jogo",
            MessageBoxButtons.YesNoCancel,
            MessageBoxIcon.Question);

        if (resultado == DialogResult.Yes)
            return ModoJogo.Rapido;

        if (resultado == DialogResult.Cancel)
            return ModoJogo.Patrimonio;

        return ModoJogo.Classico;
    }

    private Desafio EscolherDesafio()
    {
        return EscolherSimNao(
            "Deseja ativar o desafio sem hotéis?",
            "Desafio")
            ? Desafio.SemHoteis
            : Desafio.Nenhum;
    }

    private int EscolherTurnosMaximos()
    {
        string texto = PerguntarTexto(
            "Número máximo de turnos para modo rápido:",
            "30");

        if (int.TryParse(texto, out int turnos) && turnos > 0)
            return turnos;

        return 30;
    }

    private string EscolherIdiomaVoz()
    {
        DialogResult resultado = MessageBox.Show(
            "Escolha o idioma da voz:" + Environment.NewLine +
            "Sim = Português de Portugal." + Environment.NewLine +
            "Não = Português do Brasil.",
            "Idioma da voz",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        return resultado == DialogResult.Yes ? "pt-PT" : "pt-BR";
    }

    private bool EscolherSimNao(string pergunta, string titulo)
    {
        DialogResult resultado = MessageBox.Show(
            pergunta,
            titulo,
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        return resultado == DialogResult.Yes;
    }

    private bool PodeAcaoHumana()
    {
        return _engine.Estado.Jogadores.Count > 0 &&
            !_engine.Estado.JogoTerminado &&
            !_engine.JogadorAtual.Falido &&
            !_engine.JogadorAtual.IsBot;
    }
    private bool PodeLancarDados()
    {
        return _engine.Estado.Jogadores.Count > 0 &&
            !_engine.Estado.JogoTerminado &&
            !_engine.Estado.CompraPendente &&
            !_engine.Estado.DividaPendente;
    }
    private bool ValidarAcaoHumana(
        bool exigeCompra = false,
        bool exigeSemDivida = false)
    {
        if (!PodeAcaoHumana())
        {
            DefinirUltimaMensagem(
                "A\u00e7\u00e3o indispon\u00edvel. Apenas um jogador humano ativo pode executar esta opera\u00e7\u00e3o.");
            FocarUltimaMensagem();
            return false;
        }
        if (exigeCompra && !_engine.Estado.CompraPendente)
        {
            DefinirUltimaMensagem(
                "N\u00e3o existe uma compra pendente.");
            FocarUltimaMensagem();
            return false;
        }
        if (exigeSemDivida && _engine.Estado.DividaPendente)
        {
            DefinirUltimaMensagem(
                "Resolva primeiro a d\u00edvida pendente.");
            FocarUltimaMensagem();
            return false;
        }
        return true;
    }
    private bool PodeEscolherLibertacaoInterface()
    {
        return PodeAcaoHumana() &&
            _engine.JogadorAtual.Preso &&
            !_engine.Estado.CompraPendente &&
            !_engine.Estado.DividaPendente;
    }
    private bool PodeUsarCartaPrisao()
    {
        return PodeEscolherLibertacaoInterface() &&
            _engine.JogadorAtual.CartasSairPrisao > 0;
    }
    private bool PodePagarMultaPrisao()
    {
        return PodeEscolherLibertacaoInterface() &&
            _engine.JogadorAtual.Dinheiro >= 50;
    }
    private void UsarCartaPrisao()
    {
        if (!PodeUsarCartaPrisao())
        {
            DefinirUltimaMensagem(
                "N\u00e3o pode utilizar uma carta de liberta\u00e7\u00e3o neste momento.");
            FocarUltimaMensagem();
            return;
        }
        ExecutarAcao(() => _engine.UsarCartaSairPrisao());
    }
    private void PagarMultaPrisao()
    {
        if (!PodePagarMultaPrisao())
        {
            DefinirUltimaMensagem(
                "N\u00e3o pode pagar a multa da pris\u00e3o neste momento.");
            FocarUltimaMensagem();
            return;
        }
        ExecutarAcao(() => _engine.PagarMultaPrisao());
    }
    private void AtualizarPermissoesInterface()
    {
        bool humano = PodeAcaoHumana();
        foreach (Button botao in _painelBotoes.Controls.OfType<Button>())
        {
            botao.Enabled = botao.Text switch
            {
                "Lan\u00e7ar dados" => PodeLancarDados(),
                "Sim comprar" => humano && _engine.Estado.CompraPendente,
                "N\u00e3o comprar" => humano && _engine.Estado.CompraPendente,
                "Construir" => humano && !_engine.Estado.DividaPendente,
                "Vender" => humano,
                "Hipotecar" => humano,
                "Empr\u00e9stimo" => humano,
                "Fal\u00eancia" => humano,
                "Usar carta" => PodeUsarCartaPrisao(),
                "Pagar multa" => PodePagarMultaPrisao(),
                _ => true
            };
        }
    }
    private void LancarDados()
    {
        if (!PodeLancarDados())
        {
            DefinirUltimaMensagem(
                "N\u00e3o \u00e9 poss\u00edvel lan\u00e7ar os dados neste momento. Consulte o menu de decis\u00f5es.");
            FocarUltimaMensagem();
            return;
        }
        _ultimoTurno.Clear();

        int antes = _engine.Estado.Historico.Count;

        _engine.LancarDados();

        List<string> novas = _engine.Estado.Historico.Skip(antes).ToList();
        _ultimoTurno.AddRange(novas);

        AtualizarTudo();

        if (novas.Count > 0)
            DefinirUltimaMensagem(string.Join(Environment.NewLine, novas));

        FocarUltimaMensagem();
    }

    private void ResponderCompra(bool comprar)
    {
        if (!ValidarAcaoHumana(exigeCompra: true))
            return;
        int antes = _engine.Estado.Historico.Count;

        _engine.ResponderCompra(comprar);

        List<string> novas = _engine.Estado.Historico.Skip(antes).ToList();

        AtualizarTudo();

        DefinirUltimaMensagem(
            novas.Count > 0
                ? string.Join(Environment.NewLine, novas)
                : "Não havia compra pendente.");

        FocarUltimaMensagem();
    }

    private void Construir()
    {
        if (!ValidarAcaoHumana(exigeSemDivida: true))
            return;
        ExecutarAcao(() => _engine.Construir());
    }

    private void VenderConstrucao()
    {
        if (!ValidarAcaoHumana())
            return;
        ExecutarAcao(() => _engine.VenderConstrucao());
    }

    private void Hipotecar()
    {
        if (!ValidarAcaoHumana())
            return;
        ExecutarAcao(() => _engine.Hipotecar());
    }

    private void PedirEmprestimo()
    {
        if (!ValidarAcaoHumana())
            return;
        using var janela = new GestaoEmprestimosForm(_engine);
        janela.ShowDialog(this);
        AtualizarTudo();
        FocarUltimaMensagem();
    }
    private void DeclararFalencia()
    {
        if (!ValidarAcaoHumana())
            return;
        int antes = _engine.Estado.Historico.Count;

        _engine.DeclararFalencia();

        List<string> novas = _engine.Estado.Historico.Skip(antes).ToList();

        AtualizarTudo();

        DefinirUltimaMensagem(
            novas.Count > 0
                ? string.Join(Environment.NewLine, novas)
                : "N\u00e3o foi poss\u00edvel confirmar a fal\u00eancia.");

        FocarUltimaMensagem();
    }

    private void ExecutarAcao(Func<bool> acao)
    {
        int antes = _engine.Estado.Historico.Count;

        bool sucesso = acao();

        List<string> novas = _engine.Estado.Historico.Skip(antes).ToList();

        AtualizarTudo();

        if (novas.Count > 0)
            DefinirUltimaMensagem(string.Join(Environment.NewLine, novas));
        else
            DefinirUltimaMensagem(sucesso ? "Ação executada." : "A ação não foi possível.");

        FocarUltimaMensagem();
    }

    private void GuardarJogo()
    {
        _engine.Guardar();
        FocarUltimaMensagem();
    }
    private void CarregarJogo()
    {
        _engine.Carregar();
        FocarUltimaMensagem();
    }

    private void MostrarEstado()
    {
        DefinirUltimaMensagem(_engine.EstadoTexto());
        FocarUltimaMensagem();
    }

    private void MostrarEstatisticasAvancadas()
    {
        DefinirUltimaMensagem(_engine.EstatisticasAvancadas());
        FocarUltimaMensagem();
    }

    private void MostrarManual()
    {
        string manual =
            "Manual do Império Imobiliário Portugal." + Environment.NewLine +
            "F9: lançar dados." + Environment.NewLine +
            "Y: comprar propriedade pendente." + Environment.NewLine +
            "N: não comprar propriedade pendente." + Environment.NewLine +
            "F2: ouvir estado do jogo." + Environment.NewLine +
            "F4: repetir última mensagem." + Environment.NewLine +
            "F5: guardar jogo." + Environment.NewLine +
            "F6: focar histórico." + Environment.NewLine +
            "F7: focar tabuleiro." + Environment.NewLine +
            "F8: focar descrição da casa." + Environment.NewLine +
            "F10: repetir último turno." + Environment.NewLine +
            "F11: utilizar carta de liberta\u00e7\u00e3o da pris\u00e3o." + Environment.NewLine +
            "F12: pagar 50 euros para sair da pris\u00e3o." + Environment.NewLine +
            "R: repetir última mensagem." + Environment.NewLine +
            "" + Environment.NewLine +
            "GEST\u00c3O FINANCEIRA" + Environment.NewLine +
            "O bot\u00e3o Empr\u00e9stimo abre a janela de gest\u00e3o financeira." + Environment.NewLine +
            "Pode consultar o saldo, o banco e os empr\u00e9stimos ativos." + Environment.NewLine +
            "Pode pedir um empr\u00e9stimo indicando o valor pretendido." + Environment.NewLine +
            "Os juros s\u00e3o de 10% sobre o capital em d\u00edvida, com intervalo de cinco turnos." + Environment.NewLine +
            "Os juros cobrados n\u00e3o aumentam o capital do empr\u00e9stimo." + Environment.NewLine +
            "Pode selecionar um empr\u00e9stimo e amortizar parte do capital." + Environment.NewLine +
            "Pode tamb\u00e9m liquidar integralmente um empr\u00e9stimo." + Environment.NewLine +
            "O reembolso exige saldo suficiente." + Environment.NewLine +
            "Utilize Tab e Shift+Tab para navegar na janela e Escape para fechar." + Environment.NewLine +
            "" + Environment.NewLine +
            "REGRAS DO BANCO" + Environment.NewLine +
            "No modo de banco limitado, os empr\u00e9stimos, hipotecas e vendas de constru\u00e7\u00f5es dependem dos fundos dispon\u00edveis." + Environment.NewLine +
            "Os pr\u00e9mios podem ser pagos parcialmente quando faltam fundos." + Environment.NewLine +
            "Excecionalmente, o banco limitado tamb\u00e9m pode apresentar saldo negativo ao assumir perdas resultantes da fal\u00eancia de um jogador." + Environment.NewLine +
            "No modo de banco ilimitado, o saldo contabil\u00edstico do banco pode ficar negativo." + Environment.NewLine +
            "" + Environment.NewLine +
            "CONSTRU\u00c7\u00d5ES E HIPOTECAS" + Environment.NewLine +
            "As constru\u00e7\u00f5es respeitam as regras do grupo de propriedades e a configura\u00e7\u00e3o da partida." + Environment.NewLine +
            "Pode vender constru\u00e7\u00f5es e hipotecar propriedades eleg\u00edveis para recuperar dinheiro." + Environment.NewLine +
            "Se estiver em d\u00edvida, resolva a situa\u00e7\u00e3o antes de continuar a jogar." + Environment.NewLine +
            "" + Environment.NewLine +
            "MODOS DE JOGO" + Environment.NewLine +
            "O jogo inclui modo cl\u00e1ssico, modo r\u00e1pido, vit\u00f3ria por patrim\u00f3nio, desafio sem hot\u00e9is, advers\u00e1rios autom\u00e1ticos e m\u00faltiplos perfis.";

        DefinirUltimaMensagem(manual);
        FocarUltimaMensagem();
    }

    private void RepetirUltimaMensagem()
    {
        FocarUltimaMensagem();

        if (_perfil.VozAutomatica)
            NarradorService.Falar(_ultimaMensagem.Text);
    }

    private void RepetirUltimoTurno()
    {
        string texto = _ultimoTurno.Count == 0
            ? "Ainda não existe último turno."
            : string.Join(Environment.NewLine, _ultimoTurno);

        DefinirUltimaMensagem(texto);
        FocarUltimaMensagem();
    }

    private void ReceberMensagem(string mensagem)
    {
        DefinirUltimaMensagem(mensagem);
    }

    private void DefinirUltimaMensagem(string texto)
    {
        _ultimaMensagem.Text = texto;
        _ultimaMensagem.AccessibleDescription = texto.Replace(Environment.NewLine, " ");

        if (_perfil.VozAutomatica)
            NarradorService.Falar(texto);
    }

    private void FocarUltimaMensagem()
    {
        _ultimaMensagem.Focus();
        _ultimaMensagem.SelectionStart = 0;
        _ultimaMensagem.SelectionLength = _ultimaMensagem.Text.Length;
    }

    private void AtualizarTudo()
    {
        if (_engine.Estado.Tabuleiro.Count == 0)
            return;

        AtualizarTabuleiro();

        _estado.Text = _engine.EstadoTexto();

        _historico.Text = string.Join(
            Environment.NewLine,
            _engine.Estado.Historico.TakeLast(150));
        if (!_historico.Focused)
        {
            _historico.SelectionStart = _historico.TextLength;
            _historico.SelectionLength = 0;
            _historico.ScrollToCaret();
        }

        AtualizarPermissoesInterface();
        AtualizarMenu();
        _menu.AccessibleDescription =
            _menu.Text.Replace(Environment.NewLine, " ");

        SelecionarCasa(_engine.JogadorAtual.Posicao);
    }

    private static Color ObterCorGrupoTabuleiro(GrupoCor grupo)
    {
        return grupo switch
        {
            GrupoCor.Castanho => Color.FromArgb(121, 85, 72),
            GrupoCor.AzulClaro => Color.FromArgb(2, 132, 199),
            GrupoCor.Rosa => Color.FromArgb(190, 24, 93),
            GrupoCor.Laranja => Color.FromArgb(194, 65, 12),
            GrupoCor.Vermelho => Color.FromArgb(185, 28, 28),
            GrupoCor.Amarelo => Color.FromArgb(161, 98, 7),
            GrupoCor.Verde => Color.FromArgb(21, 128, 61),
            GrupoCor.AzulEscuro => Color.FromArgb(30, 64, 175),
            _ => TemaVisual.Contorno
        };
    }
    private void AtualizarTabuleiro()
    {
        for (int i = 0; i < _botoesCasas.Count; i++)
        {
            if (i >= _engine.Estado.Tabuleiro.Count)
            {
                _botoesCasas[i].Visible = false;
                continue;
            }

            Casa casa = _engine.Estado.Tabuleiro[i];

            string dono = casa.Dono == null
                ? "Sem dono"
                : _engine.Estado.Jogadores[casa.Dono.Value].Nome;

            string jogadoresAqui = string.Join(", ",
                _engine.Estado.Jogadores
                    .Where(j => j.Posicao == i && !j.Falido)
                    .Select(j => j.Nome));

            _botoesCasas[i].Visible = true;
            bool posicaoAtual = _engine.JogadorAtual.Posicao == i;
            TemaVisual.AplicarCasa(
                _botoesCasas[i],
                ObterCorGrupoTabuleiro(casa.Grupo),
                posicaoAtual);

            Button botao = _botoesCasas[i];
            List<string> linhas = new()
            {
                $"{i + 1}. {casa.Nome}"
            };
            if (posicaoAtual)
                linhas.Insert(0, "Posi\u00e7\u00e3o atual");
            if (casa.Compravel)
            {
                if (casa.Preco > 0)
                    linhas.Add($"Pre\u00e7o: {casa.Preco} \u20ac");
                linhas.Add(casa.Dono == null
                    ? "Sem dono"
                    : $"Dono: {dono}");
            }
            string construcao = casa.Hotel
                ? "Hotel"
                : casa.Casas > 0
                    ? $"Casas: {casa.Casas}"
                    : "";
            if (!string.IsNullOrEmpty(construcao))
                linhas.Add(construcao);
            if (casa.Hipotecada)
                linhas.Add("HIPOTECADA");
            if (!string.IsNullOrWhiteSpace(jogadoresAqui))
                linhas.Add("Aqui: " + jogadoresAqui);
            botao.Text = string.Join(
                Environment.NewLine, linhas);
            botao.AutoEllipsis = false;
            Size tamanhoTexto = TextRenderer.MeasureText(
                botao.Text,
                botao.Font,
                new Size(Math.Max(40, botao.Width - 24), 10000),
                TextFormatFlags.WordBreak |
                TextFormatFlags.NoPrefix);
            botao.Height = Math.Max(
                110, tamanhoTexto.Height + 32);
            botao.AccessibleName =
                $"Casa {i + 1}, {casa.Nome}" +
                (posicaoAtual
                    ? ", posi\u00e7\u00e3o do jogador atual"
                    : "") +
                (!string.IsNullOrEmpty(construcao)
                    ? ", " + construcao
                    : "") +
                (casa.Hipotecada
                    ? ", hipotecada"
                    : "");
            _botoesCasas[i].AccessibleDescription = _engine.DescreverCasa(i).Replace(Environment.NewLine, " ");
        }
        UniformizarAlturasTabuleiro();
    }

    private bool _aUniformizarTabuleiro;
    private void UniformizarAlturasTabuleiro()
    {
        if (_aUniformizarTabuleiro)
            return;
        int quantidade = Math.Min(
            _botoesCasas.Count,
            _engine.Estado.Tabuleiro.Count);
        if (quantidade == 0 ||
            _tabuleiro.ClientSize.Width <= 0)
            return;
        _aUniformizarTabuleiro = true;
        _tabuleiro.SuspendLayout();
        try
        {
            List<Button> linha = new();
            int larguraDisponivel = Math.Max(
                1,
                _tabuleiro.ClientSize.Width -
                _tabuleiro.Padding.Horizontal -
                (_tabuleiro.VerticalScroll.Visible
                    ? 0
                    : SystemInformation.VerticalScrollBarWidth));
            int larguraOcupada = 0;
            foreach (Button b in _botoesCasas)
                _tabuleiro.SetFlowBreak(b, false);
            void AjustarLinha(bool quebrar)
            {
                if (linha.Count == 0)
                    return;
                int altura = linha.Max(b => b.Height);
                foreach (Button b in linha)
                    b.Height = altura;
                if (quebrar)
                    _tabuleiro.SetFlowBreak(
                        linha[linha.Count - 1], true);
                linha.Clear();
            }
            for (int i = 0; i < quantidade; i++)
            {
                Button b = _botoesCasas[i];
                Size tamanho = TextRenderer.MeasureText(
                    b.Text,
                    b.Font,
                    new Size(
                        Math.Max(40, b.Width - 24),
                        10000),
                    TextFormatFlags.WordBreak |
                    TextFormatFlags.NoPrefix);
                b.Height = Math.Max(
                    110, tamanho.Height + 32);
                int largura =
                    b.Width + b.Margin.Horizontal;
                if (linha.Count > 0 &&
                    larguraOcupada + largura >
                    larguraDisponivel)
                {
                    AjustarLinha(true);
                    larguraOcupada = 0;
                }
                linha.Add(b);
                larguraOcupada += largura;
            }
            AjustarLinha(false);
        }
        finally
        {
            try
            {
                _tabuleiro.ResumeLayout(true);
            }
            finally
            {
                _aUniformizarTabuleiro = false;
            }
        }
    }
    private void AtualizarMenu()
    {
        if (_engine.Estado.JogoTerminado)
        {
            _menu.Text =
                "Jogo terminado." + Environment.NewLine +
                $"Vencedor: {_engine.Estado.Vencedor}." + Environment.NewLine +
                "Pode consultar as estat\u00edsticas ou iniciar um novo jogo.";
            return;
        }
        if (!PodeAcaoHumana())
        {
            _menu.Text =
                "Modo de acompanhamento da partida." + Environment.NewLine +
                "As decis\u00f5es dos bots s\u00e3o autom\u00e1ticas." + Environment.NewLine +
                "As a\u00e7\u00f5es manuais est\u00e3o indispon\u00edveis." + Environment.NewLine +
                (PodeLancarDados()
                    ? "F9 - Continuar a partida."
                    : "N\u00e3o \u00e9 poss\u00edvel avan\u00e7ar neste momento.") + Environment.NewLine +
                "F2 - Estado do jogo." + Environment.NewLine +
                "F7 - Tabuleiro." + Environment.NewLine +
                "F8 - Descri\u00e7\u00e3o da casa.";
            return;
        }
        if (_engine.Estado.CompraPendente)
        {
            Casa casa = _engine.CasaAtual;
            _menu.Text =
                "Compra pendente:" + Environment.NewLine +
                $"Comprar {casa.Nome} por {casa.Preco} euros." + Environment.NewLine +
                $"Renda: {casa.Renda} euros." + Environment.NewLine +
                "Y - Sim, comprar." + Environment.NewLine +
                "N - N\u00e3o comprar.";
            return;
        }
        if (_engine.Estado.DividaPendente)
        {
            _menu.Text =
                "Est\u00e1 em d\u00edvida:" + Environment.NewLine +
                "Use uma das op\u00e7\u00f5es dispon\u00edveis:" + Environment.NewLine +
                "Vender constru\u00e7\u00e3o." + Environment.NewLine +
                "Hipotecar propriedade." + Environment.NewLine +
                "Pedir empr\u00e9stimo." + Environment.NewLine +
                "Declarar fal\u00eancia.";
            return;
        }
        if (_engine.JogadorAtual.Preso)
        {
            _menu.Text =
                "Est\u00e1 na pris\u00e3o." + Environment.NewLine +
                $"Cartas de liberta\u00e7\u00e3o: {_engine.JogadorAtual.CartasSairPrisao}." + Environment.NewLine +
                (PodeUsarCartaPrisao()
                    ? "F11 - Utilizar carta de liberta\u00e7\u00e3o."
                    : "F11 - Sem cartas dispon\u00edveis.") + Environment.NewLine +
                (PodePagarMultaPrisao()
                    ? "F12 - Pagar multa de 50 euros."
                    : "F12 - Saldo insuficiente para pagar a multa.") + Environment.NewLine +
                "F9 - Tentar sair com dados iguais." + Environment.NewLine +
                "F2 - Estado do jogo.";
            return;
        }
        _menu.Text =
            "Menu de decis\u00f5es:" + Environment.NewLine +
            "F9 - Lan\u00e7ar dados." + Environment.NewLine +
            "F2 - Estado do jogo." + Environment.NewLine +
            "F7 - Tabuleiro." + Environment.NewLine +
            "F8 - Descri\u00e7\u00e3o da casa." + Environment.NewLine +
            "F1 - Manual." + Environment.NewLine +
            "R - Repetir \u00faltima mensagem.";
    }

    private void SelecionarCasa(int indice)
    {
        if (indice < 0 || indice >= _engine.Estado.Tabuleiro.Count)
            return;

        string descricao = _engine.DescreverCasa(indice);

        _descricao.Text = descricao;
        _descricao.AccessibleDescription = descricao.Replace(Environment.NewLine, " ");
    }

    private string PerguntarTexto(string pergunta, string valorPadrao)
    {
        using Form janela = new()
        {
            Text = pergunta,
            Width = 480,
            Height = 180,
            StartPosition = FormStartPosition.CenterParent
        };

        TextBox caixa = new()
        {
            Left = 20,
            Top = 25,
            Width = 420,
            Text = valorPadrao,
            AccessibleName = pergunta
        };

        Button ok = new()
        {
            Text = "OK",
            Left = 250,
            Top = 85,
            Width = 85,
            DialogResult = DialogResult.OK,
            AccessibleName = "OK"
        };

        Button cancelar = new()
        {
            Text = "Cancelar",
            Left = 345,
            Top = 85,
            Width = 95,
            DialogResult = DialogResult.Cancel,
            AccessibleName = "Cancelar"
        };

        janela.Controls.Add(caixa);
        janela.Controls.Add(ok);
        janela.Controls.Add(cancelar);

        janela.AcceptButton = ok;
        janela.CancelButton = cancelar;

        DialogResult resultado = janela.ShowDialog(this);

        if (resultado == DialogResult.OK && !string.IsNullOrWhiteSpace(caixa.Text))
            return caixa.Text.Trim();

        return valorPadrao;
    }
}