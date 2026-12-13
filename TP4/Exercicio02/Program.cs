Console.Write("Idioma (pt/en/es): "); var language=Console.ReadLine(); Console.Write("Nome: "); var name=Console.ReadLine() ?? "";
Action<string> pt=n=>Console.WriteLine($"Bem-vindo, {n}!");
Action<string> en=n=>Console.WriteLine($"Welcome, {n}!");
Action<string> es=n=>Console.WriteLine($"¡Bienvenido, {n}!");
Action<string>? welcome=language switch {"pt"=>pt,"en"=>en,"es"=>es,_=>null}; if(welcome is null) Console.WriteLine("Idioma inválido."); else welcome(name);