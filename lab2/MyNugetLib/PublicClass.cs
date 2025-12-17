using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyNugetLib
{
    public class PublicClass
    {
        public string SayHello(string name)
        {
            return $"Привет, {name}! Это публичный метод из NuGet-пакета.";
        }
    }
}

