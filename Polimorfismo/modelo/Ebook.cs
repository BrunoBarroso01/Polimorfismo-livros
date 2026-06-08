using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polimorfismo.modelo
{
    public class Ebook : Material, ICobrado
    {
        public float TamanhoMb { get; set; }

        public Ebook(string titulo, string autor, DateTime dtPublicacao, float tamanhoMb)
            : base(titulo, autor, dtPublicacao)
        {
            TamanhoMb = tamanhoMb;
        }

        public override void ExibirInformacao()
        {
            base.ExibirInformacao();
            Console.WriteLine($"Tamanho: {TamanhoMb} MB");
        }

        public void Cobrar()
        {
            throw new NotImplementedException();
        }
    }
    
    }

