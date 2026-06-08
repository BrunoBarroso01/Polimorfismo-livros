using Polimorfismo;
using Polimorfismo.modelo;


    public class Program
{
    static void Main(string[] args)
    {

        var livro = new Livro("Heranca Maligna 2", "Prof. Marcilio", DateTime.Now, "123");
        var livro2 = new Livro("Heranca Maligna 3", "Prof. M", DateTime.Now, "1234");
        var ebook = new Ebook("Heranca Maligna 4", "Prof. M", DateTime.Now, 8.9f);
        var revista = new Revista("Interface do Mal 1", "Prof. M", DateTime.Now, "2025");

        //Uma lista de materiais (classe abstrata)
        List<Material> materiais = new List<Material>();
        materiais.Add(livro);
        materiais.Add(livro2);
        materiais.Add(ebook);
        materiais.Add(revista);

        var listaTemporaria = materiais.Where(m => m.Autor.StartsWith("P"))
                                       .Where(m => m.Titulo.Contains("4"))
                                        .ToList();

        //Ter uma lista de items COBRADOS!
        List<ICobrado> cobrados = [livro, livro2, ebook, revista];

        //loop
        foreach (Material mat in materiais)
        {
            mat.ExibirInformacao();
            Console.WriteLine("Deseja emprestar o material?");
            int opc = int.Parse(Console.ReadLine());

            if (opc == 1 && mat.GetType() == typeof(Livro))
            {
                //forçando a variável mat ser um livro para acessar os métodos
                //ISSO É CHAMADO DE CAST
                ((Livro)mat).Emprestar();
            }
        }

        Console.WriteLine("#########################");

        //loop 
        foreach (var cobrado in cobrados)
        {
            cobrado.Cobrar();
            Console.WriteLine("Utilizando os métodos da INTEFACE");
            if (cobrado.GetType() == typeof(Livro))
            {
                //cast para tipo Livro
                ((Livro)cobrado).ExibirInformacao();
            }
        }
    }
}

