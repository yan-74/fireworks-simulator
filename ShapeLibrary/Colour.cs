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
        if (red > 255 || green > 255 || blue > 255)
        {
            throw new ArgumentException("Values cannot be greater than 255");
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

        if (red > 255)
        {
            red = 255;
        }
        if (green > 255)
        {
            green = 255;
        }
        if (blue > 255)
        {
            blue = 255;
        }
        return new Colour(red, green, blue);
    }

    public static Colour operator - (Colour left, Colour right)
    {
        int red, green, blue;
        red = left.Red - right.Red;
        green = left.Green - right.Green;
        blue = left.Blue - right.Blue;

        if (red < 0)
        {
            red = 0;
        }
        if (green < 0)
        {
            green = 0;
        }
        if (blue < 0)
        {
            blue = 0;
        }

        return new Colour(red, green, blue);
    }
    public static Colour operator * (Colour left, int multiplier)
    {
        if(multiplier < 0)
        {
            throw new ArgumentException("Multiplier cannot be negative.");
        }
        int red, green, blue;
        red = left.Red * multiplier;
        green = left.Green * multiplier;
        blue = left.Blue * multiplier;

        if (red > 255)
        {
            red = 255;
        }
        if (green > 255)
        {
            green = 255;
        }
        if (blue > 255)
        {
            blue = 255;
        }
        return new Colour(red, green, blue);
    }

    public static bool operator == (Colour left, Colour right)
    {
        return left.Red == right.Red && left.Green == right.Green && left.Blue == right.Blue;
    }

    public static bool operator !=(Colour left, Colour right)
    {
        return left.Red != right.Red && left.Green != right.Green && left.Blue != right.Blue;
    }

    public override string ToString()
    {
        return "Red: " + Red + ", Green: " + Green + ", Blue: " + Blue;
    }
}
