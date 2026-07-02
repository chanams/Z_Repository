namespace CSharp_DataStructureAndAlgorithms.Lib;

// You are given an integer array C of size A. Now you need to find a subarray (contiguous elements) so that the sum of contiguous elements is maximum.
// But the sum must not exceed B.
//Solution By: Namitha
public class MaxSubArray
{
    public int FindMaxSubArray(int A, int B, List<int> C)
    {
        int maxSum = 0;// int.MinValue;
        var f = prifixSum(C);
        List<int> res = new List<int>();
        
        for(int s =0; s<A;++s)
        {
            for(int e =s; e<A;++e)
            {
				int subArraySum =0;
                
				if(s==0) subArraySum = f[e];
				else subArraySum = f[e]-f[s-1];

                if( subArraySum > maxSum && subArraySum <= B)
                      maxSum = subArraySum;
            }
        }
        return maxSum;
    }
    public List<int> prifixSum (List<int> x)
	{
		List<int> d = new List<int>();
		d.Add(x[0]);
		for(int i = 1; i<x.Count;++i)
		{
			d.Add(d[i-1]+x[i]);
		}
		return d;		
	}
}
