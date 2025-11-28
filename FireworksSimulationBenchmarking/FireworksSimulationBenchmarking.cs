using Fireworks;
using Microsoft.Xna.Framework;
using ShapeLibrary;
using System.Diagnostics;
using System.Drawing;
using System.Dynamic;

class FireworksSimulationBenchmarking
{
    static void Main()
    {
        //assuming 60 frames per second, one frame = ~0.016 seconds
        const float deltaTime = 0.016f;
        const int runs = 100;

        int numFireworks;

        for (int i = 0; i < 4; i++)
        {
            double totalTime = 0;
            
            switch (i)
            {
                case 0:
                    numFireworks = 10;
                    break;
                case 1:
                    numFireworks = 50;
                    break;
                case 2:
                    numFireworks = 100;
                    break;
                default:
                    numFireworks = 500;
                    break;
            }
            

            for (int j = 0; j < runs; j++)
            {
                Console.WriteLine($"RUN {j + 1} / {runs}");
                var fireworkEnv = new FireworkEnvironment();

                var color = new Colour(0, 0, 0);
                var launch = new Vector(0, 10);

                //https://learn.microsoft.com/en-us/dotnet/api/system.diagnostics.stopwatch?view=net-10.0
                Stopwatch stopwatch = Stopwatch.StartNew();

                //add fireworks to environment
                for (int k = 0; k < numFireworks; k++)
                {
                    var newFirework = FireworkFactory.CreateCustomFirework(640, 480, 320, 480, color, launch, 50);
                    fireworkEnv.AddFirework(newFirework, true);
                }

                while (!fireworkEnv.CheckAllFireworksFinished())
                {
                    fireworkEnv.Update(deltaTime);
                }

                stopwatch.Stop();

                Console.WriteLine($"Time: {stopwatch.ElapsedMilliseconds} ms");
                totalTime += stopwatch.ElapsedMilliseconds;
            }

            double averageTime = totalTime / runs;
            Console.WriteLine($"Average time over {runs} runs: {averageTime} ms");
            Console.WriteLine("Press any key to run again");
            Console.ReadKey();
        }
    }
}