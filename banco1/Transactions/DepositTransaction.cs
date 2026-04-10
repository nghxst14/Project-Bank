using banco1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace banco1.Transactions
{
    public class DepositTransaction : Transaction
    {
        private Conta destino;

        public DepositTransaction(Conta destino, decimal valor)
            : base(valor)
        {
            this.destino = destino;
        }

        public Conta GetDestino()
        {
            return destino;
        }
    }
}
