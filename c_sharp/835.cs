public class Solution
{
    public int LargestOverlap(int[][] img1, int[][] img2)
    {
        int n = img1.Length;
        List<int[]> ones1 = new(), ones2 = new();

        for (int r = 0; r < n; r++)
        {
            for (int c = 0; c < n; c++)
            {
                if (img1[r][c] == 1) ones1.Add([r, c]);
                if (img2[r][c] == 1) ones2.Add([r, c]);
            }
        }

        int[,] cnts = new int[n * 2, n * 2];
        int ans = 0;
        foreach (var one1 in ones1)
        {
            foreach (var one2 in ones2)
            {
                int dr = one1[0] - one2[0] + n;
                int dc = one1[1] - one2[1] + n;
                ans = Math.Max(ans, ++cnts[dr, dc]);
            }
        }
        return ans;
    }
}