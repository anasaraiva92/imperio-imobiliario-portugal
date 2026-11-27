# Arquitetura do Império Imobiliário Portugal
[Regressar ao README](../README.md)
## Enquadramento
Aplicação desktop desenvolvida em C# com .NET 8 e Windows Forms.
A organização do código separa os modelos, as regras de negócio, os serviços e a interface gráfica.
## Camada Core
- JogoEngine: coordenação da partida, turnos e operações.
- JogoEstado: representação do estado da partida.
- MotorRegras: regras e cálculos do jogo.
- Jogador: informação e situação financeira dos jogadores.
- Casa: representação das casas do tabuleiro.
- Carta e TipoCarta: representação das cartas.
- ConfiguracaoJogo: opções de configuração.
- TabuleiroFactory: preparação do tabuleiro.
- PerfilJogador: informação do perfil.
- PropostaTroca: representação de propostas de troca.
- ModoVitoria: modalidades de vitória.
- GrupoCor e TipoCasa: classificação das propriedades e casas.
## Camada Services
- DataService: acesso aos recursos e dados locais.
- SaveService: gravação, carregamento e validação das partidas.
- NarradorService: síntese de voz.
- DebugLogger: registos técnicos.
## Camada UI
- MainForm: janela principal do jogo.
- GestaoEmprestimosForm: consulta e gestão de empréstimos.
- AccessibleUiHelper: apoio à acessibilidade dos controlos.
- TemaVisual: apresentação visual e contraste.
## Fluxo de funcionamento
1. A interface recebe uma ação do jogador.
2. O motor verifica as condições aplicáveis.
3. As regras determinam a validade da operação.
4. O estado da partida é atualizado.
5. A interface apresenta o resultado.
6. As mensagens podem ser comunicadas através da narração.
## Persistência
Os recursos e as partidas utilizam ficheiros JSON.
A gravação utiliza um ficheiro temporário na mesma pasta e mecanismos de substituição do ficheiro anterior.
O carregamento distingue situações de inexistência, conteúdo inválido, erros de acesso e erros de leitura.
Uma tentativa de carregamento inválida não deve substituir o estado válido da partida em curso.
## Recursos públicos
- Data/Cartas/caixa.json
- Data/Cartas/sorte.json
- Data/Tabuleiros/portugal.json
- Assets/logo_monopolio.png
## Dados locais
Os perfis, partidas guardadas, relatórios e logs são excluídos do Git.
Os projetos de testes são separados da compilação da aplicação principal.
## Acessibilidade
A interface combina navegação por teclado, nomes acessíveis, informação textual, atalhos e síntese de voz.
A validação funcional foi realizada com NVDA em Windows.
## Evolução
O projeto demonstra a aplicação de programação orientada a objetos, separação de responsabilidades, persistência local, tratamento de erros e testes automatizados.