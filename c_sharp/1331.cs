public class Solution
{
    public int[] ArrayRankTransform(int[] arr)
    {
        int[] sortedSet = new HashSet<int>(arr).ToArray();
        Array.Sort(sortedSet);
        Dictionary<int, int> map = new(sortedSet.Length);

        for (int i = 0; i < sortedSet.Length; i++)
        {
            map[sortedSet[i]] = i + 1;
        }

        int[] ans = new int[arr.Length];
        for (int i = 0; i < arr.Length; i++)
        {
            ans[i] = map[arr[i]];
        }

        return ans;
    }
}

public class Solution
{
    public int[] ArrayRankTransform(int[] arr)
    {
        int n = arr.Length;
        if (n == 0)
            return [];

        int[] idMap = new int[n];
        for (int i = 0; i < n; i++)
        {
            idMap[i] = i;
        }

        Array.Sort(idMap, (a, b) => arr[a].CompareTo(arr[b]));

        int[] ans = new int[n];
        int cnt = 1;
        ans[idMap[0]] = cnt;
        int prev = arr[idMap[0]];

        for (int i = 1; i < n; i++)
        {
            if (arr[idMap[i]] != prev)
                cnt++;

            ans[idMap[i]] = cnt;
            prev = arr[idMap[i]];
        }

        return ans;
    }
}