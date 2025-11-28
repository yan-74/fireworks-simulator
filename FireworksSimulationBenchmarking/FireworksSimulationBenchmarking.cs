using Fireworks;
using Microsoft.Xna.Framework;
using ShapeLibrary;
using System.Diagnostics;
using System.Drawing;

class FireworksSimulationBenchmarking
{
    static void Main()
    {
        const int numFireworks = 100;
        const int runs = 100;
        //assuming 60 frames per second, one frame = ~0.016 seconds
        const float deltaTime = 0.016f;

        double totalTime = 0;

        for(int i = 0; i < runs; i++)
        {
            Console.WriteLine($"RUN {i+1} / {runs}");
            var fireworkEnv = new FireworkEnvironment();

            var color = new Colour(0, 0, 0);
            var launch = new Vector(0, 10);

            //https://learn.microsoft.com/en-us/dotnet/api/system.diagnostics.stopwatch?view=net-10.0
            Stopwatch stopwatch = Stopwatch.StartNew();

            //add fireworks to environment
            for (int j = 0; j < numFireworks; j++)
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


            //Console.WriteLine("Press any key to run again");
            //Console.ReadKey();
        }

        double averageTime = totalTime / runs;
        Console.WriteLine($"Average time over {runs} runs: {averageTime} ms");
    }
}