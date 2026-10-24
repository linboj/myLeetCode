public class Solution
{
    private int[] cumDaysOfMonth = { 0, 31, 59, 90, 120, 151, 181, 212, 243, 273, 304, 334 };
    public int CountDaysTogether(string arriveAlice, string leaveAlice, string arriveBob, string leaveBob)
    {
        int arriveAliceCum = ParseDateToCumDays(arriveAlice);
        int leaveAliceCum = ParseDateToCumDays(leaveAlice);
        int arriveBobCum = ParseDateToCumDays(arriveBob);
        int leaveBobCum = ParseDateToCumDays(leaveBob);
        return Math.Max(0, Math.Min(leaveAliceCum, leaveBobCum) - Math.Max(arriveAliceCum, arriveBobCum) + 1);
    }

    private int ParseDateToCumDays(string dateStr)
    {
        int month = int.Parse(dateStr.Substring(0, 2));
        int date = int.Parse(dateStr.Substring(3, 2));

        return cumDaysOfMonth[month - 1] + date;
    }
}