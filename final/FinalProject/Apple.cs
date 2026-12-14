using System;

public class Apple : Fruit
{
    public override void Effect(Snake s)
    {
        s.Grow(true);
    }
}