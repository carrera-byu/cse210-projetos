public class MetaSimples : Meta
{
    public MetaSimples(string nome, string descricao, int pontos) : base(nome, descricao, pontos) { }
    public override int RegistrarEvento()
    {
        if (_estaCompleta) return 0;
        _estaCompleta = true;
        return _pontos;
    }
    public override string ObterRepresentacaoEmTexto()
    {
        return $"MetaSimples:{_nome},{_descricao},{_pontos},{_estaCompleta}";
    }
}