using System;
using System.Collections.Generic;

class UrzadzenieElektroniczne
{
    // Pola
    public string nazwa;
    public string model;
    public string producent;
    public int rokProdukcji;
    public string opis;
    public List<string> funkcje;
    public double cena;
    public int gwarancja; // w miesiacach
    public string instrukcjaObslugi;

    private bool wlaczone;
    private bool sprawne;

    // Konstruktor
    public UrzadzenieElektroniczne(string nazwa, string model, string producent, int rokProdukcji, string opis,
                                   List<string> funkcje, double cena, int gwarancja, string instrukcjaObslugi)
    {
        this.nazwa = nazwa;
        this.model = model;
        this.producent = producent;
        this.rokProdukcji = rokProdukcji;
        this.opis = opis;
        this.funkcje = funkcje;
        this.cena = cena;
        this.gwarancja = gwarancja;
        this.instrukcjaObslugi = instrukcjaObslugi;

        wlaczone = false;
        sprawne = true;
    }

    // Metody

    public void Wlacz()
    {
        if (!sprawne)
        {
            Console.WriteLine("Urządzenie wymaga naprawy. Nie mozna wlaczyc.");
            return;
        }

        if (!wlaczone)
        {
            wlaczone = true;
            Console.WriteLine("Urzadzenie wlaczone.");
        }
        else
        {
            Console.WriteLine("Urzadzenie juz jest wlaczone.");
        }
    }

    public void Wylacz()
    {
        if (wlaczone)
        {
            wlaczone = false;
            Console.WriteLine("Urzadzenie wylaczone.");
        }
        else
        {
            Console.WriteLine("Urzadzenie juz jest wylaczone.");
        }
    }

    public void Ustawienia()
    {
        Console.WriteLine("Otworzono panel ustawien urzadzenia.");
    }

    public void Napraw()
    {
        sprawne = true;
        Console.WriteLine("Urzadzenie zostalo naprawione i jest gotowe do uzytku.");
    }
}