using System;
using System.Collections.Generic;
using System.Linq;

namespace TaskManager_Example
{
    // =========================================================================
    // [Лекция 4 — Паттерн Iterator (Итератор)]:
    // Предоставляет последовательный доступ к элементам коллекции задач
    // через HasNext() / Next(), скрывая внутренний способ хранения элементов.
    // =========================================================================
    public interface ITaskIterator<T>
    {
        bool HasNext();
        T Next();
    }

    public class TaskListIterator : ITaskIterator<TaskItem>
    {
        private readonly List<TaskItem> _items;
        private int _position;

        public TaskListIterator(List<TaskItem> items)
        {
            // Делаем снимок ссылок, чтобы обход был безопасным
            _items = new List<TaskItem>(items);
            _position = 0;
        }

        public bool HasNext()
        {
            return _position < _items.Count;
        }

        public TaskItem Next()
        {
            if (HasNext())
                return _items[_position++];

            throw new InvalidOperationException("Элементы в итераторе закончились.");
        }
    }

    // =========================================================================
    // [Лекция 4 — Паттерн Strategy (Стратегия)] + [Лекция 2 — OCP]:
    // Семейства взаимозаменяемых алгоритмов фильтрации и сортировки задач,
    // инкапсулированных за интерфейсами ITaskFilterStrategy и ITaskSortStrategy.
    // =========================================================================

    // Интерфейс стратегии фильтрации
    public interface ITaskFilterStrategy
    {
        bool Matches(TaskItem task);
    }

    public class AllTasksFilterStrategy : ITaskFilterStrategy
    {
        public bool Matches(TaskItem task) { return true; }
    }

    public class DoneTasksFilterStrategy : ITaskFilterStrategy
    {
        public bool Matches(TaskItem task) { return task.IsDone; }
    }

    public class NotDoneTasksFilterStrategy : ITaskFilterStrategy
    {
        public bool Matches(TaskItem task) { return !task.IsDone; }
    }

    public class HighPriorityFilterStrategy : ITaskFilterStrategy
    {
        public bool Matches(TaskItem task) { return task.Priority >= 4; }
    }

    public class Priority3NotDoneFilterStrategy : ITaskFilterStrategy
    {
        public bool Matches(TaskItem task) { return task.Priority >= 3 && !task.IsDone; }
    }

    // Интерфейс стратегии сортировки
    public interface ITaskSortStrategy
    {
        List<TaskItem> Sort(List<TaskItem> tasks);
    }

    public class StatusAndPrioritySortStrategy : ITaskSortStrategy
    {
        public List<TaskItem> Sort(List<TaskItem> tasks)
        {
            return tasks.OrderBy(t => t.IsDone).ThenByDescending(t => t.Priority).ToList();
        }
    }

    public class CreatedDateSortStrategy : ITaskSortStrategy
    {
        public List<TaskItem> Sort(List<TaskItem> tasks)
        {
            return tasks.OrderBy(t => t.CreatedAt).ThenByDescending(t => t.Priority).ToList();
        }
    }

    public class NameSortStrategy : ITaskSortStrategy
    {
        public List<TaskItem> Sort(List<TaskItem> tasks)
        {
            return tasks.OrderBy(t => t.Name, StringComparer.OrdinalIgnoreCase).ToList();
        }
    }

    // Контекст (Context) паттерна Strategy:
    // Применяет текущие стратегии фильтрации и сортировки, используя Iterator.
    public class TaskViewProcessor
    {
        private ITaskFilterStrategy _filterStrategy;
        private ITaskSortStrategy _sortStrategy;

        public TaskViewProcessor(ITaskFilterStrategy filterStrategy, ITaskSortStrategy sortStrategy)
        {
            _filterStrategy = filterStrategy;
            _sortStrategy = sortStrategy;
        }

        public void SetFilterStrategy(ITaskFilterStrategy strategy)
        {
            _filterStrategy = strategy;
        }

        public void SetSortStrategy(ITaskSortStrategy strategy)
        {
            _sortStrategy = strategy;
        }

        // [Лекция 2 — DIP, ISP]: зависит только от интерфейса чтения ITaskReader
        public List<TaskItem> Process(ITaskReader reader)
        {
            List<TaskItem> filtered = new List<TaskItem>();

            // [Лекция 4 — Использование Iterator]: последовательный обход коллекции
            ITaskIterator<TaskItem> iterator = reader.CreateIterator();
            while (iterator.HasNext())
            {
                TaskItem current = iterator.Next();
                if (_filterStrategy.Matches(current))
                    filtered.Add(current);
            }

            return _sortStrategy.Sort(filtered);
        }
    }

    // =========================================================================
    // [Лекция 4 — Паттерн Chain of Responsibility (Цепочка обязанностей)]:
    // Запрос на действие с задачей (Add / ToggleDone / Delete) передаётся по
    // цепочке обработчиков; каждый либо обрабатывает свой тип, либо передаёт дальше.
    // =========================================================================
    public enum TaskRequestType
    {
        Add,
        ToggleDone,
        Delete
    }

    public class TaskRequest
    {
        public TaskRequestType Type { get; private set; }
        public TaskItem Task { get; private set; }
        public bool Success { get; set; }
        public string ResultMessage { get; set; }

        public TaskRequest(TaskRequestType type, TaskItem task)
        {
            Type = type;
            Task = task;
            Success = false;
            ResultMessage = string.Empty;
        }
    }

    public interface ITaskRequestHandler
    {
        ITaskRequestHandler SetNextHandler(ITaskRequestHandler nextHandler);
        void HandleRequest(TaskRequest request);
    }

    public abstract class BaseTaskRequestHandler : ITaskRequestHandler
    {
        private ITaskRequestHandler _nextHandler;

        public ITaskRequestHandler SetNextHandler(ITaskRequestHandler nextHandler)
        {
            _nextHandler = nextHandler;
            return nextHandler;
        }

        public virtual void HandleRequest(TaskRequest request)
        {
            if (_nextHandler != null)
            {
                _nextHandler.HandleRequest(request);
            }
            else
            {
                request.Success = false;
                request.ResultMessage = "Обработчик для запроса не найден.";
            }
        }
    }

    // Обработчик 1: добавление задачи
    public class AddTaskRequestHandler : BaseTaskRequestHandler
    {
        private readonly ITaskWriter _writer;
        private readonly TaskEventNotifier _notifier;

        public AddTaskRequestHandler(ITaskWriter writer, TaskEventNotifier notifier)
        {
            _writer = writer;
            _notifier = notifier;
        }

        public override void HandleRequest(TaskRequest request)
        {
            if (request.Type == TaskRequestType.Add)
            {
                _writer.Add(request.Task);
                request.Success = true;
                request.ResultMessage = "Добавлена";
                _notifier.Send(request.Task, request.ResultMessage);
            }
            else
            {
                base.HandleRequest(request);
            }
        }
    }

    // Обработчик 2: переключение статуса выполнения
    public class ToggleDoneRequestHandler : BaseTaskRequestHandler
    {
        private readonly TaskEventNotifier _notifier;

        public ToggleDoneRequestHandler(TaskEventNotifier notifier)
        {
            _notifier = notifier;
        }

        public override void HandleRequest(TaskRequest request)
        {
            if (request.Type == TaskRequestType.ToggleDone)
            {
                request.Task.ChangeIsDone();
                request.Success = true;
                request.ResultMessage = request.Task.IsDone
                    ? "Выполнена"
                    : "Отмечена невыполненной";
                _notifier.Send(request.Task, request.ResultMessage);
            }
            else
            {
                base.HandleRequest(request);
            }
        }
    }

    // Обработчик 3: удаление задачи (работает через ITaskWriter — сюда подключён Proxy)
    public class DeleteTaskRequestHandler : BaseTaskRequestHandler
    {
        private readonly ITaskWriter _writer;
        private readonly TaskEventNotifier _notifier;

        public DeleteTaskRequestHandler(ITaskWriter writer, TaskEventNotifier notifier)
        {
            _writer = writer;
            _notifier = notifier;
        }

        public override void HandleRequest(TaskRequest request)
        {
            if (request.Type == TaskRequestType.Delete)
            {
                bool removed = _writer.Remove(request.Task);
                request.Success = removed;
                if (removed)
                {
                    request.ResultMessage = "Удалена";
                    _notifier.Send(request.Task, request.ResultMessage);
                }
                else
                {
                    request.ResultMessage = "Удаление запрещено прокси: включите режим администратора!";
                }
            }
            else
            {
                base.HandleRequest(request);
            }
        }
    }
}