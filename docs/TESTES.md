# Testes automatizados
[Regressar ao README](../README.md)
## Objetivo
Validar o comportamento do motor do jogo, as regras, a persistência e as operações financeiras.
## Metodologia
Os testes estão organizados em 14 projetos executáveis de consola, desenvolvidos em C#.
Cada projeto referencia diretamente a aplicação principal.
As verificações apresentam resultados PASS ou FAIL.
Não é necessário instalar uma framework de testes adicional.
## Cobertura por bateria
| Bateria | Cenários |
| --- | ---: |
| Vitoria | 25 |
| Prisao | 24 |
| Cartas | 25 |
| Libertacao | 38 |
| Bots | 41 |
| Construcoes | 26 |
| Persistencia | 25 |
| FalhaSimultanea | 1 |
| DividasBots | 16 |
| DividasComplementares | 12 |
| IntegracaoTurnos | 8 |
| EmprestimosJuros | 20 |
| FinanceirosPrincipais | 30 |
| FinanceirosComplementares | 16 |
| Total | 307 |
O cenário de falha simultânea contém 14 verificações individuais, resultando num total de 320 verificações.
## Execução
Na pasta principal do repositório, executar:
    powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Tests\Executar-Testes.ps1
## Isolamento
O script cria uma pasta temporária independente.
Apenas o código e os recursos necessários são copiados.
Os perfis pessoais e as partidas guardadas não são copiados.
O script compila os projetos, executa as baterias e verifica os resultados.
Em caso de sucesso, a pasta temporária é removida.
Em caso de falha, é preservada para diagnóstico.
## Relatórios
Por omissão, os relatórios são guardados em Tests/Execucoes/.
Esta pasta está excluída do controlo de versões.
O código de saída zero indica que os testes e a limpeza do ambiente temporário foram concluídos com sucesso.
## Resultados de referência
Data: 27 de novembro de 2026.
- Baterias aprovadas: 14/14.
- Cenários aprovados: 307/307.
- Verificações aprovadas: 320/320.
- Taxa de sucesso: 100%.
- Erros de compilação: 0.
- Avisos de compilação: 0.
- Tempo observado: 37,29 segundos.
## Validação funcional complementar
Foram também realizadas verificações manuais da interface, da navegação por teclado, da utilização com NVDA, da gestão de empréstimos e da gravação e recuperação de partidas.
## Limitações
Os resultados correspondem aos cenários implementados e ao ambiente utilizado.
Não representam uma medição de cobertura integral do código.
Não constituem uma garantia de ausência de erros.
A acessibilidade não foi formalmente certificada.
Não foram testadas todas as combinações de resoluções, leitores de ecrã e temas de alto contraste.
As proteções contra valores numéricos extremos não abrangem todas as operações.