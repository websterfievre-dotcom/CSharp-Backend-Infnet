/*
ENUNCIADO

1 — Implementação de Delegate Personalizado para Descontos

Imagine que você está desenvolvendo um módulo de regras de negócio para uma aplicação de vendas online. Esse sistema deve aplicar diferentes políticas de desconto conforme o perfil do cliente. Para isso, é necessário encapsular as regras de cálculo de desconto em uma estrutura reutilizável.

Tarefas:
- Crie uma aplicação de console em C#.
- Solicite ao usuário que informe o preço original de um produto.
- Crie um delegate chamado CalculateDiscount que receba esse valor como decimal e retorne o preço com 10% de desconto aplicado.
- Implemente um método compatível com esse delegate.
- Utilize o delegate no fluxo da aplicação para calcular e exibir o valor final ao usuário.

Este exercício introduz o uso de delegates personalizados para encapsular lógicas de negócio com alta reutilização e manutenção.
*/

// RESOLUÇÃO

Console.Write("Preço: ");

if (decimal.TryParse(Console.ReadLine(), out decimal price) && price >= 0)
{
    CalculateDiscount discount = ApplyDiscount;
    Console.WriteLine($"Preço final: {discount(price):F2}");
}
else
{
    Console.WriteLine("Preço inválido.");
}

static decimal ApplyDiscount(decimal price)
{
    return price * 0.90m;
}

delegate decimal CalculateDiscount(decimal price);
