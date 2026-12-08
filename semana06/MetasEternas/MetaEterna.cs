public class MetaEterna : Meta
{
    public MetaEterna(string name, string description, int points) : base(name, description, points)
    {
    }

    public override int RegistrarEvento()
    {
        return _pontos;
    }

    public override bool EstaConcluida()
    {
        return false;
    }

    public override string ObterRepresentacaoEmTexto()
    {
        return $"MetaEterna:{_nomeCurto},{_descricao},{_pontos}";
    }
}
