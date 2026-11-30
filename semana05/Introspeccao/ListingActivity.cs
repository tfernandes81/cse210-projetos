using System;
using System.Collections.Generic;

public class ListingActivity : Activity
{
    private readonly RandomPool _prompts = new RandomPool(new[]
    {
        "Quem são as pessoas que você aprecia?",
        "Quais são seus pontos fortes pessoais?",
        "Quem são as pessoas que você ajudou esta semana?",
        "Quando você sentiu o Espírito Santo neste mês?",
        "Quem são alguns dos seus heróis pessoais?"
    });

    public ListingActivity() : base(
        "Atividade de Listagem",
        "Esta atividade ajudará você a refletir sobre as coisas boas da sua vida, fazendo com que você liste o máximo de coisas que puder em uma determinada área.")
    { }

    protected override void Execute()
    {
        Console.WriteLine("Liste o máximo de itens que puder a partir do seguinte tema:\n");
        Console.WriteLine($"  --- {_prompts.Next()} ---\n");
        Console.Write("Você pode começar em: ");
        ShowCountdown(5);
        Console.WriteLine("\n\nComece a listar! (digite um item e pressione Enter)");

        List<string> items = new List<string>();
        // Observação: se o tempo acabar enquanto você digita, o último item ainda conta.
        while (HasTimeLeft)
        {
            Console.Write("> ");
            string item = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(item))
                items.Add(item.Trim());
        }

        Console.WriteLine($"\nVocê listou {items.Count} iten(s)!");
    }
}