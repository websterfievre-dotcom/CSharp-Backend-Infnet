/*
ENUNCIADO

4 — Monitoramento de Temperatura com Evento Personalizado

Sistemas embarcados em ambientes industriais monitoram sensores em tempo real. Uma funcionalidade comum é emitir alertas quando a temperatura ultrapassa o limite seguro.

Tarefas:
- Crie uma classe TemperatureSensor com um evento TemperatureExceeded.
- Solicite entradas do usuário para simular leituras de temperatura.
- Dispare o evento sempre que o valor ultrapassar 100ºC.
- Crie um manipulador que mostre um alerta no console.

Com este exercício, você aprende a usar eventos para tornar aplicações mais reativas e seguras.
*/

// RESOLUÇÃO

var sensor = new TemperatureSensor();

sensor.TemperatureExceeded += t => Console.WriteLine($"ALERTA: {t} °C");

while (true)
{
    Console.Write("Temperatura (ou sair): ");
    string? input = Console.ReadLine();

    if (input is null || input == "sair")
    {
        break;
    }

    if (double.TryParse(input, out double temperature))
    {
        sensor.Read(temperature);
    }
    else
    {
        Console.WriteLine("Valor inválido.");
    }
}

class TemperatureSensor
{
    public event Action<double>? TemperatureExceeded;

    public void Read(double value)
    {
        if (value > 100)
        {
            TemperatureExceeded?.Invoke(value);
        }
    }
}
