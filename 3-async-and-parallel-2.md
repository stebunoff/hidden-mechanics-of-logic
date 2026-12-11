# Асинхронное программирование и многопоточность

## Events

### Задача
В графическом редакторе при изменении яркости изображения перерисовывать превью.

### Проблема
Генерация предпросмотра занимает примерно 300 миллисекунд, а пользователь за это время может изменить яркость десятки раз.

## Решение
```cs
using System.Threading;

class PreviewRenderer {
    private readonly AutoResetEvent _changed = new(false);
    private readonly ManualResetEvent _stop = new(false);

    private readonly Thread _worker;

    private int _brightness = 100;

    public PreviewRenderer() {
        _worker = new Thread(RenderLoop);
        _worker.Start();
    }

    public void SetBrightness(int brightness) {
        Volatile.Write(ref _brightness, brightness);
        _changed.Set();
    }

    private void RenderLoop() {
        WaitHandle[] handles = { _stop, _changed };

        while(true) {
            int signal = WaitHandle.WaitAny(handles);

            if (signal == 0) return;

            int brightness = Volatile.Read(ref _brightness);
            RenderImage(brightness);
        }
    }

    private void RenderImage(int brightness) {
        Console.WriteLine($"Rendering: {brightness}%");
        // Рендер изображения, который занимает много времени
    }

    public void Stop() {
        _stop.Set();
        _worker.Join();
        _changed.Dispose();
        _stop.Dispose();
    }
}
```

## Mutex

## Задача
Выполнить резервное копирование

## Проблема
Если повторно запустить приложение, то два экземпляра будут работать с одними и теми же файлами.

## Решение
```cs
using System;
using System.Threading;

using var mutex = new Mutex(false, "MyBackUpApp.SingleInstance");

bool acquired;

try {
    acquired = mutex.WaitOne(0);
} catch (AbandonedMutexException) {
    acquired = true;
}

if (!acquired) {
    Console.WriteLine("Приложение уже запущено!");
    return;
}

try {
    Console.WriteLine("Приложение успешно запущено.");
    // Резервное копирование
} finally {
    mutex.ReleaseMutex();
}
```

## 3. Semaphore

### Задача
Проверить ссылки в рекламных кампаниях.

### Проблема
Если превысить лимит одновременных обращений к серверу (пусть будет 3), он нас забанит.

### Решение
```cs
using var semaphore = new SemaphoreSlim(3, 3);
using var httpClient = new HttpClient();

async Task CheckLinkAsync(string url) {
    await semaphore.WaitAsync();

    try {
        using var response = await httpClient.GetAsync(url);
        Console.WriteLine($"{url}: {response.StatusCode}");
    } finally {
        semaphore.Release();
    }
}

var urls = new[] {
    "https://example.com/1",
    "https://example.com/2",
    "https://example.com/3",
    "https://example.com/4",
    "https://example.com/5"
};

var tasks = urls.Select(CheckLinkAsync);
await Task.WhenAll(tasks);
```

## Future / Promise

### Задача
Максимально быстро сформировать отчёт по рекламным кампаниям, когда все данные будут собраны.

### Проблема
Данные нужно получить из нескольких источников и если это делать последовательно, то ждать нужно дольше необходимого.

### Решение
```cs
Task<decimal> expensesFuture = GetExpensesAsync();
Task<int> conversionsFuture = GetConversionsAsync();
Task<decimal> revenueFuture = GetRevenueAsync();

await Task.WhenAll(
    expensesFuture,
    conversionsFuture,
    revenueFuture
);

decimal expenses = await expensesFuture;
int conversions = await conversionsFuture;
decimal revenue = await revenueFuture;

// Формирование отчёта
```

## Read-Write Locks

### Задача
Банить IP ботов при постоянном обновлении чёрного списка.

### Проблема
Читают список намного чаще, чем пишут в него.

### Решение
```cs
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading;

public class IpBanService : IDisposable {
    private readonly ReaderWriterLockSlim _lock = new();

    private readonly Dictionary<IPAddress, DateTimeOffset> = _globalBans = new();

    private readonly Dictionary<(string SiteId, IPAddress Ip), DateTimeOffset> _siteBans = new();

    public bool IsBanned(string siteId, IPAddress ip) {
        _lock.EnterReadLock();

        try {
            var now = DateTimeOffset.UtcNow;
            if (_globalBans.TryGetValue(ip, out var globalUntil) && globalUntil > now) {
                return true;
            }

            if (_siteBans.TryGetValue((siteId, ip), out var siteUntil) && siteUntil > now) {
                return true;
            }

            return false;
        } finally {
            _lock.ExitReadLock();
        }
    }

    public void BanGlobally(IPAddress ip, TimeSpan duration) {
        _lock.EnterWriteLock();

        try {
            _globalBans[ip] = DateTimeOffset.UtcNow + duration;
        } finally {
            _lock.ExitWriteLock();
        }
    }

    public void UnbanGlobally(IPAddress ip) {
        _lock.EnterWriteLock();

        try {
            _globalBans.Remove(ip);
        } finally {
            _lock.ExitWriteLock();
        }
    }

    public void BanForSite(string siteId, IPAddress ip, TimeSpan duration) {
        _lock.EnterWriteLock();

        try {
            _siteBans[(siteId, ip)] = DateTimeOffset.UtcNow + duration;
        } finally {
            _lock.ExitWriteLock();
        }
    }

    public void Dispose()
    {
        _lock.Dispose();
    }
}
```

