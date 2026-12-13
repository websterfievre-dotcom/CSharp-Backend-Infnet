using ConsoleExemplo1.Classes;
using Support;
using Support.Exceptions;
using Support.Financeiro;
using Support.Transporte;
using Support.Utilitarios;
using System.Collections;
using System.Diagnostics.CodeAnalysis;

namespace ConsoleExemplo1
{
    internal class Program
    {
        /// <summary>
        /// Chame aqui, cada um dos métodos para ver o funcionamento. Procure executar depurando,
        /// para testar o debug e entender a execução de cada linha.
        /// Cada region tem os métodos usados em aula, sobre cada tópico abordado.
        /// </summary>
        static void Main(string[] args)
        {
            UseRangeConstructor();
        }


        #region Datas

        static void InicializarDatas()
        {
            DateTime defaultDate = DateTime.MinValue;
            DateTime currentDate = DateTime.Now;
            DateTime currentDateUtc = DateTime.UtcNow;
            DateTime dateConstructor = new DateTime(2026, 2, 18);
            DateTime dateConstructorNew = new(2026, 4, 25, 14, 34, 55);

            string resume = $@"Default: {defaultDate}
                               Corrente: {currentDate}
                               Corrente UTC: {currentDateUtc}
                               Construtor: {dateConstructor}
                               Construtor New: {dateConstructorNew}";

            //string resume2 =
            //            $"Default: {defaultDate}\n" +
            //            $"Corrente: {currentDate}\n" +
            //            $"Corrente UTC: {currentDateUtc}\n" +
            //            $"Construtor: {dateConstructor}\n +" +
            //            $"Construtor New: {dateConstructorNew}";

            //raw string literal (.Net 8.0)
            string resume3 = $"""
                            Default: {defaultDate:MM}
                            Corrente: {currentDate}
                            Corrente UTC: {currentDateUtc}
                            Construtor: {dateConstructor}
                            Construtor New: {dateConstructorNew}
                            """;


            Console.WriteLine(resume);
            Console.WriteLine();
            Console.WriteLine(resume3);

            Console.ReadLine();

        }

        static void ExibirDatas()
        {
            DateTime start = new DateTime(2026, 7, 1);
            DateTime currentData = DateTime.Now;
            DateTime tomorrow = currentData.AddDays(1);
            DateTime yesterday = currentData.AddDays(-1);
            int days = currentData.Subtract(start).Days;

            string resume = @$"Hoje: {currentData:dd/MM/yyyy}
                            Amanhã: {tomorrow:dd/MM/yyyy}
                            Ontem: {yesterday:dd/MM/yyyy}
                            Dias até hoje: {days}";

            //string resume =
            //            $"Hoje: {currentData:dd/MM/yyyy}\n" +
            //            $"Amanhã: {tomorrow:dd/MM/yyyy}\n" +
            //            $"Ontem: {yesterday:dd/MM/yyyy}\n" +
            //            $"Dias até: {days}";

            //string resume = $"""
            //                Hoje: {currentData:dd/MM/yyyy}
            //                Amanhã: {tomorrow:dd/MM/yyyy}
            //                Ontem: {yesterday:dd/MM/yyyy}
            //                Dias até hoje: {days}
            //                """;

            Console.WriteLine(resume);
            Console.ReadLine();
        }

        #endregion

        #region Operadores

        static void SampleOperators()
        {
            //Operadores e precedência
            double implicitPrecedence = 4 + 8 * 3;
            Console.WriteLine($"Precedência implícita: {implicitPrecedence}");
            Console.WriteLine();

            double explicitPrecedence = (4 + 8) * 3;
            Console.WriteLine($"Precedência explícita: {explicitPrecedence}");

            double moreExplicitPrecedence = (explicitPrecedence * 3.7) / 2;
            Console.WriteLine($"Precedência explícita: {moreExplicitPrecedence}");
            Console.ReadLine();

        }

        #endregion

        #region Nullables

        static void DisplayAge()
        {
            int inicio = 90;
            int? idade = null;

            if (idade.HasValue)
            {
                Console.WriteLine($"A idade inicial é: {idade.Value}");
            }
            else
            {
                Console.Write($"A idade não foi informada");
            }
        }

        static void DisplaySalary()
        {
            Nullable<double> salario = 100D;
            if (salario.HasValue)
            {
                Console.WriteLine($"O salário do professor é: {salario.Value}");
            }
            else
            {
                Console.WriteLine($"O salário do professor não foi informado");
            }
        }

        static void DisplayAllValues()
        {
            double? growthFactor = null;

            Console.WriteLine($"EXibição do método ToString(): {growthFactor}");
            Console.WriteLine($"Variável 'growthFactor' é nula?: {growthFactor is null}");
            Console.WriteLine($"Variável 'growthFactor' é nula?: {growthFactor is not null}");

            if (growthFactor is not null)
            {
                Console.WriteLine($"Checagem no if. Variável 'growthFactor' não é nula");
            }
            else
            {
                Console.WriteLine($"Checagem no if. Variável 'growthFactor' é nula");
            }
        }

        static void DisplayCoalesce()
        {
            string comparativo =
                $"""
                Resultados da comparação:
                < 0 = Variável menor do que o valor;
                0 = Variável iual ao valor de comparação;
                > 0 = Variável maior do que o valor;
                """;
            
            Console.WriteLine(comparativo);
            Console.WriteLine();

            double? growthFactor = null;
            Console.WriteLine($"Comparativo de 'growthFactor': {growthFactor?.CompareTo(0)}");

            growthFactor = 15;
            Console.WriteLine($"Comparativo de 'growthFactor': {growthFactor?.CompareTo(0)}");
        }

        static void DisplayCoalesceResult()
        {
            string nome = string.Empty;

            double? growthFactor = null;
            Console.WriteLine($"Valor de 'growthFactor': {growthFactor ?? 0}");

            growthFactor = 15;
            Console.WriteLine($"Valor de 'growthFactor': {growthFactor ?? 0}");
        }

        static void CheckNullException(bool avoidNull)
        {
            string? nome = "Tião Veneno";

            try
            {
                if (!avoidNull) // Expressão equivalente à avoidNull == false
                {
                    nome = null;
                }

                string message = $"O nome possui {nome.Length} caracteres";
                Console.WriteLine(message);
            }
            catch (NullReferenceException Nex)
            {
                Console.WriteLine("O nome não foi informado: " + Nex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro inesperado: " + ex.Message);
            }
        }

        static void CheckCustomException(double value)
        {

            try
            {

                ContaBancaria titularConta = new()
                {
                    Instituição = "Itaú",
                    Agencia = "Ilha de Paquetá",
                    Conta = Utils.CreateAccountNumber(),
                    Digito = Utils.CreateAccountDigit(),
                };


                ContaBancaria dependenteConta = new()
                {
                    Instituição = "Itaú",
                    Agencia = "Ilha de Paquetá",
                    Conta = Utils.CreateAccountNumber(),
                    Digito = Utils.CreateAccountDigit(),
                };

                var b = titularConta.Equals( dependenteConta );

                Console.WriteLine(titularConta.ToString());

                titularConta.CheckAndDebit(value, DateTime.Now);

            }
            catch (InvalidDebitException Invex)
            {
                Console.WriteLine($"Erro: {Invex.Message} - Valor: {Invex.InvalidValue}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro inesperado: " + ex.Message);
            }
        }


        static void CheckConsoleEntry()
        {
            Console.Write("Digite o seu nome: ");
            string? entrada = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(entrada))
            {
                Console.WriteLine("Erro: Você não digitou nada!");
            }
            else
            {
                Console.WriteLine($"Olá, {entrada}!");
            }
        }

        #endregion

        #region Classes

        static void CreateSimpleInstance()
        {
            Person titular = new();
            titular.Nome = "Atanagildo";
            titular.Sobrenome = "de Paula";
            titular.Nascimento = new DateTime(1965, 03, 21);
            titular.Endereco = "Rua Capim Facão, 18";
            titular.TipoDocumento = Person.DocumentoOficial.Cpf;

            Person dependente = new();
            dependente.Nome = "Gilvêncio";
            dependente.Sobrenome = "de Paula Aguinoppoulos";
            dependente.Nascimento = new DateTime(2001, 6, 16);
            dependente.Endereco = "Rua Capim Facão, 18, quarto 2";
            dependente.TipoDocumento = Person.DocumentoOficial.Rg;

            string resumo =
                $"""
                Dados do titular:
                Nome completo: {titular.NomeCompleto}
                Nascimento: {titular.Nascimento:dd/MM/yyyy}
                Endereço: {titular.Endereco}
                Tipo de documento: {titular.TipoDocumento.ToString().ToUpper()}

                Dados do dependente:
                Nome completo: {dependente.NomeCompleto}
                Nascimento: {dependente.Nascimento:dd/MM/yyyy}
                Endereço: {dependente.Endereco}
                Tipo de documento: {dependente.TipoDocumento.ToString().ToUpper()}
                """;
            

            Console.WriteLine(resumo);
            Console.ReadLine();
        }

        static Person GetInstance(string personData)
        {
            Person? person = null;

            if (string.IsNullOrWhiteSpace(personData))
            {
                throw new ArgumentNullException("É preciso informar o tipo de pessoa para o retorno");
            }
            else if (personData.Equals("T", StringComparison.OrdinalIgnoreCase)){
                person = new();
                person.Nome = "Atanagildo";
                person.Sobrenome = "de Paula";
                person.Nascimento = new DateTime(1965, 03, 21);
                person.Endereco = "Rua Capim Facão, 18";
                person.TipoDocumento = Person.DocumentoOficial.Rg;
            }
            else if (personData.Equals("D", StringComparison.OrdinalIgnoreCase))
            {
                person = new();
                person.Nome = "Gilvêncio";
                person.Sobrenome = "de Paula Aguinoppoulos";
                person.Nascimento = new DateTime(2001, 6, 16);
                person.Endereco = "Rua Capim Facão, 18, quarto 2";
                person.TipoDocumento = Person.DocumentoOficial.Rg;
            }

            return person;
        }

        static void GetInstanceWithDates()
        {
            Passagem pass = new();
            pass.TipoPassagem = "Busão";

            Endereco enderecoTitular = new Endereco();
            enderecoTitular.Logradouro = "Rua Qualquer, 2";
            enderecoTitular.Bairro = "Putfire";
            enderecoTitular.Cidade = "Rio de Janeiro";

            Person titular = new();
            titular.Nome = "Atanagildo";
            titular.Sobrenome = "de Paula";
            titular.Nascimento = new DateTime(1965, 03, 21);
            titular.Endereco = "Rua Capim Facão, 18";
            titular.TipoDocumento = Person.DocumentoOficial.Cpf;

            Person dependente = new();
            dependente.Nome = "Gilvêncio";
            dependente.Sobrenome = "de Paula Aguinoppoulos";
            dependente.Nascimento = new DateTime(2001, 6, 16);
            dependente.Endereco = "Rua Capim Facão, 18, quarto 2";
            dependente.TipoDocumento = Person.DocumentoOficial.Rg;

            var (titularYears, titularMonths, titularDays) = titular.RetornarIdadeCompleta();
            var (dependenteYears, dependenteMonths, dependenteDays) = dependente.RetornarIdadeCompleta();

            string resumo =
                $"""
                Dados do titular:
                Nome completo: {titular.NomeCompleto}
                Nascimento: {titular.Nascimento:dd/MM/yyyy}
                Idade: {titular.RetornarIdade()}
                Idade Completa: {titularYears} anos | {titularMonths} meses | {titularDays} dias
                Maior de idade? {titular.EhMaiorDeIdade()}
                Endereço: {titular.Endereco}
                Tipo de documento: {titular.TipoDocumento.ToString().ToUpper()}

                Dados do dependente:
                Nome completo: {dependente.NomeCompleto}
                Nascimento: {dependente.Nascimento:dd/MM/yyyy}
                Idade: {dependente.RetornarIdade()}
                Idade Completa: {dependenteYears} anos | {dependenteMonths} meses | {dependenteDays} dias
                Maior de idade? {dependente.EhMaiorDeIdade()}
                Endereço: {dependente.Endereco}
                Tipo de documento: {dependente.TipoDocumento.ToString().ToUpper()}
                """;


            Console.WriteLine(resumo);
            Console.ReadLine();

        }

        #endregion

        #region Métodos e Sobrecarga

        static void ShowOverloadedMethods()
        {

            ContaBancaria titularConta = new("Paquetá", 2121, 6, false);
            titularConta.Instituição = "Itaú";


            //ContaBancaria titularConta = new()
            //{
            //    Instituição = "Itaú",
            //    Agencia = "Ilha de Paquetá",
            //    Conta = 1212,
            //    Digito = 4,
            //};

            Console.Write("Informe o valor à ser debitado: ");
            string? entrada = Console.ReadLine();

            bool valido = double.TryParse(entrada, out double valorValido);
            if (valido)
            {
                titularConta.Debit(valorValido, DateTime.Now);
            }

            string resumo =
                $"""
                Banco: {titularConta.Instituição}
                Agência: {titularConta.Agencia}
                Conta {titularConta.Conta}
                Dígito: {titularConta.Digito}
                Saldo: {titularConta.Saldo:C}
                Movimentação: {titularConta.DataOperacao:dd/MM/yyyy}
                """;

            Console.WriteLine(resumo);
        }

        static void ShowInstanceProperty()
        {
            bool canCreateAccount = ContaBancaria.IsEligibleForCredit("SP");
            if (!canCreateAccount)
            {
                throw new ApplicationException("Este usuário não é elegível para criação de conta corrente");
            }

            ContaBancaria titularConta = new()
            {
                Instituição = "Itaú",
                Agencia = "Ilha de Paquetá",
                Conta = Utils.CreateAccountNumber(),
                Digito = Utils.CreateAccountDigit(),
            };


            Console.Write("Informe o valor à ser debitado: ");
            string? entrada = Console.ReadLine();

            bool valido = double.TryParse(entrada, out double valorValido);
            if (valido)
            {
                titularConta.Debit(valorValido);
            }

            Person titular = new();
            titular.Nome = "Atanagildo";
            titular.Sobrenome = "de Paula";
            titular.Nascimento = new DateTime(1965, 03, 21);
            titular.Endereco = "Rua Capim Facão, 18";
            titular.TipoDocumento = Person.DocumentoOficial.Cpf;
            titular.ContaBancaria = titularConta;

            string resumo =
                $"""
                Dados do titular:
                Nome completo: {titular.NomeCompleto}
                Nascimento: {titular.Nascimento:dd/MM/yyyy}
                Endereço: {titular.Endereco}
                Tipo de documento: {titular.TipoDocumento.ToString().ToUpper()}
                Conta: {titular.ContaBancaria.Conta}-{titular.ContaBancaria.Digito}
                """;

            Console.WriteLine(resumo);

            if (titular.ContaBancaria.Saldo < 0)
            {
                Console.Write("Saldo: ");
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.Write(titular.ContaBancaria.Saldo.ToString("C"));
                Console.ResetColor();
            }
            else {
                Console.WriteLine("Saldo: ");
                Console.Write(titular.ContaBancaria.Saldo);
            }

            Console.ReadLine();
        }


        #endregion

        #region Listas

        static void ShowLists()
        {
            List<string> tiposLogradouro = new List<string> { "Rua", "Avenida", "Praça", "Alameda", "Travessa" };
            List<string> estados = ["Rio de Janeiro", "Minas Gerais", "Santa Catarina", "São Paulo", "Paraná", "Bahia"]; //C# 12

            Console.Write("Deseja adicionar estados não habilitados? (S/N) ");
            string adicionar = Console.ReadLine();

            if (string.Equals(adicionar, "S", StringComparison.OrdinalIgnoreCase))
            {
                estados.AddRange(new List<string> { "Pará", "Amazonas", "Acre" });
                estados.Sort();
            }

            Console.WriteLine("Listando os estados:");
            foreach (string selecao in estados)
            {
                Console.WriteLine($"Índice: {estados.IndexOf(selecao)} - Estado: {selecao}");
            }

            Console.Write("Informe o logradouro: ");
            string logradouro = Console.ReadLine();
            Console.Write("Informe o tipo de logradouro: ");
            string tipoLogradouro = Console.ReadLine();
            Console.Write("Informe o estado: ");
            string estado =  Console.ReadLine();
            Console.Write("Informe a cidade: ");
            string cidade = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(estados.Find(e => e == estado)))
            {
                estados.Add(estado);
            }
            
            if (string.IsNullOrWhiteSpace(tiposLogradouro.FirstOrDefault(t => t == tipoLogradouro)))
            {
                tipoLogradouro = "N/A";
            }

            Endereco endereco = new()
            {
                Logradouro = logradouro,
                TipoLogradouro = tipoLogradouro,
                Cidade = cidade,
                Estado = estado
            };
            
            ContaBancaria titularConta = new()
            {
                Instituição = "Itaú",
                Agencia = "Ilha de Paquetá",
                Conta = 1212,
                Digito = 4,
                Endereco = endereco
            };


            string resumo =
                $"""
                Dados da conta bancária:
                Instituição: {titularConta.Instituição}
                Aência: {titularConta.Agencia}
                Conta: {titularConta.Conta}
                Dígito: {titularConta.Digito}
                Endereço: {titularConta.Endereco.TipoLogradouro} {titularConta.Endereco.Logradouro} {titularConta.Endereco.Cidade} {titularConta.Endereco.Estado}
                """;

            Console.WriteLine(resumo);
            Console.ReadLine();
        }

        #endregion

        #region Aplicando interfaces

        static void ApplyCompareMethods()
        {

            TarifaOperacional tarifa = new(97.20m);

            ContaBancaria clienteUm = new()
            {
                Instituição = "Itaú",
                Agencia = "Ilha de Paquetá",
                Conta = Utils.CreateAccountNumber(),
                Digito = Utils.CreateAccountDigit(),
            };

            ContaBancaria clienteDois = new()
            {
                Instituição = "Itaú",
                Agencia = "Central",
                Conta = Utils.CreateAccountNumber(),
                Digito = Utils.CreateAccountDigit(),
            };


            ContaBancaria clienteTres = new()
            {
                Instituição = "Itaú",
                Agencia = "Praça XI",
                Conta = Utils.CreateAccountNumber(),
                Digito = Utils.CreateAccountDigit(),
            };


            List<ContaBancaria> contas = new();
            contas.Add(clienteUm);
            contas.Add(clienteDois);
            contas.Add(clienteTres);
            contas.Sort(); //Executa o CompareTo do List<T> genérico

            foreach (ContaBancaria item in contas)
            {
                Console.WriteLine($"Conta: {item.Conta}-{item.Digito} | Saldo: R$ {item.Saldo:C}");
            }

            //Aqui usando um ArrayList, tipo de lista genérica existente desde o início do .Net
            ArrayList listaAntiga = new ArrayList { clienteUm, clienteDois, clienteTres };
            listaAntiga.Sort(); //Executa o CompareTo não genérico

            foreach (ContaBancaria conta in listaAntiga)
            {
                Console.WriteLine($"Conta: {conta.Conta}-{conta.Digito} | Saldo: R$ {conta.Saldo:C}");
            }
        }

        #endregion

        #region Usando Structures

        static void ApplyStructures(double valorDebito)
        {

            TarifaOperacional tarifa = new(97.20m);

            ContaBancaria clienteUm = new()
            {
                Instituição = "Itaú",
                Agencia = "Ilha de Paquetá",
                Conta = Utils.CreateAccountNumber(),
                Digito = Utils.CreateAccountDigit(),
                Tarifa = tarifa
            };

            clienteUm.Debit(valorDebito);
            clienteUm.Debit(valorDebito * 2, DateTime.Now.AddDays(5));
            clienteUm.Debit(valorDebito * 3, DateTime.Now.AddMonths(-2).AddDays(12));

            //Loop percorrendo as structures de transação
            foreach (Transacao transacao in clienteUm.Historico)
            {
                Console.WriteLine($"Transação: {transacao.Data} | {transacao.Valor:C} | {transacao.Tipo} | Tarifa: {clienteUm.Tarifa.Valor:C}");
            }

            Console.ReadLine();

            //Loop percorrendo os records de ItemExtrato
            List<ItemExtrato> extrato = clienteUm.GerarExtrato();
            foreach (ItemExtrato entrada in extrato)
            {
                Console.WriteLine($"Extrato: {entrada.Data} | {entrada.Operacao} | {entrada.ValorFormatado}");
            }

            //Loop mostrando mutação não destrutiva em um record
            foreach (ItemExtrato entrada in extrato)
            {
                bool validEntry = DateTime.TryParse(entrada.Data, out DateTime validDate);
                if (validEntry && (validDate.Day >= 25 && validDate.Day <= 31))
                {
                    ItemExtrato payProfit = entrada with { Operacao = "Juros" };
                    Console.WriteLine($"Extrato: {payProfit.Data} | {payProfit.Operacao} | {payProfit.ValorFormatado}");
                }

                Console.WriteLine($"Extrato: {entrada.Data} | {entrada.Operacao} | {entrada.ValorFormatado}");
            }

            Console.ReadLine();


        }


        #endregion

        #region Arrays

        public static void InitializeArray()
        {
            int[] validDigits = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 0 };

            Console.WriteLine($"Elementos no array: {validDigits.Length}");
            Console.WriteLine();

            for (int i = 0; i < validDigits.Length; i++)
            {
                Console.WriteLine($"Elemento {i}: {validDigits[i]}");
            }
        }

        public static void GetArrayElement()
        {
            int[] validDigits = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 0 };

            Console.WriteLine($"O elemento na posição 3 é: {validDigits[2]}");
            Console.WriteLine($"O elemento na posição 6 é: {validDigits.ElementAt(6)}");

            Console.ReadLine();
        }


        public static void ChangeArrayElement()
        {
            int[] validDigits = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 0 };

            Console.WriteLine($"O elemento na posição 3 é: {validDigits[2]}");
            Console.WriteLine($"Agora, alterando o elemento na posição 3");
            validDigits[2] = 17;
            Console.WriteLine($"O elemento na posição 3 é: {validDigits[2]}");

            Console.ReadLine();
        }

        public static void GetArrayBounds()
        {
            int[] validDigits = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 0 };

            Console.WriteLine($"Elementos no array: {validDigits.Length}");
            Console.WriteLine($"O limite inferior do array é: {validDigits.GetLowerBound(0)}");
            Console.WriteLine($"O limite superior do array é: {validDigits.GetUpperBound(0)}");

            Console.ReadLine();
        }

        public static void CheckElementExists()
        {
            int[] validDigits = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 0 };

            Console.Write("Digite o valor para a busca: ");
            string value = Console.ReadLine();

            bool exists = Array.Exists(validDigits, e => e == Convert.ToInt32(value));
            Console.WriteLine($"O valor {value} existe no array? {exists}");
            Console.ReadLine();

        }


        public static void CheckElementIndex()
        {
            int[] validDigits = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 0 };

            Console.Write("Digite o valor para a busca: ");
            string value = Console.ReadLine();

            int index = Array.IndexOf(validDigits, Convert.ToInt32(value));
            Console.WriteLine($"O índice do valor {value} é {index}");
            Console.ReadLine();

        }

        public static void CreateMultiArray()
        {
            int[,] matriz = { { 1, 2 }, { 3, 4 } };

            for (int i = 0; i < matriz.GetLength(0); i++)
            {
                for (int j = 0; j < matriz.GetLength(1); j++)
                {
                    Console.WriteLine($"Elemento: {matriz[i, j]}");
                }
            }
        }

        public static void SumMultiArrays()
        {
            int[,] matrizA = { { 1, 2 }, { 3, 4 } };
            int[,] matrizB = { { 5, 6 }, { 7, 8 } };
            int[,] resultado = new int[2, 2];

            // Somando as matrizes
            for (int i = 0; i < matrizA.GetLength(0); i++)
            {
                for (int j = 0; j < matrizA.GetLength(1); j++)
                {
                    resultado[i, j] = matrizA[i, j] + matrizB[i, j];
                }
            }

            for (int i = 0; i < resultado.GetLength(0); i++)
            {
                for (int j = 0; j < resultado.GetLength(1); j++)
                {
                    Console.WriteLine($"Elemento: {resultado[i, j]}");
                }
            }

        }

        #endregion

        #region Arrays [ranges]

        public static void GetElementByIndexOperator()
        {
            int[] validDigits = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 0 };
            int indexLast = validDigits[^1]; //Do fim para o início
            int indexOperator = validDigits[^3]; //Do fim para o início
            int indexClassic = validDigits[validDigits.Length - 8];

            Console.WriteLine($"Valor usando o operador de índice [^1]: {indexLast}");
            Console.WriteLine($"Valor usando o operador de índice [^3]: {indexOperator}");
            Console.WriteLine($"Valor usando o método tradicional: {indexClassic}");

            Console.ReadLine();
        }

        public static void GetRangeIndexes()
        {
            int[] validDigits = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 0 };
            int[] range = validDigits[2..6];

            Console.WriteLine($"Elementos do subconjunto: {string.Join(',', range)}");

            Console.ReadLine();
        }

        public static void GetSimpleRangeIndexes()
        {
            int[] validDigits = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 0 };
            int[] fromStart = validDigits[2..];
            int[] fromMiddle = validDigits[..6];

            Console.WriteLine($"Elementos do subconjunto 1: {string.Join(',', fromStart)}");
            Console.WriteLine($"Elementos do subconjunto 2: {string.Join(',', fromMiddle)}");

            Console.ReadLine();
        }

        public static void UseRange()
        {
            int[] validDigits = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 0 };
            Range range = new Range(2, 6);

            int[] fromRange = validDigits[range];
            string result = string.Join(',', fromRange);

            Console.WriteLine($"O Range [{range.ToString()}] retorna os elementos: {result}");

            Console.ReadLine();
        }

        public static void UseRangeMethods()
        {
            int[] validDigits = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 0 };
            int[] fromStart = validDigits[Range.StartAt(3)];
            int[] fromPoint = validDigits[Range.EndAt(7)];
            int[] all = validDigits[Range.All];

            Console.WriteLine($"Elementos no subconjunto 1: {string.Join(',', fromStart)}");
            Console.WriteLine($"Elementos no subconjunto 2: {string.Join(',', fromPoint)}");
            Console.WriteLine($"Elementos no subconjunto : {string.Join(',', all)}");

            Console.ReadLine();
        }

        public static void UseRangeConstructor()
        {
            int[] validDigits = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 0 };
            int[] fromStart = validDigits[new Range(3, 5)];

            Console.WriteLine($"Elementos no subconjunto 1: {string.Join(',', fromStart)}");

            Console.ReadLine();
        }

        public static void CombineOperators()
        {
            string[] languages = { "C#", "VB.Net", "Python", "C++", "GoLang", "Java", "Ruby" };
            string[] subset = languages[2..^2];
            string[] firstThree = languages[0..^4];

            //Usando a lógica tradicional para criar o array subset
            int initialSize = languages.Length - 4;
            string[] subsetOld = new string[initialSize];
            Array.Copy(languages, 2, subsetOld, 0, initialSize);

            Console.WriteLine($"Elementos no subconjunto 1: {string.Join(',', subset)}");
            Console.WriteLine($"Usando a lógica tradicional no subconjunto 1: {string.Join(", ", subsetOld)}");
            Console.WriteLine($"Três primeiros elementos no subconjunto 2: {string.Join(',', firstThree)}");
            Console.ReadLine();
        }



        #endregion

        static (int Sum, int Product) CalculateSumAndProduct(int a, int b)
        {
            int sum = a + b;
            int product = a * b;

            return (sum, product);
        }

    }
}
