using System;

class Program
{

    static async Task Main(string[] args)
    {
        Console.Clear();
        List<Fruit> fruits = new List<Fruit>();
        Grid grid = new Grid(20,10);
        Snake snake = new Snake();
        Renderer renderer = new Renderer();
        snake.InitializePosition(grid);
        Random r = new Random();
        while (snake.GetAlive())
        {
            if (fruits.Count < 3)
            {
                int randomFruit = r.Next(0,5);//there are 5 fruits
                if (randomFruit == 1)
                {
                    Apple apple = new Apple();
                    apple.PickRandomPos(grid, snake);
                    fruits.Add(apple);
                }
                else if (randomFruit == 2)
                {
                    Orange orange = new Orange();
                    orange.PickRandomPos(grid, snake);
                    fruits.Add(orange);
                }
                else if (randomFruit == 3)
                {
                    SuperStar superStar = new SuperStar();
                    superStar.PickRandomPos(grid, snake);
                    fruits.Add(superStar);
                }
                else if (randomFruit == 4)
                {
                    Poison poison = new Poison();
                    poison.PickRandomPos(grid, snake);
                    fruits.Add(poison);
                }
                else if (randomFruit == 5)
                {
                    Bomb bomb = new Bomb();
                    bomb.PickRandomPos(grid, snake);
                    fruits.Add(bomb);
                }
            }
            
            for (int i = fruits.Count - 1; i >= 0; i--)
            {
                Fruit fruit = fruits[i];

                if (snake.GetPosition()[0].X == fruit.GetPosition().X && snake.GetPosition()[0].Y == fruit.GetPosition().Y)//touched fruit
                {
                    fruit.Effect(snake);
                    fruits.Remove(fruit);
                }
            }

            snake.GatherInput(grid);

            renderer.Draw(grid, snake, fruits);
            System.Threading.SpinWait.SpinUntil( () => renderer.GetDrawStatus());//hold until draw complete
            Console.WriteLine($"Frame finished"+"{"+snake.GetPosition()[0].X+","+snake.GetPosition()[0].Y+"}"+"FPS: "+(int)renderer.GetAverageFPS()+"  Length: "+snake.GetPosition().Count+"                    ");//buffer to keep end clean
        }
        //the snake has died, now write game over
        Thread.Sleep(500);
        Console.Clear();
        Console.WriteLine(" 🭋🭫🭀 🭋█🭀  🭋🭏🭄🭀 █▀▀  🭋🭫🭀🭦🭐  🭅🭛█▀▀ █▀🭑     ");
        Console.WriteLine(" ▐🬞🬏 🭅▄🭐  🭅🭣🭘🭐 █▀▀  ▐ ▌ 🭖🭀🭋🭡 █▀▀ █▀🭜     ");
        Console.WriteLine(" 🭦🭩🭛🭋🭡 🭖🭀🭋🭡  🭖🭀█▄▄  🭦🭩🭛 🭦██🭛 █▄▄ █ 🭐     ");
    }
}