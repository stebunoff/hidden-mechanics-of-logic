# Рефакторинг

## Разбораем незнакомый код
```java
import java.util.Random;

public class ComplexMultiThreadProcessing {
    private static final int SIZE = 1000000;
    private static final int THREADS = 4;
    private static final int[] data = new int[SIZE];
    
    // volatile обеспечивает видимость изменений переменной между потоками
    private static volatile int sum = 0;

    public static void main(String[] args) {
        // Класс, генерирующий случайное число
        Random random = new Random();

        // Заполняем массив случайными числами
        for (int i = 0; i < SIZE; i++) {
            data[i] = random.nextInt(100);
        }

        // Создаём потоки
        Thread[] threads = new Thread[THREADS];

        // Определяемся с размером чанков
        int chunkSize = SIZE / THREADS;

        for (int i = 0; i < THREADS; i++) {
            // Определяем начало чанка
            final int start = i * chunkSize;
            
            // Определяем конец чанка
            final int end = (i + 1) * chunkSize;

            // Передаём задачу потоку
            threads[i] = new Thread(() -> {
                // Вычисляем сумму элементов чанка
                int localSum = 0;
                for (int j = start; j < end; j++) {
                    localSum += data[j];
                }

                // synchronized защищает операцию sum += localSum от одновременного изменения несколькими потоками
                synchronized (ComplexMultiThreadProcessing.class) {
                    // Добавляем вычисленную сумму элементов чанка к общей сумме
                    sum += localSum;
                }
            });

            // Запускаем задачу
            threads[i].start();
        }

        // Главный поток дожидается завершения всех потоков перед выводом итоговой суммы
        for (int i = 0; i < THREADS; i++) {
            try {
                // Блокируем main до того, как поток threads[i] не завершит свою работу
                threads[i].join();
            } catch (InterruptedException e) {
                e.printStackTrace();
            }
        }

        // Выводим результат
        System.out.println("Sum of all elements: " + sum);
    }
}
```

## Переписываем на C#
```cs
using System;
using System.Threading;

public class ComplexMultiThreadProcessing {
    private const int Size = 1_000_000;
    private const int Threads = 4;
    private static const readonly int[] data = new int[Size];
    public static volatile int sum = 0;

    public static void Main() {
        Random random = new Random();

        for (int i = 0; i < Size; i++) {
            data[i] = random.Next(100);
        }

        Thread[] threads = new Thread[Threads];
        int chunkSize = Size / Threads;

        for (int i = 0; i < Threads; i++) {
            int start = i * chunkSize;
            int end = (i + 1) * chunkSize;

            threads[i] = new Thread(() => {
                int localSum = 0;

                for (int j = start; j < end; j++) {
                    localSum += data[j];
                }

                lock (typeof(ComplexMultiThreadProcessing)) {
                    sum += localSum;
                }
            });

            threads[i].Start()
        }

        for (int i = 0; i < Threads; i++) {
            try {
                threads[i].Join();
            } catch (ThreadInterruptedException e) {
                Console.WriteLine(e);
            }
        }

        Console.WriteLine($"Sum of all elements: {sum}");
    }
}
```

## Шаг 1: цикл с заполнением массива данными можно заменить на цепочку вызова функций
Enumerable.Range(0, Size) генерирует последовательность чисел, .Select(_ => Random.Shared.Next(100)) применяет функцию к каждому элементу последовательности.
```cs
using System;
using System.Threading;

public class ComplexMultiThreadProcessing {
    private const int Size = 1_000_000;
    private const int Threads = 4;
    public static volatile int sum = 0;

    public static void Main() {
        int[] data = Enumerable.Range(0, Size)
            .Select(_ => Random.Shared.Next(100))
            .ToArray();

        // Код ниже без изменений
    }
}
```

## Шаг 2: Заменяем алгоритм на готовые абстракции
Разбиение на чанки с контролем потоков сделает AsParallel(), WithDegreeOfParallelism() задаст степень параллелизма, Sum() просуммирует элементы.
```cs
using System;
using System.Threading;

public class ComplexMultiThreadProcessing {
    private const int Size = 1_000_000;
    private const int Threads = 4;

    public static void Main() {
        int[] data = Enumerable.Range(0, Size)
            .Select(_ => Random.Shared.Next(100))
            .ToArray();

        int sum = data.AsParallel()
            .WithDegreeOfParallelism(4)
            .Sum();

        Console.WriteLine($"Sum of all elements: {sum}");
    }
}
```
