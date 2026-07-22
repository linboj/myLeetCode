public class Solution
{
    public IList<int> MaxActiveSectionsAfterTrade(string s, int[][] queries)
    {
        int n = s.Length;
        int cnt1 = 0;

        foreach (var c in s)
        {
            cnt1 += c - '0';
        }

        List<int> zeroBlocks = new();
        List<int> blockL = new();
        List<int> blockR = new();

        int i = 0;
        while (i < n)
        {
            int st = i;
            while (i < n && s[i] == s[st])
            {
                i++;
            }

            if (s[st] == '0')
            {
                zeroBlocks.Add(i - st);
                blockL.Add(st);
                blockR.Add(i - 1);
            }
        }

        int m = zeroBlocks.Count;
        if (m < 2)
        {
            return [.. Enumerable.Repeat(cnt1, queries.Length)];
        }

        int[] tmpSum = new int[m - 1];
        for (int k = 0; k < m - 1; k++)
        {
            tmpSum[k] = zeroBlocks[k] + zeroBlocks[k + 1];
        }
        SegmentTree seg = new(tmpSum);
        List<int> ans = new(queries.Length);

        foreach (var query in queries)
        {
            int l = query[0], r = query[1];
            int idx = LowerBound(blockR, l);
            int jdx = UpperBound(blockL, r) - 1;

            if (idx > m - 1 || jdx < 0 || idx >= jdx)
            {
                ans.Add(cnt1);
                continue;
            }

            int firstLen = blockR[idx] - Math.Max(blockL[idx], l) + 1;
            int lastLen = Math.Min(blockR[jdx], r) - blockL[jdx] + 1;

            int maxGain;
            if (idx + 1 == jdx)
            {
                maxGain = firstLen + lastLen;
            }
            else
            {
                int val1 = firstLen + zeroBlocks[idx + 1];
                int val2 = zeroBlocks[jdx - 1] + lastLen;
                int val3 = seg.Query(idx + 1, jdx - 2);
                maxGain = Math.Max(val1, Math.Max(val2, val3));
            }

            ans.Add(cnt1 + maxGain);
        }
        return ans;
    }

    private int LowerBound(List<int> list, int target)
    {
        int l = 0, r = list.Count;
        while (l < r)
        {
            int mid = l + (r - l) / 2;
            if (list[mid] < target)
                l = mid + 1;
            else
                r = mid;
        }

        return l;
    }

    private int UpperBound(List<int> list, int target)
    {
        int l = 0, r = list.Count;
        while (l < r)
        {
            int mid = l + (r - l) / 2;
            if (list[mid] <= target)
                l = mid + 1;
            else
                r = mid;
        }

        return l;
    }
}

public class SegmentTree
{
    private int n;
    private int[] arr;
    private int[] seg;

    private void Build(int p, int l, int r)
    {
        if (l == r)
        {
            seg[p] = arr[l];
            return;
        }

        int mid = (l + r) / 2;
        Build(p * 2, l, mid);
        Build(p * 2 + 1, mid + 1, r);
        seg[p] = Math.Max(seg[p * 2], seg[p * 2 + 1]);
    }

    private int QueryInternal(int p, int l, int r, int L, int R)
    {
        if (L <= l && r <= R)
            return seg[p];

        int mid = (l + r) / 2;
        int ans = 0;
        if (L <= mid)
        {
            ans = Math.Max(ans, QueryInternal(p * 2, l, mid, L, R));
        }

        if (R > mid)
        {
            ans = Math.Max(ans, QueryInternal(p * 2 + 1, mid + 1, r, L, R));
        }

        return ans;
    }

    public SegmentTree(int[] arr)
    {
        this.arr = arr;
        n = arr.Length;
        seg = new int[4 * n];
        Build(1, 0, n - 1);
    }

    public int Query(int L, int R)
    {
        if (L > R) return 0;

        return QueryInternal(1, 0, n - 1, L, R);
    }
}