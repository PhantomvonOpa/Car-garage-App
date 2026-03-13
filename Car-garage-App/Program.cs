using System;
using System.Collections.Generic;

class Auto
{


    public string marke { get; set; }
    public int baujahr { get; set; }
    public string ID { get; set; }
    public string farbe { get; set; }

}
class Progam
{
    static void Main()
    {
        List<Auto> list = new List<Auto>();

        Auto a1 = new Auto();

        a1.marke = "BMW";
        a1.baujahr = 2018;
        a1.farbe = "schwarz";
        a1.ID = "A1";

        Auto b1 = new Auto();

        b1.marke = "Audi";
        b1.baujahr = 2020;
        b1.farbe = "weiß";
        b1.ID = "A2";

        Auto c1 = new Auto();

        c1.marke = "Volkswagen";
        c1.baujahr = 2015;
        c1.farbe = "blau";
        c1.ID = "A3";

        list.Add(a1);
        list.Add(b1);
        list.Add(c1);

        int auswahl = -1;
        while (auswahl != 0)
        {
            Console.WriteLine("==================MENÜ===================");
            Console.WriteLine("1 - Auto hinzufügen");
            Console.WriteLine("2 - Alle Autos anzeigen");
            Console.WriteLine("3 - Alle Autos nach Baujahr anzeigen");
            Console.WriteLine("4 - Auto nach ID suchen");
            Console.WriteLine("5 - Beenden");
            Console.WriteLine("=========================================");

            if (!int.TryParse(Console.ReadLine(), out auswahl))
            {
                Console.WriteLine("Bitte eine gültige Zahl eingeben");
                auswahl = -1;
            }

            else if (auswahl == 1)
            {
                Auto neu = new Auto();

                Console.WriteLine("Marke: ");
                neu.marke = Console.ReadLine();

                Console.WriteLine("Baujahr: ");
                neu.baujahr = int.Parse(Console.ReadLine());

                Console.WriteLine("Farbe: ");
                neu.farbe = Console.ReadLine();

                Console.WriteLine("ID: ");
                neu.ID = Console.ReadLine();

                list.Add(neu);
                Console.WriteLine("Das neue Auto wurde hinzugefügt");
            }

            else if (auswahl == 2)
            {
                foreach (var a in list)
                {
                    Console.WriteLine(a.marke + " " + a.ID + " aus dem Jahr " + a.baujahr + " in der Farbe " + a.farbe);

                }
            }
            else if (auswahl == 3)
            {
                foreach (var a in list)
                {
                    if (a.baujahr > 2019)
                    {
                        Console.WriteLine(a.marke + " " + a.ID + " aus dem Jahr " + a.baujahr + " in der Farbe " + a.farbe);
                    }
                }
            }
            else if (auswahl == 4)
            {
                Console.WriteLine("Was für eine ID suchst du?");
                string gesuchteID = Console.ReadLine();
                bool gefunden = false;

                foreach (var a in list)
                {
                    if (a.ID == gesuchteID)
                    {
                        Console.WriteLine(a.marke + " " + a.ID + " aus dem Jahr " + a.baujahr + " in der Farbe " + a.farbe);
                        gefunden = true;
                    }

                }
                if (!gefunden)
                {
                    Console.WriteLine("Kein Auto mit dieser ID gefunden.");
                }

            }
            else if (auswahl == 5)
            {
                break;
            }
        }
    }
}