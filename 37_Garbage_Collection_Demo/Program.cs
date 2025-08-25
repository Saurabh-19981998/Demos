using System.Text;

namespace _37_Garbage_Collection_Demo
{
    class MyDisposableObject : IDisposable
    {
        public string Name { get; set; }
        private bool disposed = false;

        public MyDisposableObject(string name)
        {
            Name = name;
            Console.WriteLine($"Object '{Name}' created.");
        }

        // Finalizer (destructor) - Called by GC before reclaiming memory
        ~MyDisposableObject()
        {
            if (!disposed)
            {
                Console.WriteLine($"Finalizer for '{Name}' called by GC.");
            }
            // IMPORTANT: Do NOT call Dispose() here in typical scenarios.
            // This is for unmanaged resources, not managed.
        }

        // IDisposable interface for deterministic cleanup of unmanaged resources
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this); // Tell GC not to call the finalizer
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposed)
            {
                if (disposing)
                {
                    // Dispose managed state (release managed objects)
                    Console.WriteLine($"Object '{Name}' (managed) explicitly disposed.");
                }
                // Free unmanaged resources (e.g., file handles, network connections)
                Console.WriteLine($"Object '{Name}' (unmanaged) resource cleaned up.");
                disposed = true;
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Start of Program ---");

            // Example 1: Object goes out of scope
            CreateAndLoseReference();

            // Example 2: Explicitly disposing and making object eligible for GC
            using (MyDisposableObject obj3 = new MyDisposableObject("Object 3 - Using Block"))
            {
                // obj3 is in scope
                Console.WriteLine($"Inside using block with {obj3.Name}");
            } // obj3.Dispose() is called automatically here, then obj3 becomes eligible for GC

            // Example 3: Creating many objects to force GC pressure
            Console.WriteLine("\nCreating many objects to trigger GC...");
            for (int i = 0; i < 50000; i++) // Create enough objects to potentially trigger GC
            {
                StringBuilder sb = new StringBuilder(); // These are short-lived Gen 0 objects
                sb.Append("Some data " + i);
            }
            Console.WriteLine("Finished creating many objects.");


            // Explicitly requesting GC (rarely needed in production code)
            Console.WriteLine("\nManually requesting GC.Collect()...");
            GC.Collect(); // Forces a full garbage collection across all generations
            GC.WaitForPendingFinalizers(); // Waits for finalizers to complete
            Console.WriteLine("Manual GC.Collect() completed.");

            Console.WriteLine("\n--- End of Program ---");
            Console.ReadKey(); // Keep console open to observe output
        }

        static void CreateAndLoseReference()
        {
            MyDisposableObject obj1 = new MyDisposableObject("Object 1 - Lost Reference");
            // obj1 is now out of scope as the method ends, making it eligible for GC
            Console.WriteLine("Reference to Object 1 lost after method execution.");

            MyDisposableObject obj2 = new MyDisposableObject("Object 2 - Nullified");
            Console.WriteLine($"Object '{obj2.Name}' created. Setting reference to null.");
            obj2 = null; // Setting reference to null makes it eligible for GC immediately
        }
    }
}
