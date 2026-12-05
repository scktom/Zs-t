internal class Program
{
    private static void Main(string[] args)
    {
        #region Változók
        /*A változók az adatértékek tárolására szolgáló tárolók.

        A C#-ban különböző típusú változók léteznek (különböző kulcsszavakkal definiálva), például:

        int- egész számokat tárol tizedesjegyek nélkül, például 123 vagy -123
        double- lebegőpontos számokat tárol tizedesjegyekkel, például 19,99 vagy -19,99
        char- egyetlen karaktert tárol, például 'a' vagy 'B'. A karakterértékeket aposztrófok veszik körül.
        string- szöveget tárol, például "Hello World". A karakterlánc értékek idézőjelek között vannak.
        bool- két állapottal tárolja az értékeket: igaz vagy hamis (true, false)
        Változó létrehozásához adjuk meg a típusát , és rendeljünk hozzá egy értéket:

        type variableName = value;

        Ahol a type egy C# típus (például int vagy string), és a variableName a változó neve (például x vagy nev). 
        Az egyenlőségjelet használjuk a változóhoz való értékek rendelésére.
        
        A változókat mindig kisbetüvel kezdjük.
        Az összetett szavaknál pedig minden új szót nagy betűvel kezdjük a többi pedig kicsi:
        
        int ujSzam;
        
        */

        Console.WriteLine("VÁLTOZÓK:");
        
        // szöveg
        string nev = "John";
        Console.WriteLine(nev);

        // szám
        int szam = 15;
        Console.WriteLine(szam);

        // lebegőpontos szám
        double tort = 15.56;
        Console.WriteLine(tort);

        // karakter
        char karakter = '@';
        Console.WriteLine(karakter);

        // logikai
        bool logikai = true;
        Console.WriteLine(logikai);

        // értékváltoztatás
        int ertek = 122;
        Console.WriteLine(ertek);
        ertek = 3; // az értéknek az új értéke 3 lesz.
        Console.WriteLine(ertek);
        
        Console.WriteLine();
        #endregion

        #region Konstansok
        /*Ha nem szeretnéd, hogy mások (vagy te magad) felülírják a meglévő értékeket, akkor a kulcsszót a változó típusa elé helyezheted: const.

        Ez a változót "konstansként" deklarálja, ami azt jelenti, hogy megváltoztathatatlan és csak olvasható:
        
        const double pi = 3.14;
        pi = 20; // Itt hibát fog dobni a fordító
        ezért kommenteltem ki ezt a részt.
        
        A const kulcsszó akkor hasznos, ha azt szeretnéd, hogy egy változó mindig ugyanazt az értéket tárolja, így mások (vagy te magad) nem tudják elrontani a kódodat. 
        Egy példa, amelyet gyakran konstansnak neveznek, a PI (3.14159...).

        Megjegyzés: Nem deklarálhatsz konstans változót anélkül, hogy hozzárendelnéd az értékét. 
        Ha mégis megteszed, hiba történik: Egy konstans mezőhöz meg kell adni egy értéket .*/
        #endregion

        #region Megjelített változók
        //A WriteLine() metódust gyakran használják változóértékek konzolablakban történő megjelenítésére.
        
        Console.WriteLine("MEGJELENÍTETT VÁLTOZÓK:");

        //Szöveg és egy változó kombinálásához használd a következő '+' karaktert: 
        string name = "Zsót";
        Console.WriteLine("Hello " + name);

        // A karaktert arra is használhatod +, hogy egy változót egy másik változóhoz adj hozzá:
        string firstName = "Zsót";
        string lastName = "Lukács ";
        string fullName = lastName + firstName;
        Console.WriteLine(fullName);

        // Numerikus értékek esetén a +karakter matematikai operátorként működik (figyeljük meg, hogy intitt (egész szám) változókat használunk):
        int x = 5;
        int y = 6;
        Console.WriteLine(x + y);

        Console.WriteLine();
        #endregion

        #region Többszörös változók

        Console.WriteLine("TÖBBSZÖRÖS VÁLTOZÓK:");

        // Több azonos típusú változó deklarálásához vesszővel elválasztott listát kell használni:
        int a = 5, b = 6, c = 50;
        Console.WriteLine(a + b + c);

        // Ugyanazt az értéket több változóhoz is hozzárendelhetjük egy sorban:
        int d, e, f;
        d = e = f = 50;
        Console.WriteLine(d + e + f);

        Console.WriteLine();
        #endregion

        #region  Azonosítók

        /*Minden C# változót egyedi névvel kell ellátni .

        Ezeket az egyedi neveket azonosítóknak nevezzük .

        Az azonosítók lehetnek rövid nevek (mint például x és y) vagy leíróbb nevek (mint például age, sum, totalVolume).
        A változók elnevezésének általános szabályai a következők:

        A nevek betűket, számokat és aláhúzásjelet (_) tartalmazhatnak.
        A neveknek betűvel vagy aláhúzásjellel kell kezdődniük
        A neveknek kisbetűvel kell kezdődniük, és nem tartalmazhatnak szóközöket
        A nevek megkülönböztetik a kis- és nagybetűket (a "myVar" és a "myvar" különböző változók).
        A foglalt szavak (mint például a C# kulcsszavak, mint például int a vagy double) nem használhatók névként.*/

        // Jó
        int perc = 60;

        // Oké, de elég nehéz megérteni mégis mi is az a p.
        int p = 60;

        #endregion
    }
}