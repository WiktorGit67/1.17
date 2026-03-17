class Program
{
    static void Main(string[] args)
    {
        List<string> funkcjeTV = new List<string> { "Odbior telewizji", "Smart TV", "Nagrywanie programow" };

        UrzadzenieElektroniczne tv1 = new UrzadzenieElektroniczne(
            "Telewizor",
            "Samsung QLED 55",
            "Samsung",
            2022,
            "Nowoczesny telewizor 4K z funkcja Smart TV",
            funkcjeTV,
            3500.0,
            24,
            "instrukcja.pdf"
        );

        tv1.Wlacz();
        tv1.Ustawienia();
        tv1.Wylacz();
        tv1.Napraw();
    }
}