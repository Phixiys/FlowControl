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
                Console.WriteLine("0. Avsluta");

                // Får feltmeddelande om jag inte använder ?? string.Empty, men det är ju egentligen inte nödvändigt.
                string choise = Console.ReadLine() ?? string.Empty;

                switch (choise)
                {
                    case "0":
                        isRunning = false;
                        break;

                    default:
                        Console.WriteLine("Felaktig inmatning, försök igen.");
                        break;
                }
            }

            // Returnerar biljettpriset för en ålder.
            static int GetPrice(int age)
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
