using System;

namespace Aula_09___POO
{
    public class Pessoa
    {
        public string nome;
        public int idade;

    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("\n\t Etapa 1: Criando o Objeto\n");

            Pessoa pessoa1 = new Pessoa();

            pessoa1.nome = "Higor";
            pessoa1.idade = 25;

            Pessoa pessoa2 = new Pessoa();

            pessoa2.nome = "Ana";
            pessoa2.idade = 30;

            Console.WriteLine($"\n\t Nome:{pessoa1.nome}, Idade {pessoa1.idade}");
            Console.WriteLine($"\n\t Nome:{pessoa2.nome}, Idade {pessoa2.idade}");

        }
    }
}








