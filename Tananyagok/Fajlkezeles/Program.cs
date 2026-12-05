using System.Text;

internal class Program
{
    private static void Main(string[] args)
    {
        /*
            A névtérből File származó osztály lehetővé teszi számunkra, hogy fájlokkal dolgozzunk.
            Az File osztály számos hasznos metódust kínál fájlok létrehozásához és róluk információk lekéréséhez. Például:
            Metódus                                                             Leírás

            AppendAllText()                                     Szöveget fűz hozzá a fájl végéhez 
            Copy()                                                          Fájlt másol 
            Create()                                            Létrehoz vagy felülír egy fájlt 
            Delete()                                                        Törli a fájlt 
            Exists()                                            Ellenőrzi, hogy létezik-e a fájl 
            ReadAllText()                                           Beolvassa a fájl tartalmát 
            Replace()                                   Egy fájl tartalmát egy másik fájl tartalmával cseréli le 
            WriteAllText()                  Létrehoz egy új fájlt és beleírja a tartalmát. Ha a fájl már létezik, akkor felülírja.
        */

        // A következő példában a metódust használjuk WriteAllText() egy "filename.txt" nevű fájl létrehozásához és valamilyen tartalom írásához. 
        // Ezután a ReadAllText() metódust használjuk a fájl tartalmának beolvasásához:

        string beleIras = "Hello Zsolt!";                   // Létrehozzuk amit bele akarunk írni majd a fájlba.
        File.WriteAllText("ujFajl.txt", beleIras);          // Létrehozzuk a fáljt és bele írjuk azt amit létrehoztunk.

        string olvasas = File.ReadAllText("ujFajl.txt");    // Ki olvassuk a fájl tartalmát és metnjük egy változóba.
        Console.WriteLine(olvasas);                         // Kiíratjuk a mentett adatokat.

        /*
        Ha excel táblázatból olvasunk ki adatokat, akkor el kell mentetünk egy csv fájlba ahol pontosvesszővel vannak tagolva a sorok és oszlopok.
        Ezután pedig kiolvassuk a sorokat és oszlopokat a pontos vesszők elválasztásával.
        Mentjük az adatokat mátrixba, mivel sor és oszlopok lesznek.
        A ReadAllLines() és a WriteAllLines() metódusokkal az összes sorokat beolvassuk és beleírunk.
        */

        string fajlNeve = "munka.csv"; // ez csak a projekten belül érhető el, ha ugyan abban a mappában van mint maga a projekt.
        string fajlNev = @"C:\Users\Asztal\munka.csv";  // ez pedig ha projekten kívűl van a fájl, a @ segítségével adhatunk meg fájl utvonal elérést fordított per jellel elválaszva. \

        string[] adatok = File.ReadAllLines(fajlNeve);   // Itt ki olvassuk az adatokat soronként egy mátrixba.
        int sorok = adatok.Length;                       // Meg számoljuk hány sor van.
        int oszlopok = adatok[0].Split(',').Length;      // Meg számoljuk az 1. sorban hány oszlop található. A split segítségével , tagolásokkal leválasztjuk az elkülönített adatokat (oszlopokat) és meg számoljuk (Length)
        string[,] matrix = new string[sorok, oszlopok];  // Létrehozunk egy mátrix tömböt a sorok és oszlopok számával.
        
        for (int sor = 0; sor < sorok; sor++)           // for ciklus a sorok számával
        {
            string[] elem = adatok[sor].Split(',');   // A sorokban lévő elemeket ki mentjük egy tömbe amivel , tagolással választunk szét.
            
            // Megjegyzés:
            // Mivel ez a 1. for ciklusban van, a második for ciklus végével ki nullázodik, és az ujabb sor adatai kerülnek a tömbe.
            // kezdüdik előről a folyamat a 2. for ciklussal.
            // Tehát mindeg egyes 1. for ciklus után uj sor elemei kerülnek be a tömbe
            // 2. for ciklusban az adott sor oszlopában szereplő értékek kerülnek be.

            for (int oszlop = 0; oszlop < oszlopok; oszlop++)       // oszlopok számával ciklus inditás
            {
                matrix[sor,oszlop] = elem[oszlop];              // a mátrixnak az adott for ciklusban lévő sor és oszlop indexével elhelyezzük a sorban lévő adott oszlop értékét.
            }
        }


        // Kiiratás
        for (int sor = 0; sor < matrix.GetLength(0); sor++)                 // matrix sorszámával for ciklus inditása
        {
            for (int oszlop = 0; oszlop < matrix.GetLength(1); oszlop++)    // matrix oszlop számával ciklus inditása
            {
                Console.Write(matrix[sor, oszlop]+ "\t");               // A matrix adott sor és oszlopban lévő elem kiíratása tabulátorokkal elválasztva.
            }
            Console.WriteLine();                                        // Az uj sor miatt sor törést íratunk ki. Így a 2. ciklus elkezdésével új sorba fognak kiirodni az oszlopok.
        }


        // Fálj létrehozás
        Console.WriteLine("Adja meg a fájl nevét:");    // Bekérjük a felhasználótól a fájl nevét.
        fajlNeve = Console.ReadLine();                  // Lementjük a fáljnevét egy változóba.
        fajlNeve += ".txt";                             // pluszba hozzá adjuk a fáljnevéhez a kiterjesztést.

        string[] ujSor = new string[matrix.GetLength(0)];       // létrehozunk egy tömbök a matrix sorai számával

        // végig megyünk a mátrix sorain.
        for (int sor = 0; sor < matrix.GetLength(0); sor++)
        {
            ujSor[sor] = "";        // a sorokat kinullázukk, mert uj sor kezdődik. 1 futásnál 1. sor kezdődik értelemszerűen.
            
            // végig megyünk a mátrix oszlopain.
            for (int oszlop = 0; oszlop < matrix.GetLength(1); oszlop++)
            {
                ujSor[sor] += matrix[sor, oszlop];      // Beszurjuk a sorba az adott mátrix értékét ahol éppen a ciklus sor és oszlop számánál tart.
                
                // Megvizsgáljuk a mátrix oszlop számát, és a mátrix utolsó előtti oszlopnál kissebb az adott oszlop szám.
                // Ez azért kell mert az utolsó sorban már nem csinálunk majd semmit.
                if(oszlop < matrix.GetLength(1) - 1)
                {
                    ujSor[sor] += ";";      // Az érték után egy pontoszvesszőt szurunk be, ha igaz a feltétel.
                }
            }
        }

        File.WriteAllLines(fajlNeve, ujSor, Encoding.Unicode);      // Létrehozzuk a fájlt, bele írjuk a tömb adatait, és Unicode kódolást használunk a magyar ékezettek miatt.

        // Kiolvasásnál is ha magyar ékezeteket használunk érdemes ezt használni:       File.ReadAllLines(fajlNeve, Encoding.Unicode);
    }
}