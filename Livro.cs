namespace Biblioteca;

public class Livro
{
    // Campos privados (Backing Fields) onde a informação real fica guardada
    private string _isbn;
    private string _titulo;
    private string _subTitulo;
    private string _escritor;
    private string _editora;
    private string _genero;
    private int _anoPublicacao;
    private string _tipoDaCapa;
    private int _numeroDePaginas;

    // --- PROPRIEDADES COM VALIDAÇÕES ---

    public string Isbn
    {
        get { return _isbn; }
        // Usamos 'init' em vez de 'set'. Só pode ser preenchido na hora do "new Livro()"
        init 
        {
            if (string.IsNullOrWhiteSpace(value)) throw new Exception("O ISBN não pode ser vazio.");
            _isbn = value.Trim(); 
        }
    }

    public string Titulo
    {
        get { return _titulo; }
        set
        {
            if (string.IsNullOrWhiteSpace(value)) throw new Exception("O Título não pode ser vazio.");
            _titulo = value.Trim(); // .Trim() remove espaços antes e depois do texto
        }
    }

    public string SubTitulo
    {
        get { return _subTitulo; }
        set
        {
            if (string.IsNullOrWhiteSpace(value)) throw new Exception("O Subtítulo não pode ser vazio.");
            _subTitulo = value.Trim();
        }
    }

    public string Escritor
    {
        get { return _escritor; }
        set
        {
            if (string.IsNullOrWhiteSpace(value)) throw new Exception("O Escritor não pode ser vazio.");
            _escritor = value.Trim();
        }
    }

    public string Editora
    {
        get { return _editora; }
        set
        {
            if (string.IsNullOrWhiteSpace(value)) throw new Exception("A Editora não pode ser vazia.");
            _editora = value.Trim();
        }
    }

    public string Genero
    {
        get { return _genero; }
        set
        {
            if (string.IsNullOrWhiteSpace(value)) throw new Exception("O Gênero não pode ser vazio.");
            _genero = value.Trim();
        }
    }

    public string TipoDaCapa
    {
        get { return _tipoDaCapa; }
        set
        {
            if (string.IsNullOrWhiteSpace(value)) throw new Exception("O Tipo da Capa não pode ser vazio.");
            _tipoDaCapa = value.Trim();
        }
    }

    public int AnoPublicacao
    {
        get { return _anoPublicacao; }
        set
        {
            // Pega o ano em que estamos dinamicamente (DateTime.Now.Year)
            if (value < 1970 || value > DateTime.Now.Year)
                throw new Exception($"O ano de publicação deve ser entre 1970 e {DateTime.Now.Year}.");
            
            _anoPublicacao = value;
        }
    }

    public int NumeroDePaginas
    {
        get { return _numeroDePaginas; }
        set
        {
            if (value < 0) throw new Exception("O número de páginas não pode ser negativo.");
            _numeroDePaginas = value;
        }
    }

    // CONSTRUTOR ATUALIZADO (Incluindo ISBN)
    public Livro(string isbn, string titulo, string subTitulo, string escritor, string editora, string genero, int anoPublicacao, string tipoDaCapa, int numeroDePaginas)
    {
        Isbn = isbn; // Vai passar pelo 'init'
        Titulo = titulo; // Vai passar pelas regras do 'set'
        SubTitulo = subTitulo;
        Escritor = escritor;
        Editora = editora;
        Genero = genero;
        AnoPublicacao = anoPublicacao;
        TipoDaCapa = tipoDaCapa;
        NumeroDePaginas = numeroDePaginas;
    }
}