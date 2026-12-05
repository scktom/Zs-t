internal class Program
{
    private static void Main(string[] args)
    {
        #region Feltételek és utasítások
        Console.WriteLine("Feltételek és utasítások:".ToUpper());

        /*Már tudod, hogy a C# támogatja a matematikából ismert összehasonlítási feltételeket, például:

        Kevesebb, mint: a < b
        Kisebb vagy egyenlő, mint: a <= b
        Nagyobb, mint: a > b
        Nagyobb vagy egyenlő, mint: a >= b
        Egyenlő a == b-vel
        Nem egyenlő: a != b
        Ezekkel a feltételekkel különböző döntésekhez különböző műveleteket hajthat végre.

        A C# a következő feltételes utasításokat tartalmazza:

        Használja "if" egy kódblokk megadására, amely akkor hajtódik végre, ha egy megadott feltétel igaz.
        Használja "else" egy kódblokk megadására, amely akkor hajtódik végre, ha ugyanaz a feltétel hamis.
        Új feltétel megadására használható "else if" teszteléshez, ha az első feltétel hamis.
        "switch" Több alternatív végrehajtandó kódblokk megadására használható.
        
        Az if utasítás:
        Az if utasítással adhatja meg a C# kód egy blokkját, 
        amely akkor hajtódik végre, ha egy feltétel True.
        
        Szintaxis:
        if (feltétel) 
        {
            kód, ami akkor fute le ha a feltétel igaz.
        }
        
        Figyelem, if kisbetűkkel van írva. A nagybetűk (Ha vagy HA) hibát generálnak.*/

        // Az alábbi példában két értéket tesztelünk, hogy kiderüljön, a 20 nagyobb-e, mint 18. 
        // Ha a feltétel True, akkor írjon ki egy szöveget:
        if (20 > 18) 
        {
            Console.WriteLine("20 nagyobb mint 18");
        }

        // A változókat is tesztelhetjük:
        int x = 20;
        int y = 18;
        if (x > y) 
        {
            Console.WriteLine("x nagyobb mint y");
        }

        // A fenti példában két változót, x- et és y-t használunk annak tesztelésére, 
        // hogy x nagyobb-e, mint y (az >operátor használatával). 
        // Mivel x értéke 20, y értéke 18, és tudjuk, hogy a 20 nagyobb, mint 18, 
        // a képernyőre azt írjuk, hogy „x nagyobb, mint y”.

        Console.WriteLine();
        #endregion

        #region Az else utasítás
        Console.WriteLine("Az else utasítás:".ToUpper());

        /*Az else utasítással adhatja meg a végrehajtandó kódblokkot, ha a feltétel False.
        
        Szintaxis: 
        if (feltétel)
        {
            // kód blokk lefut ha a feltétel igaz.
        } 
        else 
        {
            // kód blokk lefut ha a feltétel hamis.
        }*/

        int time = 20;
        if (time < 18) 
        {
            Console.WriteLine("Jó napot.");
        } 
        else 
        {
            Console.WriteLine("Jó estét.");
        }
        
        // A fenti példában a (20) idő nagyobb, mint 18, így a feltétel False. 
        // Emiatt továbblépünk a else feltételre, és a képernyőre kiírjuk, hogy "Jó estét". 
        // Ha az idő kisebb, mint 18, a program a "Jó napot" szöveget írja ki.
        
        Console.WriteLine();
        #endregion

        #region Az else if utasítás
        Console.WriteLine("Az else if utasítás:".ToUpper());

        /*Az else if utasítással adjon meg egy új feltételt, ha az első feltétel False.
        
        Szintaxis:
        if (feltétel1)
        {
            Az itt írt kód lefut ha a feltétel1 igaz
        } 
        else if (feltétel2) 
        {
            //  Az itt írt kód lefut ha a feltétel1 hamis és a feltétel2 igaz.
        } 
        else
        {
            // Az itt írt kód lefut ha mind kettő feltétel hamis.
        }*/

        time = 22;
        if(time < 10)
        {
            Console.WriteLine("Jó reggelt.");
        }
        else if(time < 20)
        {
            Console.WriteLine("Jó napot.");
        }
        else
        {
            Console.WriteLine("Jó estét.");
        }

        // A fenti példában a (22) idő nagyobb, mint 10, így az első feltétel False.
        // A következő feltétel az else if utasításban szintén False, 
        // tehát továbblépünk a else feltételre, mivel az első és a második feltétel is False, 
        // és a képernyőre írjuk a "Jó estét" szöveget.
        // Ha azonban az idő 14 lenne, a programunk a „Jó napot!” üzenetet nyomtatta volna ki.

        Console.WriteLine();
        #endregion

        #region Ternáris operátor
        Console.WriteLine("Ternáris operátor:".ToUpper());

        /*Létezik egy rövidített if else operátor is, amelyet ternáris operátornak neveznek, mivel három operandusból áll. 
        Használható több sornyi kód egyetlen sorral való helyettesítésére. 
        Gyakran használják egyszerű if else utasítások helyettesítésére:
        
        Szintaxis:
        változó = (feltétel) ? feltételIgaz : feltételHamis;
        */

        time = 14;
        string eredmény = (time < 18) ? "Jó napot." : "Jó estét.";
        Console.WriteLine(eredmény);

        Console.WriteLine();
        #endregion

        #region Kapcsoló utasítások
        Console.WriteLine("Kapcsoló utasítások:".ToUpper());

        /*Az switch utasítással kiválaszthat egyet a végrehajtandó kódblokkok közül.
        
        Szintaxis:
        switch(érték vizsgálata) 
        {
            case x:
                // kód blokk
                break;
            case y:
                // kód blokk
                break;
            default:
                // kód blokk
                break;
        }
        
        Így működik:

        A switch kifejezés kiértékelése egyszer történik
        A kifejezés értékét összehasonlítjuk az egyes értékek értékeivel. case
        Ha van egyezés, a hozzá tartozó kódblokk végrehajtásra kerül.
        Amikor a C# elér egy break kulcsszót, kilép a kapcsoló blokkból.
        Ez leállítja a további kód- és eset tesztelés végrehajtását a blokkon belül.
        Amikor találnak egyezést, és a munka elkészült, itt az ideje egy kis szünetnek. Nincs szükség további tesztelésre.
        Egy break sok végrehajtási időt takaríthat meg, mivel "figyelmen kívül hagyja" a switch blokk összes többi kódjának végrehajtását.
        A default kulcsszó opcionális, és meghatározza a futtatandó kódot, ha nincs egyezés a kis- és nagybetűk között.

        Az alábbi példa a hét napja számának felhasználásával számítja ki a hét napjának nevét:*/

        int day = 4;
        switch (day) 
        {
            case 1:
                Console.WriteLine("Hétfő");
                break;
            case 2:
                Console.WriteLine("Kedd");
                break;
            case 3:
                Console.WriteLine("Szerda");
                break;
            case 4:
                Console.WriteLine("Csütörtök");
                break;
            case 5:
                Console.WriteLine("Péntek");
                break;
            case 6:
                Console.WriteLine("Szombat");
                break;
            case 7:
                Console.WriteLine("Vasárnap");
                break;
            default:
                Console.WriteLine("Nincs ilyen nap");
                break;
        }

        #endregion
    }
}