public class Solution
{
    private char[] sArr;
    private int[] pre, suf, maxLen;
    private char[] lChar, rChar;

    public int[] LongestRepeating(string s, string queryCharacters, int[] queryIndices)
    {
        int n = s.Length;
        sArr = s.ToCharArray();
        pre = new int[4 * n];
        suf = new int[4 * n];
        maxLen = new int[4 * n];
        lChar = new char[4 * n];
        rChar = new char[4 * n];

        Build(1, 0, n - 1);
        int k = queryCharacters.Length;
        int[] ans = new int[k];
        for (int i = 0; i < k; i++)
        {
            Update(1, 0, n - 1, queryIndices[i], queryCharacters[i]);
            ans[i] = maxLen[1];
        }

        return ans;
    }

    private void PushUp(int u, int l, int r)
    {
        int mid = (l + r) / 2;
        int lLen = mid - l + 1, rLen = r - mid;
        int left = u * 2, right = u * 2 + 1;

        lChar[u] = lChar[left];
        rChar[u] = rChar[right];
        pre[u] = pre[left];
        if (pre[left] == lLen && rChar[left] == lChar[right])
        {
            pre[u] = pre[left] + pre[right];
        }

        suf[u] = suf[right];
        if (suf[right] == rLen && rChar[left] == lChar[right])
        {
            suf[u] = suf[left] + suf[right];
        }

        maxLen[u] = Math.Max(maxLen[left], maxLen[right]);
        if (lChar[right] == rChar[left])
        {
            maxLen[u] = Math.Max(maxLen[u], suf[left] + pre[right]);
        }
    }

    private void Build(int u, int l, int r)
    {
        if (l == r)
        {
            pre[u] = 1;
            suf[u] = 1;
            maxLen[u] = 1;
            lChar[u] = sArr[l];
            rChar[u] = sArr[r];
            return;
        }

        int mid = (l + r) / 2;
        Build(u * 2, l, mid);
        Build(u * 2 + 1, mid + 1, r);
        PushUp(u, l, r);
    }

    private void Update(int u, int l, int r, int pos, char ch)
    {
        if (l == r)
        {
            lChar[u] = ch;
            rChar[u] = ch;
            return;
        }

        int mid = (l + r) / 2;
        if (pos <= mid)
        {
            Update(u * 2, l, mid, pos, ch);
        }
        else
        {
            Update(u * 2 + 1, mid + 1, r, pos, ch);
        }
        PushUp(u, l, r);
    }
}