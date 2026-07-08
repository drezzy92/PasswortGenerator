using PasswortGenerator.Models;
using PasswortGenerator.Services;

PasswortService passwortService = new PasswortService();
MenuService menuService = new MenuService();

bool beendet = false;

while (!beendet)
{
    menuService.ZeigeTitel();
    menuService.ZeigeMenue();

    string? eingabe = Console.ReadLine();

    switch (eingabe)
    {
        case "1":

            PasswortOptionen optionen = menuService.LeseOptionen();

            string passwort = passwortService.GenerierePasswort(optionen);

            int staerke = passwortService.BerechneStaerke(passwort);

            menuService.ZeigePasswort(passwort, staerke);

            passwortService.ZeigeAnalyse(passwort);

            menuService.Pause();

            break;

        case "2":

            PasswortOptionen optionenMehrfach = menuService.LeseOptionen();

            Console.Write("Wie viele Passwörter sollen erstellt werden? ");

            if (!int.TryParse(Console.ReadLine(), out int anzahl))
            {
                anzahl = 5;
            }

            List<string> passwoerter =
                passwortService.GeneriereMehrere(optionenMehrfach, anzahl);

            Console.WriteLine();

            menuService.ZeigePasswortListe(passwoerter);

            menuService.Pause();

            break;

        case "3":

            PasswortOptionen optionenSpeichern = menuService.LeseOptionen();

            Console.Write("Wie viele Passwörter sollen gespeichert werden? ");

            if (!int.TryParse(Console.ReadLine(), out int anzahlSpeichern))
            {
                anzahlSpeichern = 5;
            }

            List<string> liste =
                passwortService.GeneriereMehrere(optionenSpeichern, anzahlSpeichern);

            passwortService.Speichern(liste);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine();
            Console.WriteLine("✓ Datei 'Passwoerter.txt' wurde erfolgreich erstellt.");
            Console.ResetColor();

            menuService.Pause();

            break;

        case "0":

            beendet = true;

            break;

        default:

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine();
            Console.WriteLine("Ungültige Eingabe!");
            Console.ResetColor();

            menuService.Pause();

            break;
    }
}