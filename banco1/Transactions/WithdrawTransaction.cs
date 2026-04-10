using banco1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace banco1.Transactions
{
    public class WithdrawTransaction : Transaction
    {
        private Conta origem;

        public WithdrawTransaction(Conta origem, decimal valor)
        : base(valor)
        {
            this.origem = origem;
        }

        public Conta GetOrigem()
        {
            return origem;
        }
    }
}
