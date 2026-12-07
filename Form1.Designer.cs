
namespace TaskManager_Example
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.numericPriority = new System.Windows.Forms.NumericUpDown();
            this.buttonAdd = new System.Windows.Forms.Button();
            this.comboBoxFilter = new System.Windows.Forms.ComboBox();
            this.listBoxTasks = new System.Windows.Forms.ListBox();
            this.labelName = new System.Windows.Forms.Label();
            this.labelPriority = new System.Windows.Forms.Label();
            this.labelFilter = new System.Windows.Forms.Label();
            this.btn_Done = new System.Windows.Forms.Button();
            this.btn_Delete = new System.Windows.Forms.Button();
            this.LB_Log = new System.Windows.Forms.ListBox();
            this.lbl_Stats = new System.Windows.Forms.Label();
            this.lbl_Status = new System.Windows.Forms.Label();
            this.chbx_Notifycation = new System.Windows.Forms.CheckBox();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);

            // Новые элементы для демонстрации паттернов Лекций 3–5
            this.labelTaskType = new System.Windows.Forms.Label();
            this.comboBoxTaskType = new System.Windows.Forms.ComboBox();
            this.labelSort = new System.Windows.Forms.Label();
            this.comboBoxSort = new System.Windows.Forms.ComboBox();
            this.labelTheme = new System.Windows.Forms.Label();
            this.comboBoxTheme = new System.Windows.Forms.ComboBox();
            this.chbx_AdminMode = new System.Windows.Forms.CheckBox();
            this.labelReport = new System.Windows.Forms.Label();
            this.comboBoxReportFormat = new System.Windows.Forms.ComboBox();
            this.comboBoxReportDevice = new System.Windows.Forms.ComboBox();
            this.btn_Report = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.numericPriority)).BeginInit();
            this.SuspendLayout();

            // textBoxName
            this.textBoxName.Location = new System.Drawing.Point(168, 21);
            this.textBoxName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBoxName.Name = "textBoxName";
            this.textBoxName.Size = new System.Drawing.Size(247, 26);
            this.textBoxName.TabIndex = 1;

            // numericPriority
            this.numericPriority.Location = new System.Drawing.Point(168, 62);
            this.numericPriority.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.numericPriority.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            this.numericPriority.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numericPriority.Name = "numericPriority";
            this.numericPriority.Size = new System.Drawing.Size(78, 26);
            this.numericPriority.TabIndex = 3;
            this.numericPriority.Value = new decimal(new int[] { 3, 0, 0, 0 });

            // buttonAdd
            this.buttonAdd.Location = new System.Drawing.Point(270, 59);
            this.buttonAdd.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.buttonAdd.Name = "buttonAdd";
            this.buttonAdd.Size = new System.Drawing.Size(147, 38);
            this.buttonAdd.TabIndex = 4;
            this.buttonAdd.Text = "Добавить";
            this.buttonAdd.UseVisualStyleBackColor = true;
            this.buttonAdd.Click += new System.EventHandler(this.buttonAdd_Click);

            // comboBoxFilter
            this.comboBoxFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxFilter.Location = new System.Drawing.Point(168, 109);
            this.comboBoxFilter.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.comboBoxFilter.Name = "comboBoxFilter";
            this.comboBoxFilter.Size = new System.Drawing.Size(247, 28);
            this.comboBoxFilter.TabIndex = 6;
            this.comboBoxFilter.SelectedIndexChanged += new System.EventHandler(this.comboBoxFilter_SelectedIndexChanged);

            // listBoxTasks
            this.listBoxTasks.FormattingEnabled = true;
            this.listBoxTasks.ItemHeight = 20;
            this.listBoxTasks.Location = new System.Drawing.Point(17, 151);
            this.listBoxTasks.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.listBoxTasks.Name = "listBoxTasks";
            this.listBoxTasks.Size = new System.Drawing.Size(517, 344);
            this.listBoxTasks.TabIndex = 7;

            // labelName
            this.labelName.AutoSize = true;
            this.labelName.Location = new System.Drawing.Point(17, 25);
            this.labelName.Name = "labelName";
            this.labelName.Size = new System.Drawing.Size(146, 20);
            this.labelName.TabIndex = 0;
            this.labelName.Text = "Название задачи:";

            // labelPriority
            this.labelPriority.AutoSize = true;
            this.labelPriority.Location = new System.Drawing.Point(17, 65);
            this.labelPriority.Name = "labelPriority";
            this.labelPriority.Size = new System.Drawing.Size(97, 20);
            this.labelPriority.TabIndex = 2;
            this.labelPriority.Text = "Приоритет:";

            // labelFilter
            this.labelFilter.AutoSize = true;
            this.labelFilter.Location = new System.Drawing.Point(17, 112);
            this.labelFilter.Name = "labelFilter";
            this.labelFilter.Size = new System.Drawing.Size(74, 20);
            this.labelFilter.TabIndex = 5;
            this.labelFilter.Text = "Фильтр:";

            // labelTaskType (Factory Method / Builder)
            this.labelTaskType.AutoSize = true;
            this.labelTaskType.Location = new System.Drawing.Point(435, 25);
            this.labelTaskType.Name = "labelTaskType";
            this.labelTaskType.Text = "Тип задачи:";

            // comboBoxTaskType
            this.comboBoxTaskType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxTaskType.Location = new System.Drawing.Point(541, 21);
            this.comboBoxTaskType.Name = "comboBoxTaskType";
            this.comboBoxTaskType.Size = new System.Drawing.Size(200, 28);
            this.comboBoxTaskType.TabIndex = 14;

            // labelSort (Strategy)
            this.labelSort.AutoSize = true;
            this.labelSort.Location = new System.Drawing.Point(435, 65);
            this.labelSort.Name = "labelSort";
            this.labelSort.Text = "Сортировка:";

            // comboBoxSort
            this.comboBoxSort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxSort.Location = new System.Drawing.Point(541, 62);
            this.comboBoxSort.Name = "comboBoxSort";
            this.comboBoxSort.Size = new System.Drawing.Size(200, 28);
            this.comboBoxSort.TabIndex = 15;
            this.comboBoxSort.SelectedIndexChanged += new System.EventHandler(this.comboBoxSort_SelectedIndexChanged);

            // labelTheme (Abstract Factory)
            this.labelTheme.AutoSize = true;
            this.labelTheme.Location = new System.Drawing.Point(765, 25);
            this.labelTheme.Name = "labelTheme";
            this.labelTheme.Text = "Тема UI:";

            // comboBoxTheme
            this.comboBoxTheme.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxTheme.Location = new System.Drawing.Point(845, 21);
            this.comboBoxTheme.Name = "comboBoxTheme";
            this.comboBoxTheme.Size = new System.Drawing.Size(160, 28);
            this.comboBoxTheme.TabIndex = 16;
            this.comboBoxTheme.SelectedIndexChanged += new System.EventHandler(this.comboBoxTheme_SelectedIndexChanged);

            // chbx_AdminMode (Singleton + Proxy)
            this.chbx_AdminMode.AutoSize = true;
            this.chbx_AdminMode.Checked = true;
            this.chbx_AdminMode.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chbx_AdminMode.Location = new System.Drawing.Point(765, 64);
            this.chbx_AdminMode.Name = "chbx_AdminMode";
            this.chbx_AdminMode.Size = new System.Drawing.Size(270, 24);
            this.chbx_AdminMode.TabIndex = 17;
            this.chbx_AdminMode.Text = "Режим админа (Proxy: удаление)";
            this.chbx_AdminMode.UseVisualStyleBackColor = true;
            this.chbx_AdminMode.CheckedChanged += new System.EventHandler(this.chbx_AdminMode_CheckedChanged);

            // btn_Done
            this.btn_Done.Location = new System.Drawing.Point(20, 521);
            this.btn_Done.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_Done.Name = "btn_Done";
            this.btn_Done.Size = new System.Drawing.Size(122, 29);
            this.btn_Done.TabIndex = 8;
            this.btn_Done.Text = "Выполнить";
            this.btn_Done.UseVisualStyleBackColor = true;
            this.btn_Done.Click += new System.EventHandler(this.btn_Done_Click);

            // btn_Delete
            this.btn_Delete.Location = new System.Drawing.Point(161, 521);
            this.btn_Delete.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_Delete.Name = "btn_Delete";
            this.btn_Delete.Size = new System.Drawing.Size(102, 29);
            this.btn_Delete.TabIndex = 9;
            this.btn_Delete.Text = "Удалить";
            this.btn_Delete.UseVisualStyleBackColor = true;
            this.btn_Delete.Click += new System.EventHandler(this.btn_Delete_Click);

            // LB_Log
            this.LB_Log.FormattingEnabled = true;
            this.LB_Log.ItemHeight = 20;
            this.LB_Log.Location = new System.Drawing.Point(541, 151);
            this.LB_Log.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.LB_Log.Name = "LB_Log";
            this.LB_Log.Size = new System.Drawing.Size(560, 344);
            this.LB_Log.TabIndex = 10;

            // labelReport (Bridge)
            this.labelReport.AutoSize = true;
            this.labelReport.Location = new System.Drawing.Point(541, 525);
            this.labelReport.Name = "labelReport";
            this.labelReport.Text = "Отчёт (Bridge):";

            // comboBoxReportFormat
            this.comboBoxReportFormat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxReportFormat.Location = new System.Drawing.Point(665, 521);
            this.comboBoxReportFormat.Name = "comboBoxReportFormat";
            this.comboBoxReportFormat.Size = new System.Drawing.Size(145, 28);
            this.comboBoxReportFormat.TabIndex = 18;

            // comboBoxReportDevice
            this.comboBoxReportDevice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxReportDevice.Location = new System.Drawing.Point(820, 521);
            this.comboBoxReportDevice.Name = "comboBoxReportDevice";
            this.comboBoxReportDevice.Size = new System.Drawing.Size(140, 28);
            this.comboBoxReportDevice.TabIndex = 19;

            // btn_Report
            this.btn_Report.Location = new System.Drawing.Point(970, 520);
            this.btn_Report.Name = "btn_Report";
            this.btn_Report.Size = new System.Drawing.Size(131, 30);
            this.btn_Report.TabIndex = 20;
            this.btn_Report.Text = "Сформировать";
            this.btn_Report.UseVisualStyleBackColor = true;
            this.btn_Report.Click += new System.EventHandler(this.btn_Report_Click);

            // lbl_Stats
            this.lbl_Stats.AutoSize = true;
            this.lbl_Stats.Location = new System.Drawing.Point(17, 576);
            this.lbl_Stats.Name = "lbl_Stats";
            this.lbl_Stats.Size = new System.Drawing.Size(51, 20);
            this.lbl_Stats.TabIndex = 11;
            this.lbl_Stats.Text = "Статистика появится после добавления задачи";

            // lbl_Status
            this.lbl_Status.AutoSize = true;
            this.lbl_Status.Location = new System.Drawing.Point(17, 686);
            this.lbl_Status.Name = "lbl_Status";
            this.lbl_Status.Size = new System.Drawing.Size(51, 20);
            this.lbl_Status.TabIndex = 12;
            this.lbl_Status.Text = "Готово к работе";

            // chbx_Notifycation
            this.chbx_Notifycation.AutoSize = true;
            this.chbx_Notifycation.Checked = true;
            this.chbx_Notifycation.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chbx_Notifycation.Location = new System.Drawing.Point(541, 108);
            this.chbx_Notifycation.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.chbx_Notifycation.Name = "chbx_Notifycation";
            this.chbx_Notifycation.Size = new System.Drawing.Size(218, 24);
            this.chbx_Notifycation.TabIndex = 13;
            this.chbx_Notifycation.Text = "Включить уведомления";
            this.chbx_Notifycation.UseVisualStyleBackColor = true;
            this.chbx_Notifycation.CheckedChanged += new System.EventHandler(this.chbx_Notifycation_CheckedChanged);

            // contextMenuStrip1
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1186, 739);
            this.Controls.Add(this.btn_Report);
            this.Controls.Add(this.comboBoxReportDevice);
            this.Controls.Add(this.comboBoxReportFormat);
            this.Controls.Add(this.labelReport);
            this.Controls.Add(this.chbx_AdminMode);
            this.Controls.Add(this.comboBoxTheme);
            this.Controls.Add(this.labelTheme);
            this.Controls.Add(this.comboBoxSort);
            this.Controls.Add(this.labelSort);
            this.Controls.Add(this.comboBoxTaskType);
            this.Controls.Add(this.labelTaskType);
            this.Controls.Add(this.chbx_Notifycation);
            this.Controls.Add(this.lbl_Status);
            this.Controls.Add(this.lbl_Stats);
            this.Controls.Add(this.LB_Log);
            this.Controls.Add(this.btn_Delete);
            this.Controls.Add(this.btn_Done);
            this.Controls.Add(this.labelName);
            this.Controls.Add(this.textBoxName);
            this.Controls.Add(this.labelPriority);
            this.Controls.Add(this.numericPriority);
            this.Controls.Add(this.buttonAdd);
            this.Controls.Add(this.labelFilter);
            this.Controls.Add(this.comboBoxFilter);
            this.Controls.Add(this.listBoxTasks);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Form1";
            this.Text = "Менеджер задач — ООП, SOLID и Паттерны (Лекции 2–5)";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numericPriority)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.NumericUpDown numericPriority;
        private System.Windows.Forms.Button buttonAdd;
        private System.Windows.Forms.ComboBox comboBoxFilter;
        private System.Windows.Forms.ListBox listBoxTasks;
        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.Label labelPriority;
        private System.Windows.Forms.Label labelFilter;
        private System.Windows.Forms.Button btn_Done;
        private System.Windows.Forms.Button btn_Delete;
        private System.Windows.Forms.ListBox LB_Log;
        private System.Windows.Forms.Label lbl_Stats;
        private System.Windows.Forms.Label lbl_Status;
        private System.Windows.Forms.CheckBox chbx_Notifycation;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.Label labelTaskType;
        private System.Windows.Forms.ComboBox comboBoxTaskType;
        private System.Windows.Forms.Label labelSort;
        private System.Windows.Forms.ComboBox comboBoxSort;
        private System.Windows.Forms.Label labelTheme;
        private System.Windows.Forms.ComboBox comboBoxTheme;
        private System.Windows.Forms.CheckBox chbx_AdminMode;
        private System.Windows.Forms.Label labelReport;
        private System.Windows.Forms.ComboBox comboBoxReportFormat;
        private System.Windows.Forms.ComboBox comboBoxReportDevice;
        private System.Windows.Forms.Button btn_Report;
    }
}
