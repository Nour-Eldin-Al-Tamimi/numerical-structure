using System;
using System.Xml.Serialization;

class Program
{
    static void Main()
    {
        Console.WriteLine("========================================");
        Console.WriteLine("     Welcome to Numerical Structure     ");
        Console.WriteLine("========================================");
        Console.WriteLine("");

       char program_loop = 'N';

        do
        {
        
        // program menu
        int menu_choice = -1;
        do
        {
            Console.WriteLine("1. Number System Converter");
            Console.WriteLine("2. Numerical Calculator");
            Console.WriteLine("3. Sequences");
            Console.WriteLine("0. Exit");
            Console.WriteLine("");
            Console.WriteLine("enter your choice & hit enter");
            menu_choice = int.Parse(Console.ReadLine());
            Console.WriteLine("");

            // class converter
            if(menu_choice == 1)
                {
                    Converter.Run();
                }
            
            // class calculator
            else if(menu_choice == 2)
                {
                    calculator.Run();
                }

            // calss sequances
            else if(menu_choice == 3)
                {
                    
                }

            // ending
            else if (menu_choice == 0)
                {
                    Console.WriteLine("Exit menu");
                }

                // invalid input
                else
                {
                    Console.WriteLine("Invaled number, plead try again");
                }
                
        }   while(menu_choice !=0);




        Console.WriteLine("continue? 'Y' , or 'N' to stop");
        program_loop = char.ToUpper(char.Parse(Console.ReadLine()));
        }while(program_loop == 'Y');

        // ending screen
            Console.WriteLine("");
            Console.WriteLine("Thank you for using Numerical Structure");
            Console.WriteLine("Goodbye!");
            Console.WriteLine("");
            Console.WriteLine("Developed by Nour-Eldin");
    }
}