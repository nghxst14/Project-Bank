using banco1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace banco1.Transactions
{
    public class TransferTransaction : Transaction
    {
        private Conta origem;
        private Conta destino;

        public TransferTransaction(Conta origem, Conta destino, decimal valor)
            : base(valor)
        {
            this.origem = origem;
            this.destino = destino;
        }

        public Conta GetOrigem()
        {
            return origem;
        }

        public Conta GetDestino()
        {
            return destino;
        }
    }
}
