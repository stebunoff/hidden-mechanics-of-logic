using System;
using System.Threading;

public class ThreadExample {
  private static int counter = 0;

  public static void Main(string[] args) {
    ThreadStart task = () => {
      for (int i = 0; i < 1000; i++) {
        Interlocked.Increment(ref counter);
      }
    };

    Thread thread1 = new Thread(task);
    Thread thread2 = new Thread(task);

    thread1.Start();
    thread2.Start();

    thread1.Join();
    thread2.Join();

    Console.WriteLine("Counter: " + counter);
  }
}
