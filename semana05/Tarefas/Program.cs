using System;

class Program
{
    static void Main(string[] args)
    {
        // Teste da classe base
        Tarefa tarefa = new Tarefa("Samuel Silva", "Multiplicação");
        Console.WriteLine(tarefa.ObterResumo());

        Console.WriteLine();

        // Teste da TarefaDeMatematica
        TarefaDeMatematica tarefaMatematica = new TarefaDeMatematica(
            "Roberto Rodriguez", "Frações", "Capítulo 7.3", "8-19");
        Console.WriteLine(tarefaMatematica.ObterResumo());
        Console.WriteLine(tarefaMatematica.ObterListaDeTarefas());

        Console.WriteLine();

        // Teste da TarefaDeRedacao
        TarefaDeRedacao tarefaRedacao = new TarefaDeRedacao(
            "Maria Antunes", "História da Europa", "As Causas da Segunda Guerra Mundial");
        Console.WriteLine(tarefaRedacao.ObterResumo());
        Console.WriteLine(tarefaRedacao.ObterInformacoesDaRedacao());
    }
}