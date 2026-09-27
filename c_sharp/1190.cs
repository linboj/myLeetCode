using System.Text;

public class Solution
{
    public string ReverseParentheses(string s)
    {
        int n = s.Length;
        Stack<int> opens = new();
        int[] pairs = new int[n];

        for (int i = 0; i < n; i++)
        {
            if (s[i] == '(')
            {
                opens.Push(i);
            }
            else if (s[i] == ')')
            {
                int j = opens.Pop();
                pairs[i] = j;
                pairs[j] = i;
            }
        }

        StringBuilder ans = new();
        for (int curIdx = 0, dir = 1; curIdx < n; curIdx += dir)
        {
            if (s[curIdx] == '(' || s[curIdx] == ')')
            {
                curIdx = pairs[curIdx];
                dir *= -1;
            }
            else
            {
                ans.Append(s[curIdx]);
            }
        }

        return ans.ToString();
    }
}