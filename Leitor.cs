namespace Biblioteca;

public class Leitor(string nome, byte idade, string cpf)
{
    public string Nome = nome;
    public byte Idade = idade;
    public string Cpf = cpf;
    public List<Livro> LivrosLeitor = new List<Livro>(); 
    public void AdicionarLivro(Livro livro)
    {
        this.LivrosLeitor.Add(livro);
    }
    public void RemoverLivro(Livro livro)
    {
        this.LivrosLeitor.Remove(livro);
    }
    public void DoarLivro(Livro livroDoado, Leitor leitorDestino)
    {
        leitorDestino.LivrosLeitor.Add(livroDoado);
        this.LivrosLeitor.Remove(livroDoado);
    }
}