using System;

class Program
{
    static void Main()
    {
        Logger logger = new Logger();
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n=== Dziennik zdarzeń do pliku ===");
            Console.WriteLine("[1] Dodaj wpis");
            Console.WriteLine("[2] Szukaj");
            Console.WriteLine("[3] Wyczyść");
            Console.WriteLine("[0] Wyjdź");
            Console.Write("Wybierz opcję: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Podaj treść wpisu: ");
                    string? message = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(message))
                    {
                        logger.Write(message);
                        Console.WriteLine("Wpis został zapisany.");
                    }
                    break;

                case "2":
                    Console.Write("Podaj słowo kluczowe: ");
                    string? keyword = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(keyword))
                    {
                        var results = logger.Search(keyword);
                        Console.WriteLine("\nWyniki wyszukiwania:");
                        if (results.Count == 0)
                        {
                            Console.WriteLine("Brak wyników.");
                        }
                        else
                        {
                            foreach (var line in results)
                                Console.WriteLine(line);
                        }
                    }
                    break;

                case "3":
                    logger.Clear();
                    Console.WriteLine("Plik został wyczyszczony.");
                    break;

                case "0":
                    running = false;
                    break;

                default:
                    Console.WriteLine("Nieprawidłowa opcja.");
                    break;
            }
        }
    }
}
