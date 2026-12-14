using System;

public class SuperStar : Fruit
{
    public override void Effect(Snake s)
    {
        for (int i = s.GetPosition().Count; i > 0; i --)
        {
            s.Grow(false);
        }
    }
}