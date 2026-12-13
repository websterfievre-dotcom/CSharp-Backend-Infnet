Console.Write("Preço: "); if(decimal.TryParse(Console.ReadLine(),out var price) && price>=0){ CalculateDiscount discount=ApplyDiscount; Console.WriteLine($"Preço final: {discount(price):F2}"); } else Console.WriteLine("Preço inválido.");
static decimal ApplyDiscount(decimal price)=>price*0.90m;
delegate decimal CalculateDiscount(decimal price);