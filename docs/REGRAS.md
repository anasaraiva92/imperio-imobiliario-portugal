# Regras e funcionamento do jogo
[Regressar ao README](../README.md)
## Objetivo
O Império Imobiliário Portugal é uma adaptação independente de jogos de negociação imobiliária.
As regras implementadas são próprias deste projeto e podem diferir das regras de jogos comerciais.
## Tabuleiro
O tabuleiro contém 30 casas inspiradas em Portugal.
Existem propriedades compráveis e casas especiais, incluindo cartas, impostos e prisão.
## Jogadores
A partida permite a participação de um jogador humano e adversários controlados pelo computador.
Os adversários podem utilizar estratégias conservadoras ou agressivas.
## Propriedades
Os jogadores podem comprar propriedades disponíveis e receber rendas de outros jogadores.
A construção e venda de casas e hotéis está sujeita às regras de equilíbrio do grupo de propriedades e à disponibilidade de construções.
As propriedades elegíveis podem ser hipotecadas.
## Banco
O banco pode funcionar em dois modos.
### Banco ilimitado
O banco pode efetuar pagamentos mesmo quando o seu saldo contabilístico fica negativo.
### Banco limitado
As operações opcionais que dependem de pagamentos do banco são recusadas quando não existem fundos suficientes.
Os prémios obrigatórios podem ser pagos parcialmente, de acordo com os fundos disponíveis.
Não é criada uma dívida do banco relativamente à parte não paga.
Excecionalmente, o banco limitado pode apresentar saldo negativo ao assumir perdas resultantes da falência de um jogador.
O saldo inicial do banco é de 50 000 unidades monetárias após a distribuição inicial de dinheiro aos jogadores.
## Empréstimos
Quando autorizados pela configuração da partida, os jogadores podem pedir empréstimos ao banco.
A janela de gestão permite:
- Consultar empréstimos existentes.
- Consultar o capital em dívida.
- Consultar a taxa e os intervalos de cobrança de juros.
- Pedir novos empréstimos.
- Amortizar parcialmente um empréstimo.
- Liquidar integralmente um empréstimo.
Os juros são calculados sobre o capital ainda em dívida.
O pagamento de juros não aumenta o capital do empréstimo.
Uma amortização reduz o capital em dívida sem reiniciar o calendário de cobrança de juros.
## Dívidas e falências
Os adversários controlados pelo computador podem vender construções e hipotecar propriedades elegíveis para recuperar de uma situação de dívida.
A recuperação automática não cria novos empréstimos.
Quando a recuperação não é possível, aplicam-se as regras de falência.
Os jogadores falidos deixam de participar nos turnos.
As propriedades e construções são devolvidas ao banco de acordo com as regras implementadas.
O banco assume o saldo negativo remanescente do jogador falido.
## Prisão e cartas
O jogo inclui cartas de Sorte e Caixa, regras de prisão e cartas de libertação.
## Modos de vitória
- Clássico.
- Rápido.
- Por património.
## Gravação
É possível guardar uma partida e retomá-la posteriormente.
A aplicação apresenta mensagens relativas ao resultado das operações de gravação e carregamento.
## Manual integrado
A aplicação inclui um manual de utilização com informação sobre as operações e os atalhos disponíveis.