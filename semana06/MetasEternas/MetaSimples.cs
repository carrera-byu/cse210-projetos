public class MetaSimples : Meta
{
    private bool _estaConcluida;

    public MetaSimples(string name, string description, int points) : base(name, description, points)
    {
        _estaConcluida = false;
    }

    public MetaSimples(string name, string description, int points, bool isComplete) : base(name, description, points)
    {
        _estaConcluida = isComplete;
    }

    public override int RegistrarEvento()
    {
        if (!_estaConcluida)
        {
            _estaConcluida = true;
            return _pontos;
        }
        return 0;
    }

    public override bool EstaConcluida()
    {
        return _estaConcluida;
    }

    public override string ObterRepresentacaoEmTexto()
    {
        return $"MetaSimples:{_nomeCurto},{_descricao},{_pontos},{_estaConcluida}";
    }
}