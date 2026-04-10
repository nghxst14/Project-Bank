using banco1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static banco1.Models.Conta;

namespace banco1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            /*User user1 = new User("Manel");
            User user2 = new User("Alerhandro");

            Conta conta1 = new Conta(user1, Tipo_conta.standard);
            Conta conta2 = new Conta(user1, Tipo_conta.standard);

            conta1.Depositar(100);
            conta1.Levantar(20);
            conta1.Transferir(conta2, 30);

            conta1.MostrarHistorico();
            conta2.MostrarHistorico();*/

            Bank banco1 = new Bank("Banco Central Europeu");

            User user1 = new User("Emanuel Joaquim de Sousa Oliveira da Silva Morais");

            var conta1 = banco1.CriarConta(user1, Tipo_conta.standard);

            Console.WriteLine("Qual o seu nome");

            User user2 = new User(Console.ReadLine());

            var conta2 = banco1.CriarConta(user2, Tipo_conta.standard);

            conta1.Depositar(100);
            conta1.Levantar(20);
            conta1.Transferir(conta2, 30);

            conta1.MostrarHistorico();
            conta2.MostrarHistorico();

            while(true)
            {

            }




        }
    }
}
