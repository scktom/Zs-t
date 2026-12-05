using System.Security.AccessControl;

internal class Program
{
    private static void Main(string[] args)
    {
        /*A típusátalakítás az, amikor egy adattípus értékét egy másik típushoz rendeljük.

        A C#-ban kétféle konvertálás létezik:

        Implicit típusátalakítás (automatikusan) - kisebb típus konvertálása nagyobb típusméretre
        char-> int-> double

        Explicit típusátalakítás (manuális) - nagyobb típus konvertálása kisebb méretű típussá
        double-> int -> char
        */
        
        #region Implicit konverzió

        Console.WriteLine("IMPLICIT KONVERZIÓ:");

        // Az implicit konvertálás automatikusan megtörténik, amikor egy kisebb méretű típust nagyobb méretű típusra adunk át:
        char karakter = 'X';
        int karakterKodSzam = karakter;
        double tortSzam = karakterKodSzam;

        Console.WriteLine(karakter);
        Console.WriteLine(karakterKodSzam);
        Console.WriteLine(tortSzam);

        Console.WriteLine();
        #endregion

        #region  Explicit konverzió

        Console.WriteLine("EXPLICIT KONVERZIÓ:");

        // Az explicit konverziót manuálisan kell elvégezni a zárójelben lévő típus érték elé helyezésével:
        double tort = 66.66;
        int szam = (int) tort;
        char karakterSzamAlapjan = (char) szam;
        
        Console.WriteLine(tort);
        Console.WriteLine(szam);
        Console.WriteLine(karakterSzamAlapjan);

        Console.WriteLine();

        // Az adattípusok explicit módon is konvertálhatók beépített metódusok, 
        // például a Convert.ToBoolean, Convert.ToDouble, Convert.ToString, Convert.ToInt32(int), Convert.ToChar használatával:

        int x = 937;
        double xFele = x / 2D; // A D segítségével kiírjuk a tizedesvessző utáni értéket.

        int y = Convert.ToInt32(xFele); // Konvertálás double -> int
        char omega = Convert.ToChar(x); // Konvertálás int -> char
        string szoveg = Convert.ToString(omega); // Konvertálás char -> string
        bool osztas = Convert.ToBoolean(x * 0); // Konvertálás int -> bool
        double check = Convert.ToDouble(osztas); // Konvertálás bool -> double

        Console.WriteLine(x);
        Console.WriteLine(xFele);
        Console.WriteLine(y);
        Console.WriteLine(omega);
        Console.WriteLine(szoveg);
        Console.WriteLine(osztas);
        Console.WriteLine(check);

        #endregion
    }
}