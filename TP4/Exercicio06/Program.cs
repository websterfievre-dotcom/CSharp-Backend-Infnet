/*
ENUNCIADO

6 — Sistema de Registro com Multicast Delegate

Uma aplicação corporativa precisa registrar logs simultaneamente em vários destinos: console, arquivo e banco (simulado).

Tarefas:
- Crie uma classe Logger com três métodos: LogToConsole, LogToFile, LogToDatabase.
- Crie um Action<string> multicast delegate.
- Adicione os três métodos ao delegate.
- Ao chamar o delegate com uma mensagem, todas as saídas devem ser executadas.

Esse exercício reforça como delegates podem ser encadeados para criar comportamentos complexos com baixa acoplamento.
*/

// RESOLUÇÃO

var logger = new Logger();

Action<string> log = logger.LogToConsole;
log += logger.LogToFile;
log += logger.LogToDatabase;

log("Sistema iniciado.");

class Logger
{
    public void LogToConsole(string message)
    {
        Console.WriteLine(message);
    }

    public void LogToFile(string message)
    {
        File.AppendAllText("log.txt", message + Environment.NewLine);
    }

    public void LogToDatabase(string message)
    {
        Console.WriteLine($"Banco (simulado): {message}");
    }
}
