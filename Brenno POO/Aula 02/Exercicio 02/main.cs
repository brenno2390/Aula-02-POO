class Carro
{
    private string modelo;
    private int velocidadeAtual;

    public Carro(string modelo)
    {
        this.modelo;
    }

    public string Marca { get; set; }

    public int VelocidadeAtual
    {
        get { return velocidadeAtual; }

        set
        {
            if (value < 0)
            {
                Console.WriteLine("Não existe velocidade negativa paizao");
            }
            else
            {
                velocidadeAtual = value;
            }
        }
    }
    public void Acelerar(int vel)
    {
        velocidadeAtual += vel;
    }

    public void Frear(int vel)
    {
        if (velocidadeAtual < vel)
        {
            velocidadeAtual = 0;
        }
        else
        {
            velocidadeAtual -= vel;
        }
    }

}

class Programa
{
    static void Main(string[] args)
    {
        Carro c = new Carro("Ferrari");
        c.Acelerar(50);
        Console.WriteLine(c.VelocidadeAtual); 
        c.Frear(30);
        Console.WriteLine(c.VelocidadeAtual);
        c.Frear(50);
    }
}
