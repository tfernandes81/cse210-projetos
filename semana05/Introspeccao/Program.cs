using System;
using System.Text;

/*
 * IR ALÉM DOS REQUISITOS (criatividade):
 *  1. Quarta atividade: "Escaneamento Corporal" (BodyScanActivity), guiada e com contagem regressiva.
 *  2. Registro de atividades (ActivityLog): conta quantas vezes cada atividade foi feita e o tempo
 *     total; é salvo em "registro_atividades.txt" e carregado ao abrir o programa (opção 5 do menu).
 *  3. Sem repetição (RandomPool): nenhuma mensagem/pergunta aleatória se repete até que todas
 *     tenham sido usadas; só então a lista é reiniciada.
 *  4. Animação de respiração: uma barra cresce rápido no início da inspiração e desacelera,
 *     e diminui na expiração, junto com a contagem regressiva.
 *  5. Design: padrão "método-modelo" na classe Activity (Run) evita duplicação de código, e todos
 *     os atributos são privados.
 */
public class Program
{
    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        ActivityLog log = new ActivityLog("registro_atividades.txt");

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Aplicativo de Atenção Plena ===\n");
            Console.WriteLine("Menu de opções:");
            Console.WriteLine("  1. Começar atividade de respiração");
            Console.WriteLine("  2. Começar atividade de reflexão");
            Console.WriteLine("  3. Começar atividade de listagem");
            Console.WriteLine("  4. Começar atividade de escaneamento corporal");
            Console.WriteLine("  5. Ver registro de atividades");
            Console.WriteLine("  6. Sair");
            Console.Write("\nEscolha uma opção: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1": new BreathingActivity().Run(log); break;
                case "2": new ReflectionActivity().Run(log); break;
                case "3": new ListingActivity().Run(log); break;
                case "4": new BodyScanActivity().Run(log); break;
                case "5": log.Display(); break;
                case "6": Console.WriteLine("\nAté a próxima!"); return;
                default:
                    Console.WriteLine("Opção inválida.");
                    System.Threading.Thread.Sleep(1200);
                    break;
            }
        }
    }
}