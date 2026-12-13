using Support.Financeiro;

namespace Support
{
    public class Person
    {

        public enum DocumentoOficial
        {
            Rg = 1,
            Cpf = 2,
            Passaporte = 3
        }

        public ContaBancaria? ContaBancaria { get; set; } = null;

        public DocumentoOficial TipoDocumento { get; set; } = DocumentoOficial.Cpf;

        public DateTime Nascimento { get; set; }

        private string _endereco = string.Empty;
        public string Endereco
        {
            get
            {
                return _endereco;
            }
            set
            {
                _endereco = value;
            }
        }


        public string Nome = string.Empty;

        public string Sobrenome { get; set; } = string.Empty;

        public string NomeCompleto => $"{Nome} {Sobrenome}";

        #region Métodos

        public int RetornarIdade()
        {
            if (Nascimento == DateTime.MinValue)
                return 0;

            int idade = DateTime.Now.Year - this.Nascimento.Year;

            if (Nascimento > DateTime.Now.AddYears(-idade))
                idade--;

            return idade;
        }

        public (double years, double months, double days) RetornarIdadeCompleta()
        {
            if (this.Nascimento == DateTime.MinValue)
                return (0, 0, 0);

            double tempo = (DateTime.Now - this.Nascimento).TotalDays;
            double anos = Math.Truncate(tempo / 365);
            double meses = Math.Truncate((tempo % 365) / 30);
            double dias = Math.Truncate((tempo % 365) % 30);

            return (anos, meses, dias);
        }

        public bool EhMaiorDeIdade()
            => this.Nascimento.AddYears(18) <= DateTime.Today;

        #endregion
    }



    public interface ISeguranca
    {
        bool CheckAccountLogin();
    }

    public interface ISegurancaIntranet : ISeguranca
    {
        bool CheckAccountLogin();

        bool CheckAccountLoginByToken();
    }
}
