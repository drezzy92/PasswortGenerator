using PasswortGenerator.Models;

namespace PasswortGenerator.Services
{
    public class PasswortService
    {
        private readonly Random random = new Random();

        private const string GROSS = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private const string KLEIN = "abcdefghijklmnopqrstuvwxyz";
        private const string ZAHLEN = "0123456789";
        private const string SONDER = "!@#$%&*+-_=?.,";

        public string GenerierePasswort(PasswortOptionen optionen)
        {
            List<char> passwort = new List<char>();
            string erlaubteZeichen = "";

            if (optionen.Grossbuchstaben)
            {
                erlaubteZeichen += GROSS;
                passwort.Add(GROSS[random.Next(GROSS.Length)]);
            }

            if (optionen.Kleinbuchstaben)
            {
                erlaubteZeichen += KLEIN;
                passwort.Add(KLEIN[random.Next(KLEIN.Length)]);
            }

            if (optionen.Zahlen)
            {
                erlaubteZeichen += ZAHLEN;
                passwort.Add(ZAHLEN[random.Next(ZAHLEN.Length)]);
            }

            if (optionen.Sonderzeichen)
            {
                erlaubteZeichen += SONDER;
                passwort.Add(SONDER[random.Next(SONDER.Length)]);
            }

            if (string.IsNullOrEmpty(erlaubteZeichen))
                return "Keine Zeichen ausgewählt.";

            while (passwort.Count < optionen.Laenge)
            {
                passwort.Add(erlaubteZeichen[random.Next(erlaubteZeichen.Length)]);
            }

            passwort = passwort.OrderBy(x => random.Next()).ToList();

            return new string(passwort.ToArray());
        }

        public List<string> GeneriereMehrere(PasswortOptionen optionen, int anzahl)
        {
            List<string> passwoerter = new List<string>();

            for (int i = 0; i < anzahl; i++)
            {
                passwoerter.Add(GenerierePasswort(optionen));
            }

            return passwoerter;
        }

        public void Speichern(List<string> passwoerter)
        {
            List<string> ausgabe = new List<string>();

            ausgabe.Add("PASSWORTLISTE");
            ausgabe.Add("==========================");
            ausgabe.Add("");

            for (int i = 0; i < passwoerter.Count; i++)
            {
                ausgabe.Add($"{i + 1}. {passwoerter[i]}");
            }

            File.WriteAllLines("Passwoerter.txt", ausgabe);
        }

        public int BerechneStaerke(string passwort)
        {
            int punkte = 0;

            if (passwort.Length >= 8)
                punkte += 20;

            if (passwort.Length >= 12)
                punkte += 20;

            if (passwort.Any(char.IsUpper))
                punkte += 20;

            if (passwort.Any(char.IsLower))
                punkte += 20;

            if (passwort.Any(char.IsDigit))
                punkte += 10;

            if (passwort.Any(c => SONDER.Contains(c)))
                punkte += 10;

            return Math.Min(punkte, 100);
        }

        public void ZeigeAnalyse(string passwort)
        {
            Console.WriteLine();
            Console.WriteLine("Passwortanalyse");
            Console.WriteLine("--------------------------------");

            Console.WriteLine($"Länge: {passwort.Length}");

            Console.WriteLine(passwort.Any(char.IsUpper)
                ? "✓ Großbuchstaben vorhanden"
                : "✗ Keine Großbuchstaben");

            Console.WriteLine(passwort.Any(char.IsLower)
                ? "✓ Kleinbuchstaben vorhanden"
                : "✗ Keine Kleinbuchstaben");

            Console.WriteLine(passwort.Any(char.IsDigit)
                ? "✓ Zahlen vorhanden"
                : "✗ Keine Zahlen");

            Console.WriteLine(passwort.Any(c => SONDER.Contains(c))
                ? "✓ Sonderzeichen vorhanden"
                : "✗ Keine Sonderzeichen");

            Console.WriteLine(passwort.Length >= 12
                ? "✓ Länge mindestens 12 Zeichen"
                : "✗ Passwort könnte länger sein");
        }
    }
}