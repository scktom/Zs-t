internal class Program
{
    private static void Main(string[] args)
    {
        /*
        Írj egy programot, amely egy kávéautomata működését szimulálja. A felhasználó kiválaszt egy italt, megadja a cukor mennyiségét, majd fizet.

        1. Ital kiválasztása (switch szerkezettel)

            Írd ki a menüt a konzolra, majd kérj be egy sorszámot (int valasztas):
            • 1: Eszpresszó – 400 Ft
            • 2: Cappuccino – 600 Ft
            • 3: Forró csoki – 700 Ft
            • 4: Tea – 350 Ft
            Használj switch szerkezetet:
            • Állítsd be az ital nevét (string italNev) és az árát (int ar).
            • A default ágban jelezd, hogy érvénytelen választás történt.

        2. Cukor és fizetés ellenőrzése (if - else if - else szerkezettel)

        Ha érvényes italt választott a felhasználó (if (ervenyes)), lépj tovább:

            A) Cukor mennyiségének vizsgálata (int cukor 0 és 5 között):
            • Ha a cukor kisebb mint 0 VAGY nagyobb mint 5: írd ki, hogy "Érvénytelen cukormennyiség, alapértelmezett (1) adaggal készül." és állítsd 1-re.
            • Különben ha a cukor 0: írd ki, hogy "Cukormentes ital készül."
            • Különben: írd ki, hogy "Az ital X adag cukorral készül."

            B) Fizetés és visszajáró (int bedobottPenz):
            Kérd be a bedobott összeget, majd vizsgáld meg:
            • Ha bedobottPenz kissebb mit az ar: írd ki, hogy "Nincs elég fedezet! Hiányzik még X Ft."
            • Különben ha bedobottPenz egyenlő az árral: írd ki, hogy "Pontosan annyit dobtál be! Készül a(z) ital neve."
            • Különben: írd ki, hogy "Készül a(z) ital neve! A visszajáród: X Ft."

        */
    }
}