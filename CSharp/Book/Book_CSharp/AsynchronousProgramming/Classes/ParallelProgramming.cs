using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AsynchronousProgramming
{
    internal class ParallelProgramming
    {
        static int total = 0;    
        static int counter = 0;
        static object syncRoot = new object();
        private static object lockA = new object();
        private static object lockB = new object();
        static ThreadLocal<int?> threadLocalValue = new ThreadLocal<int?>();
        static AsyncLocal<int?> asyncLocalValue = new AsyncLocal<int?>();

        public static void WaitForFourSeconds()
        {
            DateTime endTime = DateTime.UtcNow.AddSeconds(4);
            while (DateTime.UtcNow < endTime)
            {
                // Keep looping until 4 seconds have passed
            }
        }

        public static void ParallelInvoke()
        {
            Console.WriteLine("Starting parallel tasks...");

            var results = new ConcurrentBag<string>();

            Parallel.Invoke(
                new ParallelOptions { MaxDegreeOfParallelism = 2 },
                () =>
                {
                    WaitForFourSeconds();
                    results.Add("Task 1 completed");
                    Console.WriteLine("Task 1 completed");
                },
                () =>
                {
                    WaitForFourSeconds();
                    results.Add("Task 2 completed");
                    Console.WriteLine("Task 2 completed");
                },
                () =>
                {
                    WaitForFourSeconds();
                    results.Add("Task 3 completed");
                    Console.WriteLine("Task 3 completed");
                },
                () =>
                {
                    WaitForFourSeconds();
                    results.Add("Task 4 completed");
                    Console.WriteLine("Task 4 completed");
                }
            );

            Console.WriteLine("All tasks finished.\nResults:");
            foreach (var result in results)
            {
                Console.WriteLine(result);
            }
        }

        public async static Task ParallelInvokeWithAsync()
        {
            Console.WriteLine("Starting parallel tasks...");

            var results = new ConcurrentBag<string>();

            var task = Task.Run(() =>
            {
                Parallel.Invoke(
                    new ParallelOptions { MaxDegreeOfParallelism = 2 },
                    () =>
                    {
                        WaitForFourSeconds();
                        results.Add("Task 1 completed");
                        Console.WriteLine("Task 1 completed");
                    },
                    () =>
                    {
                        WaitForFourSeconds();
                        results.Add("Task 2 completed");
                        Console.WriteLine("Task 2 completed");
                    },
                    () =>
                    {
                        WaitForFourSeconds();
                        results.Add("Task 3 completed");
                        Console.WriteLine("Task 3 completed");
                    },
                    () =>
                    {
                        WaitForFourSeconds();
                        results.Add("Task 4 completed");
                        Console.WriteLine("Task 4 completed");
                    }
                );
            });
            Console.WriteLine("This runs before, because of the task.run");
            await task;            
        }

        public async static Task ParallelInvokeWithAsyncAndException()
        {
            Console.WriteLine("Starting parallel tasks...");

            var results = new ConcurrentBag<string>();

            var task = Task.Run(() =>
            {
                try
                {
                    Parallel.Invoke(
                        new ParallelOptions { MaxDegreeOfParallelism = 2 },
                        () =>
                        {
                            WaitForFourSeconds();
                            results.Add("Task 1 completed");
                            throw new Exception("task 1  error!");
                            Console.WriteLine("Task 1 completed");
                        },
                        () =>
                        {
                            WaitForFourSeconds();
                            results.Add("Task 2 completed");
                            throw new Exception("task 1  error!");
                            Console.WriteLine("Task 2 completed");
                        },
                        () =>
                        {
                            WaitForFourSeconds();
                            results.Add("Task 3 completed");
                            Console.WriteLine("Task 3 completed");
                        },
                        () =>
                        {
                            WaitForFourSeconds();
                            results.Add("Task 4 completed");
                            Console.WriteLine("Task 4 completed");
                        }
                    );
                }
                catch (Exception ex)
                {
                    // The other programs will keep on running
                    Console.WriteLine("Catching the Error!!!");
                }
            });
            Console.WriteLine("This runs before, because of the task.run");
            await task;
        }

        public static void ProcessStocksInParallelForEach(List<string> stockSymbols)
        {
            var results = new ConcurrentBag<string>();

            ParallelLoopResult loopResult = Parallel.ForEach(
                stockSymbols,
                new ParallelOptions { MaxDegreeOfParallelism = 4 },
                (stock, state) =>
                {
                    Console.WriteLine($"[Thread {Environment.CurrentManagedThreadId}] Processing: {stock}");

                    // Simulate work
                    Task.Delay(300).Wait();

                    // Break condition: if we find a specific stock
                    if (stock == "AMZN")
                    {
                        Console.WriteLine($"Found {stock}, breaking the loop.");
                        state.Break(); // Only stops future iterations > current index
                        //state.Stop(); // Requests everything to stop
                        return;
                    }

                    // Respect Break/Stop requests
                    if (state.ShouldExitCurrentIteration)
                    {
                        Console.WriteLine($"Skipping {stock} due to break/stop request.");
                        return;
                    }
                    results.Add($"Processed: {stock}");
                });

            Console.WriteLine("\n== Loop Summary ==");
            Console.WriteLine("Completed: " + loopResult.IsCompleted);
            if (loopResult.LowestBreakIteration.HasValue)
                Console.WriteLine("Lowest Break Iteration: " + loopResult.LowestBreakIteration.Value);

            Console.WriteLine("\n== Final Results ==");
            foreach (var result in results)
            {
                Console.WriteLine(result);
            }
        }

        #region Lock
        public static int Compute(int i)
        {
            // Random delay to simulate time-consuming work
            var delay = new Random().Next(1, 5);
            var sw = Stopwatch.StartNew();
            while (sw.ElapsedMilliseconds < delay) ;
            return 50; 
        }

        public static void RunSequential()
        {
            int total = 0;
            Stopwatch sw = Stopwatch.StartNew();

            for (int i = 0; i < 100; i++)
            {
                total += Compute(i);
            }

            sw.Stop();
            Console.WriteLine($"Total: {total} | Time: {sw.ElapsedMilliseconds} ms");
        }

        public static void RunParallelUnsafe()
        {
            int total = 0;
            Stopwatch sw = Stopwatch.StartNew();

            Parallel.For(0, 100, i =>
            {
                total += Compute(i); // Wrong Result
            });

            sw.Stop();
            Console.WriteLine($"Total: {total} | Time: {sw.ElapsedMilliseconds} ms");
        }

        public static void RunParallelLockedAll()
        {
            int total = 0;
            Stopwatch sw = Stopwatch.StartNew();

            Parallel.For(0, 100, i =>
            {
                lock (syncRoot)
                {
                    total += Compute(i); // Entire compute + update is locked
                }
            });

            sw.Stop();
            Console.WriteLine($"Total: {total} | Time: {sw.ElapsedMilliseconds} ms");
        }

        public static void RunParallelOptimized()
        {
            int total = 0;
            Stopwatch sw = Stopwatch.StartNew();

            Parallel.For(0, 100, i =>
            {
                int result = Compute(i); // Do heavy work outside lock

                lock (syncRoot)
                {
                    total += result; // Only update is locked
                }
            });

            sw.Stop();
            Console.WriteLine($"Total: {total} | Time: {sw.ElapsedMilliseconds} ms");
        }
        #endregion

        #region Atomic Operation
        public static void RunParallelAdd()
        {
            total = 0;
            Stopwatch sw = Stopwatch.StartNew();

            Parallel.For(0, 100, i =>
            {
                int result = Compute(i);
                Interlocked.Add(ref total, result);
            });

            sw.Stop();
            Console.WriteLine($"[ADD] Total : {total} | Time: {sw.ElapsedMilliseconds} ms");
        }

        // Runs parallel loop with safe increment using Interlocked
        public static void RunParallelIncrement()
        {
            counter = 0;
            Stopwatch sw = Stopwatch.StartNew();

            Parallel.For(0, 1000, i =>
            {
                Interlocked.Increment(ref counter);
            });

            sw.Stop();
            Console.WriteLine($"[INCREMENT] : {counter} | Time: {sw.ElapsedMilliseconds} ms");
        }
        #endregion

        public static async Task Deadlock()
        {
            Task task1 = Task.Run(() =>
            {
                lock (lockA)
                {
                    Console.WriteLine("Task 1 acquired lockA");
                    Thread.Sleep(100); // Simulate work

                    Console.WriteLine("Task 1 waiting for lockB...");
                    lock (lockB)
                    {
                        Console.WriteLine("Task 1 acquired lockB");
                    }
                }
            });

            Task task2 = Task.Run(() =>
            {
                lock (lockB)
                {
                    Console.WriteLine("Task 2 acquired lockB");
                    Thread.Sleep(100); // Simulate work

                    Console.WriteLine("Task 2 waiting for lockA...");
                    lock (lockA)
                    {
                        Console.WriteLine("Task 2 acquired lockA");
                    }
                }
            });

            // Wait for both tasks to complete (they won’t because of deadlock)
            await Task.WhenAll(task1, task2);

            Console.WriteLine("This line will never be reached due to deadlock.");
        }

        public static void RunParallelWithCancellation()
        {
            int total = 0;
            var cts = new CancellationTokenSource();
            cts.CancelAfter(2000); // Cancel after 2 seconds
            var token = cts.Token;

            var options = new ParallelOptions
            {
                CancellationToken = token,
                MaxDegreeOfParallelism = 1
            };

            var stopwatch = Stopwatch.StartNew();

            try
            {
                Parallel.For(0, 1000, options, i =>
                {
                    int result = Compute(i);

                    // Thread-safe update
                    Interlocked.Add(ref total, result);
                    if (token.IsCancellationRequested)
                    {
                        token.ThrowIfCancellationRequested();
                    }
                });
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Operation was canceled.");
            }

            stopwatch.Stop();
            Console.WriteLine($"[Total]: {total} | [Elapsed Time]: {stopwatch.ElapsedMilliseconds} ms");
        }
        public static void ThreadLocal()
        {
            Parallel.For(0, 5, new ParallelOptions { MaxDegreeOfParallelism = 2 }, i =>
            {
                Console.WriteLine($"[Thread {Thread.CurrentThread.ManagedThreadId}] Initial: {threadLocalValue.Value}");

                threadLocalValue.Value += i;

                Console.WriteLine($"[Thread {Thread.CurrentThread.ManagedThreadId}] After Set: {threadLocalValue.Value}");
            });
        }

        public static async Task AsyncLocal()
        {
            asyncLocalValue.Value = 100;
            Console.WriteLine($"[Main Thread] Initial AsyncLocal Value: {asyncLocalValue.Value}");

            var tasks = new Task[3];

            for (int i = 0; i < 3; i++)
            {
                int local = i;
                tasks[i] = Task.Run(async () =>
                {
                    Console.WriteLine($"[Task {local}] Initial: {asyncLocalValue.Value}");
                    asyncLocalValue.Value += local * 10;
                    await Task.Delay(100);
                    Console.WriteLine($"[Task {local}] After Set: {asyncLocalValue.Value}");
                });
            }

            await Task.WhenAll(tasks);

            Console.WriteLine($"[Main Thread] Final AsyncLocal Value: {asyncLocalValue.Value}");
        }



    }
}



