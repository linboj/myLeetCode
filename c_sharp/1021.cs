using System.Text;

public class Solution
{
    public string RemoveOuterParentheses(string s)
    {
        StringBuilder sb = new();
        int opens = 0;

        foreach (var c in s)
        {
            if (c == '(')
            {
                if (opens != 0)
                    sb.Append(c);
                opens++;
            }
            else
            {
                opens--;
                if (opens != 0)
                    sb.Append(c);
            }
        }

        return sb.ToString();
    }
}