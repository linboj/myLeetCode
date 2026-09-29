public class Solution
{
    public int MaxDepth(string s)
    {
        int open = 0;
        int ans = 0;

        foreach (var c in s)
        {
            if (c == '(')
            {
                open++;
                ans = Math.Max(ans, open);
            }
            else if (c == ')')
            {
                open--;
            }
        }
        return ans;
    }
}