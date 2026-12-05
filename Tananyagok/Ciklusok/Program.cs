internal class Program
{
    private static void Main(string[] args)
    {
        // A ciklusok egy kódblokkot végrehajthatnak, amíg egy megadott feltétel teljesül. 
        // A ciklusok hasznosak, mert időt takarítanak meg, csökkentik a hibákat, és olvashatóbbá teszik a kódot.

        #region While ciklus
        Console.WriteLine("While ciklus:".ToUpper());

        /*A while ciklus végigmegy egy kódblokkon, amíg a megadott feltétel teljesül True
        
        Szintaxis:
        while (feltétel) 
        {
            // amíg a feltétel igaz addig fut le ez a kód blokk.
        }*/

        // Az alábbi példában a ciklusban lévő kód újra és újra lefut, amíg az (i) változó értéke kisebb, mint 5:
        int i = 0;
        while (i < 5) 
        {
            Console.WriteLine(i);
            i++; // Megjegyzés: Ne felejtsd el növelni a feltételben használt változó értékét, különben a ciklus soha nem ér véget!
        }
        
        Console.WriteLine();
        #endregion

        #region Do/While ciklus
        Console.WriteLine("Do/While ciklus:".ToUpper());

        /* A do/while ciklus egy while ciklus változata. 
        Ez a ciklus egyszer végrehajtja a kódblokkot, mielőtt ellenőrzi, hogy a feltétel igaz-e, 
        majd addig ismétli a ciklust, amíg a feltétel igaz.
        Szintaxis:
        do 
        {
            // kód blokk lefut aztán ellenőrzi a feltételt.
        }
        while (feltétel);*/

        // Az alábbi példa egy do/while ciklust használ. 
        // A ciklus mindig legalább egyszer végrehajtódik, 
        // még akkor is, ha a feltétel hamis, mivel a kódblokk a feltétel tesztelése előtt végrehajtódik:
        i = 0;
        do 
        {
            Console.WriteLine(i);
            i++; // Ne felejtsd el növelni a feltételben használt változó értékét, különben a ciklus soha nem ér véget!
        }
        while (i < 5);

        Console.WriteLine();
        #endregion

        #region For ciklus
        Console.WriteLine("For ciklus:".ToUpper());

        /* Ha pontosan tudod, hányszor akarsz végigmenni egy kódblokkon, használd a for ciklust a while ciklus helyett.
        Szintaxis:

        for (utasítás 1; utasítás 2; utasítás 3) 
        {
            // kód blokk
        }

        Az 1. utasítás (egyszer) a kódblokk végrehajtása előtt végrehajtódik.
        A 2. utasítás definiálja a kódblokk végrehajtásának feltételét.
        A 3. utasítás (minden alkalommal) a kódblokk végrehajtása után kerül végrehajtásra. */

        // Az alábbi példa 0-tól 4-ig terjedő számokat nyomtat ki:
        for (int index = 0; index < 5; index++)
        {
            Console.WriteLine(index);
        }

        Console.WriteLine();

        //Az 1. utasítás beállít egy változót a ciklus kezdete előtt ( int index = 0).
        // A 2. utasítás definiálja a ciklus futásának feltételét ( indexnek kisebbnek kell lennie, mint 5). 
        // Ha a feltétel true, a ciklus újraindul, ha pedig false, akkor véget ér.
        // A 3. utasítás minden alkalommal növeli az értéket ( index++), amikor a ciklusban lévő kódblokk végrehajtásra került.

        // Ez a példa csak a 0 és 10 közötti páros értékeket nyomtatja ki:
        for (int index = 0; index <= 10; index += 2)
        {
            Console.WriteLine(index);
        }

        Console.WriteLine();

        // Az is lehetséges, hogy egy ciklust egy másik ciklusba helyezünk. 
        // Ezt beágyazott ciklusnak nevezzük.
        // A „belső ciklus” minden egyes „külső ciklus” iterációjához egyszer fog végrehajtódni:
        for (int sor = 1; sor <= 2; sor ++)
        {
            Console.Write($"{sor}. sor: \t");

            for (int oszlop = 1; oszlop <= 3; oszlop++)
            {
                Console.Write($"{oszlop}. oszlop \t");
            }
            Console.WriteLine();
        }

        Console.WriteLine();
        #endregion

        #region Foreach ciklus
        Console.WriteLine("Foreach ciklus:".ToUpper());

        /* Van egy ciklus is, amelyet kizárólag egy tömb (vagy más adathalmaz) foreach elemeinek végigjárására használnak.
           Szintaxis:
           foreach (típus változó neve in tömb) 
            {
                // kód blokk
            }
        */

        // A következő példa egy ciklus segítségével kiírja a kocsik tömb összes elemét:
        string[] kocsik = {"Volvo", "BMW", "Ford", "Mazda"}; // Megjegyzés: Ne aggódj, ha nem érted a példát. A tömbökről többet is megtudhatsz a Tömbök leckében.
        foreach (string kocsi in kocsik)
        {
            Console.WriteLine(kocsi);
        }

        Console.WriteLine();
        #endregion

        #region Megszakítás és folytatás
        Console.WriteLine("Megszakítás és folytatás:".ToUpper());

        // Már láttad ezt az break utasítást a bemutató egy korábbi fejezetében. 
        // Arra használtuk, hogy "kiugorjunk" egy switch utasításból.
        // Az utasítás ciklusból való kiugrásra is használható. 
        // Ez a példa akkor ugrik ki a ciklusból, ha index egyenlő ezzel 4:
        for (int index = 0; index < 10; index++)
        {
            if(index == 4)
            {
                break;
            }
            Console.WriteLine(index);
        }
        Console.WriteLine();

        // A continue utasítás megszakít egy iterációt (a ciklusban), 
        // ha egy megadott feltétel teljesül, és a ciklus következő iterációjával folytatódik.
        // Ez a példa kihagyja a következő értékét 4:
        for (int index = 0; index < 10; index++)
        {
            if(index == 4)
            {
                continue;
            }
            Console.WriteLine(index);
        }
        Console.WriteLine();

        // A break és continuea függvényeket while ciklusokban is használhatod :
        i = 0;
        while (i < 10) 
        {
            Console.WriteLine(i);
            i++;

            if (i == 4) 
            {
                break;
            }
        }
        Console.WriteLine();

        i = 0;
        while (i < 10) 
        {
            if (i == 4) 
            {
                i++;
                continue;
            }
            Console.WriteLine(i);
            i++;
        }

        #endregion
    }
}