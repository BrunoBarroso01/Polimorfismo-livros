using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polimorfismo
{
    public interface IEmprestavel
    {
        public bool Emprestado { get; set; }

        public void Emprestar();
        public void Devolver();
    }
    
    }

