public class Solution
{
    public int MaxIceCream(int[] costs, int coins)
    {
        int max = 0;
        foreach (var cost in costs)
        {
            max = Math.Max(max, cost);
        }

        int[] cnts = new int[max + 1];
        foreach (var cost in costs)
        {
            cnts[cost]++;
        }

        int ans = 0;
        for (int i = 1; i <= max; i++)
        {
            if (coins >= i * cnts[i])
            {
                coins -= i * cnts[i];
                ans += cnts[i];
            }
            else
            {
                int available = coins / i;
                ans += available;
                break;
            }
        }

        return ans;
    }
}