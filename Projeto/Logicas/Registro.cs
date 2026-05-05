using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto.Logicas
{
    internal class Registro
    {
        public int valor { get; set; }

        public string Clasificar()
        {if (valor > 0)     
        return "baixa";
            else if (valor <= 180)
                return "normal";
            else 
                return "alta";

        }
    }
}
