public class Solution
{
    public IList<int> SequentialDigits(int low, int high)
    {
        List<int> ans = new();
        int logL = (int)Math.Log10(low), logH = (int)Math.Log10(high);

        for (int n = logL; n <= logH; n++)
        {
            int upBase = (int)Math.Pow(10, n + 1);
            int lowBase = upBase / 10;
            int cur = 0;
            for (int i = 1; i < 10; i++)
            {
                cur = (cur * 10 + i) % upBase;
                if (cur < low || cur < lowBase) continue;

                if (cur > high) break;

                ans.Add(cur);
            }
        }

        return ans;
    }
}