using System.Reflection;

// color wali line 
Console.BackgroundColor = ConsoleColor.DarkGray;
Console.ForegroundColor = ConsoleColor.White;
Console.Clear(); // poori screen is color ki ho jaati hai
Console.WriteLine("___________________________________________________________________________________________________________________");
Console.WriteLine("___________________________________________________________________________________________________________________");

 Console.WriteLine("                                         !C# CONSOLE CALCULATOR!       ");

Console.WriteLine("                                         WELCOME TO MY CALCULATOR");

Console.WriteLine("WHAT WOULD YOU LIKE TO DO ? ");

Console.WriteLine("       [1] Addition       (+)\r\n       [2] Subtraction    (-)\r\n       [3] Multiplication (*)\r\n       [4] Division       (/)\r\n       [5] Modulus        (%)");

string input = Console.ReadLine();
int inputc = Convert.ToInt32(input);





switch (inputc)
{   case 1:
        Console.WriteLine("ENTER FIRST NUMER = ");
        string fa = Console.ReadLine();
        Console.WriteLine("ENTER SECOND NUMER = ");
        string Sa = Console.ReadLine();

        int f1 = Convert.ToInt32(fa);
        int s1 = Convert.ToInt32(Sa);
        int add =  f1 + s1;

        Console.WriteLine(" ADDITION RESULT = " + add);
        break;

    case 2:
        Console.WriteLine("ENTER FIRST NUMER = ");
        string fs = Console.ReadLine();
        Console.WriteLine("ENTER SECOND NUMER = ");
        string Ss = Console.ReadLine();

        int S1 = Convert.ToInt32(fs);
        int S2 = Convert.ToInt32(Ss);
        int sub = S1 - S2;

        Console.WriteLine(" Subtraction RESULT = " + sub);
        break;

    case 3:
        Console.WriteLine("ENTER FIRST NUMER = ");
        string Mu1 = Console.ReadLine();
        Console.WriteLine("ENTER SECOND NUMER = ");
        string Mu2 = Console.ReadLine();

        int Mt1 = Convert.ToInt32(Mu1);
        int Mt2 = Convert.ToInt32(Mu2);
        int multi = Mt1 * Mt2;

        Console.WriteLine(" Multiplication RESULT = " + multi);
        break;


    case 4:
        Console.WriteLine("ENTER FIRST NUMER = ");
        string D1 = Console.ReadLine();
        Console.WriteLine("ENTER SECOND NUMER = ");
        string D2 = Console.ReadLine();

        int Divi1 = Convert.ToInt32(D1);
        int Divi2 = Convert.ToInt32(D2);
        int Division = Divi1 / Divi2;

        Console.WriteLine("  Division RESULT = " + Division);
        break;

    case 5:
        Console.WriteLine("ENTER FIRST NUMER = ");
        string M1 = Console.ReadLine();
        Console.WriteLine("ENTER SECOND NUMER = ");
        string M2 = Console.ReadLine();

        int Mo1 = Convert.ToInt32(M1);
        int Mo2 = Convert.ToInt32(M2);
        int Modulus = Mo1 % Mo2;

        Console.WriteLine("  Modulus RESULT = " + Modulus);
        break;

default:
        Console.WriteLine("INVALID INPUT");
        break;

}
string choice;

Console.WriteLine( "THANK YOU FOR USING MY CALCULATOR" );
