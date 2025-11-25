using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using Fireworks;
using ShapeLibrary;

namespace FireworksSimulationBenchmarking
{
    class Program
    {
        private static readonly Random _random = new Random();

        static async Task Main(string[] args)
        {
            Console.WriteLine("Fireworks Simulation Benchmarking Tool");
            Console.WriteLine("==============================================");
            Console.WriteLine();
            var benchmarks = new[]
            {
                new BenchmarkConfig { Name = "Small Circle Fireworks", FireworkCount = 10, Type = "circle" },
                new BenchmarkConfig { Name = "Medium Star Fireworks", FireworkCount = 50, Type = "star" },
                new BenchmarkConfig { Name = "Large Mixed Fireworks", FireworkCount = 100, Type = "mixed" },
                new BenchmarkConfig { Name = "Heavy Load Spiral Fireworks", FireworkCount = 200, Type = "spiral" }
            };
            const int numberOfRuns = 5;
            foreach (var benchmark in benchmarks)
            {
                Console.WriteLine($"Benchmark: {benchmark.Name}");
                Console.WriteLine($"Fireworks: {benchmark.FireworkCount}, Type: {benchmark.Type}");
                Console.WriteLine($"Runs: {numberOfRuns}");
                Console.WriteLine("Press any key to start benchmarking...");
                Console.ReadKey(true);
                Console.WriteLine();

                var results = new List<BenchmarkResult>();

                for (int run = 1; run <= numberOfRuns; run++)
                {
                    Console.Write($"Run {run}/{numberOfRuns}... ");
                    var result = await RunBenchmark(benchmark);
                    results.Add(result);
                    Console.WriteLine($"Completed in {result.TotalTimeMs:F2}ms");
                    await Task.Delay(100);
                }

                var averageResult = CalculateAverageResults(results);
                ReportResults(benchmark, averageResult, results);
                Console.WriteLine("Press any key to continue to next benchmark...");
                Console.ReadKey(true);
            }

            Console.WriteLine("All benchmarks completed! Press any key to exit...");
            Console.ReadKey(true);
        }
        private static async Task<BenchmarkResult> RunBenchmark(BenchmarkConfig config)
        {
            var stopwatch = new Stopwatch();
            var environment = new FireworkEnvironment();
            var fireworks = new List<IFirework>();
            stopwatch.Start();

            for (int i = 0; i < config.FireworkCount; i++)
            {
                var firework = CreateFireworkByType(config.Type, i);
                fireworks.Add(firework);
                environment.AddFirework(firework);
            }

            var addTime = stopwatch.Elapsed;
            int frames = 0;
            bool allDone = false;
            while (!allDone && frames < 1000)
            {
                environment.Update();
                frames++;
                allDone = true;
                foreach (var firework in environment.ActiveFireworks)
                {
                    if (!firework.Exploded || firework.Particles.Count > 0)
                    {
                        allDone = false;
                        break;
                    }
                }
                await Task.Delay(1);
            }
            stopwatch.Stop();
            return new BenchmarkResult
            {
                AddTimeMs = addTime.TotalMilliseconds,
                UpdateTimeMs = stopwatch.Elapsed.TotalMilliseconds - addTime.TotalMilliseconds,
                TotalTimeMs = stopwatch.Elapsed.TotalMilliseconds,
                Frames = frames,
                FireworksCompleted = CountCompletedFireworks(environment)
            };
        }

        private static IFirework CreateFireworkByType(string type, int index)
        {
            // create fireworks at different positions
            float x = 100 + (index % 10) * 100;
            var colour = new Colour(
                _random.Next(100, 255),
                _random.Next(100, 255),
                _random.Next(100, 255)
            );
            return type.ToLower() switch
            {
                "circle" => CreateCircleFirework(x, colour),
                "star" => CreateStarFirework(x, colour),
                "spiral" => CreateSpiralFirework(x, colour),
                "mixed" => CreateMixedFirework(x, colour, index),
                _ => CreateCircleFirework(x, colour)
            };
        }

        private static IFirework CreateCircleFirework(float x, Colour colour)
        {
            var circle = ShapesFactory.CreateCircle(0, 0, 30f, colour, 40);
            var pattern = new ShapeExplosionPattern(circle, magnitude: 5f);
            return new Firework(1280, 720, x, 600f, colour, 40f, pattern);
        }

        private static IFirework CreateStarFirework(float x, Colour colour)
        {
            var star = ShapesFactory.CreateStar(0, 0, 40f, 15f, colour, 5);
            var pattern = new ShapeExplosionPattern(star, magnitude: 5f);
            return new Firework(1280, 720, x, 600f, colour, 40f, pattern);
        }

        private static IFirework CreateSpiralFirework(float x, Colour colour)
        {
            var pattern = new SpiralExplosionPattern(particles: 80, spiralTightness: 0.4f);
            return new Firework(1280, 720, x, 600f, colour, 40f, pattern);
        }

        private static IFirework CreateMixedFirework(float x, Colour colour, int index)
        {
            // different types of fire work
            return (index % 4) switch
            {
                0 => CreateCircleFirework(x, colour),
                1 => CreateStarFirework(x, colour),
                2 => CreateSpiralFirework(x, colour),
                _ => CreateCircleFirework(x, colour)
            };
        }

        private static int CountCompletedFireworks(FireworkEnvironment environment)
        {
            int completed = 0;
            foreach (var firework in environment.ActiveFireworks)
            {
                if (firework.Exploded && firework.Particles.Count == 0)
                {
                    completed++;
                }
            }
            return completed;
        }

        private static BenchmarkResult CalculateAverageResults(List<BenchmarkResult> results)
        {
            return new BenchmarkResult
            {
                AddTimeMs = results.Average(r => r.AddTimeMs),
                UpdateTimeMs = results.Average(r => r.UpdateTimeMs),
                TotalTimeMs = results.Average(r => r.TotalTimeMs),
                Frames = (int)results.Average(r => r.Frames),
                FireworksCompleted = (int)results.Average(r => r.FireworksCompleted)
            };
        }

        private static void ReportResults(BenchmarkConfig config, BenchmarkResult average, List<BenchmarkResult> allResults)
        {
            Console.WriteLine("BENCHMARK RESULTS:");
            Console.WriteLine("--------------------");
            Console.WriteLine($"Average Time to Add:     {average.AddTimeMs:F2}ms");
            Console.WriteLine($"Average Time to Update:  {average.UpdateTimeMs:F2}ms");
            Console.WriteLine($"Average Total Time:      {average.TotalTimeMs:F2}ms");
            Console.WriteLine($"Average Frames:          {average.Frames}");
            Console.WriteLine($"Average Completed:       {average.FireworksCompleted}/{config.FireworkCount}");

            var stdDev = CalculateStandardDeviation(allResults.Select(r => r.TotalTimeMs).ToList());
            Console.WriteLine($"Standard Deviation:      {stdDev:F2}ms");
            Console.WriteLine("Individual Runs:");
            for (int i = 0; i < allResults.Count; i++)
            {
                Console.WriteLine($"Run {i + 1}: {allResults[i].TotalTimeMs:F2}ms");
            }
        }
        private static double CalculateStandardDeviation(List<double> values)
        {
            var avg = values.Average();
            var sum = values.Sum(d => Math.Pow(d - avg, 2));
            return Math.Sqrt(sum / values.Count);
        }
    }

    public class BenchmarkConfig
    {
        public string Name { get; set; } = string.Empty;
        public int FireworkCount { get; set; }
        public string Type { get; set; } = "circle";
    }

    public class BenchmarkResult
    {
        public double AddTimeMs { get; set; }
        public double UpdateTimeMs { get; set; }
        public double TotalTimeMs { get; set; }
        public int Frames { get; set; }
        public int FireworksCompleted { get; set; }
    }
}