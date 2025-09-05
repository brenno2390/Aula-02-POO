class Produto
{
    private string nome;
    private decimal preco;

    public Produto(string nome, decimal preco)
    {
        this.nome = nome;
        this.preco = preco;
    }

    public string Nome { get; set; }
    public decimal Preco
    {
        get { return preco; }
        set
        {
            if (value < 0)
            {
                Console.WriteLine("Erro de preço");
            }
            else
            {
                preco = value;
            }
        }
    }
    public void ExibirDetalhes()
    {
        Console.WriteLine($"Nome do produto: {this.nome} preco do poduto {this.preco}");
    }
}

class Programa
{
    static void Main(string[] args)
    {
        Produto p = new Produto("Celular", 1500);
        p.ExibirDetalhes();
        p.Preco = -200;
    }
}



