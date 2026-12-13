/*
ENUNCIADO

2 — Ações Multilíngues com Action<string>

Uma aplicação SaaS voltada ao público internacional precisa exibir mensagens de boas-vindas em diferentes idiomas, conforme a configuração do cliente.

Tarefas:
- Crie um programa de console em C#.
- Solicite ao usuário que escolha um idioma (português, inglês ou espanhol).
- Crie uma estrutura com Action<string> para exibir a mensagem de boas-vindas no idioma escolhido.
- Implemente ao menos três versões de mensagens encapsuladas nos delegates.

Este exercício mostra como delegates com Action são úteis em interações que envolvem ações sem retorno, como feedback ao usuário.
*/

// RESOLUÇÃO

Console.Write("Idioma (pt/en/es): ");
string? language = Console.ReadLine();

Console.Write("Nome: ");
string name = Console.ReadLine() ?? "";

Action<string> pt = n => Console.WriteLine($"Bem-vindo, {n}!");
Action<string> en = n => Console.WriteLine($"Welcome, {n}!");
Action<string> es = n => Console.WriteLine($"¡Bienvenido, {n}!");

Action<string>? welcome = language switch
{
    "pt" => pt,
    "en" => en,
    "es" => es,
    _ => null
};

if (welcome is null)
{
    Console.WriteLine("Idioma inválido.");
}
else
{
    welcome(name);
}
