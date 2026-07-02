
using System.Data;
namespace CSharp_DataStructureAndAlgorithms.Lib;

public class WordNumCalculator
{
    public static string WordNum(string str)
    {
        Dictionary<string, int> dict = new Dictionary<string, int>()
        {
            {"zero", 0},
            {"one", 1},
            {"two", 2},
            {"three", 3},
            {"four", 4},
            {"five", 5},
            {"six", 6},
            {"seven", 7},
            {"eight", 8},
            {"nine", 9}
        };

        foreach (var item in dict)
        {
            str = str.Replace(item.Key, item.Value.ToString());
        }

        str = str.Replace("plus", "+")
                 .Replace("minus", "-");
        
        //compute the result of the expression using for loop
        int result = 0;
        int currentNumber = 0;
        char lastOperator = '+';
        foreach(var c in str)
        {
            if(char.IsDigit(c))
            {
                currentNumber =  currentNumber * 10 + (c - '0');
            }
            if(!char.IsDigit(c) || c == str.Length - 1)
            {
                if(lastOperator == '+')
                {
                    result += currentNumber;
                }
                else if(lastOperator == '-')
                {
                    result -= currentNumber;
                }
                lastOperator = c;
                currentNumber = 0;
            }
        }
        if(lastOperator == '+')
        {
            result += currentNumber;
        }
        else if(lastOperator == '-')
        {
            result -= currentNumber;
        }

        Console.WriteLine(result);
        string test = result.ToString();
        foreach (var item in dict)
        {
            test = test.Replace(item.Value.ToString(), item.Key);
            if(test.Contains("-"))
            {
                test = test.Replace("-", "minus");
            }
            Console.WriteLine(test);
        }

        // DataTable dt = new DataTable();
        // var result = Convert.ToInt32(dt.Compute(str, ""));
        // if(result == 0)
        // {
        //     return "zero";
        // }
        // if(result < 0)
        // {
        //     return "negative" + result;
        // }
        // else
        // {
        //     string resultStr = result.ToString();
        //     string finalResult = "";
        //     foreach (char c in resultStr)
        //     {
        //         int digit = int.Parse(c.ToString());
        //         finalResult += dict.FirstOrDefault(x => x.Value == digit).Key;
        //         Console.WriteLine(finalResult);
        //     }
        //     str = finalResult;
        // }
       return str;
    }

    // public static void Main()
    // {
    //     Console.WriteLine(WordNum("foursixminussixsixplusonezero")); 
    // }
}