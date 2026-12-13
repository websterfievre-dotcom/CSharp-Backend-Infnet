Console.Write("Nome: "); var first=Console.ReadLine()??""; Console.Write("Sobrenome: "); var last=Console.ReadLine()??"";
Func<string,string,string> transform=Concat; transform+=Upper; transform+=RemoveSpaces;
Console.WriteLine($"Multicast: {transform(first,last)}");
Console.WriteLine($"Pipeline: {string.Concat(Concat(first,last).ToUpperInvariant().Where(c=>!char.IsWhiteSpace(c)))}");
// Multicast executa todos os métodos com os mesmos argumentos e retorna somente o último resultado.
static string Concat(string a,string b)=>a+" "+b;
static string Upper(string a,string b)=>Concat(a,b).ToUpperInvariant();
static string RemoveSpaces(string a,string b)=>string.Concat(Concat(a,b).Where(c=>!char.IsWhiteSpace(c)));