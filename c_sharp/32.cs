public class Solution
{
    public int LongestValidParentheses(string s)
    {
        int n = s.Length;
        int[] earliest = new int[2 * n + 1];
        Array.Fill(earliest, -1, 0, n);

        int h = 0, ans = 0;
        earliest[n] = 0;

        for (int p = 1; p <= n; p++)
        {
            if (s[p - 1] == '(')
            {
                h++;
                earliest[n + h] = p;
            }
            else
            {
                earliest[h + n] = -1;
                h--;

                int idx = h + n;
                if (earliest[idx] == -1)
                    earliest[idx] = p;
                else
                    ans = Math.Max(ans, p - earliest[idx]);
            }
        }

        return ans;
    }
}

public class Solution2
{
    public int LongestValidParentheses(string s)
    {
        int n = s.Length;
        Stack<int> st = new();
        st.Push(-1);

        int ans = 0;

        for (int i = 0; i < n; i++)
        {
            if (s[i] == '(')
                st.Push(i);
            else
            {
                st.Pop();

                if (st.Count == 0)
                {
                    st.Push(i);
                }
                else
                {
                    int len = i - st.Peek();
                    ans = Math.Max(ans, len);
                }
            }
        }

        return ans;
    }
}