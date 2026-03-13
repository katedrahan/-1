// See https://aka.ms/new-console-template for more information
using System;
using System.Linq;

struct SkyUp
{
    public string Destination;   // Назва пункту призначення
    public int FlightNumber;     // Номер рейсу
    public string AircraftType;  // Тип літака
}

class Program
{
    static void Main(string[] args)
    {
        const int numFlights = 7;
        SkyUp[] flights = new SkyUp[numFlights];

        // Введення даних про рейси
        for (int i = 0; i < numFlights; i++)
        {
            Console.Write($"Введіть пункт призначення рейсу {i + 1}: ");
            flights[i].Destination = Console.ReadLine();

            Console.Write($"Введіть номер рейсу {i + 1}: ");
            flights[i].FlightNumber = int.Parse(Console.ReadLine());

            Console.Write($"Введіть тип літака рейсу {i + 1}: ");
            flights[i].AircraftType = Console.ReadLine();
        }

        // Сортування за номером рейсу
        flights = flights.OrderBy(f => f.FlightNumber).ToArray();

        // Пошук за пунктом призначення
        Console.Write("Введіть назву пункту призначення для пошуку: ");
        string searchDestination = Console.ReadLine();

        bool found = false;
        foreach (var flight in flights)
        {
            if (flight.Destination.Equals(searchDestination, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine($"Рейс: {flight.FlightNumber}, Літак: {flight.AircraftType}");
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("Рейсів до цього пункту призначення не знайдено.");
        }
    }
}