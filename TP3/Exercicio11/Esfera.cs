/*
 * TP3 — Exercício 11: Criando Métodos de Cálculo
 * Enunciado: Implemente CalcularArea() retornando Math.PI * Raio * Raio e CalcularVolume() retornando (4.0 / 3.0) * Math.PI * Raio * Raio * Raio, sem herança ou interfaces.
 */
using System;

namespace TP3.Exercicio11;

public class Esfera
{
    public double Raio;

    public double CalcularVolume()
    {
        return (4.0 / 3.0) * Math.PI * (Raio * Raio * Raio);
    }
}
