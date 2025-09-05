using AsynchronousProgramming;
using AsynchronousProgramming.Classes;
using LINQQueries;

#region Asynchronous Operations

//// Async with creating a lambda function
//Func<Task> action = async () => await Task.Delay(1000);

//Console.WriteLine("Waiting...");
//await action(); // This calls and awaits the async lambda
//Console.WriteLine("Done!");

//// Async with creating a normal function
//Console.WriteLine("App started.");

//// Start the async task but don't wait for it yet
//Task<int> task = AsyncPrograms.GetDataAsync();

//Console.WriteLine("Doing other work while waiting...");

//int result = await task;

//Console.WriteLine($"Result from async task: {result}"); // This is Continution
//Console.WriteLine("App finished.");


#endregion

#region Handle Exception
//Console.WriteLine("=== With await ===");
//try
//{
//    await AsyncPrograms.FailingTaskAsync(); // exception is caught
//}
//catch (Exception ex)
//{
//    Console.WriteLine($"Caught exception: {ex.Message}");
//}

//Console.WriteLine();

//Console.WriteLine("=== Without await ===");
//try
//{
//    AsyncPrograms.FailingTaskAsync(); // exception is swallowed
//}
//catch (Exception ex)
//{
//    Console.WriteLine($"This won't be shown: {ex.Message}");
//}
#endregion

#region Task Parallel Library for Async Operations
//await AsyncPrograms.TaskWithAwait();
//AsyncPrograms.RunChainedTasks();
//Task t = AsyncPrograms.RunTaskWithSuccessAndFailureContinuation();
//t.Wait();
#endregion

#region CancellationToken
//Console.WriteLine("Press 's' to start loading data, 'c' to cancel, 'q' to quit.");

//while (true)
//{
//    var key = Console.ReadKey(true).KeyChar;

//    if (key == 'q')
//    {
//        Console.WriteLine("Quitting...");
//        break;
//    }
//    else if (key == 's')
    //{
    //    if (AsyncPrograms.IsRunning)
    //    {
    //        Console.WriteLine("Already running. Press 'c' to cancel.");
    //        continue;
    //    }

    //    AsyncPrograms.StartAsync();
    //    }
    //    else if (key == 'c')
    //    {
    //        AsyncPrograms.Cancel();
    //    }
    //}

    #endregion

#region UsefulMethodsInTaskParallelLibrary
// Running multile tasks in parallel (async and await)
await AsyncPrograms.LoadStocksAsync();

// Storing precomputed result of a task (Used for Testing)
//await AsyncPrograms.PrecomputedResults();

// Process the tasks running in parallel as they completed (show one by one)
//await AsyncPrograms.LoadStocksAsTheyArriveAsync();

// Not switching execution control using configure await

//var result = await AsyncPrograms.GetStocksUsingConfigureAwait("MSFT");
//// Not returning to original thread because console app does not store a original context
//Console.WriteLine($"Back in Main after await. Thread: {Thread.CurrentThread.ManagedThreadId}");

#endregion

#region Async Await Advanced Topics

// Asychronous stream
//await foreach (var price in AsyncPrograms.GetStockPricesAsyncStream())
//{
//    Console.WriteLine($"Received: {price}");
//}

// Introducing DeadLock
//AsyncPrograms.RunDeadLock(); // Would cause a deadlock where there is a original context like WPF
#endregion

#region Async Programming Advanced Topics

// Showing Progess using <IProgress> Interface
//await AsyncPrograms.LoadStocksWithProgressAsync();

// Creating manual Task using Task Completion
//var result = await AsyncPrograms.GetStockPrices("MSFT");

//foreach (var price in result)
//{
//    Console.WriteLine(price);
//}

// Task.Factory.Startnew (The lower level library for Task.Run)
//await AsyncPrograms.RunAttachedTasksFactoryStart();
#endregion

#region Parallel Programming and Multi Threading

// parallel Running programs
//ParallelProgramming.ParallelInvoke();

// Parallel programming with Task.Run
//await ParallelProgramming.ParallelInvokeWithAsync();

// Parallel programming with Task.Run and exception
//await ParallelProgramming.ParallelInvokeWithAsyncAndException();

// Using For Each to work on collection
//List<string> stocks = new List<string> { "AAPL", "MSFT", "GOOG", "AMZN", "TSLA", "META", "NFLX" };
//ParallelProgramming.ProcessStocksInParallelForEach(stocks);

#endregion

#region Locked and Shared Variables

    // Demonstrating Lock within program
//Console.WriteLine("=== Normal for loop ===");
//ParallelProgramming.RunSequential();

//Console.WriteLine("\n=== Parallel without lock (WRONG result) ===");
//ParallelProgramming.RunParallelUnsafe();

//Console.WriteLine("\n=== Parallel with full lock (Correct, but slow) ===");
//ParallelProgramming.RunParallelLockedAll();

//Console.WriteLine("\n=== Parallel with optimized lock (Correct and fast) ===");
//ParallelProgramming.RunParallelOptimized();

// Atomic Operations
//ParallelProgramming.RunParallelAdd();
//ParallelProgramming.RunParallelIncrement();

// Parallel DeadLock
//await ParallelProgramming.Deadlock();

// Cancellation on Parallel
//ParallelProgramming.RunParallelWithCancellation();

// Thread Local And Async Local
//ParallelProgramming.ThreadLocal();
//await ParallelProgramming.AsyncLocal();
#endregion

#region Parallel LINQ
//var context = new BookStoreContext();
//context.Database.EnsureCreated();

//var plinq = new ParallelLINQ(context);

////plinq.DisplayAllBooks();
////plinq.DisplayAllBooksMethod();
//plinq.DisplayAllBooksForcedParallelWithCancellation();
#endregion
