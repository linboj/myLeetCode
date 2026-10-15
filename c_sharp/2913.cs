public class Solution
{
    public int SumCounts(IList<int> nums)
    {
        int n = nums.Count;
        long ans = 0, cur = 0;
        BIT bit = new BIT(n + 10);
        Dictionary<int, int> seen = new Dictionary<int, int>();
        long MOD = 1_000_000_007;

        for (int i = 0; i < n; i++)
        {
            int num = nums[i];
            int j = (seen.ContainsKey(num) ? seen[num] : -1) + 1;
            long q = bit.Query(j, i);
            cur = (cur + q * 2 + i - j + 1) % MOD;
            ans = (ans + cur) % MOD;
            bit.Add(j, i, 1);
            seen[num] = i;
        }

        return (int)ans;
    }
}

public class BIT
{
    public int size;
    public long[] tree1;
    public long[] tree2;

    public BIT(int n)
    {
        this.size = n;
        this.tree1 = new long[n + 2];
        this.tree2 = new long[n + 2];
    }

    private int LowBit(int idx)
    {
        return idx & -idx;
    }

    public void Add(int l, int r, int d)
    {
        _Add(l, d);
        _Add(r + 1, -d);
    }

    public long Query(int l, int r)
    {
        return _Query(r) - _Query(l - 1);
    }

    private void _Add(int idx, int d)
    {
        idx += 1;
        long rawIdx = idx;
        while (idx <= size)
        {
            tree1[idx] += d;
            tree2[idx] += rawIdx * d;
            idx += LowBit(idx);
        }
    }

    private long _Query(int idx)
    {
        idx += 1;
        long rawIdx = idx + 1;
        idx = Math.Min(idx, size);

        long ans = 0;
        while (idx > 0)
        {
            ans += rawIdx * tree1[idx] - tree2[idx];
            idx -= LowBit(idx);
        }
        return ans;
    }
}