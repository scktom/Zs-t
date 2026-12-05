internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("OPERÁTOROK:");
        
        #region Számtani operátorok
        /* Az operátorokat változókon és értékeken végzett műveletek végrehajtására használjuk.
        A számtani operátorokat gyakori matematikai műveletek végrehajtására használjuk:
        Operátor neve               Leírás                              Példa
        +               Összeadás Két értéket összead                   x + y 
        -               Kivonás Egy értéket kivon egy másikból          x - y 
        *               Szorzás Két értéket szoroz                      x * y 
        /               Osztás Egy értéket eloszt egy másikkal          x / y 
        %               Modulus Az osztási maradékot adja vissza        x % y 
        ++              Növelés Egy változó értékét növeli 1-gyel       x++ 
        --              Csökkentés Egy változó értékét csökkenti 1-gyel x--
        */

        // Az alábbi példában a következő + operátort használjuk két érték összeadására:
        int x = 100 + 50;

        // Bár az + operátort gyakran használják két érték összeadására, 
        // mint a fenti példában, egy változó és egy érték, vagy egy változó és egy másik változó összeadására is használható:
        int sum1 = 100 + 50;        
        int sum2 = sum1 + 250;      
        int sum3 = sum2 + sum2;
        #endregion

        #region  Értékadó operátorok

        /* Az értékadó operátorokat változókhoz való értékek rendelésére használjuk.
        Operátor            Példa           Ugyanaz                                                                     Magyarázat                                                                  
        =	                x = 5	        x = 5	            
        +=	                x += 3	        x = x + 3           
        -=	                x -= 3	        x = x - 3	
        *=	                x *= 3	        x = x * 3	
        /=	                x /= 3	        x = x / 3	
        %=	                x %= 3	        x = x % 3	
        &=	                x &= 3	        x = x & 3           Bitenkénti ÉS (AND)	Csak ott lesz 1, ahol mindkét számban 1-es áll.                 0101 & 0011 \(\rightarrow \) 0001	    x = 1	
        |=	                x|= 3	        x = x | 3	        Bitenkénti VAGY (OR) Ott lesz 1, ahol legalább az egyik számban 1-es áll.           0101 | 0011 \(\rightarrow \) 0111	    x = 7
        ^=	                x ^= 3	        x = x ^ 3	        Bitenkénti kizáró VAGY (XOR) Ott lesz 1, ahol a két bit különbözik.                 0101 ^ 0011 \(\rightarrow \) 0110	    x = 6  
        >>=	                x >>= 3	        x = x >> 3          Jobbra eltolás (Right shift) Eltolja a biteket jobbra (a jobbról kiesők elvesznek).	0101 >> 3 \(\rightarrow \) 0000	        x = 0
        <<=	                x <<= 3	        x = x << 3          Balra eltolás (Left shift) Eltolja a biteket balra (jobbról nullákkal tölti fel).   0101 << 3 \(\rightarrow \) 0010 1000	x = 40
        */

        // Az alábbi példában az értékadó operátort (=) használjuk a 10-es érték hozzárendeléséhez a z nevű változóhoz : 
        int y = 10;

        // Az összeadás-értékadó operátor (+=) értéket ad hozzá egy változóhoz: 
        y+=5;

        #endregion

        #region Összehasonlító operátorok
        /*Az összehasonlító operátorokat két érték (vagy változó) összehasonlítására használjuk. 
        Ez fontos a programozásban, mert segít válaszokat találni és döntéseket hozni.
        Egy összehasonlítás visszatérési értéke False vagy True. 
        Ezeket az értékeket logikai értékeknek nevezzük.
        Az összes összehasonlító operátor listája:

        Operátor    Jelentése                   Példa
        ==          Egyenlő                     x == y 
        !=          Nem egyenlő                 x!= y 
        >           Nagyobb, mint               x > y 
        <           Kisebb, mint                x < y 
        >=          Nagyobb vagy egyenlő, mint  x >= y 
        <=          Kisebb vagy egyenlő, mint   x <= y
        */

        int a = 5;
        int b = 3;
        Console.WriteLine(a > b);
        Console.WriteLine();

        #endregion

        #region Logikai operátorok
        /*Az összehasonlító operátorokhoz hasonlóan az Truevagy False értékeket is ellenőrizheti logikai operátorokkal.
        A logikai operátorok a változók vagy értékek közötti logika meghatározására szolgálnak:

        Operátor                                    Leírás                                                                                          Példa
        &&                  Logikai ÉS. Igaz értéket ad vissza, ha mindkét állítás igaz                                  x < 5 && x < 10
        ||                  Logikai VAGY. Igaz értéket ad vissza, ha az állítások egyike igaz                            x < 5 || x < 4 
        !                   Logikai, NEM, pedig megfordítja az eredményt. Hamis értéket ad vissza, ha az eredmény igaz   !(x < 5 && x < 10)
        */

        bool and = (a > b) && (x < y);
        bool or = (a > b) || (x < y);
        bool not = !or;

        Console.WriteLine(and);
        Console.WriteLine(or);
        Console.WriteLine(not);

        #endregion
    }
}