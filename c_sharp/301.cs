public class Solution
{
    public IList<string> RemoveInvalidParentheses(string s)
    {
        List<string> ans = new();
        Remove(s, 0, 0, '(', ')', ans);
        return ans;
    }

    private void Remove(string s, int scanStart, int deleteStart, char open, char close, List<string> ans)
    {
        int b = 0;

        for (int i = scanStart; i < s.Length; i++)
        {
            char c = s[i];

            if (c == open)
                b++;
            else if (c == close)
                b--;

            if (b >= 0) continue;

            for (int j = deleteStart; j <= i; j++)
            {
                if (s[j] == close && (j == deleteStart || s[j - 1] != close))
                    Remove(s[..j] + s[(j + 1)..], i, j, open, close, ans);
            }

            return;
        }

        var rArr = s.ToCharArray();
        Array.Reverse(rArr);
        var reversed = new string(rArr);

        if (open == '(')
            Remove(reversed, 0, 0, ')', '(', ans);
        else
            ans.Add(reversed);
    }
}