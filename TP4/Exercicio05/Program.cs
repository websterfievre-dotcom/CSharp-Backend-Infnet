/*
ENUNCIADO

5 — Notificação de Conclusão de Download com Eventos

Ao lidar com tarefas assíncronas, como downloads, sistemas devem informar o usuário sobre a finalização do processo.

Tarefas:
- Crie uma classe DownloadManager.
- Simule o tempo de download usando Thread.Sleep.
- Crie um evento DownloadCompleted.
- Dispare o evento ao final do processo e exiba uma mensagem no console.

Este exercício ensina como eventos são utilizados para notificar o sistema sobre o fim de uma operação.
*/

// RESOLUÇÃO

var manager = new DownloadManager();

manager.DownloadCompleted += () => Console.WriteLine("Download concluído!");
manager.Download();

class DownloadManager
{
    public event Action? DownloadCompleted;

    public void Download()
    {
        Console.WriteLine("Baixando...");
        Thread.Sleep(2000);
        DownloadCompleted?.Invoke();
    }
}
