using System;
using System.Text;

namespace MoziJegyfoglalas
{
    internal class Program
    {
        // Az ülőhelyek egyszerű számozott listát alkotnak: 1, 2, ..., 20.
        // Egyetlen, EGYDIMENZIÓS tömb: false = szabad, true = foglalt.
        private static bool[] Foglalt = new bool[20];

        private static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("========== MOZI – HELYFOGLALÁS ==========");
                Console.WriteLine("1. Helyek megjelenítése");
                Console.WriteLine("2. Helyfoglalás");
                Console.WriteLine("3. Foglalás lemondása");
                Console.WriteLine("4. Statisztika");
                Console.WriteLine("5. Első szabad hely");
                Console.WriteLine("0. Kilépés");

                int valasztas = SzamBekeres("Választás: ");
                Console.WriteLine();

                switch (valasztas)
                {
                    case 1: HelyekKiirasa(); break;
                    case 2: Foglalas(); break;
                    case 3: Lemondas(); break;
                    case 4: Statisztika(); break;
                    case 5: ElsoSzabadHely(); break;
                    case 0: return;
                    default: Console.WriteLine("Nincs ilyen menüpont."); break;
                }
            }
        }

        // KÉSZ: biztonságos egészszám-beolvasás.
        private static int SzamBekeres(string kerdes)
        {
            int szam;
            while (true)
            {
                Console.Write(kerdes);
                if (int.TryParse(Console.ReadLine(), out szam))
                {
                    return szam;
                }
                Console.WriteLine("Egész számot adj meg!");
            }
        }

        // KÉSZ: a helyszám alapján meghatározza a jegy árát.
        // Csak az 1–20 közötti helyszámokra használjuk.
        private static int HelyAra(int helyszam)
        {
            if (helyszam <= 5) return 3000;
            if (helyszam <= 15) return 2500;
            return 2000;
        }

        // 1. FELADAT – 15 pont
        private static void HelyekKiirasa()
        {
            for (int i = 0; i < Foglalt.Length; i++)
            {
                int helyszam = i + 1;
                string allapot = Foglalt[i] ? "X" : "O";
                int ar = HelyAra(helyszam);
                Console.WriteLine($"{helyszam}. hely: {allapot} - {ar} Ft");
            }

            Console.WriteLine("TODO: mind a 20 hely száma, O/X állapota és jegyára.");
        }


        // 2. FELADAT – 25 pont
        private static void Foglalas()
        {
            int helyszam = SzamBekeres("Melyik helyet szeretned? ");

            if (helyszam < 1 || helyszam > 20)
            {
                Console.WriteLine("Érvénytelen helyszám");
            }
            else if (Foglalt[helyszam - 1])
            {
                Console.WriteLine("Ez a hely mar foglalt");
            }
            else
            {
                Foglalt[helyszam - 1] = true;
                Console.WriteLine("Sikeres foglalás! Ár: " + HelyAra(helyszam) + " Ft");
            }
            Console.WriteLine("TODO: helyszám bekérése, ellenőrzése, foglalás.");
        }

        // 3. FELADAT – 20 pont
        private static void Lemondas()
        {
            int helyszam = SzamBekeres("Melyik foglalást mondod le? ");

            if (helyszam < 1 || helyszam > 20)
            {
                Console.WriteLine("Érvénytelen helyszám!");
            }
            else if (!Foglalt[helyszam - 1])
            {
                Console.WriteLine("Ez a hely nincs lefoglalva!");
            }
            else
            {
                Foglalt[helyszam - 1] = false;
                Console.WriteLine("A foglalás lemondva.");
            }
            Console.WriteLine("TODO: egy meglévő foglalás lemondása.");
        }

        // 4. FELADAT – 25 pont
        private static void Statisztika()
        {
            int foglaltDb = 0;
            int bevetel = 0;
            for (int i = 0; i < 20; i++)
            {
                if (Foglalt[i])
                {
                    foglaltDb++;
                    bevetel += HelyAra(i + 1);
                }
            }
            int szabadDb = 20 - foglaltDb;
            double kihasznaltsag = foglaltDb / 20.0 * 100;

            Console.WriteLine("Foglalt helyek: " + foglaltDb);
            Console.WriteLine("Szabad helyek: " + szabadDb);
            Console.WriteLine("Bevétel: " + bevetel + " Ft");
            Console.WriteLine("Kihasználtság: " + kihasznaltsag + "%");

            Console.WriteLine("TODO: foglalt/szabad helyek, bevétel és kihasználtság.");
        }


        // 5. FELADAT – 15 pont
        private static void ElsoSzabadHely()
        {
            for (int i = 0; i < 20; i++)
            {
                if (!Foglalt[i])
                {
                    Console.WriteLine("Az első szabad hely: " + (i + 1));
                    return;
                }
            }
            Console.WriteLine("Nincs szabad hely.");
        
        Console.WriteLine("TODO: a legkisebb számú szabad hely megkeresése.");
        }
    }
}