using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polimorfismo.modelo
{
    public class Revista : Material, IEmprestavel, ICobrado
    {
        public string Edicao { get; set; }
        public bool Emprestado { get; set; }


        public Revista(string titulo, string autor, DateTime dtPublicacao, string edicao)
           : base(titulo, autor, dtPublicacao)
        {
            Edicao = edicao;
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

