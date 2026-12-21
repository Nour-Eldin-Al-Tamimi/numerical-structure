using System;
using System.Xml.Serialization;

class Program
{

    // method to convert from decimal to target base 
    static string decimalToTarget(int decimal_number, int target_base)
    {
        string result = "";
        int reminder =0;

        if(decimal_number == 0)
        {
            result ="0";
        }
        else
        {
            while(decimal_number > 0)
            {
                reminder = decimal_number % target_base;

                // to convert to hexadecimal 
                if(reminder < 10)
                {
                result = Convert.ToString(reminder) + result;
                }
                else
                {
                    result = Convert.ToChar(reminder - 10 + 'A') + result;
                }
                decimal_number = decimal_number / target_base;
            }

        }
            return result;
    }
    static void Main()
    {
        
        // starting screen
        Console.WriteLine("========================================");
        Console.WriteLine("   Welcome to Number System Converter   ");
        Console.WriteLine("========================================");
        Console.WriteLine("");

        // program loop
        char choice = 'N';
        do
        {
                //take input form user
            Console.WriteLine("Enter the number:");
            string num = Console.ReadLine();
            Console.WriteLine("");

            Console.WriteLine("Enter the source base ( 2,8,10,16 ):");
            int sourse_base = int.Parse(Console.ReadLine());
            Console.WriteLine("");

        


            // check the base
            if (sourse_base != 2 && sourse_base != 8 && sourse_base != 10 && sourse_base != 16 )
            {
                Console.WriteLine("invalid  source base, please try again.");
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
                    

                    // convert to binary
                string binary_result = decimalToTarget(decimal_number , 2);

                    // convert to octal
                    string octal_result = decimalToTarget(decimal_number , 8);

                    // convert to decimal
                    string decimal_result = decimalToTarget(decimal_number , 10);

                    // convert to hexadecimal
                    string hexadecimal_result = decimalToTarget(decimal_number , 16);

                
                    // printing the output
                    Console.WriteLine("");
                    Console.WriteLine("===============");
                    Console.WriteLine("    RESULTS    ");
                    Console.WriteLine("===============");
                    Console.WriteLine("");


                    // if user want the converters from binary to other bases
                    if( sourse_base == 2)
                    {
                        Console.WriteLine("Octal          : "  +octal_result);
                        Console.WriteLine("Decimal        : "  +decimal_result);
                        Console.WriteLine("Hexadecimal    : "  +hexadecimal_result);
                    }

                    // if user choose octal
                    else if(sourse_base == 8)
                    {
                        Console.WriteLine("Binary         : "  +binary_result);
                        Console.WriteLine("Decimal        : "  +decimal_result);
                        Console.WriteLine("Hexadecimal    : "  +hexadecimal_result);
                    }

                    // if user choose decimal 
                    else if( sourse_base == 10)
                    {
                        Console.WriteLine("Binary         : "  +binary_result);
                        Console.WriteLine("Octal          : "  +octal_result);
                        Console.WriteLine("Hexadecimal    : "  +hexadecimal_result);
                    }

                    // if user choose hexadecimal
                    else
                    {
                        Console.WriteLine("Binary         : "  +binary_result);
                        Console.WriteLine("Octal          : "  +octal_result);
                        Console.WriteLine("Decimal        : "  +decimal_result);
                    }

                    // ending screen
                    Console.WriteLine("===============");
                    Console.WriteLine("");


                }
            }

            Console.WriteLine("continue ? press Y , or press N to stop");
             choice = char.ToUpper(char.Parse(Console.ReadLine()));

        } while( choice == 'Y');

        
    }
}