using Support.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Support.Financeiro
{
    public class ContaBase : IContaBase
    {
        public int Conta { get; set; }

        public byte Digito { get; set; }

        public DateTime DataOperacao { get; private set; }

        public double Saldo { get; private set; }

        public List<Transacao> Historico { get; } = new List<Transacao>();

        public void Debit(double value)
        {
            this.Saldo -= value;
            this.Historico.Add(new Transacao(value, Transacao.TipoTransacao.Saque));
        }

        public void Debit(int value)
        {
            this.Saldo -= value;
            this.Historico.Add(new Transacao(value, Transacao.TipoTransacao.Saque));
        }

        public void Debit(int value, DateTime dataOperacao)
        {
            this.Saldo -= value;
            this.DataOperacao = dataOperacao;
            this.Historico.Add(new Transacao(value, dataOperacao, Transacao.TipoTransacao.Saque));
        }

        public void Debit(double value, DateTime dataOperacao)
        {
            this.Saldo -= value;
            this.DataOperacao = dataOperacao;
            this.Historico.Add(new Transacao(value, dataOperacao, Transacao.TipoTransacao.Saque));
        }
    }
}
