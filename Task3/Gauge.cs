using System;

namespace Task3;

public class Gaug
{
    public int value { get; set; }

    public Gaug()
    {
        value = 0;
    }

    public void Enhance()
    {
        if (value < 5)
        {
            value++;
        }
    }

    public void Decrease()
    {
        if (value > 0)
        {
            value--;
        }
    }

    public bool Full()
    {
        if (value == 5)
        {
            return true;
        }
        else return false;
    }
}
