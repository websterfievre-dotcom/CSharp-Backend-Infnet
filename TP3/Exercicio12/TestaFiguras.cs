/*
 * TP3 — Exercício 12: Testando as Classes de Figuras
 * Enunciado: Instancie Circulo com raio 3 e Esfera com raio 5. Chame os métodos de cálculo e exiba os resultados, sem herança ou polimorfismo.
 */
using System;

namespace TP3.Exercicio12;

public class TestaFiguras
{
    public static void Main(string[] args)
    {
        Circulo circulo = new Circulo();
        circulo.Raio = 3.0;
        Esfera esfera = new Esfera();
        esfera.Raio = 5.0;
        Console.WriteLine($"Área do círculo: {circulo.CalcularArea():F2}");
        Console.WriteLine($"Volume da esfera: {esfera.CalcularVolume():F2}");
    }
}
