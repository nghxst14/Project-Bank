using banco1.Transactions;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace banco1.Models
{
    public class Conta
    {
        private static int nextId = 1;
        private int id;
        private decimal saldo;
        private List<Transaction> historico;
        private User titular;
        private Estado_conta estado_conta;
        private Tipo_conta tipo_conta;


        public Conta(User titular, Tipo_conta tipo)
        {
            this.titular = titular;
            this.id = nextId++;
            this.saldo = 0;
            this.estado_conta = Estado_conta.ativa;
            this.tipo_conta = tipo;
            this.historico = new List<Transaction>();
        }

        public enum Estado_conta { ativa, bloqueada, fechada };

        public enum Tipo_conta { standard, premium };


        public Estado_conta GetEstado_Conta()
        {
            return estado_conta;
        }

        public decimal GetSaldo()
        {
            return saldo;
        }

        public int GetId()
        {
            return id;
        }


        //Depositar*************************************
        public void Depositar(decimal valor)
        {
            if (valor <= 0)
            {
                Console.WriteLine($"Deposito Invalido: Valor invalido");
                return;
            }

            if (estado_conta != Estado_conta.ativa)
            {
                Console.WriteLine($"Deposito Invalido: Conta {estado_conta}");
                return;
            }

            saldo += valor;

            var transaction = new DepositTransaction(this, valor);

            transaction.DefinirNovoSaldo(saldo);
            transaction.MarcarComoConcluida();

            historico.Add(transaction);

        }


        //Levantar*************************************
        public void Levantar(decimal valor)
        {
            if (estado_conta != Estado_conta.ativa)
            {
                Console.WriteLine($"Levantamento Invalido: Conta {estado_conta}");
                return;
            }

            if (valor <= 0)
            {
                Console.WriteLine("Levantamento Invalido: Valor invalido");
                return;
            }

            if (valor > saldo)
            {
                Console.WriteLine("Levantamento Invalido: Saldo insuficiente");
                return;
            }

            saldo -= valor;

            var transaction = new WithdrawTransaction(this, valor);

            transaction.DefinirNovoSaldo(saldo);
            transaction.MarcarComoConcluida();

            historico.Add(transaction);
        }

        //Transferir*************************************
        public void Transferir(Conta destino , decimal valor)
        {
            if (estado_conta != Estado_conta.ativa)
            {
                Console.WriteLine($"Trasferencia Invalida: Conta {estado_conta}");
                return;
            }

            if (destino.estado_conta != Estado_conta.ativa)
            {
                Console.WriteLine($"Trasferencia Invalida: Conta destino {destino.estado_conta}");
                return;
            }

            if (valor <= 0)
            {
                Console.WriteLine("Trasferencia Invalida: Valor Invalido");
                return;
            }

            if (valor > saldo)
            {
                Console.WriteLine("Trasferencia Invalida: Saldo Insuficiente");
                return;
            }

            saldo -= valor;
            destino.ReceberTransferencia(valor);

            var transactionOrigem = new TransferTransaction(this, destino, valor);
            transactionOrigem.DefinirNovoSaldo(saldo);
            transactionOrigem.MarcarComoConcluida();
            historico.Add(transactionOrigem);

            var transactionDestino = new TransferTransaction(this, destino, valor);
            transactionDestino.DefinirNovoSaldo(destino.GetSaldo());
            transactionDestino.MarcarComoConcluida();
            destino.historico.Add(transactionDestino);
        }


        //Receber Transferencia***************************
        public void ReceberTransferencia(decimal valor)
        {
            this.saldo += valor;
        }

        public void MostrarHistorico()
        {
            foreach (var t in historico)
            {
                if (t is DepositTransaction)
                {
                    Console.WriteLine($"+{t.GetValor()}€ -> saldo: {t.GetNovoSaldo()}");
                }
                else if (t is WithdrawTransaction)
                {
                    Console.WriteLine($"-{t.GetValor()}€ -> saldo: {t.GetNovoSaldo()}");
                }
                else if (t is TransferTransaction)
                {
                    Console.WriteLine($"Transferência: {t.GetValor()}€ -> saldo: {t.GetNovoSaldo()}");
                }
            }
        }
    }
}
