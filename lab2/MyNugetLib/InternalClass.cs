using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyNugetLib
{
    internal class InternalClass
    {
        public string HiddenMethod()
        {
            return "Это internal метод — он недоступен вне самой сборки.";
        }
    }
}

