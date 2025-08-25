namespace _32_EventsDemo
{
    // 1. Define custom EventArgs (optional, but common for passing event data)
    // All event data classes should derive from System.EventArgs.
    public class TaskCompletedEventArgs : EventArgs
    {
        public string TaskName { get; }
        public DateTime CompletionTime { get; }
        public bool Success { get; }
        public string Message { get; }

        public TaskCompletedEventArgs(string taskName, bool success, string message)
        {
            TaskName = taskName;
            CompletionTime = DateTime.Now;
            Success = success;
            Message = message;
        }
    }

    // 2. The Event Publisher (the "Doorbell Button" or "Worker")
    class Worker
    {
        // 3. Declare the Event:
        // 'event' keyword indicates this is an event.
        // 'EventHandler<TEventArgs>' is the standard delegate for events.
        // It always takes 'object sender' (who raised the event) and 'TEventArgs e' (the event data).
        public event EventHandler<TaskCompletedEventArgs>? TaskCompleted; // '?' for null-safety

        public void DoWork(string taskName, int durationSeconds)
        {
            Console.WriteLine($"\nWorker: Starting task '{taskName}' for {durationSeconds} seconds...");
            Thread.Sleep(durationSeconds * 1000); // Simulate work

            bool didSucceed = true; // Assume success for simplicity
            string completionMessage = $"Task '{taskName}' finished.";

            // 4. Raise the Event:
            // Use the null-conditional operator '?.' to safely invoke the event.
            // This prevents a NullReferenceException if no one has subscribed to the event.
            TaskCompleted?.Invoke(this, new TaskCompletedEventArgs(taskName, didSucceed, completionMessage));

            Console.WriteLine($"Worker: Finished executing '{taskName}'.");
        }
    }

    class Program
    {
        // ... (previous delegate demo code) ...

        static void Main(string[] args)
        {
            // ... (previous delegate demo code) ...

            Console.WriteLine("\n--- Simple Event Demo ---");

            Worker myWorker = new Worker();

            // 5. Subscribe to the Event:
            // Use the '+= operator' to add event handlers.
            myWorker.TaskCompleted += OnTaskCompletedLog;      // Subscribe a static method
            myWorker.TaskCompleted += OnTaskCompletedNotifyUser; // Subscribe another static method

            // You can also subscribe using a lambda expression directly (very common!)
            myWorker.TaskCompleted += (sender, e) =>
            {
                Console.WriteLine($"  [Lambda Handler]: Event received for '{e.TaskName}'. Success: {e.Success}");
            };

            // Call the method that raises the event
            myWorker.DoWork("Data Processing", 2);
            myWorker.DoWork("Report Generation", 1);

            // 6. Unsubscribe from the Event (important for long-lived objects to prevent memory leaks)
            Console.WriteLine("\n--- Unsubscribing a listener ---");
            myWorker.TaskCompleted -= OnTaskCompletedLog; // Remove the logger

            myWorker.DoWork("Final Cleanup", 1); // Logged only by remaining handlers

            Console.WriteLine("\nPress any key to exit.");
            Console.ReadKey();
        }

        // 7. Event Handler Methods (the "Listeners" or "Subscribers")
        // These methods must match the delegate's signature (object sender, TEventArgs e).
        static void OnTaskCompletedLog(object sender, TaskCompletedEventArgs e)
        {
            Console.WriteLine($"  [Logger]: Task '{e.TaskName}' completed at {e.CompletionTime}. Message: {e.Message}");
            if (sender is Worker worker) // You can cast sender to know who raised it
            {
                Console.WriteLine($"  [Logger]: Raised by a Worker instance.");
            }
        }

        static void OnTaskCompletedNotifyUser(object sender, TaskCompletedEventArgs e)
        {
            Console.WriteLine($"  [User Notifier]: Dear User, your task '{e.TaskName}' finished {(e.Success ? "successfully" : "with errors")}!");
        }
    }
}
