/*
ENUNCIADO

3 — Cálculo de Área Utilizando Func

Um sistema de engenharia precisa realizar cálculos de área com base em entradas fornecidas pelo operador.

Tarefas:
- Crie um programa de console em C#.
- Solicite ao usuário que insira a base e a altura de um retângulo.
- Crie um Func<double, double, double> para calcular a área.
- Utilize o delegate para exibir o resultado ao final do processo.

Esse exercício demonstra o uso prático do Func como abstração de cálculos com retorno.
*/

// RESOLUÇÃO

Console.Write("Base: ");
bool validWidth = double.TryParse(Console.ReadLine(), out double width);

Console.Write("Altura: ");
bool validHeight = double.TryParse(Console.ReadLine(), out double height);

Func<double, double, double> area = (x, y) => x * y;

if (validWidth && validHeight && width > 0 && height > 0)
{
    Console.WriteLine($"Área: {area(width, height)}");
}
else
{
    Console.WriteLine("Medidas inválidas.");
}
