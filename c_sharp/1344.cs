public class Solution
{
    public double AngleClock(int hour, int minutes)
    {
        double hourAngle = hour * 30.0d + 30.0d * minutes / 60;
        double minuteAngle = minutes * 6.0d;
        double diff = Math.Abs(hourAngle % 360 - minuteAngle % 360);

        return Math.Min(diff, 360 - diff);
    }
}