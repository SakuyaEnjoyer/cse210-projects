using System;

public class Fruit
{
    private Position position;


    public void PickRandomPos(Grid g, Snake s)
    {
        Random r = new Random();

        List<Position> snakePos = s.GetPosition();
        
        do
        {
            position.X = r.Next(0, g.GetDimensions()[0]);
            position.Y = r.Next(0, g.GetDimensions()[1]);
        }
        while(snakePos.Exists(p => p.X == position.X && p.Y == position.Y));
    }

    public Position GetPosition()
    {
        return position;
    }

    public virtual void Effect(Snake s)
    {
        //different effect for each fruit
    }
}