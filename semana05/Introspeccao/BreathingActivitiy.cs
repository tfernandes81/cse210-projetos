using System;
using System.Threading;

public class BreathingActivity : Activity
{
    private const int BarWidth = 30;

    public BreathingActivity() : base(
        "Atividade de Respiração",
        "Esta atividade ajudará você a relaxar, inspirando e expirando lentamente. Limpe sua mente e concentre-se na sua respiração.")
    { }

    protected override void Execute()
    {
        bool inhale = true;
        while (HasTimeLeft)
        {
            int phase = Math.Min(inhale ? 4 : 6, Math.Max(1, SecondsLeft));
            Console.WriteLine(inhale ? "Inspire..." : "Expire...");
            Animate(phase, inhale);
            Console.WriteLine("\n");
            inhale = !inhale;
        }
    }

    // Barra que cresce rápido e desacelera ao inspirar, e diminui ao expirar,
    // junto com a contagem regressiva.
    private void Animate(int seconds, bool grow)
    {
        int steps = seconds * 10;
        for (int s = 0; s <= steps; s++)
        {
            double t = (double)s / steps;
            double eased = grow ? 1 - Math.Pow(1 - t, 2) : 1 - t;
            int filled = (int)Math.Round(eased * BarWidth);
            int remaining = (int)Math.Ceiling((steps - s) / 10.0);
            Console.Write($"\r[{new string('█', filled)}{new string(' ', BarWidth - filled)}] {remaining}s ");
            Thread.Sleep(100);
        }
    }
}