using System;

public class Bomb : Fruit
{
    public override void Effect(Snake s)
    {
        s.Kill();
    }
}