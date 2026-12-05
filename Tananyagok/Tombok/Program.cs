internal class Program
{
    private static void Main(string[] args)
    {
        #region Tömbök
        Console.WriteLine("Tömbök:".ToUpper());

        // A tömböket több érték egyetlen változóban történő tárolására használjuk, 
        // ahelyett, hogy minden értékhez külön változókat deklarálnánk.
        // Egy tömb deklarálásához a változó típusát szögletes zárójelben kell megadni :
        string[] tömb;

        // Most deklaráltunk egy változót, amely karakterláncok tömbjét tartalmazza.
        // Értékek beszúrásához használhatunk egy tömbliterált - 
        // az értékeket vesszővel elválasztott listába helyezzük, kapcsos zárójelek között:
        string[] kocsik = {"Volvo", "BMW", "Ford", "Mazda"};

        // Egész számokból álló tömb létrehozásához a következőt írhatja:
        int[] szamok = {10, 20, 30, 40};

        // Egy tömb eleméhez az indexszámra hivatkozva férhetsz hozzá. 
        // Ez az utasítás a kocsik első elemének értékét adja meg :
        Console.WriteLine(kocsik[0]);

        // Megjegyzés: A tömbindexek 0-val kezdődnek: a [0] az első elem, az [1] a második elem stb.

        // Egy adott elem értékének módosításához használja az indexszámot:
        kocsik[0] = "Opel";
        Console.WriteLine(kocsik[0]);

        // A tömb elemszámának meghatározásához használjuk a következő Length tulajdonságot:
        Console.WriteLine(kocsik.Length);

        // Ha ismered a C#-t, akkor láthattál már olyan tömböket, 
        // amelyek a new kulcsszóval lettek létrehozva, 
        // és talán olyanokat is, amelyeknek megadva volt a mérete. 
        // A C#-ban többféleképpen is létrehozhatunk tömböket:

        // Hozz létre egy négy elemből álló tömböt, és adj hozzá értékeket később
        string[] fixTömb = new string[4];

        // Hozz létre egy négy elemből álló tömböt, és azonnal add hozzá az értékeket
        string[] autok = new string[] {"Volvo", "BMW", "Ford", "Mazda"};

        // Hozz létre egy négy elemből álló tömböt az új kulcsszó elhagyásával és a méret megadása nélkül.
        string[] markak = {"Volvo", "BMW", "Ford", "Mazda"};

        // Rajtad múlik, hogy melyik lehetőséget választod. 
        // Az oktatóanyagunkban gyakran az utolsó lehetőséget fogjuk használni, 
        // mivel gyorsabb és könnyebben olvasható.
        // Azonban fontos megjegyezni, hogy ha tömböt deklarálunk és később inicializálunk, 
        // akkor a következő kulcsszót kell használnunk new:
        string[] nevek;
        nevek = new string[] {"Zsót, Tamás, Tímea, Józsi bácsi"};

        // A new kulcssó kihagyásával hibát jelezz a fordító!
        // nevek = {"Zsót, Tamás, Tímea, Józsi bácsi"};

        Console.WriteLine();
        #endregion

        #region Ciklus tömbökön keresztül
        Console.WriteLine("ciklus tömbökön keresztül:".ToUpper());

        // A ciklus segítségével végigmehetsz a tömb elemein for, és a Length tulajdonság segítségével megadhatod, hogy hányszor fusson le a ciklus. 
        // A következő példa a kocsik tömb összes elemét kimenetileg adja ki:
        Console.WriteLine("For:");
        for (int index = 0; index < kocsik.Length; index++)
        {
            Console.WriteLine(kocsik[index]);
        }
        Console.WriteLine();

        // Van egy ciklus is , amely egy tömb (vagy más gyűjtemények) foreachelemeinek végigjárására szolgál:
        // Szintaxis
        // foreach (típus változóNév in tömbNeve) 
        // {
            // kód blokk
        // }

        // A következő példa egy ciklus segítségével kiírja a kocsik tömb összes elemét: foreach
        Console.WriteLine("Foreach:");
        foreach (string index in kocsik)
        {
            Console.WriteLine(index);
        }

        // A fenti példa így olvasható: 
        // a kocsik minden string elemére ( index- nek nevezzük ) írjuk ki az index értékét.
        // Ha összehasonlítod a for és foreach ciklust, látni fogod, hogy a foreach ciklust könnyebb megírni, nem igényel számlálót (a Length tulajdonság használatával), és könnyebben olvasható.
        Console.WriteLine();
        #endregion

        #region Többdimenziós tömbök
        Console.WriteLine("Többdimenziós tömbök:".ToUpper());

        /*Az előző fejezetben a tömbökről , más néven egydimenziós tömbökről tanultál. 
        Ezek nagyszerűek, és sokat fogod használni őket C#-ban programozás közben. 
        Ha azonban táblázatos formában szeretnél adatokat tárolni, például egy sorokat és oszlopokat tartalmazó táblázatban, akkor meg kell ismerkedned a többdimenziós tömbökkel.
        A többdimenziós tömbök sorokban és oszlopokban tárolják az értékeket (mint egy táblázat).
        A tömbök tetszőleges számú dimenzióval rendelkezhetnek. A leggyakoribbak a kétdimenziós tömbök (2D).
        */

        // 2D tömb létrehozásához minden sort külön kapcsos zárójelek közé kell írni, és "," a szögletes zárójelek közé vesszőt kell beszúrni:
        int[,] tablazat = { {1, 4, 2}, {3, 6, 8} };

        /* Jó tudni: Az egyetlen vessző [,] azt jelzi, hogy a tömb kétdimenziós. Egy háromdimenziós tömbben két vessző lenne: int[,,]. 
        A tablazat most egy 2 soros és 3 oszlopos tömb. 
        Az első sor (0) az 1-et, a 4-et és a 2-t tartalmazza, 
        míg a második sor (1) a 3-at, a 6-ot és a 8-at. 
        A vizualizációhoz képzeljük el a tömböt egy sorokkal és oszlopokkal rendelkező táblázatként:
                    sor0    sor1    sor2
        oszlop0      1       4       2
        oszlop1      3       6       8
        */

        // Egy kétdimenziós tömb elemének eléréséhez két indexet kell megadni: egyet a sorhoz és egyet az oszlophoz (lásd az alábbi példát).
        // Ez az utasítás a tömb első sorában (0) és harmadik oszlopában (2) található elem értékéhez fér hozzá numbers:
        Console.WriteLine(tablazat[0,2]); // Ne feledd: A tömbindexek 0-val kezdődnek: a [0] az első elem, az [1] a második elem stb.

        // Egy elem értékét is megváltoztathatja.
        // A következő példa megváltoztatja az első sorban (0) és az első oszlopban (0) lévő elem értékét:
        tablazat[0,0] = 5;
        Console.WriteLine(tablazat[0,0]);
        Console.WriteLine();

        // Egy kétdimenziós tömb elemei között egyszerűen végiglépkedhetsz egy foreach ciklussal:
        Console.WriteLine("Foreach:");
        foreach(int elem in tablazat)
        {
            Console.WriteLine(elem);
        }
        Console.WriteLine();

        // Használhatsz for ciklust is. 
        // Többdimenziós tömbök esetén a tömb minden dimenziójához külön ciklusra van szükséged.
        // Azt is vegyük észre, hogy a Length helyett a GetLength()-t kell használnunk a ciklus futtatásának számának megadásához:
        Console.WriteLine("For:");
        for (int sor = 0; sor < tablazat.GetLength(0); sor++)
        {
            for (int oszlop = 0; oszlop < tablazat.GetLength(1); oszlop++)
            {
                Console.WriteLine(tablazat[sor, oszlop]);
            }
        }
        #endregion

    }
}