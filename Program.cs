using System.Data.SqlTypes;
using System.Runtime.Intrinsics.Arm;
using System.Text;

namespace SumDigitsInString
{
    internal class Program
    {
        static void Main(string[] args)
        {
           Console.WriteLine("Numbers in String Identification\n-------------");
            // Limitation: (Once a digit is entered it wont be identified again)
            Console.Write("Enter string: ");


           string toparse = Console.ReadLine();

           StringBuilder numberfind = new StringBuilder(toparse);

           string convertedstring = numberfind.ToString();

    

            SumDigistsinString(convertedstring);
        }

        static void SumDigistsinString(string convertedstring)
        {
            int sum = 0;
            char[] numbers = { '1', '2', '3', '4', '5', '6', '7', '8', '9' };

            foreach (char num in numbers)
            {
                if (convertedstring.Contains(num))
                {
                    string numberalone = Convert.ToString(num);
                    int conversions = Convert.ToInt32(numberalone);
                    sum += conversions;
                }
            }
            Console.WriteLine(sum);
        }



    }
}

