using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AsynchronousProgramming
{
    internal class AsyncPrograms
    {
        private static CancellationTokenSource? _cts;
        public static bool IsRunning => false;
        public static async Task<int> GetDataAsync()
        {
            Console.WriteLine("Fetching data...");

            await Task.Delay(3000);  // Wait 3 seconds

            Console.WriteLine("Data fetched.");
            return 42;
        }

        public static async Task FailingTaskAsync()
        {
            await Task.Delay(1000); // async work
            throw new InvalidOperationException("Something went wrong!");
        }

        public static async Task TaskWithAwait()
        {
            Console.WriteLine($"\nBefore Task.Run");

            // Simulate background work
            await Task.Run(() => // without await here continuation won't be introduced
            {
                Console.WriteLine($"[Task.Run] Running on background thread");

                Thread.Sleep(2000);

                //Dispatcher.Invoke(      -- Not in Console app
                //    () => {
                Console.WriteLine($"Would switch to main thread in UI apps.");
                //});
            });

            // Continuation after await - back on original context (due to await)
            Console.WriteLine($"[After Await] Continuation Here");
        }
        // Applying continuation without using async/await
        public static void RunChainedTasks()
        {
            Task<int> task = Task.Run(() =>
            {
                Console.WriteLine($"[Step 1] Running on Background Thread");
                Thread.Sleep(1000);
                return 5;
            });

            Task<int> task2 = task.ContinueWith(prev =>
            {
                Console.WriteLine($"[Step 2] Running on Background Thread");
                int result = prev.Result;
                return result + 10;
            });

            Task task3 = task2.ContinueWith(prev =>
            {
                Console.WriteLine($"[Step 3] Running on Background Thread");
                int finalResult = prev.Result;
                Console.WriteLine($"Final result is: {finalResult}");
            });

            Console.WriteLine("Works Before Continuation.");
            task3.Wait(); // Ensure the chain completes before moving on
        }
        // Continue On Completion or Fault
        public static Task RunTaskWithSuccessAndFailureContinuation()
        {
            Task<int> riskyTask = Task.Run(() =>
            {
                Console.WriteLine("[Risky Task] Running on background thread...");
                Thread.Sleep(1000);

                // Simulate success or failure randomly
                var rand = new Random();
                int number = rand.Next(2);

                if (number == 0)
                {
                    throw new InvalidOperationException("Something went wrong!");
                }

                return 100;
            });

            // Continuation for success
            Task successCont = riskyTask.ContinueWith(successTask =>
            {
                Console.WriteLine("[Success Continuation] Task completed successfully.");
                Console.WriteLine($"Result: {successTask.Result}");
            }, TaskContinuationOptions.OnlyOnRanToCompletion);

            // Continuation for failure
            Task failCont = riskyTask.ContinueWith(faultedTask =>
            {
                Console.WriteLine("[Failure Continuation] Task failed.");
            }, TaskContinuationOptions.OnlyOnFaulted);

            return Task.WhenAny(successCont, failCont);
        }

        // Demonstrating On Cancellation
        public static async Task StartAsync()
        {
            if (_cts != null)
                throw new InvalidOperationException("Already running.");

            _cts = new CancellationTokenSource();
            CancellationToken token = _cts.Token;

            token.Register(() => Console.WriteLine("[UI] Cancellation requested!"));

            try
            {
                int count = 0;
                for (int i = 1; i <= 10; i++)
                {
                    //if (token.IsCancellationRequested)
                    //{
                    //    token.ThrowIfCancellationRequested();  // If Register delegate was not defined
                    //}
                    await Task.Run(() => { Thread.Sleep(1000); }, token);
                    token.ThrowIfCancellationRequested();
                    count++;
                    Console.WriteLine($"Loaded item {count}");
                }
                Console.WriteLine($"Operation completed successfully. Loaded {count} items.");
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Operation was cancelled by user.");
            }
            finally
            {
                _cts.Dispose();
                _cts = null;
                Console.WriteLine("Ready for new operation.");
            }
        }

        public static void Cancel()
        {
            if (_cts == null)
            {
                Console.WriteLine("No operation to cancel.");
                return;
            }

            Console.WriteLine("Cancelling operation...");
            _cts.Cancel();
        }

        public static async Task<IEnumerable<string>> GetStockPricesForAsync(string symbol, CancellationToken token)
        {
            await Task.Delay(2000, token); // Simulate API call
            return new List<string> { $"{symbol}-Price1", $"{symbol}-Price2" };
        }

        public static async Task LoadStocksAsync()
        {
            string[] stockSymbols = { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J" };
            var cts = new CancellationTokenSource();
            CancellationToken token = cts.Token;

            var tasks = new List<Task<IEnumerable<string>>>();

            foreach (string symbol in stockSymbols)
            {
                tasks.Add(GetStockPricesForAsync(symbol, token));
            }

            Task<IEnumerable<string>[]> allStocksTask = Task.WhenAll(tasks);
            Task timeoutTask = Task.Delay(2000); // Timeout after 2 seconds

            Task finished = await Task.WhenAny(allStocksTask, timeoutTask);

            if (finished == timeoutTask)
            {
                Console.WriteLine("Timeout! Cancelling operations...");
                cts.Cancel();
                return;
            }

            try
            {
                var results = await allStocksTask; // Safe to await now
                var allPrices = results.SelectMany(x => x);
                Console.WriteLine("All Stock Prices:");
                foreach (var price in allPrices)
                {
                    Console.WriteLine(price);
                }
            }

            catch (OperationCanceledException)
            {
                Console.WriteLine("Operation was cancelled.");
            }
        }

        public static async Task PrecomputedResults()
        {
            // Console.WriteLine("Enter stock symbols (comma-separated):");
            string input = Console.ReadLine();

            string[] symbols = input.Split(',', StringSplitOptions.RemoveEmptyEntries);

            var mockData = new Dictionary<string, List<string>>
            {
                { "MSFT", new List<string> { "MSFT - 300", "MSFT - 310" } },
                { "AAPL", new List<string> { "AAPL - 150", "AAPL - 145" } },
                { "GOOG", new List<string> { "GOOG - 2800", "GOOG - 2820" } }
            };

            var tasks = new List<Task<IEnumerable<string>>>();

            foreach (string symbol in symbols)
            {
                string cleanSymbol = symbol.Trim().ToUpper();
                tasks.Add(Task.FromResult(
                    mockData.ContainsKey(cleanSymbol)
                        ? mockData[cleanSymbol].AsEnumerable()
                        : Enumerable.Empty<string>()
                    ));
            }

            var results = await Task.WhenAll(tasks);
            var allPrices = results.SelectMany(r => r);

            Console.WriteLine("\nRetrieved Stock Prices:");
            foreach (var price in allPrices)
            {
                Console.WriteLine(price);
            }
        }
        public static async Task LoadStocksAsTheyArriveAsync()
        {
            string input = "MSFT, AAPL, GOOG";
            string[] stockSymbols = input.Split(',');
            var cts = new CancellationTokenSource();
            CancellationToken token = cts.Token;

            var bag = new ConcurrentBag<string>();
            var tasks = new List<Task>();

            foreach (string symbol in stockSymbols)
            {
                var task = GetStockPricesForAsync(symbol, token);

                var task2 = task.ContinueWith(t =>
                {
                    if (t.Status == TaskStatus.RanToCompletion)
                    {
                        foreach (var price in t.Result)
                        {
                            bag.Add(price);
                        }

                        Console.WriteLine($"\nData received for {symbol}:");
                        foreach (var item in bag.ToArray())
                        {
                            Console.WriteLine(item);
                        }
                    }
                    else if (t.IsCanceled)
                    {
                        Console.WriteLine($"Cancelled fetching {symbol}");
                    }
                    else if (t.IsFaulted)
                    {
                        Console.WriteLine($"Error fetching {symbol}: {t.Exception?.GetBaseException().Message}");
                    }

                }, token);

                tasks.Add(task);
            }

            var timeoutTask = Task.Delay(5000); // Timeout after 5 seconds
            var allTasks = Task.WhenAll(tasks);
            var finishedFirst = await Task.WhenAny(allTasks, timeoutTask);

            if (finishedFirst == timeoutTask)
            {
                Console.WriteLine("\nTimeout reached. Cancelling all operations...");
                cts.Cancel();
            }

            try
            {
                await allTasks;
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Operation was cancelled due to timeout.");
            }

            Console.WriteLine("\nFinished processing all stocks.");
        }

        public static async Task<IEnumerable<string>> GetStocksUsingConfigureAwait(string symbol)
        {
            Console.WriteLine($"[GetStocksForAsync] Before await. Thread: {Thread.CurrentThread.ManagedThreadId}");

            // Use ConfigureAwait(false) to NOT marshal back to the calling context (e.g., main thread)
            var result = await GetStockPricesForAsync(symbol, CancellationToken.None).ConfigureAwait(false);

            Console.WriteLine($"[GetStocksForAsync] After await. Thread: {Thread.CurrentThread.ManagedThreadId}");

            return result;
        }

        public static async IAsyncEnumerable<string> GetStockPricesAsyncStream()
        {
            string[] prices = { "MSFT-Price1", "AAPL-Price2", "GOOG-Price3" };

            foreach (var price in prices)
            {
                await Task.Delay(1000); // Simulate delay
                yield return price; // Yield each price
            }
        }

        public static void RunDeadLock()
        {
            Console.WriteLine("Run method started.");

            string result = GetDataAsyncDeadLock().Result;

            Console.WriteLine("Result: " + result);
        }

        private static async Task<string> GetDataAsyncDeadLock()
        {
            Console.WriteLine("Before await");
            await Task.Delay(1000); // Simulates an asynchronous operation
            Console.WriteLine("After await");
            return "Stock data";
        }

        public static async Task LoadStocksWithProgressAsync()
        {
            var symbols = new List<string> { "MSFT", "AAPL", "GOOG" };
            var cts = new CancellationTokenSource();
            CancellationToken token = cts.Token;

            int completed = 0;

            // Declare using the interface
            IProgress<(string symbol, int completed, int total)> progress =
                new Progress<(string symbol, int completed, int total)>(report =>
                {
                    Console.WriteLine($"Loaded {report.symbol}: {report.completed}/{report.total} completed");
                });

            foreach (var symbol in symbols)
            {
                try
                {
                    var result = await GetStockPricesForAsync(symbol, token);
                    completed++;
                    progress.Report((symbol, completed, symbols.Count)); 
                }
                catch (OperationCanceledException)
                {
                    Console.WriteLine($"Cancelled loading for {symbol}.");
                }
            }

            Console.WriteLine("Done loading all stock prices.");
        }

        public static Task<List<string>> GetStockPrices(string symbol)
        {
            // Create a TaskCompletionSource manually
            var tcs = new TaskCompletionSource<List<string>>();

            // Queue a background job
            ThreadPool.QueueUserWorkItem(_ =>
            {
                try
                {
                    Thread.Sleep(1000); 

                    var prices = new List<string>
                {
                    $"{symbol}-Price1",
                    $"{symbol}-Price2"
                };

                    tcs.SetResult(prices);
                }
                catch (Exception ex)
                {
                    tcs.SetException(ex);
                }
            });

            return tcs.Task;
        }
        public static Task RunAttachedTasksFactoryStart()
        {
            return Task.Factory.StartNew(() =>
            {
                Console.WriteLine("Parent task started");

                Task.Factory.StartNew(() =>
                {
                    Thread.Sleep(1000);
                    Console.WriteLine("Child task 1 done");
                }, TaskCreationOptions.AttachedToParent);

                Task.Factory.StartNew(() =>
                {
                    Thread.Sleep(500);
                    Console.WriteLine("Child task 2 done");
                }, TaskCreationOptions.AttachedToParent);

                Task.Factory.StartNew(() =>
                {
                    Thread.Sleep(700);
                    Console.WriteLine("Child task 3 done");
                }, TaskCreationOptions.AttachedToParent);

            }, CancellationToken.None, TaskCreationOptions.None, TaskScheduler.Default); // Not having DenyChildAttach
        } 

    }
}



