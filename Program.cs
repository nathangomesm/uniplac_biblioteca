namespace Biblioteca;

//Nathan Gomes de Mattos

internal class Program
{
    public List<Leitor> Leitores = new List<Leitor>();
    public List<Livro> Livros = new List<Livro>();

    public static void Main(string[] args)
    {
        Program app = new Program();

        // - DADOS DE TESTE
        // adicionando 3 Leitores
        app.Leitores.Add(new Leitor("João Silva", 25, "11122233344"));
        app.Leitores.Add(new Leitor("Maria Souza", 30, "55566677788"));
        app.Leitores.Add(new Leitor("Carlos Eduardo", 18, "99900011122"));

        // adicionando 3 Livros
        app.Livros.Add(new Livro("1984", "O Grande Irmão", "George Orwell", "Cia das Letras", "Distopia", 1949, "Mole", 416));
        app.Livros.Add(new Livro("O Hobbit", "Lá e de Volta Outra Vez", "J.R.R. Tolkien", "HarperCollins", "Fantasia", 1937, "Dura", 336));
        app.Livros.Add(new Livro("Duna", "Planeta Deserto", "Frank Herbert", "Aleph", "Ficção Científica", 1965, "Dura", 680));

        bool executando = true;
        string opcao;

        while (executando)
        {
            Console.WriteLine("\n--- MENU BIBLIOTECA ---");
            Console.WriteLine("1 - Cadastrar Leitor");
            Console.WriteLine("2 - Listar todos os Leitores");
            Console.WriteLine("3 - Cadastrar Livro");
            Console.WriteLine("4 - Listar todos os Livros");
            Console.WriteLine("5 - Emprestar livros");
            Console.WriteLine("6 - Devolver livros");
            Console.WriteLine("7 - Doar livros");
            Console.WriteLine("8 - Editar dados do Leitor");
            Console.WriteLine("9 - Excluir Leitor");
            Console.WriteLine("10 - Editar livro específico de um leitor");
            Console.WriteLine("11 - Remover livro perdido");
            Console.WriteLine("12 - Buscar Leitor específico (por CPF)");
            Console.WriteLine("13 - Pesquisar quem está com um livro");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha uma opção: ");

            opcao = Console.ReadLine()!;

            switch (opcao)
            {
                case "1":
                    {
                        Console.WriteLine("\n-- NOVO LEITOR --");

                        Console.Write("Digite o CPF: ");
                        string cpf = Console.ReadLine()!;

                        if (app.Leitores.Exists(l => l.Cpf == cpf))
                        {
                            Console.WriteLine("\nErro: Já existe um leitor cadastrado com este CPF!");
                            break;
                        }

                        Console.Write("Digite o nome: ");
                        string nome = Console.ReadLine()!;

                        Console.Write("Digite a idade: ");
                        byte idade = byte.Parse(Console.ReadLine()!);

                        Leitor novoLeitor = new Leitor(nome, idade, cpf);
                        app.Leitores.Add(novoLeitor);

                        Console.WriteLine("\nLeitor cadastrado com sucesso!");
                    }
                    break;

                case "2":
                    Console.WriteLine("\n-- LISTA DE LEITORES --");
                    if (app.Leitores.Count == 0)
                    {
                        Console.WriteLine("Nenhum leitor cadastrado ainda.");
                    }
                    else
                    {
                        foreach (Leitor leitorAtual in app.Leitores)
                        {
                            Console.WriteLine($"\n- Nome: {leitorAtual.Nome} | Idade: {leitorAtual.Idade} | CPF: {leitorAtual.Cpf}");
                            if (leitorAtual.LivrosLeitor.Count == 0)
                            {
                                Console.WriteLine("  > Nenhum livro emprestado no momento.");
                            }
                            else
                            {
                                Console.WriteLine("  > Livros emprestados para este leitor:");
                                foreach (Livro livroEmprestado in leitorAtual.LivrosLeitor)
                                {
                                    Console.WriteLine($"    * {livroEmprestado.Titulo} | {livroEmprestado.SubTitulo} ({livroEmprestado.Escritor})");
                                }
                            }
                            Console.WriteLine("-------------------------------------------------");
                        }
                    }
                    break;

                case "3":
                    Console.WriteLine("\n-- NOVO LIVRO --");
                    Console.Write("Digite o Título: ");
                    string titulo = Console.ReadLine()!;
                    Console.Write("Digite a SubTítulo: ");
                    string subTitulo = Console.ReadLine()!;
                    Console.Write("Digite o escritor: ");
                    string escritor = Console.ReadLine()!;
                    Console.Write("Digite a editora: ");
                    string editora = Console.ReadLine()!;
                    Console.Write("Digite o genero: ");
                    string genero = Console.ReadLine()!;
                    
                    int anoPublicacao;
                    Console.Write("Digite o ano de publicação: ");
                    while (!int.TryParse(Console.ReadLine(), out anoPublicacao))
                    {
                        Console.WriteLine("Valor inválido! Por favor, digite apenas números.");
                        Console.Write("Digite o ano de publicação: ");
                    }
                    
                    Console.Write("Digite o tipo da capa: ");
                    string tipoDaCapa = Console.ReadLine()!;
                    
                    int numeroDePaginas;
                    Console.Write("Digite o número de páginas: ");
                    while (!int.TryParse(Console.ReadLine(), out numeroDePaginas))
                    {
                        Console.WriteLine("Valor inválido! Por favor, digite apenas números.");
                        Console.Write("Digite o número de páginas: ");
                    }

                    Livro novoLivro = new Livro(titulo, subTitulo, escritor, editora, genero, anoPublicacao, tipoDaCapa, numeroDePaginas);
                    app.Livros.Add(novoLivro);
                    Console.WriteLine("\nLivro cadastrado com sucesso!");
                    break;

                case "4":
                    Console.WriteLine("\n-- LISTA DE LIVROS --");
                    if (app.Livros.Count == 0)
                    {
                        Console.WriteLine("Nenhum livro cadastrado ainda.");
                    }
                    else
                    {
                        foreach (Livro livroAtual in app.Livros)
                        {
                            Console.WriteLine($"- Titulo: {livroAtual.Titulo} | SubTitulo: {livroAtual.SubTitulo} | Escritor: {livroAtual.Escritor} | Editora: {livroAtual.Editora} | Gênero: {livroAtual.Genero} | Ano Publicacao: {livroAtual.AnoPublicacao} | Tipo Da Capa: {livroAtual.TipoDaCapa} | Numero De Paginas: {livroAtual.NumeroDePaginas}\n-----------------------------------------------------------------");
                        }
                    }
                    break;

                case "5":
                    {
                        Console.WriteLine("\n-- EMPRESTAR LIVRO --");
                        if (app.Leitores.Count == 0 || app.Livros.Count == 0)
                        {
                            Console.WriteLine("Atenção: Você precisa ter pelo menos 1 Leitor e 1 Livro cadastrados para fazer isso!");
                            break;
                        }
                        Console.Write("Digite o CPF do leitor que vai pegar o livro: ");
                        string cpfBusca = Console.ReadLine()!;
                        Leitor leitorEncontrado = app.Leitores.Find(l => l.Cpf == cpfBusca);

                        Console.Write("Digite o Título do livro desejado: ");
                        string tituloBusca = Console.ReadLine()!;
                        Livro livroEncontrado = app.Livros.Find(l => l.Titulo == tituloBusca);

                        if (leitorEncontrado != null && livroEncontrado != null)
                        {
                            leitorEncontrado.AdicionarLivro(livroEncontrado);
                            Console.WriteLine($"\nO livro '{livroEncontrado.Titulo}' foi emprestado para {leitorEncontrado.Nome}.");
                        }
                        else
                        {
                            Console.WriteLine("\nErro: Leitor ou Livro não encontrado.");
                        }
                    }
                    break;

                case "6":
                    {
                        Console.WriteLine("\n-- DEVOLVER LIVRO --");
                        if (app.Leitores.Count == 0 || app.Livros.Count == 0) { break; }

                        Console.Write("Digite o CPF do leitor que vai devolver o livro: ");
                        string cpfBusca = Console.ReadLine()!;
                        Leitor leitorEncontrado = app.Leitores.Find(l => l.Cpf == cpfBusca);

                        if (leitorEncontrado != null)
                        {
                            Console.Write("Digite o Título do livro que deseja devolver: ");
                            string tituloBusca = Console.ReadLine()!;
                            Livro livroEncontrado = leitorEncontrado.LivrosLeitor.Find(l => l.Titulo == tituloBusca);

                            if (livroEncontrado != null)
                            {
                                leitorEncontrado.RemoverLivro(livroEncontrado);
                                Console.WriteLine($"\nO livro '{livroEncontrado.Titulo}' foi devolvido.");
                            }
                            else { Console.WriteLine("\nErro: Esse leitor não possui este livro emprestado."); }
                        }
                        else { Console.WriteLine("\nErro: Leitor não encontrado."); }
                    }
                    break;

                case "7":
                    {
                        Console.WriteLine("\n-- DOAR LIVRO --");
                        if (app.Leitores.Count < 2) { break; }

                        Console.Write("Digite o CPF do leitor que vai DOAR o livro: ");
                        string cpfOrigem = Console.ReadLine()!;
                        Leitor leitorOrigem = app.Leitores.Find(l => l.Cpf == cpfOrigem);

                        Console.Write("Digite o CPF do leitor que vai RECEBER o livro: ");
                        string cpfDestino = Console.ReadLine()!;
                        Leitor leitorDestino = app.Leitores.Find(l => l.Cpf == cpfDestino);

                        if (leitorOrigem != null && leitorDestino != null)
                        {
                            Console.Write("Digite o Título do livro que será doado: ");
                            string tituloBusca = Console.ReadLine()!;
                            Livro livroDoado = leitorOrigem.LivrosLeitor.Find(l => l.Titulo == tituloBusca);

                            if (livroDoado != null)
                            {
                                leitorOrigem.DoarLivro(livroDoado, leitorDestino);
                                Console.WriteLine($"\nO livro '{livroDoado.Titulo}' foi doado.");
                            }
                            else { Console.WriteLine("\nErro: O leitor de origem não possui esse livro."); }
                        }
                        else { Console.WriteLine("\nErro: Leitores não encontrados."); }
                    }
                    break;

                case "8":
                    {
                        Console.WriteLine("\n-- EDITAR LEITOR --");
                        Console.Write("Digite o CPF do leitor que deseja editar: ");
                        string cpfBusca = Console.ReadLine()!;
                        
                        Leitor leitorEncontrado = app.Leitores.Find(l => l.Cpf == cpfBusca);

                        if (leitorEncontrado != null)
                        {
                            Console.Write("Digite o novo nome: ");
                            leitorEncontrado.Nome = Console.ReadLine()!;

                            Console.Write("Digite a nova idade: ");
                            leitorEncontrado.Idade = byte.Parse(Console.ReadLine()!);
                            
                            Console.WriteLine("\nDados do leitor atualizados com sucesso!");
                        }
                        else
                        {
                            Console.WriteLine("\nErro: Leitor não encontrado.");
                        }
                    }
                    break;

                case "9":
                    {
                        Console.WriteLine("\n-- EXCLUIR LEITOR --");
                        Console.Write("Digite o CPF do leitor que deseja excluir: ");
                        string cpfBusca = Console.ReadLine()!;
                        
                        Leitor leitorEncontrado = app.Leitores.Find(l => l.Cpf == cpfBusca);

                        if (leitorEncontrado != null)
                        {
                            if (leitorEncontrado.LivrosLeitor.Count > 0)
                            {
                                Console.WriteLine("\nErro: Este leitor possui livros emprestados. Devolva-os antes de excluir o cadastro.");
                            }
                            else
                            {
                                app.Leitores.Remove(leitorEncontrado);
                                Console.WriteLine("\nLeitor removido do sistema com sucesso!");
                            }
                        }
                        else
                        {
                            Console.WriteLine("\nErro: Leitor não encontrado.");
                        }
                    }
                    break;

                case "10":
                    {
                        Console.WriteLine("\n-- EDITAR LIVRO DO LEITOR --");
                        
                        Console.Write("Digite o CPF do leitor: ");
                        string cpfBusca = Console.ReadLine()!;
                        Leitor leitor = app.Leitores.Find(l => l.Cpf == cpfBusca);

                        if (leitor != null)
                        {
                            Console.Write("Digite o Título do livro que deseja editar: ");
                            string tituloBusca = Console.ReadLine()!;
                            Livro livro = leitor.LivrosLeitor.Find(l => l.Titulo == tituloBusca);

                            if (livro != null)
                            {
                                Console.Write("Digite o novo Título (ou repita o atual): ");
                                livro.Titulo = Console.ReadLine()!;
                                
                                Console.Write("Digite a nova Editora: ");
                                livro.Editora = Console.ReadLine()!;
                                
                                Console.WriteLine("\nLivro atualizado com sucesso!");
                            }
                            else { Console.WriteLine("\nErro: Livro não encontrado com este leitor."); }
                        }
                        else { Console.WriteLine("\nErro: Leitor não encontrado."); }
                    }
                    break;

                case "11":
                    {
                        Console.WriteLine("\n-- INFORMAR LIVRO PERDIDO --");
                        
                        Console.Write("Digite o CPF do leitor que perdeu o livro: ");
                        string cpfBusca = Console.ReadLine()!;
                        Leitor leitor = app.Leitores.Find(l => l.Cpf == cpfBusca);

                        if (leitor != null)
                        {
                            Console.Write("Digite o Título do livro perdido: ");
                            string tituloBusca = Console.ReadLine()!;
                            Livro livroPerdido = leitor.LivrosLeitor.Find(l => l.Titulo == tituloBusca);

                            if (livroPerdido != null)
                            {
                                leitor.RemoverLivro(livroPerdido);
                                app.Livros.Remove(livroPerdido);
                                Console.WriteLine($"\nO livro '{livroPerdido.Titulo}' foi removido do sistema por perda.");
                            }
                            else { Console.WriteLine("\nErro: Livro não encontrado com este leitor."); }
                        }
                        else { Console.WriteLine("\nErro: Leitor não encontrado."); }
                    }
                    break;

                case "12":
                    {
                        Console.WriteLine("\n-- BUSCAR LEITOR ESPECÍFICO --");
                        
                        Console.Write("Digite o CPF do leitor: ");
                        string cpfBusca = Console.ReadLine()!;
                        Leitor leitor = app.Leitores.Find(l => l.Cpf == cpfBusca);

                        if (leitor != null)
                        {
                            Console.WriteLine($"\n- Nome: {leitor.Nome} | Idade: {leitor.Idade} | CPF: {leitor.Cpf}");
                            if (leitor.LivrosLeitor.Count == 0)
                            {
                                Console.WriteLine("  > Nenhum livro emprestado.");
                            }
                            else
                            {
                                Console.WriteLine("  > Livros emprestados:");
                                foreach (Livro l in leitor.LivrosLeitor)
                                {
                                    Console.WriteLine($"    * {l.Titulo}");
                                }
                            }
                        }
                        else { Console.WriteLine("\nErro: Leitor não encontrado."); }
                    }
                    break;

                case "13":
                    {
                        Console.WriteLine("\n-- PESQUISAR LEITOR POR LIVRO --");
                        Console.Write("Digite o Título do livro que deseja buscar: ");
                        string tituloBuscado = Console.ReadLine()!;
                        bool encontrouAlguem = false;

                        foreach (Leitor leitorAtual in app.Leitores)
                        {
                            if (leitorAtual.LivrosLeitor.Exists(l => l.Titulo == tituloBuscado))
                            {
                                Console.WriteLine($"\n=> O livro '{tituloBuscado}' está com o leitor: {leitorAtual.Nome} (CPF: {leitorAtual.Cpf})");
                                encontrouAlguem = true;
                            }
                        }

                        if (!encontrouAlguem)
                        {
                            Console.WriteLine("\nNenhum leitor está com este livro no momento.");
                        }
                    }
                    break;

                case "0":
                    Console.WriteLine("\nSaindo do sistema...");
                    executando = false;
                    break;

                default:
                    Console.WriteLine("\nOpção inválida. Tente novamente.");
                    break;
            }
        }
    }
}