using System;
using System.Diagnostics;

public class Snake
{
    private float _speed = 2;//speed is number of movements per second.
    private List<Position> _positions = new List<Position>();
    private bool _isAlive = true;
    ConsoleKeyInfo key;

    private Stopwatch _movementTimer = new Stopwatch();

    private string _direction;//this will help us know where we are going
    public void GatherInput(Grid g)
    {
        if (Console.KeyAvailable)//if there is no key pressed, we don't want to halt processing. We also don't want to directly move with the keys, only set direction.
        {
            key = Console.ReadKey();
            if (key.Key == ConsoleKey.A && _positions[0].X != 0 && _direction != "east")//for each direction, we need to make sure the player can't make a 180, they will die instantly.
            {
                _direction = "west";
            }
            else if (key.Key == ConsoleKey.D && _positions[0].X < g.GetDimensions()[0]-1 && _direction != "west")
            {
                _direction = "east";
            }
            else if (key.Key == ConsoleKey.W && _positions[0].Y != 0 && _direction != "south")
            {
                _direction = "north";
            }
            else if (key.Key == ConsoleKey.S && _positions[0].Y < g.GetDimensions()[1]-1 && _direction != "north")
            {
                _direction = "south";
            }
        }
        else//handle automatic movement
        {
            if(!_movementTimer.IsRunning)
            {
                _movementTimer.Start();
            }
            if(_movementTimer.Elapsed.Milliseconds > 1f/_speed*1000)//time to move
            {
                if (_direction == "north")
                {
                    if (_positions[0].Y == 0)//bumped into wall
                    {
                        Kill();
                    }
                    else
                    {
                        Move("north");
                    }
                }
                else if (_direction == "south")
                {
                    if (_positions[0].Y >= g.GetDimensions()[1]-1)
                    {
                        Kill();
                    }
                    else
                    {
                        Move("south");
                    }
                }
                else if (_direction == "east")
                {
                    if (_positions[0].X >= g.GetDimensions()[0]-1)
                    {
                        Kill();
                    }
                    else
                    {
                        Move("east");
                    }
                }
                else if (_direction == "west")
                {
                    if (_positions[0].X == 0)
                    {
                        Kill();
                    }
                    else
                    {
                        Move("west");
                    }
                }
                _movementTimer.Restart();
            }
        }
    }

    public void SetSpeed(int s)
    {
        _speed = s;
    }

    public float GetSpeed()
    {
        return _speed;
    }
    public bool GetAlive()
    {
        return _isAlive;
    }

    public void Kill()
    {
        _speed = 0;
        _isAlive = false;
    }

    public void InitializePosition(Grid g)
    {
        _positions.Add(new Position(g.GetDimensions()[0]/2, g.GetDimensions()[1]/2));
    }

    public List<Position> GetPosition()
    {
        return _positions;
    }

    public void ChangePosition(int index, Position newPos)
    {
        _positions[index] = newPos;
    }

    public void Grow(bool goFaster)
    {
        _positions.Add(_positions[_positions.Count-1]);//will create new segment in the place of last segment.
        if (goFaster)
        {
            _speed = _speed*1.2f;
        }
        Console.Write('\a');//beep
    }

    public void Move(Position newHeadPos)
    {
        for (int i = _positions.Count - 1; i > 0; i--)
        {
            _positions[i] = _positions[i - 1];
        }

        _positions[0] = newHeadPos;
    }
    public void Move(string direction)
    {
        if (direction == "north")
        {
            Move(new Position(_positions[0].X, _positions[0].Y-1));//invert y movement since the grid is iterated downward, not upward.
            _direction = "north";
        }
        else if (direction == "south")
        {
            Move(new Position(_positions[0].X, _positions[0].Y+1));
            _direction = "south";
        }
        else if (direction == "east")
        {
            Move(new Position(_positions[0].X+1, _positions[0].Y));
            _direction = "east";
        }
        else if (direction == "west")
        {
            Move(new Position(_positions[0].X-1, _positions[0].Y));
            _direction = "west";
        }
        else
        {
            //invalid
        }
        CheckIfDead();
    }

    public void RemoveSegments(int count)
    {
        if (_positions.Count == 0)
        {
            return;
        }
        for (int i = count; i > 0; i--)
        {
            int posCount = _positions.Count;
            _positions.RemoveAt(_positions.Count-1);
        }
    }

    public void CheckIfDead()
    {
        if (_positions.Count == 1)
        {
            return;
        }
        if (_positions.Count == 0)
        {
            Kill();
        }
        Position headPos = _positions[0];
        List<Position> segments = _positions.ToList();
        segments.RemoveAt(segments.Count-1);
        segments.RemoveAt(0);//chop the head and rattler off the snake, the last segment spawns on the head so just don't check it.
        if (segments.Contains(headPos))//has collided with body
        {
            Kill();
        }
    }
}