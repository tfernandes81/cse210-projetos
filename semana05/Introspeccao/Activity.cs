using System;
using System.Threading;

// Classe base: contém tudo o que é compartilhado entre as atividades
// (mensagens inicial/final, duração, spinner, contagem regressiva, registro).
public abstract class Activity
{
    private readonly string _name;
    private readonly string _description;
    private int _duration;
    private DateTime _endTime;

    protected Activity(string name, string description)
    {
        _name = name;
        _description = description;
    }

    public string Name => _name;
    protected int Duration => _duration;
    protected bool HasTimeLeft => DateTime.Now < _endTime;
    protected int SecondsLeft => Math.Max(0, (int)Math.Ceiling((_endTime - DateTime.Now).TotalSeconds));

    // Método-modelo: define a sequência comum; cada subclasse implementa Execute().
    public void Run(ActivityLog log)
    {
        DisplayStartingMessage();
        _duration = AskDuration();

        Console.Clear();
        Console.WriteLine("Prepare-se para começar...");
        ShowSpinner(4);
        Console.WriteLine();

        _endTime = DateTime.Now.AddSeconds(_duration);
        Execute();

        DisplayEndingMessage();
        log.Record(_name, _duration);
    }

    protected abstract void Execute();

    private void DisplayStartingMessage()
    {
        Console.Clear();
        Console.WriteLine($"=== {_name} ===\n");
        Console.WriteLine(_description);
        Console.WriteLine();
    }

    private int AskDuration()
    {
        while (true)
        {
            Console.Write("Qual a duração da atividade, em segundos? ");
            if (int.TryParse(Console.ReadLine(), out int seconds) && seconds > 0)
                return seconds;
            Console.WriteLine("Por favor, digite um número inteiro maior que zero.");
        }
    }

    private void DisplayEndingMessage()
    {
        Console.WriteLine("\n\nMuito bem!!");
        ShowSpinner(3);
        Console.WriteLine($"\n\nVocê completou {_duration} segundos da atividade \"{_name}\".");
        ShowSpinner(4);
        Console.WriteLine();
    }

    protected void ShowSpinner(int seconds)
    {
        char[] frames = { '|', '/', '-', '\\' };
        DateTime end = DateTime.Now.AddSeconds(seconds);
        int i = 0;
        while (DateTime.Now < end)
        {
            Console.Write(frames[i % frames.Length]);
            Thread.Sleep(200);
            Console.Write("\b \b");
            i++;
        }
    }

    protected void ShowCountdown(int seconds)
    {
        for (int i = seconds; i > 0; i--)
        {
            Console.Write(i);
            Thread.Sleep(1000);
            Console.Write("\b \b");
        }
    }
}