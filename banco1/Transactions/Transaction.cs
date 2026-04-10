using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;

namespace banco1.Transactions
{
    public abstract class Transaction
    {
        protected decimal valor;
        protected DateTime data;
        protected decimal novoSaldo;
        protected EstadoTransacao estado;

        public Transaction(decimal valor)
        {
            this.valor = valor;
            this.data = DateTime.Now;
            this.estado = EstadoTransacao.Pendente;
        }


        //Funçoes*************************************
        public void DefinirNovoSaldo(decimal saldo)
        {
            this.novoSaldo = saldo;
        }

        public void MarcarComoConcluida()
        {
            this.estado = EstadoTransacao.Concluido;
        }


        //Gets*************************************
        public decimal GetValor()
        {
            return valor;
        }

        public DateTime GetData()
        {
            return data;
        }

        public decimal GetNovoSaldo()
        {
            return novoSaldo;
        }

        public EstadoTransacao GetEstado()
        {
            return estado;
        }


    }

    public enum EstadoTransacao { Concluido, Pendente, Cancelado }
}
