using Support.Exceptions;
using Support.Interfaces;

namespace Support.Financeiro
{
    public class ContaBancaria : ContaBase, IInvestimento, IComparable, IComparable<ContaBancaria>
    {

        public ContaBancaria()
        {
            this.Poupanca = false;
        }

        public ContaBancaria(string agencia, int conta, byte digito, bool poupanca)
        {
            this.Agencia = agencia;
            this.Conta = conta;
            this.Digito = digito;
            this.Poupanca = poupanca;
        }

        public ContaBancaria(int conta, byte digito)
        {
            this.Conta = conta;
            this.Digito = digito;
        }

        public TarifaOperacional Tarifa { get; set; }

        public string Instituição { get; set; } = string.Empty;

        public string Agencia { get; set; } = string.Empty;

        public Endereco? Endereco { get; set; }

        public bool Poupanca { get; set; }

        /*
        
        Tudo que está comentado aqui, foi retirado dessa classe para ser colocado na classe base.
        O objetivo é mostrar o reaproveitamento do código, com a utilização de herança.
        
        public int Conta { get; set; }

        public byte Digito { get; set; }

        public DateTime DataOperacao { get; private set; }

        public double Saldo { get; private set; }

        public void Debit(double value)
        {
            this.Saldo -= value;
        }

        public void Debit(int value)
        {
            this.Saldo -= value;
        }

        public void Debit(int value, DateTime dataOperacao)
        {
            this.Saldo -= value;
            this.DataOperacao = dataOperacao;
        }

        public void Debit(double value, DateTime dataOperacao)
        {
            this.Saldo -= value;
            this.DataOperacao = dataOperacao;
        }

 
        */

        public List<ItemExtrato> GerarExtrato()
        {
            List<ItemExtrato> extrato = new List<ItemExtrato>();

            foreach (Transacao transacao in this.Historico)
            {
                ItemExtrato entrada = new ItemExtrato(transacao.Data.ToString("dd/MM/yyyy HH:mm"), transacao.Tipo.ToString(), transacao.Valor.ToString("C2"));
                extrato.Add(entrada);
            }

            return extrato;
        }

        //Fazendo um override (sobrescrita) no método ToString() vindo de Object
        public override string ToString()
        {
            string resume = $"Banco: {this.Instituição} | Conta: {this.Conta} | Saldo: {this.Saldo:C}";
            return resume;
        }

        public void CheckAndDebit(double value, DateTime dataOperacao)
        {
            if (value < 0)
            {
                throw new InvalidDebitException("O valor informado para débito é inválido", value);
            }
            else
            {
                base.Debit(value, dataOperacao);
            }
        }

        public static bool IsEligibleForCredit(string state)
        {
            bool isEligible = false;
            
            if (state.Equals("RJ", StringComparison.OrdinalIgnoreCase))
            {
                isEligible = true;
            }

            return isEligible;
        }

        //Implementando o método vindo da Interface IComparable
        public int CompareTo(object conta)
        {
            if (conta == null) return 1;
            if (conta is ContaBancaria contaComparacao) return CompareTo(contaComparacao);

            throw new ArgumentException("Objeto não é uma conta bancária válida");
        }

        //Implementando o método vindo da Interface IComparable<T>
        public int CompareTo(ContaBancaria other)
        {
            if (other == null) return 1;

            // Se o saldo for igual, faz a ordenação numérica por conta
            if (this.Saldo == other.Saldo)
            {
                return this.Conta.CompareTo(other.Conta);
            }

            // Ordenação padrão: do maior saldo para o menor
            return (other.Saldo.CompareTo(this.Saldo));
        }

        //Implementando o método vindo da Interface IInvestimento
        public void Aplicar(double valor)
        {
            throw new NotImplementedException();
        }
    }
}
