using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Testes individuais
        Quadrado quadrado = new Quadrado("Azul", 4);
        Console.WriteLine($"Quadrado: cor = {quadrado.ObterCor()}, área = {quadrado.ObterArea()}"); // 16

        Retangulo retangulo = new Retangulo("Verde", 5, 3);
        Console.WriteLine($"Retângulo: cor = {retangulo.ObterCor()}, área = {retangulo.ObterArea()}"); // 15

        Circulo circulo = new Circulo("Vermelho", 2);
        Console.WriteLine($"Círculo: cor = {circulo.ObterCor()}, área = {circulo.ObterArea():F2}"); // 12,57

        Console.WriteLine();

        // Lista de figuras (polimorfismo)
        List<Figura> figuras = new List<Figura>();
        figuras.Add(new Quadrado("Azul", 4));
        figuras.Add(new Retangulo("Verde", 5, 3));
        figuras.Add(new Circulo("Vermelho", 2));

        foreach (Figura figura in figuras)
        {
            Console.WriteLine($"Cor: {figura.ObterCor()} | Área: {figura.ObterArea():F2}");
        }
    }
}