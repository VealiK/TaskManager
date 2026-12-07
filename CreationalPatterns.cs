using System;
using System.Drawing;

namespace TaskManager_Example
{
    // =========================================================================
    // [Лекция 3 — Паттерн Singleton (Одиночка)]:
    // Гарантирует существование ровно одного экземпляра конфигурации приложения
    // и предоставляет глобальную точку доступа AppConfig.GetInstance().
    // =========================================================================
    public sealed class AppConfig
    {
        private static AppConfig _instance;
        private static readonly object _syncLock = new object();

        private int _nextTaskId = 1;

        // Глобальный флаг прав администратора (используется в Proxy — Лекция 5)
        public bool IsAdminMode { get; set; }

        // Приватный конструктор запрещает создание экземпляров извне через new
        private AppConfig()
        {
            IsAdminMode = true;
        }

        // Статическая точка доступа с потокобезопасной отложенной инициализацией
        public static AppConfig GetInstance()
        {
            if (_instance == null)
            {
                lock (_syncLock)
                {
                    if (_instance == null)
                        _instance = new AppConfig();
                }
            }
            return _instance;
        }

        public int GetNextTaskId()
        {
            return _nextTaskId++;
        }
    }

    // =========================================================================
    // [Лекция 3 — Паттерн Factory Method (Фабричный метод)] + [Лекция 2 — OCP]:
    // Абстрактный создатель определяет фабричный метод CreateTask(), а выбор
    // конкретного класса задачи делегируется подклассам-фабрикам.
    // =========================================================================
    public abstract class TaskCreator
    {
        // Фабричный метод
        public abstract TaskItem CreateTask(string name, int priority);

        // Общая операция создателя, использующая фабричный метод
        public TaskItem CreateInitializedTask(string name, int priority)
        {
            TaskItem task = CreateTask(name, priority);
            task.AssignId(AppConfig.GetInstance().GetNextTaskId());
            return task;
        }
    }

    public class SimpleTaskCreator : TaskCreator
    {
        public override TaskItem CreateTask(string name, int priority)
        {
            return new SimpleTaskItem(name, priority);
        }
    }

    public class UrgentTaskCreator : TaskCreator
    {
        public override TaskItem CreateTask(string name, int priority)
        {
            return new UrgentTaskItem(name, priority);
        }
    }

    public class RecurringTaskCreator : TaskCreator
    {
        public override TaskItem CreateTask(string name, int priority)
        {
            return new RecurringTaskItem(name, priority, "Каждую неделю");
        }
    }

    // =========================================================================
    // [Лекция 3 — Паттерн Builder (Строитель)]:
    // Разделяет поэтапное конструирование сложного объекта TaskItem (основа,
    // метаданные, дедлайн, примечание) на независимые шаги через Builder и Director.
    // =========================================================================
    public interface ITaskBuilder
    {
        void Reset(TaskCreator creator, string name, int priority);
        void BuildCategory(string category);
        void BuildDeadline(DateTime? deadline);
        void BuildNote(string note);
        TaskItem GetResult();
    }

    public class DetailedTaskBuilder : ITaskBuilder
    {
        private TaskItem _task;
        private string _category;
        private DateTime? _deadline;
        private string _note;

        public void Reset(TaskCreator creator, string name, int priority)
        {
            // Используем фабричный метод для создания нужного типа объекта
            _task = creator.CreateInitializedTask(name, priority);
            _category = "Общее";
            _deadline = null;
            _note = string.Empty;
        }

        public void BuildCategory(string category)
        {
            _category = category;
        }

        public void BuildDeadline(DateTime? deadline)
        {
            _deadline = deadline;
        }

        public void BuildNote(string note)
        {
            _note = note;
        }

        public TaskItem GetResult()
        {
            _task.AttachMetadata(new TaskMetadata(_category, _deadline, _note));
            return _task;
        }
    }

    // Директор (Director) инкапсулирует порядок шагов сборки под разные сценарии
    public class TaskDirector
    {
        private readonly ITaskBuilder _builder;

        public TaskDirector(ITaskBuilder builder)
        {
            _builder = builder;
        }

        public TaskItem ConstructTask(TaskCreator creator, string name, int priority, bool isUrgent)
        {
            _builder.Reset(creator, name, priority);
            _builder.BuildCategory(isUrgent ? "Горящие дела" : "Плановые");
            _builder.BuildDeadline(isUrgent ? DateTime.Now.AddHours(24) : (DateTime?)null);
            _builder.BuildNote($"Собрано через TaskDirector в {DateTime.Now:HH:mm:ss}");
            return _builder.GetResult();
        }
    }

    // =========================================================================
    // [Лекция 3 — Паттерн Abstract Factory (Абстрактная фабрика)]:
    // Создаёт семейство взаимосвязанных продуктов для оформления интерфейса:
    // 1) IThemePalette (цветовая палитра элементов формы)
    // 2) ITaskStatusStyle (согласованный стиль отображения статуса задач)
    // Позволяет добавить новую тему без изменения кода формы (OCP).
    // =========================================================================

    // Интерфейс продукта A: цветовая палитра
    public interface IThemePalette
    {
        Color FormBackColor { get; }
        Color ControlBackColor { get; }
        Color TextColor { get; }
        Color ButtonBackColor { get; }
    }

    // Интерфейс продукта B: стиль маркера статуса задачи
    public interface ITaskStatusStyle
    {
        string FormatStatus(bool isDone);
    }

    // Конкретные продукты для светлой темы
    public class LightThemePalette : IThemePalette
    {
        public Color FormBackColor { get { return SystemColors.Control; } }
        public Color ControlBackColor { get { return Color.White; } }
        public Color TextColor { get { return Color.Black; } }
        public Color ButtonBackColor { get { return SystemColors.ControlLight; } }
    }

    public class LightStatusStyle : ITaskStatusStyle
    {
        public string FormatStatus(bool isDone)
        {
            return isDone ? "[V]" : "[ ]";
        }
    }

    // Конкретные продукты для тёмной темы
    public class DarkThemePalette : IThemePalette
    {
        public Color FormBackColor { get { return Color.FromArgb(32, 34, 37); } }
        public Color ControlBackColor { get { return Color.FromArgb(47, 49, 54); } }
        public Color TextColor { get { return Color.FromArgb(235, 235, 235); } }
        public Color ButtonBackColor { get { return Color.FromArgb(64, 68, 75); } }
    }

    public class DarkStatusStyle : ITaskStatusStyle
    {
        public string FormatStatus(bool isDone)
        {
            return isDone ? "[★]" : "[☆]";
        }
    }

    // Интерфейс Абстрактной фабрики
    public interface IUiThemeFactory
    {
        IThemePalette CreatePalette();
        ITaskStatusStyle CreateStatusStyle();
    }

    // Конкретная фабрика 1: Светлая тема
    public class LightThemeFactory : IUiThemeFactory
    {
        public IThemePalette CreatePalette() { return new LightThemePalette(); }
        public ITaskStatusStyle CreateStatusStyle() { return new LightStatusStyle(); }
    }

    // Конкретная фабрика 2: Тёмная тема
    public class DarkThemeFactory : IUiThemeFactory
    {
        public IThemePalette CreatePalette() { return new DarkThemePalette(); }
        public ITaskStatusStyle CreateStatusStyle() { return new DarkStatusStyle(); }
    }
}