using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace banco1.Models
{
    class Bank
    {
        private string name;
        private static int nextId = 1;
        private int id;
        private List<Conta> contas;

        public Bank(string name)
        {
            this.name = name;
            this.id = nextId++;
            this.contas = new List<Conta>();
        }

        public string GetName()
        {
            return name;
        }

        public int GetId()
        {
            return id;
        }

        public Conta CriarConta(User titular , Conta.Tipo_conta tipo)
        {
            var conta = new Conta(titular, tipo);
            contas.Add(conta);
            return conta;
        }

        public Conta ProcurarConta(int id)
        {
            foreach(var conta in contas)
            {
                if(id == conta.GetId())
                {
                    return conta;
                }
            }

            return null;
        }

        public void Transferir(int idOrigem , int idDestino , int valor)
        {
            var origem = ProcurarConta(idOrigem);
            var destino = ProcurarConta(idDestino);

            if (origem == null)
            {
                Console.WriteLine("Conta inexistente");
                return;
            }
            if (destino == null)
            {
                Console.WriteLine("Conta inexistente");
                return;
            }

            origem.Transferir(destino, valor);
            
        }
    }
}
