Banco banco1 = new Banco
{
    Nome = "SAFRA",
    CodigoBACEN = "422",
    valor = 3
};

Banco banco2 = new Banco
{
    Nome = "CAIXA",
    CodigoBACEN = "622",
    valor = -12
};

Console.WriteLine("O Codigo foi Executado!");

public class Banco
{
    public string Nome { get; set; }
    private string _codigoBacen;
    private int _valor;
    public string CodigoBACEN
    {
        get { return _codigoBacen; }
        set
        {
            if (value.Length == 3)
            {
                _codigoBacen = value;
            }
            else
            {
                Console.WriteLine("ERRO: Código BACEN deve ter 3 digitos!");
            }
        }
    }

    public int valor
    {
        get { return _valor; }
        set
        {
            if (value > 0)
            {
                _valor = value;
            }
            else
            {
                Console.WriteLine($"ERRO Banco {this.Nome}: Valor deve ser positivo.");
            }
        }
    }
}