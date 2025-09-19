namespace ShapeLibrary;

public struct Colour
{
    public int Red { get; }
    public int Green { get; }
    public int Blue { get; }

    public Colour(int red, int green, int blue)
    {
        if (red < 0 || green < 0 || blue < 0)
        {
            throw new ArgumentException("Values must be greater than 0");
        }
        Red = red;
        Green = green;
        Blue = blue;
    }

    public static Colour operator + (Colour left, Colour right)
    {
        int red, green, blue;
        red = left.Red + right.Red;
        green = left.Green + right.Green;
        blue = left.Blue + right.Blue;

        if (red < 0 || green < 0 || blue < 0)
        {

        }

        return new Colour(red, green, blue);
    }

    public static Colour operator - (Colour left, Colour right)
    {
        int red, green, blue;
        red = left.Red - right.Red;
        green = left.Green - right.Green;
        blue = left.Blue - right.Blue;

        return new Colour(red, green, blue);
    }
    public static Colour operator * (Colour left, int multiplier)
    {
        int red, green, blue;
        red = left.Red * multiplier;
        green = left.Green * multiplier;
        blue = left.Blue * multiplier;

        return new Colour(red, green, blue);
    }
}
