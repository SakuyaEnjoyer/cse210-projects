using System;

public class Poison : Fruit
{
    public override void Effect(Snake s)
    {
        s.RemoveSegments(1);
    }
}