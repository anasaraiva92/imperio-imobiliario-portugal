namespace MonopolioPortugalFinal.Core;

/// <summary>
/// Responsável por criar tabuleiros (pode ser expandido para JSON no futuro)
/// </summary>
public static class TabuleiroFactory
{
    public static List<Casa> CriarTabuleiroPortugal()
    {
        return new List<Casa>
        {
            // 0
            new Casa { Nome = "Partida", Tipo = TipoCasa.Inicio },

            // Castanho
            new Casa { Nome = "Bragança", Tipo = TipoCasa.Propriedade, Grupo = GrupoCor.Castanho, Preco = 60, Renda = 20 },
            new Casa { Nome = "Sorte", Tipo = TipoCasa.Sorte },
            new Casa { Nome = "Vila Real", Tipo = TipoCasa.Propriedade, Grupo = GrupoCor.Castanho, Preco = 60, Renda = 25 },

            new Casa { Nome = "Imposto", Tipo = TipoCasa.Imposto },

            // Azul claro
            new Casa { Nome = "Braga", Tipo = TipoCasa.Propriedade, Grupo = GrupoCor.AzulClaro, Preco = 100, Renda = 35 },
            new Casa { Nome = "Guimarães", Tipo = TipoCasa.Propriedade, Grupo = GrupoCor.AzulClaro, Preco = 100, Renda = 40 },
            new Casa { Nome = "Caixa", Tipo = TipoCasa.Caixa },
            new Casa { Nome = "Viana do Castelo", Tipo = TipoCasa.Propriedade, Grupo = GrupoCor.AzulClaro, Preco = 120, Renda = 45 },

            new Casa { Nome = "Prisão", Tipo = TipoCasa.Prisao },

            // Rosa
            new Casa { Nome = "Aveiro", Tipo = TipoCasa.Propriedade, Grupo = GrupoCor.Rosa, Preco = 140, Renda = 50 },
            new Casa { Nome = "Sorte", Tipo = TipoCasa.Sorte },
            new Casa { Nome = "Coimbra", Tipo = TipoCasa.Propriedade, Grupo = GrupoCor.Rosa, Preco = 140, Renda = 55 },
            new Casa { Nome = "Leiria", Tipo = TipoCasa.Propriedade, Grupo = GrupoCor.Rosa, Preco = 160, Renda = 60 },

            new Casa { Nome = "Imposto Luxo", Tipo = TipoCasa.Imposto },

            // Laranja
            new Casa { Nome = "Santarém", Tipo = TipoCasa.Propriedade, Grupo = GrupoCor.Laranja, Preco = 180, Renda = 70 },
            new Casa { Nome = "Caixa", Tipo = TipoCasa.Caixa },
            new Casa { Nome = "Lisboa", Tipo = TipoCasa.Propriedade, Grupo = GrupoCor.Laranja, Preco = 200, Renda = 80 },
            new Casa { Nome = "Setúbal", Tipo = TipoCasa.Propriedade, Grupo = GrupoCor.Laranja, Preco = 200, Renda = 85 },

            new Casa { Nome = "Parque Livre", Tipo = TipoCasa.ParqueGratis },

            // Vermelho
            new Casa { Nome = "Évora", Tipo = TipoCasa.Propriedade, Grupo = GrupoCor.Vermelho, Preco = 220, Renda = 90 },
            new Casa { Nome = "Sorte", Tipo = TipoCasa.Sorte },
            new Casa { Nome = "Beja", Tipo = TipoCasa.Propriedade, Grupo = GrupoCor.Vermelho, Preco = 220, Renda = 95 },
            new Casa { Nome = "Portalegre", Tipo = TipoCasa.Propriedade, Grupo = GrupoCor.Vermelho, Preco = 240, Renda = 100 },

            new Casa { Nome = "Vai para Prisão", Tipo = TipoCasa.VaiParaPrisao },

            // Amarelo
            new Casa { Nome = "Faro", Tipo = TipoCasa.Propriedade, Grupo = GrupoCor.Amarelo, Preco = 260, Renda = 110 },
            new Casa { Nome = "Loulé", Tipo = TipoCasa.Propriedade, Grupo = GrupoCor.Amarelo, Preco = 260, Renda = 115 },
            new Casa { Nome = "Caixa", Tipo = TipoCasa.Caixa },
            new Casa { Nome = "Albufeira", Tipo = TipoCasa.Propriedade, Grupo = GrupoCor.Amarelo, Preco = 280, Renda = 120 },

            new Casa { Nome = "Imposto", Tipo = TipoCasa.Imposto },

            // Verde
            new Casa { Nome = "Funchal", Tipo = TipoCasa.Propriedade, Grupo = GrupoCor.Verde, Preco = 300, Renda = 130 },
            new Casa { Nome = "Sorte", Tipo = TipoCasa.Sorte },
            new Casa { Nome = "Ponta Delgada", Tipo = TipoCasa.Propriedade, Grupo = GrupoCor.Verde, Preco = 300, Renda = 135 },
            new Casa { Nome = "Horta", Tipo = TipoCasa.Propriedade, Grupo = GrupoCor.Verde, Preco = 320, Renda = 140 },

            new Casa { Nome = "Parque Livre", Tipo = TipoCasa.ParqueGratis },

            // Azul escuro
            new Casa { Nome = "Porto", Tipo = TipoCasa.Propriedade, Grupo = GrupoCor.AzulEscuro, Preco = 350, Renda = 150 },
            new Casa { Nome = "Sorte", Tipo = TipoCasa.Sorte },
            new Casa { Nome = "Lisboa Premium", Tipo = TipoCasa.Propriedade, Grupo = GrupoCor.AzulEscuro, Preco = 400, Renda = 170 }
        };
    }
}