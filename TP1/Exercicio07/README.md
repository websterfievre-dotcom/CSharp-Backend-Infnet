# Depuração

1. Descomente a linha com `Console.Writeline` e compile. Espera-se CS0117, pois C# diferencia maiúsculas de minúsculas.
2. Corrija para `WriteLine` ou comente novamente a linha incorreta.
3. Coloque um breakpoint (F9) em `Console.WriteLine(mensagem)`.
4. Inicie a depuração (F5) com Exercicio07 como projeto de inicialização. Observe `mensagem` na janela Locals e avance com F10.

## Registro

- Erro esperado: método `Writeline` inexistente.
- Correção: `WriteLine`.
- Observação esperada: `mensagem` contém `Hello, world!` antes da impressão.
- Resultado real da compilação e depuração: a preencher após executar no Visual Studio.
