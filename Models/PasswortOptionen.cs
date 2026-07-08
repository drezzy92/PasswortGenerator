namespace PasswortGenerator.Models
{
    public class PasswortOptionen
    {
        public int Laenge { get; set; } = 12;

        public bool Grossbuchstaben { get; set; } = true;

        public bool Kleinbuchstaben { get; set; } = true;

        public bool Zahlen { get; set; } = true;

        public bool Sonderzeichen { get; set; } = true;
    }
}