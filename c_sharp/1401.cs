public class Solution
{
    public bool CheckOverlap(int radius, int xCenter, int yCenter, int x1, int y1, int x2, int y2)
    {

        double dist = 0;
        if (x1 > xCenter || x2 < xCenter)
            dist += Math.Min(Math.Pow(x1 - xCenter, 2), Math.Pow(x2 - xCenter, 2));

        if (y1 > yCenter || y2 < yCenter)
            dist += Math.Min(Math.Pow(y1 - yCenter, 2), Math.Pow(y2 - yCenter, 2));


        return dist <= radius * radius;
    }
}