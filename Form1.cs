
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace TaskManager_Example
{
    // =========================================================================
    // [Лекция 2 — SRP и DIP]:
    // Форма отвечает только за взаимодействие с пользователем (UI), делегируя
    // хранение, фильтрацию, валидацию прав, логирование и отчёты абстракциям.
    // =========================================================================
    public partial class Form1 : Form
    {
        // [Лекция 2 — Композиция и DIP]: зависимости описаны через интерфейсы
        private readonly ITaskRepository _repository;
        private readonly ILogger _logger;
        private readonly TaskEventNotifier _notifier;
        private readonly TaskViewProcessor _viewProcessor;
        private readonly TaskStatisticsCalculator _statsCalculator;
        private readonly ITaskRequestHandler _requestChain;
        private readonly TaskDirector _taskDirector;

        public Form1()
        {
            InitializeComponent();

            // [Лекция 5 — Adapter]: подключаем внешний LegacyAuditSystem через адаптер ILogger
            LegacyAuditSystem legacyAudit = new LegacyAuditSystem(line => LB_Log.Items.Add(line));
            _logger = new AuditLoggerAdapter(legacyAudit);

            // [Лекция 5 — Proxy]: оборачиваем реальный репозиторий в защитный прокси
            InMemoryTaskRepository realRepository = new InMemoryTaskRepository();
            _repository = new ProtectedTaskRepositoryProxy(realRepository, _logger);

            // [Лекция 2 — SRP]: отдельные сервисы уведомлений и статистики
            _notifier = new TaskEventNotifier();
            _statsCalculator = new TaskStatisticsCalculator();

            // [Лекция 3 — Builder]: сборщик и директор задач
            _taskDirector = new TaskDirector(new DetailedTaskBuilder());

            // [Лекция 4 — Strategy]: контекст с начальными стратегиями фильтрации и сортировки
            _viewProcessor = new TaskViewProcessor(
                new AllTasksFilterStrategy(),
                new StatusAndPrioritySortStrategy());

            // [Лекция 4 — Chain of Responsibility]: собираем цепочку обработчиков запросов
            ITaskRequestHandler addHandler = new AddTaskRequestHandler(_repository, _notifier);
            ITaskRequestHandler toggleHandler = new ToggleDoneRequestHandler(_notifier);
            ITaskRequestHandler deleteHandler = new DeleteTaskRequestHandler(_repository, _notifier);
            addHandler.SetNextHandler(toggleHandler).SetNextHandler(deleteHandler);
            _requestChain = addHandler;

            // Подписка на события изменения задач
            _notifier.TaskChanged += LogTask;
            _notifier.TaskChanged += LogStatus;
            _notifier.TaskChanged += UpdStats;

            // Заполнение выпадающих списков UI
            comboBoxFilter.Items.AddRange(new object[]
            {
                "Все задачи",
                "Выполненные",
                "Невыполненные",
                "Высокий приоритет (>= 4)",
                "Невыполненные с приоритетом >= 3"
            });
            comboBoxFilter.SelectedIndex = 0;

            comboBoxTaskType.Items.AddRange(new object[]
            {
                "Обычная",
                "Срочная",
                "Повторяющаяся"
            });
            comboBoxTaskType.SelectedIndex = 0;

            comboBoxSort.Items.AddRange(new object[]
            {
                "Статус и приоритет",
                "По дате создания",
                "По названию (А–Я)"
            });
            comboBoxSort.SelectedIndex = 0;

            comboBoxTheme.Items.AddRange(new object[]
            {
                "Светлая тема",
                "Тёмная тема"
            });
            comboBoxTheme.SelectedIndex = 0;

            comboBoxReportFormat.Items.AddRange(new object[]
            {
                "Краткий отчёт",
                "Подробный отчёт"
            });
            comboBoxReportFormat.SelectedIndex = 0;

            comboBoxReportDevice.Items.AddRange(new object[]
            {
                "В окно (MessageBox)",
                "В лог (LB_Log)"
            });
            comboBoxReportDevice.SelectedIndex = 0;

            // Синхронизация флага администратора в Singleton AppConfig
            AppConfig.GetInstance().IsAdminMode = chbx_AdminMode.Checked;
        }

        // Логирование через интерфейс ILogger (фактически работает Adapter -> LegacyAuditSystem)
        public void LogTask(object sender, TaskEventArgs e)
        {
            _logger.Log($"{e.Action}: #{e.Task.Id} {e.Task.GetTaskBadge()} «{e.Task.Name}» (Приоритет: {e.Task.Priority})");
        }

        public void LogStatus(object sender, TaskEventArgs e)
        {
            lbl_Status.Text = $"{e.Action}: {e.Task.Name} | Приоритет: {e.Task.Priority}";
        }

        private void UpdStats(object sender, TaskEventArgs e)
        {
            // [Лекция 2 — ISP]: передаём _repository как ITaskReader (только чтение)
            lbl_Stats.Text = _statsCalculator.BuildStatsText(_repository);
        }

        // [Лекция 4 — Strategy]: подбираем конкретную стратегию фильтрации
        private ITaskFilterStrategy GetSelectedFilterStrategy()
        {
            switch (comboBoxFilter.SelectedIndex)
            {
                case 1: return new DoneTasksFilterStrategy();
                case 2: return new NotDoneTasksFilterStrategy();
                case 3: return new HighPriorityFilterStrategy();
                case 4: return new Priority3NotDoneFilterStrategy();
                default: return new AllTasksFilterStrategy();
            }
        }

        // [Лекция 4 — Strategy]: подбираем конкретную стратегию сортировки
        private ITaskSortStrategy GetSelectedSortStrategy()
        {
            switch (comboBoxSort.SelectedIndex)
            {
                case 1: return new CreatedDateSortStrategy();
                case 2: return new NameSortStrategy();
                default: return new StatusAndPrioritySortStrategy();
            }
        }

        // [Лекция 3 — Factory Method]: выбираем конкретную фабрику по типу задачи
        private TaskCreator GetSelectedTaskCreator()
        {
            switch (comboBoxTaskType.SelectedIndex)
            {
                case 1: return new UrgentTaskCreator();
                case 2: return new RecurringTaskCreator();
                default: return new SimpleTaskCreator();
            }
        }

        private void ApplyFilter()
        {
            if (_viewProcessor == null || _repository == null)
                return;

            _viewProcessor.SetFilterStrategy(GetSelectedFilterStrategy());
            _viewProcessor.SetSortStrategy(GetSelectedSortStrategy());

            // [Лекция 4 — Strategy + Iterator]: внутри Process используется ITaskIterator
            List<TaskItem> visibleTasks = _viewProcessor.Process(_repository);

            listBoxTasks.Items.Clear();
            foreach (TaskItem task in visibleTasks)
            {
                listBoxTasks.Items.Add(task);
            }
        }

        // [Лекция 3 — Abstract Factory]: применяем согласованное семейство продуктов темы
        private void ApplyTheme(IUiThemeFactory themeFactory)
        {
            IThemePalette palette = themeFactory.CreatePalette();
            ITaskStatusStyle statusStyle = themeFactory.CreateStatusStyle();

            TaskItem.CurrentStatusStyle = statusStyle;
            this.BackColor = palette.FormBackColor;
            this.ForeColor = palette.TextColor;

            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is ListBox || ctrl is TextBox || ctrl is ComboBox || ctrl is NumericUpDown)
                {
                    ctrl.BackColor = palette.ControlBackColor;
                    ctrl.ForeColor = palette.TextColor;
                }
                else if (ctrl is Button)
                {
                    ctrl.BackColor = palette.ButtonBackColor;
                    ctrl.ForeColor = palette.TextColor;
                }
                else
                {
                    ctrl.ForeColor = palette.TextColor;
                }
            }

            ApplyFilter();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                MessageBox.Show("Введите название задачи!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // [Лекция 3 — Factory Method + Builder + Singleton]:
            // Фабричный метод выбирает класс задачи, Builder собирает метаданные, Singleton выдаёт ID.
            TaskCreator creator = GetSelectedTaskCreator();
            bool isUrgent = comboBoxTaskType.SelectedIndex == 1;
            TaskItem task = _taskDirector.ConstructTask(
                creator,
                textBoxName.Text,
                (int)numericPriority.Value,
                isUrgent);

            // [Лекция 4 — Chain of Responsibility]: отправляем запрос на добавление в цепочку
            TaskRequest request = new TaskRequest(TaskRequestType.Add, task);
            _requestChain.HandleRequest(request);

            textBoxName.Clear();
            ApplyFilter();
        }

        private void btn_Done_Click(object sender, EventArgs e)
        {
            TaskItem task = listBoxTasks.SelectedItem as TaskItem;
            if (task == null)
            {
                MessageBox.Show("Выберите задачу", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // [Лекция 4 — Chain of Responsibility]: запрос пройдёт AddHandler и попадёт в ToggleDoneHandler
            TaskRequest request = new TaskRequest(TaskRequestType.ToggleDone, task);
            _requestChain.HandleRequest(request);

            ApplyFilter();
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            TaskItem task = listBoxTasks.SelectedItem as TaskItem;
            if (task == null)
            {
                MessageBox.Show("Выберите задачу", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // [Лекция 4 — Chain of Responsibility] + [Лекция 5 — Proxy]:
            // DeleteTaskRequestHandler вызывает _repository.Remove(), который проверяется прокси.
            TaskRequest request = new TaskRequest(TaskRequestType.Delete, task);
            _requestChain.HandleRequest(request);

            if (!request.Success)
            {
                MessageBox.Show(request.ResultMessage, "Доступ ограничен (Proxy)",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }

            ApplyFilter();
        }

        // [Лекция 5 — Bridge]: комбинируем выбранную абстракцию отчёта и устройство вывода
        private void btn_Report_Click(object sender, EventArgs e)
        {
            IReportDevice device = comboBoxReportDevice.SelectedIndex == 0
                ? (IReportDevice)new MessageBoxReportDevice()
                : new LogListReportDevice(line => LB_Log.Items.Add(line));

            TaskReport report = comboBoxReportFormat.SelectedIndex == 0
                ? (TaskReport)new ShortTaskReport(device)
                : new DetailedTaskReport(device);

            report.Render(_repository);
        }

        private void comboBoxFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void comboBoxSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void comboBoxTheme_SelectedIndexChanged(object sender, EventArgs e)
        {
            IUiThemeFactory factory = comboBoxTheme.SelectedIndex == 1
                ? (IUiThemeFactory)new DarkThemeFactory()
                : new LightThemeFactory();

            ApplyTheme(factory);
        }

        private void chbx_AdminMode_CheckedChanged(object sender, EventArgs e)
        {
            // [Лекция 3 — Singleton]: меняем глобальное состояние прав доступа для Proxy
            AppConfig.GetInstance().IsAdminMode = chbx_AdminMode.Checked;
            lbl_Status.Text = chbx_AdminMode.Checked
                ? "Режим администратора включён (удаление разрешено)"
                : "Режим пользователя (удаление заблокировано Proxy)";
        }

        private void chbx_Notifycation_CheckedChanged(object sender, EventArgs e)
        {
            if (chbx_Notifycation.Checked)
            {
                _notifier.TaskChanged += LogTask;
                _notifier.TaskChanged += LogStatus;
            }
            else
            {
                _notifier.TaskChanged -= LogTask;
                _notifier.TaskChanged -= LogStatus;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lbl_Stats.Text = _statsCalculator.BuildStatsText(_repository);
        }
    }
}