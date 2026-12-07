using System;

namespace TaskManager_Example
{
    // =========================================================================
    // [Лекция 2 — Классы, объекты и Композиция]:
    // Отдельный класс метаданных, который входит в состав TaskItem по принципу
    // «часть–целое» (композиция) вместо раздувания иерархии наследования.
    // =========================================================================
    public class TaskMetadata
    {
        public string Category { get; private set; }
        public DateTime? Deadline { get; private set; }
        public string Note { get; private set; }

        public TaskMetadata(string category, DateTime? deadline, string note)
        {
            Category = string.IsNullOrWhiteSpace(category) ? "Общее" : category;
            Deadline = deadline;
            Note = note ?? string.Empty;
        }
    }

    // =========================================================================
    // [Лекция 2 — Абстрактный класс, Инкапсуляция, Статические члены, Полиморфизм]:
    // Базовый абстрактный класс задачи. Нельзя создать «абстрактную задачу» напрямую —
    // наследники обязаны реализовать метод GetTaskBadge().
    // =========================================================================
    public abstract class TaskItem
    {
        // [Лекция 2 — Статическое поле]:
        // Принадлежит самому классу TaskItem, а не конкретному объекту —
        // хранит общее число созданных за сессию задач.
        public static int TotalCreatedCount { get; private set; }

        // Текущий стиль отображения статуса (задаётся через Abstract Factory — Лекция 3)
        public static ITaskStatusStyle CurrentStatusStyle { get; set; } = new LightStatusStyle();

        // [Лекция 2 — Статический метод]:
        // Вызывается через имя класса TaskItem.GetCreatedSummary(), без создания объекта.
        public static string GetCreatedSummary()
        {
            return $"Создано за сессию: {TotalCreatedCount}";
        }

        // [Лекция 2 — Инкапсуляция]:
        // Внутренние поля скрыты (private), доступ и валидация — только через свойства и методы.
        private string _name;
        private int _priority;
        private bool _isDone;

        public int Id { get; private set; }

        public string Name
        {
            get { return _name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Название задачи не может быть пустым.");
                _name = value.Trim();
            }
        }

        public int Priority
        {
            get { return _priority; }
            set
            {
                // Контроль инварианта: приоритет всегда в пределах 1..5
                if (value < 1) _priority = 1;
                else if (value > 5) _priority = 5;
                else _priority = value;
            }
        }

        public bool IsDone
        {
            get { return _isDone; }
            protected set { _isDone = value; }
        }

        public DateTime CreatedAt { get; private set; }

        // [Лекция 2 — Композиция]:
        // Объект TaskItem владеет объектом TaskMetadata как своей составной частью.
        public TaskMetadata Metadata { get; private set; }

        // [Лекция 2 — Конструктор]:
        // Инициализирует базовое состояние экземпляра и увеличивает статический счётчик.
        protected TaskItem(string name, int priority)
        {
            Name = name;
            Priority = priority;
            IsDone = false;
            CreatedAt = DateTime.Now;
            Metadata = new TaskMetadata("Общее", null, string.Empty);
            TotalCreatedCount++;
        }

        public void AssignId(int id)
        {
            if (id <= 0)
                throw new ArgumentOutOfRangeException(nameof(id), "ID должен быть положительным.");
            Id = id;
        }

        public void AttachMetadata(TaskMetadata metadata)
        {
            if (metadata != null)
                Metadata = metadata;
        }

        // Инкапсулированное изменение статуса задачи
        public virtual void ChangeIsDone()
        {
            IsDone = !IsDone;
        }

        // [Лекция 2 — Абстрактный метод]:
        // Задаёт обязательный контракт: каждый наследник обязан вернуть свой текстовый бейдж.
        public abstract string GetTaskBadge();

        // [Лекция 2 — Полиморфизм (virtual)]:
        // Наследники могут переопределить этот метод, чтобы добавить специфичные детали.
        public virtual string GetDisplayDetails()
        {
            return string.IsNullOrEmpty(Metadata.Category)
                ? string.Empty
                : $"({Metadata.Category})";
        }

        // Полиморфный ToString(): вызывает переопределённые методы наследников
        public override string ToString()
        {
            string status = CurrentStatusStyle.FormatStatus(IsDone);
            string details = GetDisplayDetails();
            string suffix = string.IsNullOrEmpty(details) ? string.Empty : " " + details;
            return $"{status} #{Id} {GetTaskBadge()} [П:{Priority}] {Name}{suffix}";
        }
    }

    // =========================================================================
    // [Лекция 2 — Наследование, Полиморфизм и SOLID (LSP — Принцип подстановки Лисков)]:
    // Все три подкласса расширяют TaskItem и полностью соблюдают его поведенческий
    // контракт: любой из них можно подставить вместо TaskItem без поломки логики.
    // =========================================================================

    public class SimpleTaskItem : TaskItem
    {
        public SimpleTaskItem(string name, int priority) : base(name, priority) { }

        public override string GetTaskBadge()
        {
            return "[Обычная]";
        }
    }

    public class UrgentTaskItem : TaskItem
    {
        public UrgentTaskItem(string name, int priority)
            : base(name, Math.Max(priority, 4)) // Срочная задача имеет приоритет не ниже 4 (в рамках контракта 1..5)
        { }

        public override string GetTaskBadge()
        {
            return "[СРОЧНО]";
        }

        public override string GetDisplayDetails()
        {
            string deadlineText = Metadata.Deadline.HasValue
                ? $"до {Metadata.Deadline.Value:dd.MM HH:mm}"
                : "немедленно";
            return $"({Metadata.Category}, {deadlineText})";
        }
    }

    public class RecurringTaskItem : TaskItem
    {
        public string RepeatInterval { get; private set; }

        public RecurringTaskItem(string name, int priority, string repeatInterval = "Еженедельно")
            : base(name, priority)
        {
            RepeatInterval = repeatInterval;
        }

        public override string GetTaskBadge()
        {
            return "[Повтор]";
        }

        public override string GetDisplayDetails()
        {
            return $"({Metadata.Category}, {RepeatInterval})";
        }
    }

    // Аргументы события изменения задачи
    public class TaskEventArgs : EventArgs
    {
        public TaskItem Task { get; private set; }
        public string Action { get; private set; }

        public TaskEventArgs(TaskItem task, string action)
        {
            Task = task;
            Action = action;
        }
    }
}