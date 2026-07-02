using Microsoft.VisualBasic;
using System.Text;
namespace CSharp_DataStructureAndAlgorithms.Lib;
public class TestFile
{

    private static Dictionary<int, string> InvertDictionary(Dictionary<string, int> source)
    {
        var reverse = new Dictionary<int, string>();
        foreach (var kvp in source)
        {
            reverse[kvp.Value] = kvp.Key;
        }
        return reverse;
    }

    private static Dictionary<string, int> WordNumDict = new Dictionary<string, int>()
        {
            {"zero",0},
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

    private static readonly Dictionary<int, string> IntToWordCache = InvertDictionary(WordNumDict);
    public static string WordToNumTest(string str)
    {
        if (string.IsNullOrEmpty(str)) return string.Empty;
        

        foreach(var item in WordNumDict)
        {
            str = str.Replace(item.Key, item.Value.ToString());
        }

        str = str.Replace("plus", "+")
                 .Replace("minus", "-");

        int total = 0;
        int current = 0;
        char lastOperator = '+';

        for(int i = 0; i < str.Length; i++)
        {
            char c = str[i];
            if(char.IsDigit(c))
            {
                current = (current*10) + (c - '0');
            }
            if(!char.IsDigit(c) || i == str.Length - 1)
            {
                if(lastOperator == '+')
                {
                   total += current;

                }
                else if(lastOperator == '-')
                {
                    total -= current;
                }
            lastOperator = c;
            current = 0;
            }
        }

      StringBuilder sb = new StringBuilder();
      
      foreach(char item in total.ToString())
      {
        if(item == '-')
        {
            sb.Append("negative");
            continue;
        }
        if(IntToWordCache.TryGetValue(int.Parse(item.ToString()), out string word))
        {
                sb.Append(word);
        }
      }
      return sb.ToString();
    }
    public static void Main()
    {
        Console.WriteLine(WordToNumTest("foursixminussixsixplusonezero")); 
    }
}