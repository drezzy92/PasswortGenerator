using PasswortGenerator.Models;

namespace PasswortGenerator.Services
{
    public class MenuService
    {
        public void ZeigeTitel()
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine("========================================================");
            Console.WriteLine("   _____                                     _          ");
            Console.WriteLine("  |  __ \\                                   | |         ");
            Console.WriteLine("  | |__) |_ _ ___ ___ __      _____  _ __ __| |         ");
            Console.WriteLine("  |  ___/ _` / __/ __|\\ \\ /\\ / / _ \\| '__/ _` |         ");
            Console.WriteLine("  | |  | (_| \\__ \\__ \\\\ V  V / (_) | | | (_| |         ");
            Console.WriteLine("  |_|   \\__,_|___/___/ \\_/\\_/ \\___/|_|  \\__,_|         ");
            Console.WriteLine();
            Console.WriteLine("              PASSWORT GENERATOR");
            Console.WriteLine("========================================================");

            Console.ResetColor();
            Console.WriteLine();
        }

        public void ZeigeMenue()
        {
            Console.WriteLine("1 - Passwort generieren");
            Console.WriteLine("2 - Mehrere Passwörter generieren");
            Console.WriteLine("3 - Passwörter als TXT speichern");
            Console.WriteLine("0 - Beenden");
            Console.WriteLine();
            Console.Write("Auswahl: ");
        }

        public PasswortOptionen LeseOptionen()
        {
            PasswortOptionen optionen = new PasswortOptionen();

            Console.Write("Passwortlänge (8-64): ");

            if (int.TryParse(Console.ReadLine(), out int laenge))
            {
                if (laenge >= 8 && laenge <= 64)
                    optionen.Laenge = laenge;
            }

            optionen.Grossbuchstaben = FrageJaNein("Großbuchstaben (j/n): ");
            optionen.Kleinbuchstaben = FrageJaNein("Kleinbuchstaben (j/n): ");
            optionen.Zahlen = FrageJaNein("Zahlen (j/n): ");
            optionen.Sonderzeichen = FrageJaNein("Sonderzeichen (j/n): ");

            Console.WriteLine();

            return optionen;
        }

        private bool FrageJaNein(string text)
        {
            Console.Write(text);

            string? eingabe = Console.ReadLine();

            return eingabe?.Trim().ToLower() == "j";
        }

        public void ZeigePasswort(string passwort, int staerke)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Generiertes Passwort");
            Console.ResetColor();

            Console.WriteLine("------------------------------------------------");
            Console.WriteLine(passwort);
            Console.WriteLine("------------------------------------------------");
            Console.WriteLine();

            Console.Write("Passwortstärke: ");

            if (staerke < 40)
                Console.ForegroundColor = ConsoleColor.Red;
            else if (staerke < 70)
                Console.ForegroundColor = ConsoleColor.Yellow;
            else
                Console.ForegroundColor = ConsoleColor.Green;

            Console.Write($"{staerke}% ");

            int balken = staerke / 10;

            Console.Write("[");

            for (int i = 0; i < 10; i++)
            {
                if (i < balken)
                    Console.Write("█");
                else
                    Console.Write("░");
            }

            Console.WriteLine("]");

            Console.ResetColor();
            Console.WriteLine();
        }

        public void ZeigePasswortListe(List<string> passwoerter)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Generierte Passwörter");
            Console.ResetColor();

            Console.WriteLine("------------------------------------------------");

            for (int i = 0; i < passwoerter.Count; i++)
            {
                Console.WriteLine($"{i + 1,2}. {passwoerter[i]}");
            }

            Console.WriteLine("------------------------------------------------");
            Console.WriteLine();
        }

        public void Pause()
        {
            Console.WriteLine();
            Console.WriteLine("Weiter mit Enter...");
            Console.ReadLine();
        }
    }
}