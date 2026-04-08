namespace Biblioteca;

internal class Leitor
{
    private string _nome;
    private int _idade; // Mudamos para int para poder validar números negativos
    private string _cpf;

    public string Nome
    {
        get { return _nome; }
        set
        {
            if (string.IsNullOrWhiteSpace(value)) throw new Exception("O Nome não pode ser vazio.");
            _nome = value.Trim();
        }
    }

    public int Idade
    {
        get { return _idade; }
        set
        {
            if (value < 0) throw new Exception("A Idade não pode ser negativa.");
            _idade = value;
        }
    }

    public string Cpf
    {
        get { return _cpf; }
        set
        {
            if (string.IsNullOrWhiteSpace(value)) throw new Exception("O CPF não pode ser vazio.");
            
            string cpfLimpo = value.Trim();

            // AVALIA SE É REPETIDO:
            // Acessa a lista estática do Program. Verifica se existe um CPF igual, e garante que ele não conte "ele mesmo" no caso de uma edição (l != this).
            if (Program.Leitores.Exists(l => l.Cpf == cpfLimpo && l != this))
            {
                throw new Exception("Este CPF já está cadastrado no sistema!");
            }

            _cpf = cpfLimpo;
        }
    }

    public List<Livro> LivrosLeitor { get; }

    public Leitor(string nome, int idade, string cpf)
    {
        Nome = nome;
        Idade = idade;
        Cpf = cpf;
        LivrosLeitor = new List<Livro>();
    }

    // Comportamentos
    internal void AdicionarLivro(Livro livro) { this.LivrosLeitor.Add(livro); }
    internal void RemoverLivro(Livro livro) { this.LivrosLeitor.Remove(livro); }
    internal void DoarLivro(Livro livroDoado, Leitor leitorDestino)
    {
        leitorDestino.LivrosLeitor.Add(livroDoado);
        this.LivrosLeitor.Remove(livroDoado);
    }
}