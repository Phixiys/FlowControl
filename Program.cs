namespace FlowControl
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool isRunning = true;

            while (isRunning)
            {
                Console.WriteLine("\n=== Huvudmeny ===");
                Console.WriteLine("Du är i huvudmenyn. Navigera genom att skriva en siffra:");
                Console.WriteLine("1. Ungdom eller pensionär (pris för en person)");
                Console.WriteLine("2. Pris för ett helt sällskap");
                Console.WriteLine("3. Upprepa en text tio gånger");
                Console.WriteLine("4. Hitta tredje ordet i en mening");
                Console.WriteLine("0. Avsluta");

                string choise = Console.ReadLine() ?? "";

                switch (choise)
                {
                    case "0":
                        isRunning = false;
                        break;

                    case "1":
                        int age = ReadInt("Ange ålder: ");
                        Console.WriteLine($"Biljettpris: {GetPrice(age)}kr");
                        break;

                    case "2":
                        int count = ReadInt("Hur många personer är ni?: ");
                        int total = 0;
                        for (int i = 0; i < count; i++)
                        {
                            total += GetPrice(ReadInt($"Ange ålder för person {i + 1}: "));
                        }
                        Console.WriteLine($"Totalt antal personer: {count} st");
                        Console.WriteLine($"Totalpris för sällskapet: {total} kr");
                        break;

                    case "3":
                        Console.Write("Skriv en text: ");
                        string text = Console.ReadLine() ?? string.Empty;
                        for (int i = 0; i < 10; i++)
                        {   // Write istället för WriteLine för att skriva på samma rad
                            Console.Write($"{i}. {text} ");
                        }
                        Console.WriteLine(); // Radbrytning efter loopen
                        break;

                    case "4":
                        Console.WriteLine("Skriv en mening med minst tre ord.");
                        string sentence = Console.ReadLine() ?? "";

                        // Dela upp meningen i ord och ta bort eventuella tomma strängar
                        var words = sentence.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                        if (words.Length >= 3)
                        {
                            // Vill man snygga till det så kan man skippa måsvingarna.
                            Console.WriteLine($"Tredje ordet i meningen är: {words[2]}"); // Index börjar på 0, så det tredje ordet är index 2
                        }
                        else
                        {
                            Console.WriteLine("Mening innehåller inte minst tre ord.");
                        }
                        break;

                    default:
                        Console.WriteLine("Det där är väl ingen ålder, försök igen.");
                        break;
                }
            }

            static int ReadInt(string prompt)
            {
                while (true)
                {
                    Console.Write(prompt);
                    if (int.TryParse(Console.ReadLine(), out int value) && value >= 0)
                        return value;
                    Console.WriteLine("Det där var inte en giltig siffra. Ange ett heltal större än eller lika med 0.");
                }
            }

            // Returnerar biljettpriset för en ålder.
            static int GetPrice(int age)
            {
                if (age < 5 || age > 100)
                    return 0;       // Gratis (Extrauppgift)
                else
                {
                    if (age < 20)
                    {
                        return 80;      // Ungdomspris
                    }
                    else
                    {
                        if (age > 64)
                            return 90;  // Pensionärspris
                        else
                            return 120; // Standardpris
                    }
                }
            }
        }
    }
}
