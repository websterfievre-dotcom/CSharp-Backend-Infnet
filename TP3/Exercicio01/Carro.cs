/*
 * TP3 — Exercício 1: Conceitos de Classe, Objeto, Campos e Métodos
 * Enunciado: Explique classe, objeto, campos e métodos. Declare uma classe com dois campos e um método que os utilize, e instancie um objeto.
 */
using System;

namespace TP3.Exercicio01;

public class Carro
{
    public string Modelo = "";
    public int Velocidade;

    public void Acelerar(int aumento)
    {
        Velocidade += aumento;
        Console.WriteLine($"{Modelo}: {Velocidade} km/h");
    }
}
