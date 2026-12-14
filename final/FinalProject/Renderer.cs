using System;
using System.Diagnostics;
public class Renderer
{
    private bool _isComplete = true;

    private Stopwatch _fpsTimer = new Stopwatch();
    private int _frameCount = 0;
    private double _currentFPS = 0;

    public void Draw(Grid g, Snake s, List<Fruit> f)
    {
        Console.CursorVisible = false;
        //Console.Clear();      Until I find out if it's even possible to do this, just dont.
        //We need to ensure the draw is complete before advancing to next frame.
        _isComplete = false;
        int dimX = g.GetDimensions()[0];//x is always index 0
        int dimY = g.GetDimensions()[1];//y is always index 1

        List<Position> sPos = s.GetPosition();

        int cursorposX = 1;
        //now to draw the grid
        for (int i = 0; i < dimY; i++)
        {
            Console.SetCursorPosition(0, cursorposX);
            for (int y = 0; y < dimX; y++)
            {
                if (sPos.Exists(x => i == x.Y && y == x.X))//draw snake
                {
                    Console.Write("▓▓ ");
                }
                else if (f.Exists(x => i == x.GetPosition().Y && y == x.GetPosition().X))
                {
                    Fruit fruit = f.Find(x => i == x.GetPosition().Y && y == x.GetPosition().X);
                    if (fruit is Apple)
                    {
                        Console.Write("°@ ");
                    }
                    else if (fruit is Orange)
                    {
                        Console.Write(" ò ");
                    }
                    else if (fruit is SuperStar)
                    {
                        Console.Write(" ★ ");
                    }
                    else if (fruit is Poison)
                    {
                        Console.Write(" ¶ ");
                    }
                    else if (fruit is Bomb)
                    {
                        Console.Write(" Ő ");
                    }
                }
                else//draw grid
                {
                    Console.Write("·· ");
                    //Console.Write($"("+y+","+i+")");
                }
                
            }
            cursorposX ++;
        }
        Console.SetCursorPosition(g.GetDimensions()[0]*3+3, 1);//remember that each grid space is actually 3 characters wide
        Console.Write("S N A K I N A T O R ");
        Console.SetCursorPosition(g.GetDimensions()[0]*3+3, 2);
        Console.Write("Apple       => °@   Grants 1 length.");
        Console.SetCursorPosition(g.GetDimensions()[0]*3+3, 3);
        Console.Write("Orange      =>  ò   Grants 2 length.");
        Console.SetCursorPosition(g.GetDimensions()[0]*3+3, 4);
        Console.Write("Super Star  =>  ★   Doubles length while preserving speed.");
        Console.SetCursorPosition(g.GetDimensions()[0]*3+3, 5);
        Console.Write("Poison      =>  ¶   Removes 1 length.");
        Console.SetCursorPosition(g.GetDimensions()[0]*3+3, 6);
        Console.Write("Bomb        =>  Ő   Kills you.");
        Console.SetCursorPosition(g.GetDimensions()[0]*3+3+60, 1);//we need to make sure we draw it to the left of the legend
        //now for a BILLION write commands
        Console.Write("            ▂▄▄▄▂                   ");
        Console.SetCursorPosition(g.GetDimensions()[0]*3+3+60, 2);
        Console.Write("       ▄▄▆████████▙▃                ");
        Console.SetCursorPosition(g.GetDimensions()[0]*3+3+60, 3);
        Console.Write("     ▟██████████████▙               ");
        Console.SetCursorPosition(g.GetDimensions()[0]*3+3+60, 4);
        Console.Write("   ▟███████▛   ▜█████▙  ▜▙          ");
        Console.SetCursorPosition(g.GetDimensions()[0]*3+3+60, 5);
        Console.Write("   ███▖█ ██     ██████   ▜▙         ");
        Console.SetCursorPosition(g.GetDimensions()[0]*3+3+60, 6);
        Console.Write("   ████▘▐▕█    ▟█████    ▐█▙        ");
        Console.SetCursorPosition(g.GetDimensions()[0]*3+3+60, 7);
        Console.Write("   ▜██=-/█    ▟█████   ▄▆██▛        ");
        Console.SetCursorPosition(g.GetDimensions()[0]*3+3+60, 8);
        Console.Write("    ▜▘ /█   ▟██████  ▄█████         ");
        Console.SetCursorPosition(g.GetDimensions()[0]*3+3+60, 9);
        Console.Write("      ^   ▟█████████🮆🮆🮆🮆🮆🮆███▙      ");
        Console.SetCursorPosition(g.GetDimensions()[0]*3+3+60, 10);
        Console.Write("        ▟███▆▆▆▆▆▆▆▆██████████▙     ");
        Console.SetCursorPosition(g.GetDimensions()[0]*3+3+60, 11);
        Console.Write("       ███████████████████████▛     ");
        Console.SetCursorPosition(g.GetDimensions()[0]*3+3+60, 12);
        Console.Write("        ▜██████████████🮄🮄🮄🮄🮂🮂       ");
        Console.SetCursorPosition(g.GetDimensions()[0]*3+3+60, 13);
        Console.Write("          🮃🮃🮃🮃🮃🮃🮃🮃🮃🮃                ");
        Console.SetCursorPosition(g.GetDimensions()[0]*3+3+60, 14);
        Console.SetCursorPosition(g.GetDimensions()[0]*3+1, g.GetDimensions()[1]);//now move cursor back to end
        CalculateFPS();
        _isComplete = true;
    }

    public bool GetDrawStatus()
    {
        return _isComplete;
    }

    public double GetAverageFPS()
    {
        return _currentFPS;
    }

    private void CalculateFPS()
    {
        if (!_fpsTimer.IsRunning)
        {
            _fpsTimer.Start();
        }

        _frameCount++;

        if (_fpsTimer.Elapsed.TotalSeconds >= 1)
        {
            _currentFPS = _frameCount / _fpsTimer.Elapsed.TotalSeconds;

            _frameCount = 0;
            _fpsTimer.Restart();
        }
    }
}