using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polimorfismo.modelo
{
    public class Livro : Material, IEmprestavel, ICobrado
    {
        public string Isbn { get; set; }
        public bool Emprestado { get; set; }

        public Livro(string titulo, string autor, DateTime dtPublicacao, string isbn)
            : base(titulo, autor, dtPublicacao)
        {
            this.Isbn = isbn;
        }

        public override void ExibirInformacao()
        {
            base.ExibirInformacao();
            Console.WriteLine($"ISBN: {Isbn}");
        }

        public void Emprestar()
        {
            Console.WriteLine("Material emprestado");
        }

        public void Devolver()
        {
            Console.WriteLine("Material devolvido");
        }

        public void Cobrar()
        {
            Console.WriteLine("Cobrança realizada");
        }

    }
    
    }

