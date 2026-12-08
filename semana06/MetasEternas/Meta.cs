public abstract class Meta
{
    protected string _nome;
    protected string _descricao;
    protected int _pontos;
    protected bool _estaCompleta = false;

    public Meta(string nome, string descricao, int pontos)
    {
        _nome = nome;
        _descricao = descricao;
        _pontos = pontos;
    }

    public abstract int RegistrarEvento();

    public virtual string ObterDetalhesTexto()
    {
        string marca = _estaCompleta ? "[X]" : "[ ]";
        return $"{marca} {_nome} ({_descricao})";
    }

    public virtual string ObterRepresentacaoEmTexto()
    {
        return $"Meta:{_nome},{_descricao},{_pontos},{_estaCompleta}";
    }
}