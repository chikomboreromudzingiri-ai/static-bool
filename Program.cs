using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//Mudzingiri CC
//2029123607
namespace Question_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Student Grade Calculator");
            Console.WriteLine("========================\n");


            int iScore1 = GetScore("Enter score 1: ");
            int iScore2 = GetScore("Enter score 2: ");
            int iScore3 = GetScore("Enter score 3: ");
            double dAverage = CalculateAverage(iScore1, iScore2, iScore3);
            char cGrade = GetSymbol(dAverage);
            DisplayResult(dAverage, cGrade);


            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
       
        private static char GetSymbol(double dAverage)
        {

            
            char cSymbol = ' ';
            if (dAverage>=75)
            {
                cSymbol='A';
            }
            else if (dAverage>=65)
            {
                cSymbol= 'B';
            }
            else if (dAverage >= 50)
            {
                cSymbol= 'C';
            }
            else if (dAverage >= 40)
            {
                cSymbol= 'D';
            }
            else if (dAverage<=40)
            {
                cSymbol= 'F';
            }

            return cSymbol;
            
           
            
        }

        private static void DisplayResult(double _dAverage, char _cGrade)
        {
            Console.WriteLine();
            Console.WriteLine("Result");
            Console.WriteLine("========");

            Console.WriteLine("Average Score:"+_dAverage.ToString("F2"));
            Console.WriteLine("Grade: "+_cGrade.ToString());
            
        }

        
        private static double CalculateAverage(int iScore1, int iScore2, int iScore3)
        {
           
            

            
            double dAverage = (iScore1 + iScore2 + iScore3) / 3;
            return dAverage;
            
        }
        string prompt = " ";
        int iScores = -1;
        private static int GetScore(string prompt)
        {
            //try
            //{
            //    Console.Write(prompt);
            //    return int.Parse(Console.ReadLine());
            //}
            //catch (Exception)
            //{
            //    Console.WriteLine();
            //    Console.WriteLine("Invalid input.Score must be between 0 and 100.");
            //}


            while (true)
            {
                Console.Write(prompt);
                int iScore;

                bool valid = int.TryParse(Console.ReadLine(),out iScore);
                if (valid && iScore >= 0 && iScore <= 100)
                {
                    return iScore;
                }
                Console.WriteLine();
                Console.WriteLine("Invalid Input.Your values should be between 0 and 100");
            }

            
        }
    }
}
