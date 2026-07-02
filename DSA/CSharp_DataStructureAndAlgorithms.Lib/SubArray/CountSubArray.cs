namespace CSharp_DataStructureAndAlgorithms.Lib;

public class CountSubArray
{
    public int solve(List<int> A, int B) {
        int count = 0;
        var f = prifixSUm(A);
        List<int> res = new List<int>();
        
        for(int s =0; s<A.Count;++s)
        {
            for(int e =s; e<A.Count;++e)
            {
				int subArraySum =0;
                
				if(s==0) subArraySum = f[e];
				else subArraySum = f[e]-f[s-1];

                if( subArraySum < B)
                      count++;
            }
        }
        return count;
    }
    public List<int> prifixSUm (List<int> x)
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