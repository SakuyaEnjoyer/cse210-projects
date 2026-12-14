using System;

public class Orange : Fruit
{
    public override void Effect(Snake s)
    {
        s.Grow(true);
        s.Grow(true);
    }
}