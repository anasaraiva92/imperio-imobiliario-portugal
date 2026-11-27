using MonopolioPortugalFinal.Core;
class Program
{
    static int total;
    static int aprovados;
    static int falhados;
    static void Teste(string nome, Func<bool> executar)
    {
        total++;
        try
        {
            if (executar())
            {
                aprovados++;
                Console.WriteLine("PASS: " + nome);
            }
            else
            {
                falhados++;
                Console.WriteLine("FAIL: " + nome);
            }
        }
        catch (Exception ex)
        {
            falhados++;
            Console.WriteLine("ERRO: " + nome + " - " + ex.Message);
        }
    }
    static Casa Propriedade(string nome, GrupoCor grupo = GrupoCor.Castanho)
    {
        return new Casa
        {
            Nome = nome,
            Tipo = TipoCasa.Propriedade,
            Grupo = grupo,
            Dono = 0,
            Preco = 100,
            Renda = 10
        };
    }
    static JogoEngine Criar()
    {
        var estado = new EstadoJogo();
        estado.Configuracao.ConstrucaoEquilibradaObrigatoria = true;
        estado.Configuracao.PermitirHipotecas = true;
        estado.Configuracao.Desafio = Desafio.Nenhum;
        estado.Configuracao.Modo = ModoJogo.Classico;
        estado.Jogadores.Add(new Jogador
        {
            Nome = "HumanoTeste",
            Tipo = TipoJogador.Humano,
            Dinheiro = 5000
        });
        estado.Jogadores.Add(new Jogador
        {
            Nome = "BotTeste",
            Tipo = TipoJogador.BotConservador,
            Dinheiro = 1500
        });
        estado.Tabuleiro.Add(Propriedade("A"));
        estado.Tabuleiro.Add(Propriedade("B"));
        var motor = new JogoEngine();
        motor.AplicarEstado(estado);
        return motor;
    }
    static bool Pode(JogoEngine m, int indice = 0)
    {
        return MotorRegras.PodeConstruir(
            m.Estado, 0, m.Estado.Tabuleiro[indice], out _);
    }
    static int Main()
    {
        Teste("01 - Grupo completo permite construir", () =>
        {
            return Pode(Criar());
        });
        Teste("02 - Grupo incompleto impede construir", () =>
        {
            var m = Criar();
            m.Estado.Tabuleiro[1].Dono = 1;
            return !Pode(m);
        });
        Teste("03 - Propriedade de outro jogador bloqueada", () =>
        {
            var m = Criar();
            m.Estado.Tabuleiro[0].Dono = 1;
            return !Pode(m);
        });
        Teste("04 - Propriedade hipotecada bloqueada", () =>
        {
            var m = Criar();
            m.Estado.Tabuleiro[0].Hipotecada = true;
            return !Pode(m);
        });
        Teste("05 - Hipoteca noutra propriedade do grupo bloqueia", () =>
        {
            var m = Criar();
            m.Estado.Tabuleiro[1].Hipotecada = true;
            return !Pode(m);
        });
        Teste("06 - Construcao desequilibrada bloqueada", () =>
        {
            var m = Criar();
            m.Estado.Tabuleiro[0].Casas = 1;
            return !Pode(m);
        });
        Teste("07 - Propriedade menos desenvolvida permitida", () =>
        {
            var m = Criar();
            m.Estado.Tabuleiro[0].Casas = 1;
            return Pode(m, 1);
        });
        Teste("08 - Banco sem casas impede construir", () =>
        {
            var m = Criar();
            m.Estado.CasasBanco = 0;
            return !Pode(m);
        });
        Teste("09 - Banco sem hoteis impede hotel", () =>
        {
            var m = Criar();
            m.Estado.Tabuleiro[0].Casas = 4;
            m.Estado.Tabuleiro[1].Casas = 4;
            m.Estado.HoteisBanco = 0;
            return !Pode(m);
        });
        Teste("10 - Desafio sem hoteis respeitado", () =>
        {
            var m = Criar();
            m.Estado.Configuracao.Desafio = Desafio.SemHoteis;
            m.Estado.Tabuleiro[0].Casas = 4;
            m.Estado.Tabuleiro[1].Casas = 4;
            return !Pode(m);
        });
        Teste("11 - Construcao de casa e movimento financeiro", () =>
        {
            var m = Criar();
            return m.Construir()
                && m.Estado.Tabuleiro[0].Casas == 1
                && m.Estado.CasasBanco == 31
                && m.JogadorAtual.Dinheiro == 4950
                && m.Estado.Banco == 50050;
        });
        Teste("12 - Dinheiro insuficiente impede construir", () =>
        {
            var m = Criar();
            m.JogadorAtual.Dinheiro = 20;
            return !m.Construir()
                && m.Estado.CasasBanco == 32
                && m.JogadorAtual.Dinheiro == 20;
        });
        Teste("13 - Duas construcoes equilibradas", () =>
        {
            var m = Criar();
            return m.Construir()
                && m.Construir()
                && m.Estado.Tabuleiro.All(c => c.Casas == 1)
                && m.Estado.CasasBanco == 30;
        });
        Teste("14 - Conversao de quatro casas em hotel", () =>
        {
            var m = Criar();
            m.Estado.Tabuleiro[0].Casas = 4;
            m.Estado.Tabuleiro[1].Casas = 4;
            m.Estado.CasasBanco = 24;
            return m.Construir()
                && m.Estado.Tabuleiro[0].Hotel
                && m.Estado.Tabuleiro[0].Casas == 0
                && m.Estado.CasasBanco == 28
                && m.Estado.HoteisBanco == 11
                && m.JogadorAtual.Dinheiro == 4950;
        });
        Teste("15 - Venda de casa e movimento financeiro", () =>
        {
            var m = Criar();
            m.Estado.Tabuleiro[0].Casas = 1;
            m.Estado.CasasBanco = 31;
            return m.VenderConstrucao()
                && m.Estado.Tabuleiro[0].Casas == 0
                && m.Estado.CasasBanco == 32
                && m.JogadorAtual.Dinheiro == 5025
                && m.Estado.Banco == 49975;
        });
        Teste("16 - Venda equilibrada escolhe mais casas", () =>
        {
            var m = Criar();
            m.Estado.Tabuleiro[0].Casas = 1;
            m.Estado.Tabuleiro[1].Casas = 2;
            return m.VenderConstrucao()
                && m.Estado.Tabuleiro[0].Casas == 1
                && m.Estado.Tabuleiro[1].Casas == 1;
        });
        Teste("17 - Venda de hotel devolve quatro casas", () =>
        {
            var m = Criar();
            m.Estado.Tabuleiro[0].Hotel = true;
            m.Estado.Tabuleiro[1].Casas = 4;
            m.Estado.CasasBanco = 28;
            m.Estado.HoteisBanco = 11;
            return m.VenderConstrucao()
                && !m.Estado.Tabuleiro[0].Hotel
                && m.Estado.Tabuleiro[0].Casas == 4
                && m.Estado.CasasBanco == 24
                && m.Estado.HoteisBanco == 12
                && m.JogadorAtual.Dinheiro == 5025
                && m.Estado.Banco == 49975;
        });
        Teste("18 - Hotel nao pode ser vendido sem quatro casas", () =>
        {
            var m = Criar();
            m.Estado.Tabuleiro[0].Hotel = true;
            m.Estado.Tabuleiro[1].Hotel = true;
            m.Estado.CasasBanco = 3;
            m.Estado.HoteisBanco = 10;
            return !m.VenderConstrucao()
                && m.Estado.Tabuleiro[0].Hotel
                && m.Estado.CasasBanco == 3
                && m.Estado.HoteisBanco == 10
                && m.JogadorAtual.Dinheiro == 5000;
        });
        Teste("19 - Sem construcoes nao existe venda", () =>
        {
            return !Criar().VenderConstrucao();
        });
        Teste("20 - Hipoteca elimina renda", () =>
        {
            var m = Criar();
            var c = m.Estado.Tabuleiro[0];
            c.Hipotecada = true;
            return MotorRegras.CalcularRenda(c) == 0;
        });
        Teste("21 - Renda com quatro casas", () =>
        {
            var m = Criar();
            var c = m.Estado.Tabuleiro[0];
            c.Casas = 4;
            return MotorRegras.CalcularRenda(c) == 50;
        });
        Teste("22 - Renda com hotel", () =>
        {
            var m = Criar();
            var c = m.Estado.Tabuleiro[0];
            c.Hotel = true;
            return MotorRegras.CalcularRenda(c) == 80;
        });
        Teste("23 - Selecionar alternativa valida para construir", () =>
        {
            var m = Criar();
            m.Estado.Tabuleiro.Insert(
                0, Propriedade("Grupo incompleto", GrupoCor.Rosa));
            var outra = Propriedade("Outra rosa", GrupoCor.Rosa);
            outra.Dono = 1;
            m.Estado.Tabuleiro.Add(outra);
            return m.Construir()
                && m.Estado.Tabuleiro[0].Casas == 0
                && m.Estado.Tabuleiro[1].Casas == 1;
        });
        Teste("24 - Impedir hipoteca em grupo com construcoes", () =>
        {
            var m = Criar();
            m.Estado.Tabuleiro[1].Casas = 1;
            return !m.Hipotecar()
                && !m.Estado.Tabuleiro[0].Hipotecada;
        });
        Teste("25 - Jogador falido nao pode construir", () =>
        {
            var m = Criar();
            m.JogadorAtual.Falido = true;
            return !m.Construir();
        });
        Teste("26 - Jogo terminado impede venda", () =>
        {
            var m = Criar();
            m.Estado.Tabuleiro[0].Casas = 1;
            m.Estado.JogoTerminado = true;
            return !m.VenderConstrucao();
        });
        Console.WriteLine();
        Console.WriteLine("===== RESULTADOS DOS TESTES =====");
        Console.WriteLine("Total: " + total);
        Console.WriteLine("Aprovados: " + aprovados);
        Console.WriteLine("Falhados: " + falhados);
        return falhados == 0 ? 0 : 1;
    }
}