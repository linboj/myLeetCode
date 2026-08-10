public class Solution
{
    public bool WinnerSquareGame(int n)
    {
        bool[] dp = new bool[n + 1];

        for (int i = 0; i <= n; i++)
        {
            if (!dp[i])
            {

                for (int j = 1; i + j * j <= n; j++)
                {
                    dp[i + j * j] = true;
                }

                if (dp[n]) return true;
            }
        }

        return false;
    }
}