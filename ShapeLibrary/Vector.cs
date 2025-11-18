using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapeLibrary;

public struct Vector
{
    public float X { get; }
    public float Y { get; }

    public Vector(float x, float y)
    {
        X = x; 
        Y = y;
    }
    public Vector(Vector v)
    {
        X = v.X;
        Y = v.Y;
    }
    public static Vector operator + (Vector a, Vector b)
    {
        float newX, newY;
        newX = a.X + b.X;
        newY = a.Y + b.Y;
        return new Vector(newX, newY);
    }
    public static Vector operator - (Vector a, Vector b)
    {
        float newX, newY;
        newX = a.X - b.X;
        newY = a.Y - b.Y;
        return new Vector(newX, newY);
    }
    public static Vector operator *(Vector a, float scalar)
    {
        float newX, newY;
        newX = a.X * scalar;
        newY = a.Y * scalar;
        return new Vector(newX, newY);
    }
    public static Vector operator /(Vector a, float scalar)
    {
        float newX, newY, newScalar;
        newScalar = 1 / scalar;
        newX = a.X * newScalar;
        newY = a.Y * newScalar;
        return new Vector(newX, newY);
    }
    public static float Magnitude(Vector a)
    {
        float squaredX, squaredY, squaredMag;
        squaredX = a.X * a.X;
        squaredY = a.Y * a.Y;
        squaredMag = squaredX + squaredY;
        return (float)Math.Sqrt(squaredMag);
    }
    public static Vector Normalize(Vector a)
    {
        float magnitude, normalizedX, normalizedY;
        magnitude = Magnitude(a);
        if (magnitude == 0)
        {
            return a;
        }
        normalizedX = a.X / magnitude;
        normalizedY = a.Y / magnitude;
        return new Vector(normalizedX, normalizedY);
    }
    public override string ToString()
    {
        return "Component X: " + X + ", Component Y: " + Y;
    }
}

