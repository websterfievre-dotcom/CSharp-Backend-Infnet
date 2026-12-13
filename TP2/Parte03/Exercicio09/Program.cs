/*
 * TP2 — Exercício 9: Calculadora de Salário Líquido
 * Enunciado: Solicite salário bruto, calcule descontos conforme faixas de imposto definidas no código e exiba bruto, descontos e líquido.
 */
using System;

namespace TP2.Parte03.Exercicio09;

public class Program
{
    public static void Main(string[] args)
    {
        Console.Write("Salário bruto: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal bruto) || bruto < 0) { Console.WriteLine("Salário inválido."); return; }
        // Faixas fictícias para fins didáticos, não representam legislação fiscal.
        decimal aliquota;
        if (bruto <= 2000m) aliquota = 0m;
        else if (bruto <= 4000m) aliquota = 0.10m;
        else aliquota = 0.20m;
        decimal desconto = bruto * aliquota;
        Console.WriteLine($"Salário bruto: R$ {bruto:F2}");
        Console.WriteLine($"Descontos: R$ {desconto:F2}");
        Console.WriteLine($"Salário líquido: R$ {bruto - desconto:F2}");
    }
}
