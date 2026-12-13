/*
ENUNCIADO

11 — Manipulação de Strings com Delegates Encadeados

Transformações encadeadas são comuns em pipelines de processamento.

Tarefas:
- Crie um Func<string, string, string> que concatene nome e sobrenome.
- Encadeie mais dois métodos no delegate:
  - Um que converta a string para maiúsculas.
  - Outro que remova espaços em branco.
- Observe e analise o comportamento do resultado.

Esse exercício ajuda a compreender o comportamento de retorno em delegates multicast.
*/

// RESOLUÇÃO

Console.Write("Nome: ");
string first = Console.ReadLine() ?? "";

Console.Write("Sobrenome: ");
string last = Console.ReadLine() ?? "";

Func<string, string, string> transform = Concat;
transform += Upper;
transform += RemoveSpaces;

Console.WriteLine($"Multicast: {transform(first, last)}");

string pipeline = string.Concat(
    Concat(first, last).ToUpperInvariant().Where(c => !char.IsWhiteSpace(c)));

Console.WriteLine($"Pipeline: {pipeline}");

// Multicast executa todos os métodos com os mesmos argumentos
// e retorna somente o resultado do último método.
static string Concat(string a, string b)
{
    return a + " " + b;
}

static string Upper(string a, string b)
{
    return Concat(a, b).ToUpperInvariant();
}

static string RemoveSpaces(string a, string b)
{
    return string.Concat(Concat(a, b).Where(c => !char.IsWhiteSpace(c)));
}
