public class Solution
{
    public int MinInsertions(string s)
    {
        int n = s.Length;
        int ans = 0;
        int opens = 0;

        for (int i = 0; i < n; i++)
        {
            char c = s[i];

            if (c == '(')
            {
                opens++;
            }
            else
            {
                if (opens > 0)
                    opens--;
                else
                    ans++;

                if (i < n - 1 && s[i + 1] == ')')
                    i++;
                else
                    ans++;
            }
        }

        ans += opens * 2;
        return ans;
    }
}