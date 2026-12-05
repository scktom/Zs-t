internal class Program
{
    private static void Main(string[] args)
    {
        /* Már megtanultuk hogyan írunk a kimenetre a Write és a WriteLine segítségével.
        A bevitelt pedig a ReadLine() parancs segítségével tudjuk elmenteni egy változóba. */

        Console.WriteLine("Add meg a felhasználó nevedet:");
        string userName = Console.ReadLine();
        Console.WriteLine("A felhasználó név: " + userName);

        // A Console.ReadLine() metódus egy string értéket ad vissza. 
        // Ezért nem lehet információt kinyerni más adattípusból, például int.
        Console.WriteLine("Hány éves vagy?:");
        // int kor = Console.ReadLine(); //-----> Ahogy a hibaüzenet is mondja, a 'string' típust nem lehet implicit módon 'int' típusra konvertálni.

        // Bármilyen típust explicit módon konvertálhatsz az alábbi Convert.To módszerek egyikével:
        int kor = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Az életkorod: " + kor);

        // Megjegyzés: Ha helytelen bemenetet ad meg (pl. szöveget egy numerikus bemenetben), 
        // kivételt/hibaüzenetet kap (például System.FormatException: 'A bemeneti karakterlánc formátuma nem megfelelő.').
    }
}