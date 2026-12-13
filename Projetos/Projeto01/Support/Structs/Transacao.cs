public readonly struct Transacao
{

    public enum TipoTransacao
    {
        Deposito = 1,
        Saque = 2,
        Juros = 3
    }

    public DateTime Data { get; init; }
    public double Valor { get; init; }
    public TipoTransacao Tipo { get; init; }

    public Transacao(double valor, TipoTransacao tipo)
    {
        Data = DateTime.Now;
        Valor = valor;
        Tipo = tipo;
    }

    public Transacao(double valor, DateTime dataOperacao, TipoTransacao tipo)
    {
        Data = dataOperacao;
        Valor = valor;
        Tipo = tipo;
    }

}
