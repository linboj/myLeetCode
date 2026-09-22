public class Solution
{
    public int[] ResultArray(int[] nums, int k, int[][] queries)
    {
        int n = nums.Length;
        SegTree seg = new(nums, k);
        int[] ans = new int[queries.Length];

        for (int i = 0; i < queries.Length; i++)
        {
            int[] q = queries[i];
            int idx = q[0], val = q[1], start = q[2], x = q[3];

            seg.Update(1, 0, n - 1, idx, val);
            int[] pre = seg.Query(1, 0, n - 1, start, n - 1);
            ans[i] = pre[x];
        }

        return ans;
    }
}

public class SegTree
{
    private const int MAXK = 6;
    private int k;
    private int n;
    private int[][] tree;

    public SegTree(int[] nums, int k)
    {
        this.k = k;
        this.n = nums.Length;
        int size = 2 << Convert.ToString(n, 2).Length;
        this.tree = new int[size][];
        for (int i = 0; i < size; i++)
        {
            this.tree[i] = new int[MAXK];
        }

        Build(nums, 1, 0, n - 1);
    }

    private void MakeLeaf(int o, int val)
    {
        Array.Fill(tree[o], 0);
        int r = val % k;
        tree[o][r] = 1;
        tree[o][k] = r;
    }

    private void MergePre(int[] left, int[] right, int[] result)
    {
        int mulL = left[k];
        int mulR = right[k];

        result[k] = (mulL * mulR) % k;

        for (int i = 0; i < k; i++)
        {
            result[i] = left[i];
        }

        for (int i = 0; i < k; i++)
        {
            result[mulL * i % k] += right[i];
        }
    }

    private void Maintain(int o)
    {
        MergePre(tree[o * 2], tree[o * 2 + 1], tree[o]);
    }

    private void Build(int[] nums, int o, int l, int r)
    {
        if (l == r)
        {
            MakeLeaf(o, nums[l]);
            return;
        }

        int m = (l + r) / 2;
        Build(nums, o * 2, l, m);
        Build(nums, o * 2 + 1, m + 1, r);
        Maintain(o);
    }

    public void Update(int o, int l, int r, int idx, int val)
    {
        if (l == r)
        {
            MakeLeaf(o, val);
            return;
        }

        int m = (l + r) / 2;
        if (idx <= m)
            Update(o * 2, l, m, idx, val);
        else
            Update(o * 2 + 1, m + 1, r, idx, val);

        Maintain(o);
    }

    public int[] Query(int o, int l, int r, int L, int R)
    {
        if (L <= l && r <= R)
            return tree[o];

        int m = (l + r) / 2;
        if (R <= m)
            return Query(o * 2, l, m, L, R);

        if (L > m)
            return Query(o * 2 + 1, m + 1, r, L, R);

        int[] left = Query(o * 2, l, m, L, R);
        int[] right = Query(o * 2 + 1, m + 1, r, L, R);
        int[] result = new int[MAXK];
        MergePre(left, right, result);

        return result;
    }
}