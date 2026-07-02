namespace CSharp_DataStructureAndAlgorithms.Lib;

public class AlternateZeroes
{
//You are given an integer array A of length N comprising of 0's & 1's, and an integer B.

// You have to tell all the indices of array A that can act as a center of 2 * B + 1 length 0-1 alternating subarray.

// A 0-1 alternating array is an array containing only 0's & 1's, and having no adjacent 0's or 1's. For e.g. arrays [0, 1, 0, 1], [1, 0] and [1] are 0-1 alternating, while [1, 1] and [0, 1, 0, 0, 1] are not.
    public static List<int> AletrnatingSubarray(int[] A, int B)
    {
          List<int> output = new List<int>();
        int len = 2*B + 1;
        for(int i = 0; i< A.Count() - len +1; ++i)
        {
                int prev = -1;
                int flag =1;
            for(int j =i; j<i+len; j++)
            {
                if(A[j] == prev)
                {
                    flag = 0;
                    break;
                }
                prev = A[j];
            }
            if(flag == 1)
            {
                output.Add(i+B);  
            }
        }
        return output;
    }
}