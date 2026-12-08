public abstract class Meta
{
    protected string _nomeCurto;
    protected string _descricao;
    protected int _pontos;

    public Meta(string name, string description, int points)
    {
        _nomeCurto = name;
        _descricao = description;
        _pontos = points;
    }

    public abstract int RegistrarEvento();
    public abstract bool EstaConcluida();
    public abstract string ObterRepresentacaoEmTexto();

    public virtual string ObterDetalhesEmTexto()
    {
        string checkbox = EstaConcluida() ? "[X]" : "[ ]";
        return $"{checkbox} {_nomeCurto} ({_descricao})";
    }

    public string ObterNomeCurto()
    {
        return _nomeCurto;
    }
}