internal class Program
{
    private static void Main(string[] args)
    {
        #region Metodus
        Console.WriteLine("metódusok:".ToUpper());

        /*A metódus egy kódblokk, amely csak akkor fut le, amikor meghívják.

        Átadhatsz adatokat, más néven paramétereket egy metódusnak.

        A metódusokat bizonyos műveletek végrehajtására használjuk, és függvényeknek is nevezzük őket.

        Miért használjunk metódusokat? A kód újrafelhasználásához: definiáld a kódot egyszer, és használd sokszor.

        */

        // Egy metódus meghívásához (végrehajtásához) írd be a metódus nevét, majd két zárójelet () és egy pontosvesszőt ;
        // A következő példában SajatMetodus() a szöveg (a művelet) kinyomtatására szolgál, amikor a függvényt meghívjuk:
        SajatMetodus();

        // Egy metódus többször is meghívható:
        SajatMetodus();
        SajatMetodus();
        SajatMetodus();

        Console.WriteLine();
        #endregion


        #region Metodus parameterei
        Console.WriteLine("Metódusok paraméterei:".ToUpper());

        
        // Amikor egy paramétert átadunk a metódusnak, azt argumentumnak nevezzük. 
        // Tehát a lenti példából kiindulva: keresztNev paraméter, míg és argumentumok: Zsót.
        Keresztnev("Zsót");

        // Megjegyzendő, hogy ha több paraméterrel dolgozol, a metódushívásnak ugyanannyi argumentummal kell rendelkeznie, mint ahány paraméter van, 
        // és az argumentumokat ugyanabban a sorrendben kell átadni.
        NevEsEletkor("Herczeg", 32);

        // Az alapértelmezett értékkel rendelkező paramétereket gyakran „ opcionális paraméternek ” nevezik. 
        // A lenti példából ország egy opcionális paraméter, a "Magyarország"pedig az alapértelmezett érték.
        Orszag("Egyesült Királyság");
        Orszag();


        // Ez a példa egy metódus két paraméterének külömbségét adja vissza:
        Console.WriteLine(Kivonas(10,5));

        // Ez a példa egy metódus két paraméterének összegét adja vissza:
        Console.WriteLine(OsszeAdd(10, 10));

        // Az eredményt egy változóban is tárolhatod (ajánlott, mivel könnyebb olvasni és karbantartani):
        int osszeg = OsszeAdd(386, 212);
        Console.WriteLine(osszeg);
        Console.WriteLine();

        // Argumentumok küldése a szintaxissal is lehetséges paraméterNév: érték.
        // Így az argumentumok sorrendje nem számít:
        Legfiatalabb(gyerek2: "Tímea", gyerek1: "Zsót");

        // A metóduson belül a pontszám 15. De a pontszám továbbra is 5, mivel a metódus csak a saját másolatát változtatta meg.
        int pontszam = 5;
        PontAdd(pontszam);
        Console.WriteLine("A metódus után a pontszám értéke: " + pontszam);
        Console.WriteLine();

        // A mostani a metódushívás után a pontszám 3:
        PontElvesz(ref pontszam);
        Console.WriteLine("A metódus után a pontszám értéke: " + pontszam);
        Console.WriteLine();

        // A változó egy pillanatig megtartja az értékét, így az nem vész el, amikor az értéket veszi fel. a b 
        // Nélküle ref a metódus csak a saját másolatait cserélné ki, a x és a y nem változna.
        int x = 10;
        int y = 20;
        Console.WriteLine($"Metódus hívás előtt az x értéke: {x}, és y értéke: {y}");
        Csere(ref x, ref y);
        Console.WriteLine($"Metódus hívás után az x értéke: {x}, és y értéke: {y}");
        Console.WriteLine();

        #endregion

        #region Hatókör
        Console.WriteLine("hatókör:".ToUpper());

        Jatekos1();
        Jatekos2();
        Console.WriteLine();

        /*
        A blokk a kapcsos zárójelek között lévő kód { }, például egy if utasításon vagy cikluson belüli kód.

        Egy blokkon belül deklarált változó csak az adott blokkon belül használható:

        Példa
        int points = 80;

        if (points > 50)
        {
            string message = "You win!";
            Console.WriteLine(message);
        }

        Console.WriteLine(message);  // Error


        A változó blokk utáni használatához a blokk előtt deklaráljuk. 
        A blokkon belül csak az értékét változtatjuk meg: */
        int points = 80;
        string uzenet = "Próbáld újra!";
        if(points > 50)
        {
            uzenet = "Nyertél!";
        }
        Console.WriteLine(uzenet);

        // Ugyanez igaz a ciklusokra is. A függvényben for(int i = 0; i < 5; i++) a változó i csak a cikluson belül használható.
        #endregion

    }

    // METÓDUSOK:
    
    // Egy metódust a nevével, majd a zárójelekkel () definiálunk. 
    // A C# néhány előre definiált metódust biztosít, amelyekkel már ismersz, például a Console.WriteLine(),
    // de létrehozhatsz saját metódusokat is bizonyos műveletek végrehajtásához:
    static void SajatMetodus()
    {
        Console.WriteLine("Saját metódusom");
    }

    // A SajatMetodus() a metódus neve.
    // static azt jelenti, hogy a metódus a Program osztályhoz tartozik, és nem annak objektuma. 
    // A void azt jelenti, hogy ennek a metódusnak nincs visszatérési értéke.
    // Megjegyzés: C#-ban ajánlott nagybetűvel kezdeni a metódusok elnevezését, mivel ez megkönnyíti a kód olvasását.

    /* Az információk paraméterként adhatók át a metódusoknak. A paraméterek változókként működnek a metóduson belül.

    A metódus neve után, zárójelben vannak megadva. Annyi paramétert adhatsz meg, amennyit csak szeretnél, csak vesszővel válaszd el őket.

    A következő példában egy metódus paraméterként fogadja el a string meghívott keresztNev értéket. 
    
    A metódus meghívásakor átadunk egy keresztnevet, amelyet a metóduson belül használunk a kereszt név kinyomtatására: */
    static void Keresztnev(string keresztNev)
    {
        Console.WriteLine("Keresztnév: " + keresztNev);
        Console.WriteLine();
    }

    // Annyi paramétert használhatsz, amennyit csak szeretnél, csak vesszővel válaszd el őket:
    static void NevEsEletkor(string vezetekNev, int kor)
    {
        Console.WriteLine($"Vezeték név: {vezetekNev}, és életkora: {kor}");
        Console.WriteLine();
    }

    // Használhatsz alapértelmezett paraméterértéket is az egyenlőségjel ( = ) használatával.
    // Ha argumentum nélkül hívjuk meg a metódust, akkor az alapértelmezett értéket használja ("Magyarország"):
    static void Orszag(string orszag = "Magyarország")
    {
        Console.WriteLine(orszag);
        Console.WriteLine();
    }

    // Az előző oldalon minden példában használtuk a void kulcsszót, ami azt jelzi, hogy a metódusnak nem szabad értéket visszaadnia.
    // Ha azt szeretnéd, hogy a metódus értéket adjon vissza, akkor a void helyett használhatsz adattípust (például int),
    // és a metóduson belül a kulcsszót használhatod: return
    static int Kivonas(int x, int y)
    {
        return x - y;
    }

    static int OsszeAdd(int x, int y)
    {
        return x + y;
    }

    static void Legfiatalabb(string gyerek1, string gyerek2)
    {
        Console.WriteLine("A legfiatalabb gyerek: " + gyerek2);
        Console.WriteLine();
    }

    // Amikor átadsz egy változót egy metódusnak, a metódus lekéri az érték másolatát.
    // Ha a metódus megváltoztatja a paramétert, akkor csak a másolatot változtatja meg. Az eredeti változó megtartja az értékét:
    static void PontAdd(int pont)
    {
        pont = pont + 10;
        Console.WriteLine("A metóduson belül a pontszám értéke: " + pont);
    }

    // Általában erre van szükség: 
    // egy metódus nem változtathatja meg véletlenül a változókat. 
    // De néha olyan metódusra van szükség, amely megváltoztatja az eredeti változót. 
    // Erre a C#-ban van egy ref kulcsszó.
    // A ref kulcsszó magát a változót adja át a metódusnak, nem egy másolatát. 
    // Amikor a metódus megváltoztatja a paramétert, az eredeti változó is megváltozik.
    // Két helyre írd ref: a paraméter típusa elé, és az argumentum elé, amikor meghívod a metódust:
    static void PontElvesz(ref int pont)
    {
        pont -= 2;
        Console.WriteLine("A metóduson belül a pontszám: " + pont);
    }

    // Egy jó felhasználási módja ref egy olyan metódus, amely két változó értékét felcseréli:
    static void Csere(ref int a, ref int b)
    {
        int csere = a;
        a = b;
        b = csere;
    }

    /*A C#-ban egy változó csak a programnak abban a részében használható, ahol létrehoztuk. Ezt a részt a változó hatókörének nevezzük.

    A hatókör elkülöníti a változókat. Az egyik metódusban lévő változót egy másik metódus nem módosíthatja véletlenül, és a különböző metódusok használhatják ugyanazokat a változóneveket.
    
    Egy metóduson belül deklarált változó csak abban a metódusban létezik. Más metódusok nem használhatják:
    
    static void ShowScore()
    {
        int score = 50;
        Console.WriteLine(score);
    }

    static void Main(string[] args)
    {
        ShowScore();
        Console.WriteLine(score);  // Error
    }
    
    A változó a score-hoz tartozik, de nem látja, ezért a C# azt állítja, hogy a név nem létezik.

    Ha egy metódusból értéket szeretnénk kinyerni, akkor használjunk visszatérési értéket.

    Mivel minden metódusnak megvannak a saját változói, a különböző metódusok ugyanazt a változónevet használhatják. 

    Ez két különböző változó, és nem befolyásolják egymást:
    */
    static void Jatekos1()
    {
        int score = 10;
        Console.WriteLine("Az egyes játékos pontszáma: " + score);
    }

    static void Jatekos2()
    {
        int score = 20;
        Console.WriteLine("A kettes játékos pontszáma: " + score);
    }
}