internal class Program
{
    private static void Main(string[] args)
    {
        #region Karekterláncok
        
        Console.WriteLine("KARAKTERLÁNCOK:");

        // A karakterláncokat szöveg tárolására használjuk.
        // Egy stringváltozó idézőjelek között lévő karakterek gyűjteményét tartalmazza:
        string greeting = "Hello";

        // Egy karakterlánc változó sok szót tartalmazhat, ha szeretnéd:
        string greeting2 = "Nice to meet you!";

        // A C#-ban a karakterlánc valójában egy objektum, amely tulajdonságokat és metódusokat tartalmaz, 
        // amelyek bizonyos műveleteket hajthatnak végre karakterláncokon. 
        // Például egy karakterlánc hossza a következő Lengthtulajdonsággal határozható meg:
        string txt = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        Console.WriteLine("The length of the txt string is: " + txt.Length);

        // Sokféle karakterlánc-metódus érhető el, például ToUpper()az és a ToLower(),
        // amely a karakterlánc nagybetűs vagy kisbetűs másolatát adja vissza:
        Console.WriteLine(txt.ToUpper()); 
        Console.WriteLine(txt.ToLower()); 
        Console.WriteLine();

        #endregion

        #region  Karakterlánc-összefűzés

        Console.WriteLine("Karakterlánc-összefűzés:".ToUpper());
        // A + operátor karakterláncok között használható azok összekapcsolására. 
        // Ezt összefűzésnek nevezzük :
        string firstName = "John ";
        string lastName = "Doe";
        string name = firstName + lastName;
        Console.WriteLine(name);

        // Figyeljük meg, hogy a „John” után szóközt adtunk hozzá, hogy a firstName és a lastName között szóköz jöjjön létre a nyomtatásban.
        // string.Concat() - A metódust két karakterlánc összefűzésére is használhatod:
        name = string.Concat(firstName, lastName);
        Console.WriteLine(name);

        /*                      FIGYELMEZTETÉS!
        A C# a + operátort használja mind az összeadáshoz, mind az összefűzéshez.
        Ne feledd: A számokat összeadjuk. A karakterláncokat összefűzzük.*/

        // Ha két számot összeadunk, az eredmény a következő szám lesz:
        int x = 10;
        int y = 20;
        int z = x + y;
        Console.WriteLine(z);

        // Ha két karakterláncot adunk össze, az eredmény egy karakterlánc-összefűzés lesz:
        string a = "10";
        string b = "20";
        string c = a + b;
        Console.WriteLine(c);
        Console.WriteLine();

        #endregion

        #region Interpoláció
        
        Console.WriteLine("Interpoláció:".ToUpper());

        // A karakterlánc-összefűzés egy másik lehetősége a karakterlánc-interpoláció, 
        // amely a változók értékeit helyettesíti be a karakterláncban lévő helyőrzőkbe. 
        // Fontos megjegyezni, hogy az összefűzéssel ellentétben nem kell aggódni a szóközök miatt:
        firstName = "John";
        name = $"My full name is: {firstName} {lastName}";
        Console.WriteLine(name);
        Console.WriteLine();

        // Azt is vedd figyelembe, hogy a karakterlánc-interpolációs módszer használatakor a dollárjelet ($) kell használnod.
        // A karakterlánc-interpolációt a C# 6-os verziójában vezették be.
        #endregion

        #region Hozzáférési karakterláncok
        Console.WriteLine("Hozzáférési karakterláncok:".ToUpper());

        // Egy karakterlánc karaktereit a szögletes zárójelben lévő indexszámukkal érheted el [].
        // Ez a példa kinyomtatja a myString első karakterét:
        string myString = "Hello";
        Console.WriteLine(myString[0]);

        // Megjegyzés: A karakterlánc-indexek 0-val kezdődnek: a [0] az első karakter, az [1] a második karakter stb.
        // Ez a példa kinyomtatja a myString második karakterét:
        Console.WriteLine(myString[1]);

        // Egy adott karakter indexpozícióját egy karakterláncban a következő metódussal is megkeresheted IndexOf():
        Console.WriteLine(myString.IndexOf("e"));

        // Egy másik hasznos metódus a Substring(), 
        // amely a megadott karakterpozíciótól/indextől kezdve kinyeri a karaktereket egy karakterláncból, és egy új karakterláncot ad vissza. 
        // Ezt a metódust gyakran a IndexOf()-val együtt használják a konkrét karakterpozíció lekéréséhez:
        string nev = "Lukács Zsót";
        int pozicio = nev.IndexOf("Z");
        string keresztnev = nev.Substring(pozicio);
        Console.WriteLine(keresztnev);
        Console.WriteLine();

        #endregion

        #region Speciális karakterek
        Console.WriteLine("Speciális karakterek:".ToUpper());

        /* Mivel a karakterláncokat idézőjelek között kell írni, a C# félreértelmezi ezt a karakterláncot, és hibát generál:
        txt = "We are the so-called "Vikings" from the north.";  //Hibás

        A probléma elkerülésére a megoldás a backslash escape karakter használata .
        A fordított perjel (\) escape karakter a speciális karaktereket karakterláncokká alakítja:

        Escape karakter                Eredmény                         Leírás 
        \'                                  '                       Apró idézőjel 
        \"                                  "                       Dupla idézőjel 
        \\                                  \                       Fordított per jel
        \n	                              Enter                         Új sor
        \t                                 Tab                         Tabulátor
        \b                               Backspace              Vissza törlök egy karaktert.
        */

        // A sorozat \" idézőjelet illeszt be egy karakterláncba:
        txt = "We are the so-called \"Vikings\" from the north.";
        Console.WriteLine(txt);

        // A sorozat \'  egyetlen idézőjelet szúr be egy karakterláncba:
        txt = "It\'s alright.";
        Console.WriteLine(txt);

        // A sorozat \\  egyetlen perjelet szúr be a karakterláncba:
        txt = "The character \\ is called backslash.";
        Console.WriteLine(txt);

        //Enter, Tab, Backspace
        Console.WriteLine("Tagolom a szöveget. \n \t Ez pedig egy új sor bentebb kezdve, \n \t innentől pedig egyet törlökk\b.");
        Console.WriteLine();

        #endregion
    }
}