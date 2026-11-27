# Império Imobiliário Portugal
[English version](README.en.md)
Jogo de tabuleiro digital para Windows, inspirado nos jogos de negociação imobiliária, desenvolvido em C# com Windows Forms.
O projeto teve origem num trabalho académico e foi posteriormente recuperado, modernizado e submetido a testes automatizados.
O seu principal objetivo é proporcionar uma experiência de jogo inclusiva, com especial atenção às pessoas cegas ou com baixa visão.
## Funcionalidades
- Tabuleiro com 30 casas inspiradas em Portugal.
- Jogador humano e adversários controlados pelo computador.
- Estratégias conservadora e agressiva.
- Compra de propriedades e cobrança de rendas.
- Construção e venda de casas e hotéis.
- Gestão de hipotecas.
- Empréstimos, juros, amortizações e liquidações.
- Banco limitado ou ilimitado.
- Cartas de Sorte e Caixa.
- Sistema de prisão e cartas de libertação.
- Modos de vitória clássico, rápido e por património.
- Gestão de dívidas e falências.
- Gravação e carregamento de partidas.
- Histórico de acontecimentos e registos técnicos.
- Manual de utilização integrado.
## Acessibilidade
- Navegação através do teclado.
- Atalhos para as principais operações.
- Nomes e descrições acessíveis nos controlos.
- Informação textual sobre o estado da partida.
- Narração através da síntese de voz do Windows.
- Compatibilidade funcional testada com o NVDA.
- Atenção ao contraste e à legibilidade.
- Janela acessível de gestão de empréstimos.
A utilização do NVDA não é obrigatória para jogar.
## Tecnologias
- C#
- .NET 8
- Windows Forms
- System.Speech
- JSON
- PowerShell
- Git e GitHub
## Arquitetura
| Diretório | Responsabilidade |
| --- | --- |
| Core | Modelos, regras e motor do jogo |
| Services | Persistência, narração e registos técnicos |
| UI | Interface gráfica e acessibilidade |
| Data | Recursos públicos e dados locais |
| Assets | Recursos gráficos |
| Tests | Testes automatizados |
## Requisitos
- Windows.
- SDK do .NET 8 ou versão posterior compatível.
- Runtime do .NET Desktop 8.
- PowerShell para executar os testes.
O Visual Studio é opcional.
## Instalação e execução
Depois de descarregar ou clonar o repositório, abrir o PowerShell na pasta principal do projeto.
Compilar:
    dotnet build MonopolioPortugalFuncional.csproj
Executar:
    dotnet run --project MonopolioPortugalFuncional.csproj
## Testes automatizados
| Área | Cenários |
| --- | ---: |
| Modos de vitória | 25 |
| Prisão | 24 |
| Cartas | 25 |
| Libertação da prisão | 38 |
| Comportamento dos bots | 41 |
| Construções | 26 |
| Persistência | 25 |
| Falha simultânea de gravação e logs | 1 |
| Dívidas dos bots | 16 |
| Dívidas complementares | 12 |
| Integração de turnos | 8 |
| Empréstimos e juros | 20 |
| Operações financeiras principais | 30 |
| Operações financeiras complementares | 16 |
| Total | 307 |
### Resultados da regressão de 27 de novembro de 2026
- 14 de 14 baterias aprovadas.
- 307 de 307 cenários aprovados.
- 320 de 320 verificações aprovadas.
- Taxa de sucesso de 100%.
- Zero erros de compilação.
- Zero avisos de compilação.
- Tempo de execução observado: 37,29 segundos.
O cenário de falha simultânea contém 14 verificações individuais.
Para executar todos os testes:
    powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Tests\Executar-Testes.ps1
O script compila e executa os testes numa cópia temporária isolada, sem copiar partidas ou perfis pessoais.
Os relatórios são guardados, por omissão, em Tests/Execucoes/.
O código de saída é zero quando todas as baterias são aprovadas e a limpeza do ambiente temporário é concluída.
## Privacidade
Os perfis pessoais, partidas guardadas, relatórios locais, logs e ficheiros de compilação estão excluídos do controlo de versões.
A persistência utiliza ficheiros JSON locais.
A gravação de partidas utiliza ficheiros temporários e mecanismos de substituição destinados a preservar a gravação anterior em caso de falha.
## Limitações conhecidas
- Aplicação destinada ao Windows.
- As regras são uma adaptação própria e não uma reprodução integral das regras oficiais de qualquer jogo comercial.
- A validação de acessibilidade com NVDA não constitui uma certificação formal.
- Não foram validadas todas as combinações de leitores de ecrã, resoluções e temas de alto contraste.
- As proteções contra limites numéricos extremos não abrangem todas as operações possíveis.
## Autoria
Ana Rita Saraiva
GitHub: [anasaraiva92](https://github.com/anasaraiva92)
Projeto académico e de portefólio profissional, desenvolvido com foco na programação, qualidade de software e acessibilidade digital.
## Nota de independência
Este projeto é independente e não possui afiliação oficial com a Hasbro ou com os titulares da marca Monopoly.
A referência ao jogo comercial serve apenas para identificar a inspiração do projeto.