public class Solution
{
    public int UniqueXorTriplets(int[] nums)
    {
        int max = 0;

        foreach (var num in nums)
        {
            max = Math.Max(num, max);
        }

        int u = 1;
        while (u <= max)
            u <<= 1;

        bool[] one = new bool[u];
        bool[] two = new bool[u];
        bool[] three = new bool[u];

        foreach (var num in nums)
        {
            one[num] = true;
            for (int i = 0; i < u; i++)
            {
                if (one[i])
                    two[num ^ i] = true;
            }
        }

        foreach (var num in nums)
        {
            for (int i = 0; i < u; i++)
            {
                if (two[i])
                    three[num ^ i] = true;
            }
        }

        int ans = 0;
        foreach (var i in three)
        {
            ans += i ? 1 : 0;
        }

        return ans;
    }
}