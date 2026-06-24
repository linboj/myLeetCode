public class Solution
{
    private const int MOD = 1_000_000_007;
    public int ZigZagArrays(int n, int l, int r)
    {
        var m = r - l + 1;
        if (n == 1) return m;

        var size = m * 2;
        var mat = new Matrix(size, size);

        for (int i = 0; i < m; i++)
        {
            for (int j = 0; j < i; j++)
            {
                mat.Set(i, j + m, 1);
            }

            for (int j = i + 1; j < m; j++)
            {
                mat.Set(i + m, j, 1);
            }
        }

        var dp = new Matrix(1, size);
        Array.Fill(dp.data, 1L);

        dp = mat.PowMul(n - 1, dp);

        return (int)dp.data.Aggregate(0L, (acc, val) => (acc + val) % MOD);
    }

    public class Matrix
    {
        public int n, m;
        public long[] data;

        public Matrix(int n, int m)
        {
            this.n = n;
            this.m = m;
            data = new long[n * m];
        }

        public long Get(int r, int c) => data[r * m + c];
        public void Set(int r, int c, long val) => data[r * m + c] = val;

        public static Matrix operator *(Matrix a, Matrix b)
        {
            var ans = new Matrix(a.n, b.m);

            for (int i = 0; i < a.n; i++)
            {
                for (int k = 0; k < a.m; k++)
                {
                    var v = a.Get(i, k);
                    if (v == 0) continue;

                    for (int j = 0; j < b.m; j++)
                    {
                        ans.Set(i, j, (ans.Get(i, j) + v * b.Get(k, j)) % MOD);
                    }
                }
            }

            return ans;
        }

        public Matrix PowMul(long exp, Matrix ans)
        {
            var baseMat = new Matrix(n, m);
            Array.Copy(data, baseMat.data, data.Length);

            while (exp > 0)
            {
                if ((exp & 1) == 1)
                    ans *= baseMat;

                baseMat *= baseMat;
                exp /= 2;
            }

            return ans;
        }
    }
}