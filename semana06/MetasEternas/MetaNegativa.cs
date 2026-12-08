public class MetaNegativa : Meta
{
    public MetaNegativa(string nome, string descricao, int pontos) : base(nome, descricao, pontos) { }
    public override int RegistrarEvento() { return -_pontos; }
    public override string ObterRepresentacaoEmTexto()
    {
        return $"MetaNegativa:{_nome},{_descricao},{_pontos},{_estaCompleta}";
    }
}