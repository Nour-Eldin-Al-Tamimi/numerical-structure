using System;

class Program
{
    static void Main()
    {
        //take input form user
        Console.WriteLine("Enter the number:");
        string num = Console.ReadLine();

        Console.WriteLine("Enter the source base ( 2,8,10,16 ):");
        int sourse_base = int.Parse(Console.ReadLine());

        Console.WriteLine("Enter the target base ( 2,8,10,16 ):");
        int target_base = int.Parse(Console.ReadLine());


        // check the base
        if (sourse_base != 2 && sourse_base != 8 && sourse_base != 10 && sourse_base != 16 )
        {
            Console.WriteLine("invalid  source base, please try again.");
        }
        else if ( target_base != 2 && target_base != 8 && target_base != 10 && target_base != 16)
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

           if(value < 0 || value >= sourse_base)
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
                




                
                // convert decimal to target base 


                string result = "";
                    if(decimal_number == 0)
                    {
                        result = "0";

                    }
                else
                {
                while (decimal_number > 0)
                {
                    int reminder = decimal_number % target_base;
                    result =  Convert.ToString(reminder) + result;
                    decimal_number = decimal_number /target_base;   
                    Console.WriteLine("num = " + decimal_number + ", remainder = " + reminder);    
                }
                }

                Console.WriteLine("the number in base" + target_base + " = " +result);

            }
        }

        
        {
            
        }


    }
}