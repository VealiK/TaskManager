using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;

namespace TaskManager_Example
{
    // =========================================================================
    // [Лекция 2 — Интерфейсы и SOLID (ISP — Принцип разделения интерфейсов)]:
    // Репозиторий разделён на узкие интерфейсы чтения (ITaskReader) и записи
    // (ITaskWriter). Классы статистики и отчётов зависят только от ITaskReader.
    // =========================================================================
    public interface ITaskReader
    {
        ITaskIterator<TaskItem> CreateIterator();
        int Count { get; }
    }

    public interface ITaskWriter
    {
        void Add(TaskItem task);
        bool Remove(TaskItem task);
    }

    // Subject для паттерна Proxy (объединяет чтение и запись)
    public interface ITaskRepository : ITaskReader, ITaskWriter
    {
    }

    // =========================================================================
    // [Лекция 5 — Паттерн Proxy (Прокси)]:
    // RealSubject — реальное хранилище задач в памяти.
    // [Лекция 2 — SRP]: отвечает исключительно за хранение списка задач.
    // =========================================================================
    public class InMemoryTaskRepository : ITaskRepository
    {
        private readonly List<TaskItem> _tasks = new List<TaskItem>();

        public int Count { get { return _tasks.Count; } }

        public void Add(TaskItem task)
        {
            _tasks.Add(task);
        }

        public bool Remove(TaskItem task)
        {
            return _tasks.Remove(task);
        }

        public ITaskIterator<TaskItem> CreateIterator()
        {
            return new TaskListIterator(_tasks);
        }
    }

    // =========================================================================
    // [Лекция 5 — Паттерн Proxy (Прокси)]:
    // Суррогатный объект-заместитель, контролирующий доступ к реальному
    // хранилищу: удаление задачи разрешено только при активном режиме админа
    // (состояние берётся из Singleton AppConfig).
    // =========================================================================
    public class ProtectedTaskRepositoryProxy : ITaskRepository
    {
        private readonly InMemoryTaskRepository _realRepository;
        private readonly ILogger _logger;

        public ProtectedTaskRepositoryProxy(InMemoryTaskRepository realRepository, ILogger logger)
        {
            _realRepository = realRepository;
            _logger = logger;
        }

        public int Count { get { return _realRepository.Count; } }

        public void Add(TaskItem task)
        {
            _realRepository.Add(task);
        }

        public bool Remove(TaskItem task)
        {
            // Контроль доступа на уровне Proxy
            if (!AppConfig.GetInstance().IsAdminMode)
            {
                _logger.Log($"[PROXY ОТКАЗ] Нет прав на удаление задачи «{task.Name}»");
                return false;
            }

            return _realRepository.Remove(task);
        }

        public ITaskIterator<TaskItem> CreateIterator()
        {
            return _realRepository.CreateIterator();
        }
    }

    // =========================================================================
    // [Лекция 5 — Паттерн Adapter (Адаптер)]:
    // Целевой интерфейс Target (ILogger), ожидаемый нашим приложением,
    // и адаптируемый внешний класс Adaptee (LegacyAuditSystem) с несовместимой
    // сигнатурой метода WriteAuditRecord(severity, payload).
    // =========================================================================

    // Target (целевой интерфейс)
    public interface ILogger
    {
        void Log(string message);
    }

    // Adaptee (имитация внешней библиотеки аудита с несовместимым интерфейсом)
    public class LegacyAuditSystem
    {
        private readonly Action<string> _outputCallback;

        public LegacyAuditSystem(Action<string> outputCallback)
        {
            _outputCallback = outputCallback;
        }

        public void WriteAuditRecord(string severity, string rawPayload)
        {
            string formatted = $"[{DateTime.Now:HH:mm:ss}] [{severity}] {rawPayload}";
            _outputCallback?.Invoke(formatted);
        }
    }

    // Adapter (преобразует вызов ILogger.Log в формат LegacyAuditSystem)
    public class AuditLoggerAdapter : ILogger
    {
        private readonly LegacyAuditSystem _legacySystem;

        public AuditLoggerAdapter(LegacyAuditSystem legacySystem)
        {
            _legacySystem = legacySystem;
        }

        public void Log(string message)
        {
            _legacySystem.WriteAuditRecord("AUDIT", message);
        }
    }

    // =========================================================================
    // [Лекция 5 — Паттерн Bridge (Мост)]:
    // Разделяет абстракцию отчёта (ShortTaskReport / DetailedTaskReport)
    // и способ его вывода (MessageBoxReportDevice / LogListReportDevice)
    // на две независимые иерархии.
    // =========================================================================

    // Implementor (интерфейс реализации устройства вывода)
    public interface IReportDevice
    {
        void Print(string reportTitle, string content);
    }

    // ConcreteImplementor 1: вывод в диалоговое окно
    public class MessageBoxReportDevice : IReportDevice
    {
        public void Print(string reportTitle, string content)
        {
            MessageBox.Show(content, reportTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    // ConcreteImplementor 2: вывод в список логов (через делегат, не привязываясь к форме)
    public class LogListReportDevice : IReportDevice
    {
        private readonly Action<string> _appendLine;

        public LogListReportDevice(Action<string> appendLine)
        {
            _appendLine = appendLine;
        }

        public void Print(string reportTitle, string content)
        {
            _appendLine($"=== {reportTitle} ===");
            string[] lines = content.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string line in lines)
            {
                _appendLine("  " + line);
            }
            _appendLine("======================");
        }
    }

    // Abstraction (базовая абстракция отчёта, хранит ссылку на IReportDevice)
    public abstract class TaskReport
    {
        protected readonly IReportDevice _device;

        protected TaskReport(IReportDevice device)
        {
            _device = device;
        }

        public abstract void Render(ITaskReader reader);
    }

    // RefinedAbstraction 1: краткий отчёт
    public class ShortTaskReport : TaskReport
    {
        public ShortTaskReport(IReportDevice device) : base(device) { }

        public override void Render(ITaskReader reader)
        {
            int total = 0;
            int done = 0;
            int prioritySum = 0;

            ITaskIterator<TaskItem> iterator = reader.CreateIterator();
            while (iterator.HasNext())
            {
                TaskItem t = iterator.Next();
                total++;
                if (t.IsDone) done++;
                prioritySum += t.Priority;
            }

            double avg = total > 0 ? Math.Round((double)prioritySum / total, 2) : 0;
            string body =
                $"Всего активных в списке: {total}{Environment.NewLine}" +
                $"Выполнено: {done}, Осталось: {total - done}{Environment.NewLine}" +
                $"Средний приоритет: {avg}{Environment.NewLine}" +
                TaskItem.GetCreatedSummary();

            _device.Print("Краткий отчёт по задачам", body);
        }
    }

    // RefinedAbstraction 2: подробный отчёт
    public class DetailedTaskReport : TaskReport
    {
        public DetailedTaskReport(IReportDevice device) : base(device) { }

        public override void Render(ITaskReader reader)
        {
            StringBuilder sb = new StringBuilder();
            ITaskIterator<TaskItem> iterator = reader.CreateIterator();
            int index = 1;

            while (iterator.HasNext())
            {
                TaskItem t = iterator.Next();
                sb.AppendLine($"{index++}. {t} | Создана: {t.CreatedAt:HH:mm:ss} | {t.Metadata.Note}");
            }

            if (sb.Length == 0)
                sb.AppendLine("Список задач пуст.");

            _device.Print("Подробный отчёт по задачам", sb.ToString());
        }
    }

    // =========================================================================
    // [Лекция 2 — SOLID (SRP, ISP, DIP)]:
    // Отдельный класс расчёта статистики. Зависит только от ITaskReader (ISP/DIP)
    // и использует Iterator для обхода задач.
    // =========================================================================
    public class TaskStatisticsCalculator
    {
        public string BuildStatsText(ITaskReader reader)
        {
            int total = 0;
            int doneCount = 0;
            int prioritySum = 0;
            int[] priorityCounts = new int[5];

            ITaskIterator<TaskItem> iterator = reader.CreateIterator();
            while (iterator.HasNext())
            {
                TaskItem t = iterator.Next();
                total++;
                if (t.IsDone) doneCount++;
                prioritySum += t.Priority;
                priorityCounts[t.Priority - 1]++;
            }

            double avgPriority = total > 0 ? (double)prioritySum / total : 0;
            double donePercent = total > 0 ? doneCount * 100.0 / total : 0;

            return $"Всего задач: {total} | Выполнено: {doneCount} | Осталось: {total - doneCount}" +
                   $" | Процент: {Math.Round(donePercent, 2)}% | Средний приоритет: {Math.Round(avgPriority, 2)}" +
                   $"\nПриоритеты: 1 — {priorityCounts[0]}, 2 — {priorityCounts[1]}, 3 — {priorityCounts[2]}, 4 — {priorityCounts[3]}, 5 — {priorityCounts[4]}" +
                   $" | {TaskItem.GetCreatedSummary()}";
        }
    }

    // =========================================================================
    // [Лекция 2 — SRP]:
    // Отдельный издатель событий (исправленный и очищенный наследник TaskManger).
    // =========================================================================
    public class TaskEventNotifier
    {
        public event EventHandler<TaskEventArgs> TaskChanged;

        public void Send(TaskItem task, string action)
        {
            TaskChanged?.Invoke(this, new TaskEventArgs(task, action));
        }
    }
}