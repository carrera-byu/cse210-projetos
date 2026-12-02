public class Forma
{
    private string _cor;

    public Forma(string cor)
    {
        _cor = cor;
    }

    public string ObterCor()
    {
        return _cor;
    }

    public virtual double ObterArea()
    {
        return 0;
    }
}