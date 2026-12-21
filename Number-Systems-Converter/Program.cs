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
        else if ( baseto != 2 && baseto != 8 && baseto != 10 && baseto != 16)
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
                // convert to decimal
                int decimal_number =0;

                for(int i =0; i < num.Length; i++)
                {
                    char c = char.ToUpper(num[i]);
                    int value;

                    if(c >= '0' && c <= '9')
                    {
                        value = c - '0';
                    }
                    else 
                    {
                        value = c - 'A' + 10; 
                        /* in hexadecimal the letter A = 10 in decimal, so i set the value = the c (first letter of the base 16 that the user entered)
                        - the number of A in ASCII ( 65 ) the + 10 to start counting from 10, 11, 12 , .......*/
                    }

                    decimal_number = decimal_number * basefrom + value;

                }

                Console.WriteLine("the number in decimal = "+decimal_number);
                
            }
        }

        
        {
            
        }


    }
}