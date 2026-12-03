using System;
using System.Collections.Generic;
using System.IO;

// ============================================================
//  MISSÃO ETERNA - Programa de Metas Gamificado
//  Extras (criatividade): sistema de níveis com títulos,
//  metas negativas (perdem pontos), barra de progresso,
//  mensagens de comemoração e metas de lista de tarefas com bônus.
// ============================================================

// ---------- CLASSE BASE (abstração + encapsulamento) ----------
abstract class Goal
{
    private string _name;
    private string _description;
    private int _points;

    protected Goal(string name, string description, int points)
    {
        _name = name;
        _description = description;
        _points = points;
    }

    protected string Name => _name;
    protected string Description => _description;
    protected int Points => _points;

    // Registra um evento e retorna os pontos ganhos (ou perdidos).
    public abstract int RecordEvent();
    public abstract bool IsComplete();
    // Texto usado para salvar em arquivo.
    public abstract string GetStringRepresentation();

    // Texto exibido na lista de metas (pode ser sobrescrito).
    public virtual string GetDetailsString()
    {
        string box = IsComplete() ? "[X]" : "[ ]";
        return $"{box} {_name} ({_description})";
    }

    public string GetName() => _name;

    // Fábrica: recria uma meta a partir de uma linha salva.
    public static Goal FromString(string line)
    {
        string[] p = line.Split('|');
        switch (p[0])
        {
            case "SimpleGoal":
                return new SimpleGoal(p[1], p[2], int.Parse(p[3]), bool.Parse(p[4]));
            case "EternalGoal":
                return new EternalGoal(p[1], p[2], int.Parse(p[3]));
            case "ChecklistGoal":
                return new ChecklistGoal(p[1], p[2], int.Parse(p[3]),
                    int.Parse(p[4]), int.Parse(p[5]), int.Parse(p[6]));
            case "NegativeGoal":
                return new NegativeGoal(p[1], p[2], int.Parse(p[3]), int.Parse(p[4]));
            default:
                throw new FormatException("Tipo de meta desconhecido: " + p[0]);
        }
    }
}

// ---------- META SIMPLES ----------
class SimpleGoal : Goal
{
    private bool _isComplete;

    public SimpleGoal(string name, string description, int points, bool isComplete = false)
        : base(name, description, points)
    {
        _isComplete = isComplete;
    }

    public override int RecordEvent()
    {
        if (_isComplete)
        {
            Console.WriteLine("Esta meta já foi concluída!");
            return 0;
        }
        _isComplete = true;
        Console.WriteLine($"Parabéns! Você concluiu '{Name}' e ganhou {Points} pontos!");
        return Points;
    }

    public override bool IsComplete() => _isComplete;

    public override string GetStringRepresentation() =>
        $"SimpleGoal|{Name}|{Description}|{Points}|{_isComplete}";
}

// ---------- META ETERNA ----------
class EternalGoal : Goal
{
    public EternalGoal(string name, string description, int points)
        : base(name, description, points) { }

    public override int RecordEvent()
    {
        Console.WriteLine($"Muito bem! Você registrou '{Name}' e ganhou {Points} pontos!");
        return Points;
    }

    public override bool IsComplete() => false; // nunca termina

    public override string GetStringRepresentation() =>
        $"EternalGoal|{Name}|{Description}|{Points}";
}

// ---------- META DE LISTA DE TAREFAS ----------
class ChecklistGoal : Goal
{
    private int _amountCompleted;
    private int _target;
    private int _bonus;

    public ChecklistGoal(string name, string description, int points,
                         int target, int bonus, int amountCompleted = 0)
        : base(name, description, points)
    {
        _target = target;
        _bonus = bonus;
        _amountCompleted = amountCompleted;
    }

    public override int RecordEvent()
    {
        if (IsComplete())
        {
            Console.WriteLine("Esta meta já foi concluída!");
            return 0;
        }

        _amountCompleted++;
        int earned = Points;
        if (IsComplete())
        {
            earned += _bonus;
            Console.WriteLine($"INCRÍVEL! Você completou '{Name}'! +{Points} pontos e BÔNUS de {_bonus}!");
        }
        else
        {
            Console.WriteLine($"Ótimo! Você ganhou {Points} pontos ({_amountCompleted}/{_target}).");
        }
        return earned;
    }

    public override bool IsComplete() => _amountCompleted >= _target;

    public override string GetDetailsString() =>
        $"{base.GetDetailsString()} -- Concluída {_amountCompleted}/{_target} vezes (bônus: {_bonus})";

    public override string GetStringRepresentation() =>
        $"ChecklistGoal|{Name}|{Description}|{Points}|{_bonus}|{_target}|{_amountCompleted}";
}

// ---------- META NEGATIVA (maus hábitos) ----------
class NegativeGoal : Goal
{
    private int _timesSlipped;

    public NegativeGoal(string name, string description, int penalty, int timesSlipped = 0)
        : base(name, description, penalty)
    {
        _timesSlipped = timesSlipped;
    }

    public override int RecordEvent()
    {
        _timesSlipped++;
        Console.WriteLine($"Ops... você registrou '{Name}' e perdeu {Points} pontos. Levante-se e continue!");
        return -Points;
    }

    public override bool IsComplete() => false;

    public override string GetDetailsString() =>
        $"[!] {Name} ({Description}) -- Escorregões: {_timesSlipped} (-{Points} pts cada)";

    public override string GetStringRepresentation() =>
        $"NegativeGoal|{Name}|{Description}|{Points}|{_timesSlipped}";
}

// ---------- GERENCIADOR (jogo) ----------
class GoalManager
{
    private List<Goal> _goals = new List<Goal>();
    private int _score = 0;

    private static readonly string[] Titles =
    {
        "Aprendiz Iniciante", "Explorador de Metas", "Guerreiro Persistente",
        "Unicórnio Ninja", "Mestre da Disciplina", "Guardião da Fé",
        "Herói da Missão Eterna", "Lenda Celestial"
    };

    private const int PointsPerLevel = 1000;

    private int GetLevel() => Math.Max(1, _score / PointsPerLevel + 1);

    private string GetTitle() => Titles[Math.Min(GetLevel() - 1, Titles.Length - 1)];

    public void DisplayPlayerInfo()
    {
        int inLevel = Math.Max(0, _score % PointsPerLevel);
        int filled = inLevel * 20 / PointsPerLevel;
        string bar = new string('#', filled) + new string('-', 20 - filled);
        Console.WriteLine();
        Console.WriteLine($"Pontuação: {_score} pontos");
        Console.WriteLine($"Nível {GetLevel()} - {GetTitle()}");
        Console.WriteLine($"Progresso: [{bar}] {inLevel}/{PointsPerLevel}");
    }

    public void CreateGoal()
    {
        Console.WriteLine("\nTipos de meta:");
        Console.WriteLine("  1. Meta simples");
        Console.WriteLine("  2. Meta eterna");
        Console.WriteLine("  3. Meta de lista de tarefas");
        Console.WriteLine("  4. Meta negativa (mau hábito)");
        int type = AskInt("Qual tipo de meta você quer criar? ");

        string name = Ask("Nome da meta: ");
        string desc = Ask("Breve descrição: ");

        switch (type)
        {
            case 1:
                _goals.Add(new SimpleGoal(name, desc, AskInt("Pontos ao concluir: ")));
                break;
            case 2:
                _goals.Add(new EternalGoal(name, desc, AskInt("Pontos a cada registro: ")));
                break;
            case 3:
                int pts = AskInt("Pontos a cada registro: ");
                int target = AskInt("Quantas vezes para concluir? ");
                int bonus = AskInt("Bônus ao concluir: ");
                _goals.Add(new ChecklistGoal(name, desc, pts, target, bonus));
                break;
            case 4:
                _goals.Add(new NegativeGoal(name, desc, AskInt("Pontos perdidos a cada deslize: ")));
                break;
            default:
                Console.WriteLine("Tipo inválido.");
                return;
        }
        Console.WriteLine("Meta criada!");
    }

    public void ListGoals()
    {
        Console.WriteLine("\nSuas metas:");
        if (_goals.Count == 0) { Console.WriteLine("  (nenhuma meta ainda)"); return; }
        for (int i = 0; i < _goals.Count; i++)
            Console.WriteLine($"  {i + 1}. {_goals[i].GetDetailsString()}");
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0) { Console.WriteLine("Crie uma meta primeiro."); return; }
        ListGoals();
        int choice = AskInt("Qual meta você realizou? ") - 1;
        if (choice < 0 || choice >= _goals.Count) { Console.WriteLine("Meta inválida."); return; }

        int levelBefore = GetLevel();
        _score += _goals[choice].RecordEvent(); // polimorfismo
        int levelAfter = GetLevel();

        Console.WriteLine($"Você agora tem {_score} pontos.");
        if (levelAfter > levelBefore)
            Console.WriteLine($"*** SUBIU DE NÍVEL! Agora você é nível {levelAfter}: {GetTitle()}! ***");
        else if (levelAfter < levelBefore)
            Console.WriteLine($"Você caiu para o nível {levelAfter}. Recupere-se!");
    }

    public void Save()
    {
        string file = Ask("Nome do arquivo para salvar: ");
        using (StreamWriter w = new StreamWriter(file))
        {
            w.WriteLine(_score);
            foreach (Goal g in _goals) w.WriteLine(g.GetStringRepresentation());
        }
        Console.WriteLine("Metas salvas!");
    }

    public void Load()
    {
        string file = Ask("Nome do arquivo para carregar: ");
        if (!File.Exists(file)) { Console.WriteLine("Arquivo não encontrado."); return; }
        try
        {
            string[] lines = File.ReadAllLines(file);
            List<Goal> loaded = new List<Goal>();
            int score = int.Parse(lines[0]);
            for (int i = 1; i < lines.Length; i++)
                if (lines[i].Trim() != "") loaded.Add(Goal.FromString(lines[i]));
            _score = score;
            _goals = loaded;
            Console.WriteLine("Metas carregadas!");
        }
        catch (Exception e)
        {
            Console.WriteLine("Erro ao ler o arquivo: " + e.Message);
        }
    }

    // ---- utilitários de entrada ----
    private static string Ask(string prompt)
    {
        Console.Write(prompt);
        string s = Console.ReadLine() ?? "";
        return s.Replace("|", "/"); // '|' é o separador do arquivo
    }

    private static int AskInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int v) && v >= 0) return v;
            Console.WriteLine("Digite um número inteiro válido.");
        }
    }

    public void Run()
    {
        int option = 0;
        while (option != 6)
        {
            DisplayPlayerInfo();
            Console.WriteLine("\nMenu:");
            Console.WriteLine("  1. Criar nova meta");
            Console.WriteLine("  2. Listar metas");
            Console.WriteLine("  3. Salvar metas");
            Console.WriteLine("  4. Carregar metas");
            Console.WriteLine("  5. Registrar evento");
            Console.WriteLine("  6. Sair");
            option = AskInt("Escolha uma opção: ");

            switch (option)
            {
                case 1: CreateGoal(); break;
                case 2: ListGoals(); break;
                case 3: Save(); break;
                case 4: Load(); break;
                case 5: RecordEvent(); break;
                case 6: Console.WriteLine("Até a próxima! Continue firme na sua Missão Eterna!"); break;
                default: Console.WriteLine("Opção inválida."); break;
            }
        }
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("=== MISSÃO ETERNA ===");
        new GoalManager().Run();
    }
}