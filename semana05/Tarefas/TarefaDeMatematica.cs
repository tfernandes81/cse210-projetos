public class TarefaDeMatematica : Tarefa
{
    // Apenas os atributos novos; nomeEstudante e topico já vêm da classe base
    private string _livro;
    private string _problemas;

    public TarefaDeMatematica(string nomeEstudante, string topico, string livro, string problemas)
        : base(nomeEstudante, topico)
    {
        _livro = livro;
        _problemas = problemas;
    }

    public string ObterListaDeTarefas()
    {
        return $"{_livro} Problemas {_problemas}";
    }
}