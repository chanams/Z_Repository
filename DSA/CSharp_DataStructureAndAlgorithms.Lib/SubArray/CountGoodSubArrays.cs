// Given an array of integers A, a subarray of an array is said to be good if it fulfills any one of the criteria:
// 1. Length of the subarray is be even, and the sum of all the elements of the subarray must be less than B.
// 2. Length of the subarray is be odd, and the sum of all the elements of the subarray must be greater than B.
// Your task is to find the count of good subarrays in A.
namespace CSharp_DataStructureAndAlgorithms.Lib;

public class CountGoodSubArrays
{
    public int solve(List<int> A, int B) {
        int count = 0;
        var pf = GetPrefixSum(A);
        List<int> res = new List<int>();
        
        for(int s =0; s<A.Count;++s)
        {
            for(int e =s; e<A.Count;++e)
            {
				int sum =0;
                int len = e-s+1;
				if(s==0) sum = pf[e];
				else sum = pf[e]-pf[s-1];

                if( sum < B && len % 2 == 0)
                      count++;
                if( sum > B && len % 2 == 1)
                {
                    count++;
                }
            }
        }
        return count;
    }

    public List<int> GetPrefixSum(List<int> A)
    {
        List<int> pf = new List<int>();
        pf.Add(A[0]);

        for(int i=1; i< A.Count; ++i)
        {
            pf.Add(pf[i-1] + A[i]);
        }
        return pf;
    }
}