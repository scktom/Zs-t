internal class Program
{
    private static void Main(string[] args)
    {
        //A kiíratás segítségvel írhatunk ki a kimenetre vagyis a programban lévő konzolra.

        //A Write() parancsal tudunk kiíratni. A kiirandó szöveget mindig idézőjelek közé kell rakni.
        Console.Write("Üdvözöllek a C# tanulási kurzoson.");

        //A WriteLine() parancs pedig a kiiratás után egy sor törést illeszt be.
        Console.WriteLine(); // sor törés
        Console.WriteLine(3+3); // az eredményt írja ki még egy sortöréssel.
        Console.Write("Ez már az előző sor törés miatt kerül új sorba.");
    }
}