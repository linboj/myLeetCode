public class Solution
{
    public int MaximumLength(int[] nums)
    {
        Dictionary<long, int> cnts = new();

        foreach (var num in nums)
        {
            cnts.TryGetValue(num, out int c);
            cnts[num] = c + 1;
        }

        cnts.TryGetValue(1, out int oneCnt);
        int ans = oneCnt % 2 == 1 ? oneCnt : oneCnt - 1;

        cnts.Remove(1);

        foreach (var key in cnts.Keys)
        {
            int result = 0;
            long num = key;

            while (cnts.TryGetValue(num, out int c) && c > 1)
            {
                result += 2;
                num *= num;
            }

            ans = Math.Max(ans, result + (cnts.ContainsKey(num) ? 1 : -1));
        }

        return ans;
    }
}