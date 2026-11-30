using System;

// Atividade extra: escaneamento corporal guiado.
public class BodyScanActivity : Activity
{
    private readonly string[] _steps =
    {
        "Sinta o contato dos seus pés com o chão e relaxe-os.",
        "Relaxe as pernas, das panturrilhas até as coxas.",
        "Solte a tensão do abdômen e do quadril.",
        "Relaxe as costas, vértebra por vértebra.",
        "Solte os ombros, afastando-os das orelhas.",
        "Relaxe os braços, as mãos e cada um dos dedos.",
        "Solte o maxilar, a testa e a região dos olhos.",
        "Perceba seu corpo inteiro, calmo e em paz."
    };

    public BodyScanActivity() : base(
        "Atividade de Escaneamento Corporal",
        "Esta atividade ajudará você a perceber e soltar a tensão do corpo, passando atenção por cada região, dos pés à cabeça.")
    { }

    protected override void Execute()
    {
        int i = 0;
        while (HasTimeLeft)
        {
            Console.WriteLine(_steps[i % _steps.Length]);
            Console.Write("  ");
            ShowCountdown(Math.Min(8, Math.Max(1, SecondsLeft)));
            Console.WriteLine("\n");
            i++;
        }
    }
}