public class Solution
{
    public int RemoveCoveredIntervals(int[][] intervals)
    {
        int ans = 0;
        int maxBoundary = 0;

        Array.Sort(intervals, (a, b) => a[0].Equals(b[0]) ? b[1].CompareTo(a[1]) : a[0].CompareTo(b[0]));

        foreach (var interval in intervals)
        {
            if (interval[1] > maxBoundary) ans++;
            maxBoundary = Math.Max(maxBoundary, interval[1]);
        }

        return ans;
    }
}