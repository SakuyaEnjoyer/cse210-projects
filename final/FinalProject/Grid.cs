using System;

public class Grid
{
    private int _x;
    private int _y;

    public Grid(int x, int y)
    {
        _x = x;
        _y = y;
    }

    public List<int> GetDimensions()
    {
        return new List<int>{_x, _y};
    }
}