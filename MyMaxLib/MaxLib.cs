namespace MyMaxLib;

public class MaxLib
{
    // Maximum of 2 numbers
    public static double Max2(double a, double b)
    {
        return (a > b) ? a : b;
    }

    // Maximum of 3 numbers
    public static double Max3(double a, double b, double c)
    {
        double m = Max2(a, b);
        return (c > m) ? c : m;
    }
}
