//Se o objetivo for criar um record imutável, defina diretamente os valores a serem recebidos)
public record ItemExtrato(string Data, string Operacao, string ValorFormatado);


//Se o objetivo for criar um record mutável, defina suas propriedades como em uma classe (exemplo abaixo)
/*
public record ItemExtrato
{
    public string Data { get; set; }

    public string Operacao { get; set; }

    public string ValorFormatado { get; set; }
}
*/

//Se o objetivo for criar um record parcialmente mutável, defina suas propriedades como em uma classe (exemplo abaixo)
/*
public record ItemExtrato(string Operacao)
{
    public string Data { get; set; } = string.Empty;

    public string ValorFormatado { get; set; } = string.Empty;
}
*/
