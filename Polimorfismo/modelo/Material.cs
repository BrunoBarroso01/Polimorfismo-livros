using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polimorfismo.modelo
{
    public abstract class Material
    {
        public string Titulo { get; set; }
        public string Autor { get; set; }

        public DateTime DtPublicacao {  get; set; }

        public Material (string titulo, string autor,DateTime dtpublicacao)
        {
            Titulo = titulo;
            Autor = autor;
            DtPublicacao = dtpublicacao;

        }

        public virtual void ExibirInformacao()
        {
            Console.WriteLine($"Titulo: {Titulo}\nAutor:{Autor}\nPublicacao:{DtPublicacao}");

        }
    }

}
