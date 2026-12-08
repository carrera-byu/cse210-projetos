public class MetaDeListaDeTarefas : Meta
{
    private int _quantidadeConcluida;
    private int _metaAlvo;
    private int _bonus;

    public MetaDeListaDeTarefas(string name, string description, int points, int target, int bonus) : base(name, description, points)
    {
        _metaAlvo = target;
        _bonus = bonus;
        _quantidadeConcluida = 0;
    }

    public MetaDeListaDeTarefas(string name, string description, int points, int target, int bonus, int amountCompleted) : base(name, description, points)
    {
        _metaAlvo = target;
        _bonus = bonus;
        _quantidadeConcluida = amountCompleted;
    }

    public override int RegistrarEvento()
    {
        _quantidadeConcluida++;
        if (_quantidadeConcluida >= _metaAlvo)
        {
            return _pontos + _bonus;
        }
        return _pontos;
    }

    public override bool EstaConcluida()
    {
        return _quantidadeConcluida >= _metaAlvo;
    }

    public override string ObterDetalhesEmTexto()
    {
        string checkbox = EstaConcluida() ? "[X]" : "[ ]";
        return $"{checkbox} {_nomeCurto} ({_descricao}) -- Concluído atualmente: {_quantidadeConcluida}/{_metaAlvo}";
    }

    public override string ObterRepresentacaoEmTexto()
    {
        return $"MetaDeListaDeTarefas:{_nomeCurto},{_descricao},{_pontos},{_bonus},{_metaAlvo},{_quantidadeConcluida}";
    }
}