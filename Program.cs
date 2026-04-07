using System.Data;

namespace Al;

class Program
{
    static void Main(string[] args)
    {
        A();
       int row = 0;
        string tString = "";
       
       while (row < 8)
        {
            tString = "";

            for (int i   = 8; i  > row;     i--)          { tString += " ";                }  
                                                            tString += "#"; 
            for (int j   = 0; j <= row * 2; j++)          { tString += " ";                }  
            if  (row    == 4                   )          { tString  = "    ##########";   }
           
            row++;
            Console.WriteLine(tString + "#");
        }
    }

    static void A()
    {
        Console.WriteLine("        #");
        Console.WriteLine("       # #");
        Console.WriteLine("      #   #");
        Console.WriteLine("     #     #");
        Console.WriteLine("    #########");
        Console.WriteLine("   #         #");
        Console.WriteLine("  #           #");
        Console.WriteLine(" #             #");

    }
}