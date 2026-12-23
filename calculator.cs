using System;
using System.Xml.Serialization;

class calculator
{
    public static void Run()
    {
        // starting screen
        Console.WriteLine("=========================================");
        Console.WriteLine("   Welcome to Number System Calculator   ");
        Console.WriteLine("=========================================");
        Console.WriteLine("");

        // program loop
        char choice = 'N';
        do
        {
            //take input form user
            Console.WriteLine("Enter the fist number:");
            string num1 = Console.ReadLine();
            Console.WriteLine("");

            Console.WriteLine("Enter the second number:");
            string num2 = Console.ReadLine();
            Console.WriteLine("");

            Console.WriteLine("Enter the source base ( 2,8,10,16 ):");
            int source_base = int.Parse(Console.ReadLine());
            Console.WriteLine("");

            Console.WriteLine("choose the operator ( +, -, *, / ):");
            char operator_char = char.Parse(Console.ReadLine());
            Console.WriteLine("");

        


            // check the base
            if (source_base != 2 && source_base != 8 && source_base != 10 && source_base != 16 )
            {
                Console.WriteLine("invalid  source base, please try again.");
            }
            else
            {
            // chek the first number
            bool valid = true;
            for(int i=0; i < num1.Length; i++)
            {
                char c = char.ToUpper(num1[i]);

                int value = -1;
                if(c >= '0' && c <= '9')
                {
                    value = c - '0';
                }

                else if (c >= 'A' && c <= 'F')
                {
                    value = c - 'A' + 10;

                }

            if(value < 0 || value >= source_base)
                {
                    valid = false;
                    break;
                }

            }

            // chek the first number
            bool valid2 = true;
            for(int i=0; i < num2.Length; i++)
            {
                char c = char.ToUpper(num2[i]);

                int value = -1;
                if(c >= '0' && c <= '9')
                {
                    value = c - '0';
                }

                else if (c >= 'A' && c <= 'F')
                {
                    value = c - 'A' + 10;

                }

            if(value < 0 || value >= source_base )
                {
                    valid2 = false;
                    break;
                }

            }



                if (!valid || !valid2)
                {
                    Console.WriteLine("invalid number");
                }

                else
                {
                    // convert to decimal

                    int num1_decimal =0;
                    int num2_decimal =-1;



                    // do the operations
                    int result = 0;
                    if(operator_char == '+')
                    {
                        result = num1_decimal + num2_decimal;
                    }

                    else if (operator_char == '-')
                    {
                        result = num1_decimal - num2_decimal;
                    }

                     else if (operator_char == '*')
                    {
                        result = num1_decimal * num2_decimal;
                    }

                    else if (operator_char == '/')
                    {
                       if(num2_decimal != 0)
                        {
                             result = num1_decimal / num2_decimal;
                        }

                        else
                        {
                            Console.WriteLine("seconde number can't be zero");
                        }
                    }

                    else
                    {
                        Console.WriteLine("invaled operator");
                    }
                   
                    




                
                    
                }
            }

            Console.WriteLine("");
            Console.WriteLine("continue ? press Y , or press N to stop");
            choice = char.ToUpper(char.Parse(Console.ReadLine()));

        } while( choice == 'Y');
            

    }
}