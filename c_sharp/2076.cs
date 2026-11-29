public class Solution
{
    public bool[] FriendRequests(int n, int[][] restrictions, int[][] requests)
    {
        int m = requests.Length;
        bool[] ans = new bool[m];
        UnionFind uf = new UnionFind(n);

        for (int i = 0; i < m; i++)
        {
            int[] req = requests[i];
            int xp = uf.Find(req[0]);
            int yp = uf.Find(req[1]);

            if (xp != yp)
            {
                bool valid = true;
                foreach (var res in restrictions)
                {
                    int up = uf.Find(res[0]), vp = uf.Find(res[1]);
                    if ((xp == up && yp == vp) || (xp == vp && yp == up))
                    {
                        valid = false;
                        break;
                    }
                }

                if (valid)
                {
                    uf.Union(xp, yp);
                    ans[i] = true;
                }
            }
            else
            {
                ans[i] = true;
            }
        }

        return ans;
    }

    public class UnionFind
    {
        private int[] parents;
        private int[] sizes;
        private int n;

        public int SetCnt { get; private set; }

        public UnionFind(int _n)
        {
            n = _n;
            parents = new int[_n];
            SetCnt = _n;
            sizes = new int[_n];

            for (int i = 0; i < _n; i++)
            {
                parents[i] = i;
                sizes[i] = 1;
            }
        }

        public int Find(int x)
        {
            if (parents[x] != x)
            {
                parents[x] = Find(parents[x]);
            }

            return parents[x];
        }

        public bool Union(int x, int y)
        {
            int xp = Find(x);
            int yp = Find(y);

            if (xp == yp) return false;

            if (sizes[xp] < sizes[yp])
            {
                (xp, yp) = (yp, xp);
            }

            parents[yp] = xp;
            sizes[xp] += sizes[yp];
            SetCnt--;

            return true;
        }

        public bool Connected(int x, int y)
        {
            int xp = Find(x);
            int yp = Find(y);
            return xp == yp;
        }
    }
}