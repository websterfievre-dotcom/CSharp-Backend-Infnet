/*
 * TP2 — Exercício 8: Classificação de Nota Escolar
 * Enunciado: Solicite uma nota de 0 a 10 e classifique como Insuficiente, Regular, Bom ou Excelente usando condicionais.
 */
using System;

namespace TP2.Parte03.Exercicio08;

public class Program
{
    public static void Main(string[] args)
    {
        Console.Write("Nota (0 a 10): ");
        if (!double.TryParse(Console.ReadLine(), out double nota) || !double.IsFinite(nota) || nota < 0 || nota > 10) { Console.WriteLine("Nota inválida."); return; }
        // Faixas ilustrativas, pois o enunciado não define limites.
        if (nota < 5) Console.WriteLine("Insuficiente");
        else if (nota < 7) Console.WriteLine("Regular");
        else if (nota < 9) Console.WriteLine("Bom");
        else Console.WriteLine("Excelente");
    }
}
