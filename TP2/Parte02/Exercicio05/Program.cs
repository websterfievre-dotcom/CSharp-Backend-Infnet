/*
 * TP2 — Exercício 5: Conversor de Temperatura
 * Enunciado: Solicite Celsius e converta para Fahrenheit (C * 9/5 + 32) e Kelvin (C + 273.15). Exiba duas casas decimais.
 */
using System;

namespace TP2.Parte02.Exercicio05;

public class Program
{
    public static void Main(string[] args)
    {
        Console.Write("Temperatura em Celsius: ");
        if (!double.TryParse(Console.ReadLine(), out double c) || !double.IsFinite(c)) { Console.WriteLine("Valor inválido."); return; }
        double f = c * 9.0 / 5.0 + 32;
        double k = c + 273.15;
        Console.WriteLine($"Fahrenheit: {f:F2} °F");
        Console.WriteLine($"Kelvin: {k:F2} K");
    }
}
