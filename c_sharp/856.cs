public class Solution
{
    public int ScoreOfParentheses(string s)
    {
        int cur = 0;
        Stack<int> st = new();

        foreach (var c in s)
        {
            if (c == ')')
            {
                if (cur == 0)
                    cur = 1;
                else
                    cur *= 2;

                cur += st.Pop();
            }
            else
            {
                st.Push(cur);
                cur = 0;
            }
        }

        return cur;
    }
}

public class Solution2
{
    public int ScoreOfParentheses(string s)
    {
        int ans = 0, idx = 0;
        char prev = '(';

        for (int i = 0; i < s.Length; i++)
        {
            var c = s[i];
            if (c == '(')
                idx++;
            else
            {
                idx--;
                if (prev == '(')
                    ans += 1 << idx;
            }

            prev = c;
        }

        return ans;
    }
}