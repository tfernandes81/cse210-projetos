using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

// Guarda e carrega o registro de atividades em arquivo de texto.
public class ActivityLog
{
    private readonly string _path;
    private readonly List<(string Name, DateTime Date, int Seconds)> _entries = new();

    public ActivityLog(string path)
    {
        _path = path;
        Load();
    }

    public void Record(string name, int seconds)
    {
        _entries.Add((name, DateTime.Now, seconds));
        try
        {
            File.AppendAllText(_path,
                $"{name};{DateTime.Now.ToString("o", CultureInfo.InvariantCulture)};{seconds}{Environment.NewLine}");
        }
        catch (IOException)
        {
            Console.WriteLine("(Não foi possível salvar o registro em arquivo.)");
        }
    }

    private void Load()
    {
        if (!File.Exists(_path)) return;
        foreach (string line in File.ReadAllLines(_path))
        {
            string[] p = line.Split(';');
            if (p.Length == 3
                && DateTime.TryParse(p[1], CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var date)
                && int.TryParse(p[2], out int secs))
                _entries.Add((p[0], date, secs));
        }
    }

    public void Display()
    {
        Console.Clear();
        Console.WriteLine("=== Seu registro de atividades ===\n");
        if (_entries.Count == 0)
        {
            Console.WriteLine("Nenhuma atividade realizada ainda.");
        }
        else
        {
            foreach (var g in _entries.GroupBy(e => e.Name))
                Console.WriteLine($"{g.Key}: {g.Count()} vez(es), {g.Sum(e => e.Seconds)} segundos no total");
            Console.WriteLine($"\nTotal: {_entries.Count} sessões, {_entries.Sum(e => e.Seconds)} segundos");
            Console.WriteLine($"Última sessão: {_entries.Last().Date:dd/MM/yyyy HH:mm}");
        }
        Console.WriteLine("\nPressione Enter para voltar ao menu.");
        Console.ReadLine();
    }
}