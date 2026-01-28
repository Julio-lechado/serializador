using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace serializacion2
{
    class Persona
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }

        public Persona(int id, string name, int age)
        {
            Id = id;
            Name = name;
            Age = age;
        }

        public void Mostrar()
        {
            Console.WriteLine($"id: {Id}, name: {Name}, age: {Age}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
           

            Console.ReadLine("hola mundo");

        }
    }
}

