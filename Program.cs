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
                        Console.Write("Ange ålder: ");
                        // TryParse ger false i stället för krasch om användaren skriver text
                        if (int.TryParse(Console.ReadLine(), out int age))
                        {
                            int price = GetPrice(age);
                            if (price == 80) Console.WriteLine("Ungdomspris: 80kr");
                            else if (price == 90) Console.WriteLine("Pensionärspris: 90kr");
                            else Console.WriteLine("Standardpris: 120kr");
                        }
                        else
                        {
                            Console.WriteLine("Det där var inte en siffra.");
                        }
                        break;

                    case "2":
                        Console.Write("hur många personer är ni?: ");
                        if (int.TryParse(Console.ReadLine(), out int count) && count > 0)
                        {
                            int total = 0; // Totalpris för hela sällskapet

                            for (int i = 1; i <= count; i++)
                            {
                                Console.Write($"Ange ålder för person {i}: ");
                                if (int.TryParse(Console.ReadLine(), out int personAge))
                                {
                                    total += GetPrice(personAge);
                                }
                                else
                                {
                                    Console.WriteLine("Det där var inte en siffra. Försök igen.");
                                }
                            }

                            Console.WriteLine($"Antal personer: {count}");
                            Console.WriteLine($"Totalpris för sällskapet: {total}kr");
                        }
                        else
                        {
                            Console.WriteLine("Det där var inte en giltig siffra. Ange ett heltal större än 0.");
                        }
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
