public class Solution
{
    public int MinAddToMakeValid(string s)
    {
        int ans = 0;
        int opens = 0;

        foreach (var c in s)
        {
            if (c == '(')
            {
                opens++;
            }
            else
            {
                if (opens == 0)
                    ans++;
                else
                    opens--;
            }
        }

        return ans + opens;
    }
}