public class Solution
{
    public int[][] ValidArrangement(int[][] pairs)
    {
        int n = pairs.Length;
        Dictionary<int, Stack<int>> adjs = new();
        Dictionary<int, int> degree = new();

        foreach (var pair in pairs)
        {
            if (!adjs.ContainsKey(pair[0]))
                adjs.Add(pair[0], new Stack<int>());
            adjs[pair[0]].Push(pair[1]);
            degree[pair[0]] = degree.GetValueOrDefault(pair[0]) + 1;
            degree[pair[1]] = degree.GetValueOrDefault(pair[1]) - 1;
        }

        int startNode = pairs[0][0];
        foreach (var item in degree)
        {
            if (item.Value == 1)
            {
                startNode = item.Key;
                break;
            }
        }


        Stack<int> st = new Stack<int>();
        st.Push(startNode);
        List<int> list = new List<int>();

        while (st.Count > 0)
        {
            int node = st.Peek();
            if (adjs.TryGetValue(node, out var adj) && adj.Count > 0)
            {
                st.Push(adj.Pop());
            }
            else
            {
                list.Add(st.Pop());
            }
        }

        int len = list.Count;
        int[][] ans = new int[n][];
        for (int i = 0; i < n; i++)
        {
            ans[i] = new int[2] { list[len - 1 - i], list[len - 2 - i] };
        }

        return ans;

    }
}