/*
ENUNCIADO

7 — Garantia de Robustez em Invocação de Delegates

Ao usar delegates em tempo de execução, é fundamental garantir que invocações não gerem erros caso não haja métodos associados.

Tarefas:
- Reutilize o código do exercício anterior (Logger).
- Substitua todas as invocações diretas por chamadas usando ?.Invoke().
- Teste o sistema sem nenhum método associado ao delegate e verifique que não ocorrem exceções.

Esse exercício promove boas práticas para escrita de código mais robusto.
*/

// RESOLUÇÃO

var logger = new Logger();

Action<string>? log = logger.LogToConsole;
log += logger.LogToFile;
log += logger.LogToDatabase;

log?.Invoke("Sistema iniciado.");

log = null;
log?.Invoke("Sem assinantes");

Console.WriteLine("Nenhuma exceção.");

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
