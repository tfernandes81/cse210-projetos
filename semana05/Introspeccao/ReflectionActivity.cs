using System;

public class ReflectionActivity : Activity
{
    private readonly RandomPool _prompts = new RandomPool(new[]
    {
        "Pense em uma ocasião em que você defendeu outra pessoa.",
        "Pense em uma ocasião em que você fez algo realmente difícil.",
        "Pense em uma ocasião em que você ajudou alguém necessitado.",
        "Pense em uma ocasião em que você fez algo verdadeiramente altruísta."
    });

    private readonly RandomPool _questions = new RandomPool(new[]
    {
        "Por que essa experiência foi significativa para você?",
        "Você já fez algo assim antes?",
        "Como você começou?",
        "Como você se sentiu quando terminou?",
        "O que tornou esse momento diferente de outras vezes em que você não teve tanto sucesso?",
        "Qual é a sua coisa favorita sobre essa experiência?",
        "O que você pode aprender com essa experiência que se aplica a outras situações?",
        "O que você aprendeu sobre si mesmo por meio dessa experiência?",
        "Como você pode manter essa experiência em mente no futuro?"
    });

    public ReflectionActivity() : base(
        "Atividade de Reflexão",
        "Esta atividade ajudará você a refletir sobre momentos da sua vida em que você demonstrou força e resiliência. Isso ajudará você a reconhecer o poder que você tem e como pode usá-lo em outros aspectos da sua vida.")
    { }

    protected override void Execute()
    {
        Console.WriteLine("Considere o seguinte:\n");
        Console.WriteLine($"  --- {_prompts.Next()} ---\n");
        Console.Write("Quando tiver uma lembrança em mente, pressione Enter para continuar. ");
        Console.ReadLine();

        Console.WriteLine("\nAgora reflita sobre as perguntas abaixo, relacionadas à sua experiência.");
        Console.Write("Começando em: ");
        ShowCountdown(5);
        Console.Clear();

        while (HasTimeLeft)
        {
            Console.Write($"> {_questions.Next()} ");
            ShowSpinner(Math.Min(10, Math.Max(1, SecondsLeft)));
            Console.WriteLine("\n");
        }
    }
}