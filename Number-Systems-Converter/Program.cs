using System;

class Program
{
    static void Main()
    {
        //take input form user
        Console.WriteLine("Enter the number:");
        string num = Console.ReadLine();

        Console.WriteLine("Enter the source base ( 2,8,10,16 ):");
        int basefrom = int.Parse(Console.ReadLine());

        Console.WriteLine("Enter the target base ( 2,8,10,16 ):");
        int baseto = int.Parse(Console.ReadLine());


        // check the base
        if (basefrom != 2 && basefrom != 8 && basefrom != 10 && basefrom != 16 )
        {
            Console.WriteLine("invalid  source base, please try again.");
        }
         if ( baseto != 2 && baseto != 8 && baseto != 10 && baseto != 16)
        {
            Console.WriteLine("invalid  target base, please try again.");
        }
        else
        {
        // chek the number
        bool valid = true;
        for(int i=0; i < num.Length; i++)
        {
            char c = char.ToUpper(num[i]);

            int value = -1;
            if(c >= '0' && c <= '9')
            {
                value = c - '0';
            }

            else if (c >= 'A' && c <= 'F')
            {
                 value = c - 'A' + 10;

            }

           if(value < 0 || value >= basefrom)
            {
                  valid = false;
                  break;
            }

        }
            if (!valid)
            {
                Console.WriteLine("invalid number");
            }

            else
            {
                
            }
        }

        
        {
            
        }


    }
}