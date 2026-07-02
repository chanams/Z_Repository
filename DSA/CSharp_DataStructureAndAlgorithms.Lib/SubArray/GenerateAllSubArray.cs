namespace CSharp_DataStructureAndAlgorithms.Lib;

public class GenerateAllSubArray
{
    public static void Generate(int[] arr)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            for (int j = i; j < arr.Length; j++)
            {
                for (int k = i; k <= j; k++)
                {
                    Console.Write(arr[k] + " ");
                }
                Console.WriteLine();
            }
        }
    }
}