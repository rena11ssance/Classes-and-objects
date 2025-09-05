using System;

public class DegreeAngle
{
    private int gradus;
    private int min;
    private int sec;

    public int Gradus
    {
        get
        {
            return gradus;
        }

        set
        {
            if (value < 0 || value > 359)
            {
                throw new ArgumentOutOfRangeException("Градусы должны быть в диапазоне 0–359.");
            }

            else
            {
                gradus = value;
            }
        }
    }

    public int Min
    {
        get
        {
            return min;
        }

        set
        {
            if (value < 0 || value >= 60)
            {
                throw new ArgumentOutOfRangeException("Минуты должны быть в диапазоне 0–59.");
            }

            else
            {
                min = value;
            }
        }
    }

    public int Sec
    {
        get
        {
            return sec;
        }

        set
        {
            if (value < 0 || value >= 60)
            {
                throw new ArgumentOutOfRangeException("Секунды должны быть в диапазоне 0–59.");
            }
            else
            {
                sec = value;
            }
        }
    }

    public DegreeAngle(int gradus, int min, int sec)
    {
        Gradus = gradus;
        Min = min;
        Sec = sec;
    }

    public double ToRadians()
    {
        return (Gradus + Min / 60.0 + Sec / 3600.0) * Math.PI / 180.0;
    }
}
