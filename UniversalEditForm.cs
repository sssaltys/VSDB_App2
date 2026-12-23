using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace VSDB_App
{
    public partial class UniversalEditForm : Form
    {
        private readonly string connectionString;
        private readonly string entityType;
        private readonly int? entityId;
        private readonly Dictionary<string, Control> fieldControls = new Dictionary<string, Control>();

        private TableLayoutPanel fieldsTable;
        private ComboBox logDeviceTypeCombo;
        private ComboBox logDeviceCombo;
        private List<LookupItem> logMachineLookups = new List<LookupItem>();
        private List<LookupItem> logNetworkLookups = new List<LookupItem>();
        private bool suppressLogDeviceEvents;

        public string ResultMessage { get; private set; }
        public int? ResultId { get; private set; }

        public UniversalEditForm(string connectionString, string entityType, int? id)
        {
            InitializeComponent();
            this.connectionString = connectionString;
            this.entityType = (entityType ?? string.Empty).Trim().ToLowerInvariant();
            this.entityId = id;
        }

        private bool IsEdit
        {
            get { return entityId.HasValue; }
        }

        private void UniversalEditForm_Load(object sender, EventArgs e)
        {
            try
            {
                BuildForm();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "Не удалось загрузить данные.\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Не удалось подготовить форму.\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void BuildForm()
        {
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Не задана строка подключения.");
            }

            fieldsHostPanel.Controls.Clear();
            fieldControls.Clear();

            fieldsTable = new TableLayoutPanel();
            fieldsTable.AutoSize = true;
            fieldsTable.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            fieldsTable.ColumnCount = 2;
            fieldsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190F));
            fieldsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            fieldsTable.Dock = DockStyle.Top;
            fieldsTable.GrowStyle = TableLayoutPanelGrowStyle.AddRows;
            fieldsTable.Padding = new Padding(4, 4, 4, 4);
            fieldsHostPanel.Controls.Add(fieldsTable);

            switch (entityType)
            {
                case "tariff":
                    BuildTariffForm();
                    break;
                case "cpu":
                    BuildCpuForm();
                    break;
                case "ram":
                    BuildRamForm();
                    break;
                case "ramkit":
                    BuildRamKitForm();
                    break;
                case "memory":
                    BuildMemoryForm();
                    break;
                case "psu":
                    BuildPsuForm();
                    break;
                case "log":
                    BuildLogForm();
                    break;
                case "ticket":
                    BuildTicketForm();
                    break;
                default:
                    throw new InvalidOperationException("Неизвестный тип записи: " + entityType);
            }
        }

        private void SetTitle(string addTitle, string editTitle)
        {
            string title = IsEdit ? editTitle : addTitle;
            Text = title;
            titleLabel.Text = title;
        }

        private void BuildTariffForm()
        {
            SetTitle("Добавление тарифа", "Изменение тарифа");

            string name = string.Empty;
            string plan = "Ежемесячно";
            decimal price = 0M;

            if (IsEdit)
            {
                using (var connection = new SqlConnection(connectionString))
                using (var command = new SqlCommand(
                    "SELECT name, [plan], price FROM dbo.Tariff WHERE id_tariff = @id", connection))
                {
                    command.Parameters.Add("@id", SqlDbType.Int).Value = entityId.Value;
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            throw new InvalidOperationException("Тариф не найден.");
                        }
                        name = Convert.ToString(reader["name"]);
                        plan = Convert.ToString(reader["plan"]);
                        price = Convert.ToDecimal(reader["price"]);
                    }
                }
            }

            AddTextField("name", "Название:", 100, name);
            var planCombo = AddComboField("plan", "План:", new[] { "Еженедельно", "Ежемесячно", "Ежегодно" }, false, plan);
            if (!string.IsNullOrEmpty(plan) && planCombo.Items.IndexOf(plan) < 0)
            {
                planCombo.Items.Add(plan);
                planCombo.SelectedItem = plan;
            }
            AddNumericField("price", "Цена, р.:", 0M, 99999999.99M, 2, price, 10M);
        }

        private void BuildCpuForm()
        {
            SetTitle("Добавление процессора", "Изменение процессора");

            string model = string.Empty;
            int freq = 2000;
            int cores = 8;
            int tdp = 85;

            if (IsEdit)
            {
                using (var connection = new SqlConnection(connectionString))
                using (var command = new SqlCommand(
                    "SELECT model, freq, cores, tdp FROM dbo.CPU WHERE id_cpu = @id", connection))
                {
                    command.Parameters.Add("@id", SqlDbType.Int).Value = entityId.Value;
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            throw new InvalidOperationException("Процессор не найден.");
                        }
                        model = Convert.ToString(reader["model"]);
                        freq = Convert.ToInt32(reader["freq"]);
                        cores = Convert.ToInt32(reader["cores"]);
                        tdp = Convert.ToInt32(reader["tdp"]);
                    }
                }
            }

            AddTextField("model", "Модель:", 100, model);
            AddNumericField("freq", "Частота, МГц:", 1M, 1000000M, 0, freq, 100M);
            AddNumericField("cores", "Ядра:", 1M, 10000M, 0, cores, 1M);
            AddNumericField("tdp", "TDP, Вт:", 0M, 100000M, 0, tdp, 5M);
        }

        private void BuildRamForm()
        {
            SetTitle("Добавление оперативной памяти", "Изменение оперативной памяти");

            string model = string.Empty;
            string type = "DDR4";
            int capacity = 16;
            int freq = 2666;
            int tdp = 5;

            if (IsEdit)
            {
                using (var connection = new SqlConnection(connectionString))
                using (var command = new SqlCommand(
                    "SELECT model, type, capacity, freq, tdp FROM dbo.Ram WHERE id_ram = @id", connection))
                {
                    command.Parameters.Add("@id", SqlDbType.Int).Value = entityId.Value;
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            throw new InvalidOperationException("Модуль оперативной памяти не найден.");
                        }
                        model = Convert.ToString(reader["model"]);
                        type = Convert.ToString(reader["type"]);
                        capacity = Convert.ToInt32(reader["capacity"]);
                        freq = Convert.ToInt32(reader["freq"]);
                        tdp = Convert.ToInt32(reader["tdp"]);
                    }
                }
            }

            AddTextField("model", "Модель:", 100, model);
            AddEditableComboField("type", "Тип:", new[] { "DDR3", "DDR4", "DDR5" }, type);
            AddNumericField("capacity", "Объём, ГБ:", 1M, 100000M, 0, capacity, 1M);
            AddNumericField("freq", "Частота, МГц:", 1M, 1000000M, 0, freq, 100M);
            AddNumericField("tdp", "TDP, Вт:", 0M, 100000M, 0, tdp, 1M);
        }

        private void BuildRamKitForm()
        {
            SetTitle("Добавление комплекта ОЗУ", "Изменение комплекта ОЗУ");

            int? idRam = null;
            int amount = 2;

            if (IsEdit)
            {
                using (var connection = new SqlConnection(connectionString))
                using (var command = new SqlCommand(
                    "SELECT id_ram, amount FROM dbo.RamKit WHERE id_ramkit = @id", connection))
                {
                    command.Parameters.Add("@id", SqlDbType.Int).Value = entityId.Value;
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            throw new InvalidOperationException("Комплект ОЗУ не найден.");
                        }
                        idRam = Convert.ToInt32(reader["id_ram"]);
                        amount = Convert.ToInt32(reader["amount"]);
                    }
                }
            }

            var ramLookups = LoadRamLookups();
            AddLookupCombo("id_ram", "Модуль ОЗУ:", ramLookups, idRam, true);
            AddNumericField("amount", "Количество:", 1M, 10000M, 0, amount, 1M);
        }

        private void BuildMemoryForm()
        {
            SetTitle("Добавление накопителя", "Изменение накопителя");

            string model = string.Empty;
            string type = "SSD";
            int capacity = 960;

            if (IsEdit)
            {
                using (var connection = new SqlConnection(connectionString))
                using (var command = new SqlCommand(
                    "SELECT model, type, capacity FROM dbo.Memory WHERE id_memory = @id", connection))
                {
                    command.Parameters.Add("@id", SqlDbType.Int).Value = entityId.Value;
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            throw new InvalidOperationException("Накопитель не найден.");
                        }
                        model = Convert.ToString(reader["model"]);
                        type = Convert.ToString(reader["type"]);
                        capacity = Convert.ToInt32(reader["capacity"]);
                    }
                }
            }

            AddTextField("model", "Модель:", 100, model);
            AddEditableComboField("type", "Тип:", new[] { "SSD", "HDD", "NVMe" }, type);
            AddNumericField("capacity", "Объём, ГБ:", 1M, 1000000M, 0, capacity, 10M);
        }

        private void BuildPsuForm()
        {
            SetTitle("Добавление блока питания", "Изменение блока питания");

            string model = string.Empty;
            int power = 750;

            if (IsEdit)
            {
                using (var connection = new SqlConnection(connectionString))
                using (var command = new SqlCommand(
                    "SELECT model, power FROM dbo.PSU WHERE id_psu = @id", connection))
                {
                    command.Parameters.Add("@id", SqlDbType.Int).Value = entityId.Value;
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            throw new InvalidOperationException("Блок питания не найден.");
                        }
                        model = Convert.ToString(reader["model"]);
                        power = Convert.ToInt32(reader["power"]);
                    }
                }
            }

            AddTextField("model", "Модель:", 100, model);
            AddNumericField("power", "Мощность, Вт:", 1M, 100000M, 0, power, 50M);
        }

        private void BuildTicketForm()
        {
            SetTitle("Добавление заявки", "Изменение заявки");

            int? idMachine = null;
            int? idServer = null;
            int? idEmployee = null;
            bool isExecutor = false;
            DateTime dateCreated = DateTime.Now;
            DateTime? dateClosed = null;
            string status = "Открыта";
            string priority = "Средний";

            if (IsEdit)
            {
                using (var connection = new SqlConnection(connectionString))
                using (var command = new SqlCommand(
                    @"SELECT id_machine, id_server, id_employee, is_executor,
                             date_created, date_closed, status, priority
                      FROM dbo.Ticket WHERE id_ticket = @id", connection))
                {
                    command.Parameters.Add("@id", SqlDbType.Int).Value = entityId.Value;
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            throw new InvalidOperationException("Заявка не найдена.");
                        }
                        idMachine = Convert.ToInt32(reader["id_machine"]);
                        idServer = reader["id_server"] == DBNull.Value
                            ? (int?)null : Convert.ToInt32(reader["id_server"]);
                        idEmployee = Convert.ToInt32(reader["id_employee"]);
                        isExecutor = Convert.ToBoolean(reader["is_executor"]);
                        dateCreated = Convert.ToDateTime(reader["date_created"]);
                        dateClosed = reader["date_closed"] == DBNull.Value
                            ? (DateTime?)null : Convert.ToDateTime(reader["date_closed"]);
                        status = Convert.ToString(reader["status"]);
                        priority = Convert.ToString(reader["priority"]);
                    }
                }
            }

            var machineLookups = LoadMachineLookups();
            var serverLookups = LoadServerLookups();
            serverLookups.Insert(0, new LookupItem(0, "(не указан)"));
            var employeeLookups = LoadEmployeeLookups();

            AddLookupCombo("id_machine", "ЭВМ:", machineLookups, idMachine, true);
            AddLookupCombo("id_server", "Сервер:", serverLookups, idServer ?? 0, true);
            AddLookupCombo("id_employee", "Сотрудник:", employeeLookups, idEmployee, true);
            AddBoolField("is_executor", "Исполнитель:", isExecutor);
            AddDateField("date_created", "Дата создания:", dateCreated);
            AddNullableDateField("date_closed", "Дата закрытия:", dateClosed, false);
            AddEditableComboField("status", "Статус:",
                new[] { "Открыта", "В работе", "Закрыта" }, status);
            AddEditableComboField("priority", "Приоритет:",
                new[] { "Низкий", "Средний", "Высокий" }, priority);
        }

        private void BuildLogForm()
        {
            SetTitle("Добавление записи журнала", "Изменение записи журнала");

            int? idStand = null;
            int? idMachine = null;
            int? idNetworkDevice = null;
            int? lastPos = null;
            int? currentPos = null;
            DateTime? dateRemove = null;
            DateTime? dateInstall = null;

            if (IsEdit)
            {
                using (var connection = new SqlConnection(connectionString))
                using (var command = new SqlCommand(
                    @"SELECT id_stand, id_machine, id_networkdevice, last_pos, current_pos, date_remove, date_install
                      FROM dbo.Log WHERE id_log = @id", connection))
                {
                    command.Parameters.Add("@id", SqlDbType.Int).Value = entityId.Value;
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            throw new InvalidOperationException("Запись журнала не найдена.");
                        }
                        idStand = Convert.ToInt32(reader["id_stand"]);
                        idMachine = reader["id_machine"] == DBNull.Value
                            ? (int?)null : Convert.ToInt32(reader["id_machine"]);
                        idNetworkDevice = reader["id_networkdevice"] == DBNull.Value
                            ? (int?)null : Convert.ToInt32(reader["id_networkdevice"]);
                        lastPos = reader["last_pos"] == DBNull.Value
                            ? (int?)null : Convert.ToInt32(reader["last_pos"]);
                        currentPos = reader["current_pos"] == DBNull.Value
                            ? (int?)null : Convert.ToInt32(reader["current_pos"]);
                        dateRemove = reader["date_remove"] == DBNull.Value
                            ? (DateTime?)null : Convert.ToDateTime(reader["date_remove"]);
                        dateInstall = reader["date_install"] == DBNull.Value
                            ? (DateTime?)null : Convert.ToDateTime(reader["date_install"]);
                    }
                }
            }

            var standLookups = LoadStandLookups();
            var machineLookups = LoadMachineLookups();
            var networkLookups = LoadNetworkDeviceLookups();

            AddLookupCombo("id_stand", "Стойка:", standLookups, idStand, true);

            string deviceType;
            if (IsEdit)
            {
                if (idMachine.HasValue)
                {
                    deviceType = "ЭВМ";
                }
                else if (idNetworkDevice.HasValue)
                {
                    deviceType = "Сетевое устройство";
                }
                else
                {
                    deviceType = "Не указано";
                }
            }
            else
            {
                deviceType = machineLookups.Count > 0 ? "ЭВМ"
                    : (networkLookups.Count > 0 ? "Сетевое устройство" : "Не указано");
            }

            logMachineLookups = machineLookups;
            logNetworkLookups = networkLookups;

            logDeviceTypeCombo = AddComboField("device_type", "Тип устройства:",
                new[] { "ЭВМ", "Сетевое устройство", "Не указано" }, false, deviceType);
            logDeviceTypeCombo.SelectedIndexChanged += LogDeviceTypeCombo_SelectedIndexChanged;

            logDeviceCombo = new ComboBox();
            logDeviceCombo.Name = "field_device";
            logDeviceCombo.Dock = DockStyle.Fill;
            logDeviceCombo.Margin = new Padding(0, 3, 0, 3);
            logDeviceCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            AddRow("Устройство:", logDeviceCombo);
            fieldControls["device"] = logDeviceCombo;

            int? preferredDeviceId = deviceType == "ЭВМ" ? idMachine
                : (deviceType == "Сетевое устройство" ? idNetworkDevice : null);
            PopulateLogDeviceCombo(deviceType, preferredDeviceId);

            AddTextField("last_pos", "Последняя позиция:", 10,
                lastPos.HasValue ? lastPos.Value.ToString() : string.Empty);
            AddTextField("current_pos", "Текущая позиция:", 10,
                currentPos.HasValue ? currentPos.Value.ToString() : string.Empty);
            AddNullableDateField("date_remove", "Дата снятия:", dateRemove, false);
            AddNullableDateField("date_install", "Дата установки:", dateInstall, !IsEdit);
        }

        private void LogDeviceTypeCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (suppressLogDeviceEvents)
            {
                return;
            }

            PopulateLogDeviceCombo(GetSelectedString("device_type"), null);
        }

        private void PopulateLogDeviceCombo(string deviceType, int? preferredId)
        {
            if (logDeviceCombo == null)
            {
                return;
            }

            suppressLogDeviceEvents = true;
            try
            {
                logDeviceCombo.BeginUpdate();
                try
                {
                    logDeviceCombo.Items.Clear();

                    List<LookupItem> source = null;
                    if (deviceType == "ЭВМ")
                    {
                        source = logMachineLookups;
                    }
                    else if (deviceType == "Сетевое устройство")
                    {
                        source = logNetworkLookups;
                    }

                    if (source != null)
                    {
                        foreach (LookupItem item in source)
                        {
                            logDeviceCombo.Items.Add(item);
                        }
                    }

                    if (logDeviceCombo.Items.Count > 0)
                    {
                        int selectedIndex = 0;
                        if (preferredId.HasValue)
                        {
                            for (int i = 0; i < logDeviceCombo.Items.Count; i++)
                            {
                                var item = (LookupItem)logDeviceCombo.Items[i];
                                if (item.Id == preferredId.Value)
                                {
                                    selectedIndex = i;
                                    break;
                                }
                            }
                        }
                        logDeviceCombo.SelectedIndex = selectedIndex;
                        logDeviceCombo.Enabled = true;
                    }
                    else
                    {
                        logDeviceCombo.SelectedIndex = -1;
                        logDeviceCombo.Enabled = false;
                    }
                }
                finally
                {
                    logDeviceCombo.EndUpdate();
                }
            }
            finally
            {
                suppressLogDeviceEvents = false;
            }
        }

        private void AddRow(string labelText, Control input)
        {
            var label = new Label();
            label.AutoSize = true;
            label.Anchor = AnchorStyles.Left;
            label.Text = labelText;
            label.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            label.Margin = new Padding(0, 6, 12, 6);

            int row = fieldsTable.RowCount;
            fieldsTable.RowCount = row + 1;
            fieldsTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            fieldsTable.Controls.Add(label, 0, row);
            fieldsTable.Controls.Add(input, 1, row);
        }

        private TextBox AddTextField(string key, string labelText, int maxLength, string value)
        {
            var textBox = new TextBox();
            textBox.Name = "field_" + key;
            textBox.Dock = DockStyle.Fill;
            textBox.Margin = new Padding(0, 3, 0, 3);
            textBox.MaxLength = maxLength;
            textBox.Text = value ?? string.Empty;

            AddRow(labelText, textBox);
            fieldControls[key] = textBox;
            return textBox;
        }

        private ComboBox AddComboField(string key, string labelText, IEnumerable<string> items,
            bool editable, string value)
        {
            var comboBox = new ComboBox();
            comboBox.Name = "field_" + key;
            comboBox.Dock = DockStyle.Fill;
            comboBox.Margin = new Padding(0, 3, 0, 3);
            comboBox.DropDownStyle = editable ? ComboBoxStyle.DropDown : ComboBoxStyle.DropDownList;

            if (items != null)
            {
                foreach (string item in items)
                {
                    comboBox.Items.Add(item);
                }
            }

            if (!string.IsNullOrEmpty(value))
            {
                int index = comboBox.Items.IndexOf(value);
                if (index >= 0)
                {
                    comboBox.SelectedIndex = index;
                }
                else if (editable)
                {
                    comboBox.Text = value;
                }
                else
                {
                    comboBox.Items.Add(value);
                    comboBox.SelectedItem = value;
                }
            }
            else if (!editable && comboBox.Items.Count > 0)
            {
                comboBox.SelectedIndex = 0;
            }

            AddRow(labelText, comboBox);
            fieldControls[key] = comboBox;
            return comboBox;
        }

        private ComboBox AddEditableComboField(string key, string labelText,
            IEnumerable<string> suggestions, string value)
        {
            string initial = string.IsNullOrEmpty(value)
                ? (suggestions != null ? FirstSuggestion(suggestions) : string.Empty)
                : value;
            return AddComboField(key, labelText, suggestions, true, initial);
        }

        private static string FirstSuggestion(IEnumerable<string> suggestions)
        {
            foreach (string suggestion in suggestions)
            {
                return suggestion;
            }
            return string.Empty;
        }

        private NumericUpDown AddNumericField(string key, string labelText, decimal minimum,
            decimal maximum, int decimalPlaces, decimal value, decimal increment)
        {
            var numeric = new NumericUpDown();
            numeric.Name = "field_" + key;
            numeric.Dock = DockStyle.Fill;
            numeric.Margin = new Padding(0, 3, 0, 3);
            numeric.Minimum = minimum;
            numeric.Maximum = maximum;
            numeric.DecimalPlaces = decimalPlaces;
            numeric.Increment = increment;
            if (value < minimum)
            {
                value = minimum;
            }
            if (value > maximum)
            {
                value = maximum;
            }
            numeric.Value = value;

            AddRow(labelText, numeric);
            fieldControls[key] = numeric;
            return numeric;
        }

        private ComboBox AddLookupCombo(string key, string labelText, List<LookupItem> items,
            int? selectedId, bool enabled)
        {
            var comboBox = new ComboBox();
            comboBox.Name = "field_" + key;
            comboBox.Dock = DockStyle.Fill;
            comboBox.Margin = new Padding(0, 3, 0, 3);
            comboBox.DropDownStyle = ComboBoxStyle.DropDownList;

            if (items != null)
            {
                foreach (LookupItem item in items)
                {
                    comboBox.Items.Add(item);
                }
            }

            if (comboBox.Items.Count > 0)
            {
                int selectedIndex = 0;
                if (selectedId.HasValue)
                {
                    for (int i = 0; i < comboBox.Items.Count; i++)
                    {
                        var item = (LookupItem)comboBox.Items[i];
                        if (item.Id == selectedId.Value)
                        {
                            selectedIndex = i;
                            break;
                        }
                    }
                }
                comboBox.SelectedIndex = selectedIndex;
            }
            comboBox.Enabled = enabled && comboBox.Items.Count > 0;

            AddRow(labelText, comboBox);
            fieldControls[key] = comboBox;
            return comboBox;
        }

        private DateTimePicker AddNullableDateField(string key, string labelText,
            DateTime? value, bool defaultCheckedWhenEmpty)
        {
            var picker = new DateTimePicker();
            picker.Name = "field_" + key;
            picker.Dock = DockStyle.Fill;
            picker.Margin = new Padding(0, 3, 0, 3);
            picker.Format = DateTimePickerFormat.Custom;
            picker.CustomFormat = "dd.MM.yyyy HH:mm";
            picker.ShowCheckBox = true;
            picker.Value = value ?? DateTime.Now;
            picker.Checked = value.HasValue || defaultCheckedWhenEmpty;

            AddRow(labelText, picker);
            fieldControls[key] = picker;
            return picker;
        }

        private CheckBox AddBoolField(string key, string labelText, bool value)
        {
            var checkBox = new CheckBox();
            checkBox.Name = "field_" + key;
            checkBox.AutoSize = true;
            checkBox.Anchor = AnchorStyles.Left;
            checkBox.Margin = new Padding(0, 6, 0, 6);
            checkBox.Text = "Да";
            checkBox.Checked = value;

            AddRow(labelText, checkBox);
            fieldControls[key] = checkBox;
            return checkBox;
        }

        private DateTimePicker AddDateField(string key, string labelText, DateTime value)
        {
            var picker = new DateTimePicker();
            picker.Name = "field_" + key;
            picker.Dock = DockStyle.Fill;
            picker.Margin = new Padding(0, 3, 0, 3);
            picker.Format = DateTimePickerFormat.Custom;
            picker.CustomFormat = "dd.MM.yyyy HH:mm";
            picker.Value = value;

            AddRow(labelText, picker);
            fieldControls[key] = picker;
            return picker;
        }

        private List<LookupItem> LoadStandLookups()
        {
            var items = new List<LookupItem>();
            const string query = @"
SELECT s.id_stand, s.id_room, s.[row]
FROM dbo.Stand s
ORDER BY s.id_stand;";

            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(query, connection))
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = Convert.ToInt32(reader["id_stand"]);
                        items.Add(new LookupItem(id, string.Format("№{0} (помещение {1}, ряд {2})",
                            id,
                            Convert.ToInt32(reader["id_room"]),
                            Convert.ToInt32(reader["row"]))));
                    }
                }
            }
            return items;
        }

        private List<LookupItem> LoadRamLookups()
        {
            var items = new List<LookupItem>();
            const string query = @"
SELECT id_ram, model, type, capacity, freq
FROM dbo.Ram
ORDER BY id_ram;";

            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(query, connection))
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = Convert.ToInt32(reader["id_ram"]);
                        items.Add(new LookupItem(id, string.Format("#{0} {1} ({2}, {3} ГБ, {4} МГц)",
                            id,
                            Convert.ToString(reader["model"]),
                            Convert.ToString(reader["type"]),
                            Convert.ToInt32(reader["capacity"]),
                            Convert.ToInt32(reader["freq"]))));
                    }
                }
            }
            return items;
        }

        private List<LookupItem> LoadMachineLookups()
        {
            var items = new List<LookupItem>();
            const string query = @"
SELECT id_machine, model, serial
FROM dbo.Machine
ORDER BY id_machine;";

            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(query, connection))
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = Convert.ToInt32(reader["id_machine"]);
                        items.Add(new LookupItem(id, string.Format("#{0} {1} ({2})",
                            id,
                            Convert.ToString(reader["model"]),
                            Convert.ToString(reader["serial"]))));
                    }
                }
            }
            return items;
        }

        private List<LookupItem> LoadServerLookups()
        {
            var items = new List<LookupItem>();
            const string query = @"
SELECT id_server, dns
FROM dbo.Server
ORDER BY id_server;";

            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(query, connection))
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = Convert.ToInt32(reader["id_server"]);
                        items.Add(new LookupItem(id, string.Format("#{0} {1}",
                            id, Convert.ToString(reader["dns"]))));
                    }
                }
            }
            return items;
        }

        private List<LookupItem> LoadEmployeeLookups()
        {
            var items = new List<LookupItem>();
            const string query = @"
SELECT id_employee, first_name, second_name, surname, post
FROM dbo.Employee
ORDER BY id_employee;";

            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(query, connection))
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = Convert.ToInt32(reader["id_employee"]);
                        items.Add(new LookupItem(id, string.Format("#{0} {1} {2} ({3})",
                            id,
                            Convert.ToString(reader["second_name"]),
                            Convert.ToString(reader["first_name"]),
                            Convert.ToString(reader["post"]))));
                    }
                }
            }
            return items;
        }

        private List<LookupItem> LoadNetworkDeviceLookups()
        {
            var items = new List<LookupItem>();
            const string query = @"
SELECT id_networkdevice, type, model, serial
FROM dbo.NetworkDevice
ORDER BY id_networkdevice;";

            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(query, connection))
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = Convert.ToInt32(reader["id_networkdevice"]);
                        items.Add(new LookupItem(id, string.Format("#{0} {1} {2} ({3})",
                            id,
                            Convert.ToString(reader["type"]),
                            Convert.ToString(reader["model"]),
                            Convert.ToString(reader["serial"]))));
                    }
                }
            }
            return items;
        }

        private string GetTextValue(string key)
        {
            Control control;
            if (!fieldControls.TryGetValue(key, out control))
            {
                return string.Empty;
            }

            var textBox = control as TextBox;
            if (textBox != null)
            {
                return textBox.Text.Trim();
            }

            var comboBox = control as ComboBox;
            if (comboBox != null)
            {
                return (comboBox.Text ?? string.Empty).Trim();
            }

            return string.Empty;
        }

        private string GetSelectedString(string key)
        {
            Control control;
            if (!fieldControls.TryGetValue(key, out control))
            {
                return string.Empty;
            }

            var comboBox = control as ComboBox;
            if (comboBox != null)
            {
                string selected = comboBox.SelectedItem as string;
                if (selected != null)
                {
                    return selected.Trim();
                }
                return (comboBox.Text ?? string.Empty).Trim();
            }
            return string.Empty;
        }

        private int GetIntValue(string key)
        {
            return Convert.ToInt32(((NumericUpDown)fieldControls[key]).Value);
        }

        private decimal GetDecimalValue(string key)
        {
            return ((NumericUpDown)fieldControls[key]).Value;
        }

        private int? GetLookupId(string key)
        {
            Control control;
            if (!fieldControls.TryGetValue(key, out control))
            {
                return null;
            }

            var comboBox = control as ComboBox;
            if (comboBox == null)
            {
                return null;
            }

            var item = comboBox.SelectedItem as LookupItem;
            return item == null ? (int?)null : item.Id;
        }

        private bool GetBoolValue(string key)
        {
            Control control;
            if (!fieldControls.TryGetValue(key, out control))
            {
                return false;
            }

            var checkBox = control as CheckBox;
            return checkBox != null && checkBox.Checked;
        }

        private DateTime GetDateValue(string key)
        {
            return ((DateTimePicker)fieldControls[key]).Value;
        }

        private DateTime? GetNullableDateValue(string key)
        {
            Control control;
            if (!fieldControls.TryGetValue(key, out control))
            {
                return null;
            }

            var picker = control as DateTimePicker;
            if (picker == null || !picker.Checked)
            {
                return null;
            }
            return picker.Value;
        }

        private bool TryGetOptionalPosition(string key, string labelText, out int? value)
        {
            value = null;
            string raw = GetTextValue(key);
            if (raw.Length == 0)
            {
                return true;
            }

            int parsed;
            if (!int.TryParse(raw, out parsed) || parsed < 0)
            {
                return Warn(string.Format(
                    "Поле «{0}» должно быть неотрицательным целым числом или пустым.", labelText));
            }

            value = parsed;
            return true;
        }

        private bool Warn(string message)
        {
            MessageBox.Show(this, message, titleLabel.Text,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            try
            {
                bool saved;
                switch (entityType)
                {
                    case "tariff":
                        saved = SaveTariff();
                        break;
                    case "cpu":
                        saved = SaveCpu();
                        break;
                    case "ram":
                        saved = SaveRam();
                        break;
                    case "ramkit":
                        saved = SaveRamKit();
                        break;
                    case "memory":
                        saved = SaveMemory();
                        break;
                    case "psu":
                        saved = SavePsu();
                        break;
                    case "log":
                        saved = SaveLog();
                        break;
                    case "ticket":
                        saved = SaveTicket();
                        break;
                    default:
                        throw new InvalidOperationException("Неизвестный тип записи: " + entityType);
                }

                if (!saved)
                {
                    return;
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "Не удалось сохранить данные.\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Ошибка при сохранении данных.\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool SaveTariff()
        {
            string name = GetTextValue("name");
            string plan = GetSelectedString("plan");

            if (name.Length == 0)
            {
                return Warn("Укажите название тарифа.");
            }
            if (name.Length > 100)
            {
                return Warn("Название тарифа не должно превышать 100 символов.");
            }
            if (plan.Length == 0)
            {
                return Warn("Выберите план тарифа.");
            }
            if (plan.Length > 20)
            {
                return Warn("План тарифа не должен превышать 20 символов.");
            }

            decimal price = GetDecimalValue("price");

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (var check = new SqlCommand(
                    @"SELECT COUNT(*) FROM dbo.Tariff
                      WHERE name = @name AND [plan] = @plan
                        AND (@id IS NULL OR id_tariff <> @id)", connection))
                {
                    check.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = name;
                    check.Parameters.Add("@plan", SqlDbType.NVarChar, 20).Value = plan;
                    check.Parameters.Add("@id", SqlDbType.Int).Value = IsEdit ? (object)entityId.Value : DBNull.Value;
                    int duplicates = Convert.ToInt32(check.ExecuteScalar());
                    if (duplicates > 0)
                    {
                        return Warn("Тариф с таким названием и планом уже существует.");
                    }
                }

                using (var command = new SqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = IsEdit
                        ? @"UPDATE dbo.Tariff
                            SET name = @name, price = @price, [plan] = @plan
                            WHERE id_tariff = @id;"
                        : @"INSERT INTO dbo.Tariff (name, price, [plan])
                            VALUES (@name, @price, @plan);
                            SELECT CAST(SCOPE_IDENTITY() AS int);";
                    command.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = name;
                    command.Parameters.Add("@plan", SqlDbType.NVarChar, 20).Value = plan;
                    var priceParameter = command.Parameters.Add("@price", SqlDbType.Decimal);
                    priceParameter.Precision = 10;
                    priceParameter.Scale = 2;
                    priceParameter.Value = price;

                    if (IsEdit)
                    {
                        command.Parameters.Add("@id", SqlDbType.Int).Value = entityId.Value;
                        if (command.ExecuteNonQuery() == 0)
                        {
                            throw new InvalidOperationException("Тариф не найден.");
                        }
                        ResultId = entityId.Value;
                    }
                    else
                    {
                        ResultId = Convert.ToInt32(command.ExecuteScalar());
                    }
                }
            }

            ResultMessage = IsEdit ? "Тариф изменен." : "Тариф добавлен.";
            return true;
        }

        private bool SaveCpu()
        {
            string model = GetTextValue("model");
            if (model.Length == 0)
            {
                return Warn("Укажите модель процессора.");
            }
            if (model.Length > 100)
            {
                return Warn("Модель процессора не должна превышать 100 символов.");
            }

            ExecuteSimpleSave(
                @"INSERT INTO dbo.CPU (model, freq, cores, tdp)
                  VALUES (@model, @freq, @cores, @tdp);
                  SELECT CAST(SCOPE_IDENTITY() AS int);",
                @"UPDATE dbo.CPU
                  SET model = @model, freq = @freq, cores = @cores, tdp = @tdp
                  WHERE id_cpu = @id;",
                "Процессор добавлен.",
                "Процессор изменен.",
                new[]
                {
                    new SqlParameter("@model", SqlDbType.NVarChar, 100) { Value = model },
                    new SqlParameter("@freq", SqlDbType.Int) { Value = GetIntValue("freq") },
                    new SqlParameter("@cores", SqlDbType.Int) { Value = GetIntValue("cores") },
                    new SqlParameter("@tdp", SqlDbType.Int) { Value = GetIntValue("tdp") }
                });
            return true;
        }

        private bool SaveRam()
        {
            string model = GetTextValue("model");
            string type = GetTextValue("type");
            if (model.Length == 0)
            {
                return Warn("Укажите модель оперативной памяти.");
            }
            if (model.Length > 100)
            {
                return Warn("Модель оперативной памяти не должна превышать 100 символов.");
            }
            if (type.Length == 0)
            {
                return Warn("Укажите тип оперативной памяти.");
            }
            if (type.Length > 20)
            {
                return Warn("Тип оперативной памяти не должен превышать 20 символов.");
            }

            ExecuteSimpleSave(
                @"INSERT INTO dbo.Ram (model, type, capacity, freq, tdp)
                  VALUES (@model, @type, @capacity, @freq, @tdp);
                  SELECT CAST(SCOPE_IDENTITY() AS int);",
                @"UPDATE dbo.Ram
                  SET model = @model, type = @type, capacity = @capacity, freq = @freq, tdp = @tdp
                  WHERE id_ram = @id;",
                "Оперативная память добавлена.",
                "Оперативная память изменена.",
                new[]
                {
                    new SqlParameter("@model", SqlDbType.NVarChar, 100) { Value = model },
                    new SqlParameter("@type", SqlDbType.NVarChar, 20) { Value = type },
                    new SqlParameter("@capacity", SqlDbType.Int) { Value = GetIntValue("capacity") },
                    new SqlParameter("@freq", SqlDbType.Int) { Value = GetIntValue("freq") },
                    new SqlParameter("@tdp", SqlDbType.Int) { Value = GetIntValue("tdp") }
                });
            return true;
        }

        private bool SaveRamKit()
        {
            int? idRam = GetLookupId("id_ram");
            if (!idRam.HasValue)
            {
                return Warn("Выберите модуль оперативной памяти.");
            }

            ExecuteSimpleSave(
                @"INSERT INTO dbo.RamKit (id_ram, amount)
                  VALUES (@id_ram, @amount);
                  SELECT CAST(SCOPE_IDENTITY() AS int);",
                @"UPDATE dbo.RamKit
                  SET id_ram = @id_ram, amount = @amount
                  WHERE id_ramkit = @id;",
                "Комплект ОЗУ добавлен.",
                "Комплект ОЗУ изменен.",
                new[]
                {
                    new SqlParameter("@id_ram", SqlDbType.Int) { Value = idRam.Value },
                    new SqlParameter("@amount", SqlDbType.Int) { Value = GetIntValue("amount") }
                });
            return true;
        }

        private bool SaveMemory()
        {
            string model = GetTextValue("model");
            string type = GetTextValue("type");
            if (model.Length == 0)
            {
                return Warn("Укажите модель накопителя.");
            }
            if (model.Length > 100)
            {
                return Warn("Модель накопителя не должна превышать 100 символов.");
            }
            if (type.Length == 0)
            {
                return Warn("Укажите тип накопителя.");
            }
            if (type.Length > 20)
            {
                return Warn("Тип накопителя не должен превышать 20 символов.");
            }

            ExecuteSimpleSave(
                @"INSERT INTO dbo.Memory (model, type, capacity)
                  VALUES (@model, @type, @capacity);
                  SELECT CAST(SCOPE_IDENTITY() AS int);",
                @"UPDATE dbo.Memory
                  SET model = @model, type = @type, capacity = @capacity
                  WHERE id_memory = @id;",
                "Накопитель добавлен.",
                "Накопитель изменен.",
                new[]
                {
                    new SqlParameter("@model", SqlDbType.NVarChar, 100) { Value = model },
                    new SqlParameter("@type", SqlDbType.NVarChar, 20) { Value = type },
                    new SqlParameter("@capacity", SqlDbType.Int) { Value = GetIntValue("capacity") }
                });
            return true;
        }

        private bool SavePsu()
        {
            string model = GetTextValue("model");
            if (model.Length == 0)
            {
                return Warn("Укажите модель блока питания.");
            }
            if (model.Length > 100)
            {
                return Warn("Модель блока питания не должна превышать 100 символов.");
            }

            ExecuteSimpleSave(
                @"INSERT INTO dbo.PSU (model, power)
                  VALUES (@model, @power);
                  SELECT CAST(SCOPE_IDENTITY() AS int);",
                @"UPDATE dbo.PSU
                  SET model = @model, power = @power
                  WHERE id_psu = @id;",
                "Блок питания добавлен.",
                "Блок питания изменен.",
                new[]
                {
                    new SqlParameter("@model", SqlDbType.NVarChar, 100) { Value = model },
                    new SqlParameter("@power", SqlDbType.Int) { Value = GetIntValue("power") }
                });
            return true;
        }

        private bool SaveLog()
        {
            int? idStand = GetLookupId("id_stand");
            if (!idStand.HasValue)
            {
                return Warn("Выберите стойку.");
            }

            string deviceType = GetSelectedString("device_type");
            int? idMachine = null;
            int? idNetworkDevice = null;

            if (deviceType == "ЭВМ")
            {
                idMachine = GetLookupId("device");
                if (!idMachine.HasValue)
                {
                    return Warn("Выберите ЭВМ.");
                }
            }
            else if (deviceType == "Сетевое устройство")
            {
                idNetworkDevice = GetLookupId("device");
                if (!idNetworkDevice.HasValue)
                {
                    return Warn("Выберите сетевое устройство.");
                }
            }

            int? lastPos;
            if (!TryGetOptionalPosition("last_pos", "Последняя позиция", out lastPos))
            {
                return false;
            }
            int? currentPos;
            if (!TryGetOptionalPosition("current_pos", "Текущая позиция", out currentPos))
            {
                return false;
            }

            DateTime? dateRemove = GetNullableDateValue("date_remove");
            DateTime? dateInstall = GetNullableDateValue("date_install");
            if (dateRemove.HasValue && dateInstall.HasValue && dateRemove.Value > dateInstall.Value)
            {
                return Warn("Дата снятия не может быть позже даты установки.");
            }

            ExecuteSimpleSave(
                @"INSERT INTO dbo.Log (id_stand, id_machine, id_networkdevice,
                                       last_pos, current_pos, date_remove, date_install)
                  VALUES (@id_stand, @id_machine, @id_networkdevice,
                          @last_pos, @current_pos, @date_remove, @date_install);
                  SELECT CAST(SCOPE_IDENTITY() AS int);",
                @"UPDATE dbo.Log
                  SET id_stand = @id_stand,
                      id_machine = @id_machine,
                      id_networkdevice = @id_networkdevice,
                      last_pos = @last_pos,
                      current_pos = @current_pos,
                      date_remove = @date_remove,
                      date_install = @date_install
                  WHERE id_log = @id;",
                "Запись журнала добавлена.",
                "Запись журнала изменена.",
                new[]
                {
                    new SqlParameter("@id_stand", SqlDbType.Int) { Value = idStand.Value },
                    new SqlParameter("@id_machine", SqlDbType.Int) { Value = ToDbValue(idMachine) },
                    new SqlParameter("@id_networkdevice", SqlDbType.Int) { Value = ToDbValue(idNetworkDevice) },
                    new SqlParameter("@last_pos", SqlDbType.Int) { Value = ToDbValue(lastPos) },
                    new SqlParameter("@current_pos", SqlDbType.Int) { Value = ToDbValue(currentPos) },
                    new SqlParameter("@date_remove", SqlDbType.DateTime) { Value = ToDbValue(dateRemove) },
                    new SqlParameter("@date_install", SqlDbType.DateTime) { Value = ToDbValue(dateInstall) }
                });
            return true;
        }

        private bool SaveTicket()
        {
            int? idMachine = GetLookupId("id_machine");
            if (!idMachine.HasValue)
            {
                return Warn("Выберите ЭВМ.");
            }
            int? idEmployee = GetLookupId("id_employee");
            if (!idEmployee.HasValue)
            {
                return Warn("Выберите сотрудника.");
            }

            int? idServer = GetLookupId("id_server");
            if (idServer.HasValue && idServer.Value == 0)
            {
                idServer = null;
            }

            string status = GetTextValue("status");
            if (status.Length == 0)
            {
                return Warn("Укажите статус заявки.");
            }
            if (status.Length > 100)
            {
                return Warn("Статус заявки не должен превышать 100 символов.");
            }

            string priority = GetTextValue("priority");
            if (priority.Length == 0)
            {
                return Warn("Укажите приоритет заявки.");
            }
            if (priority.Length > 100)
            {
                return Warn("Приоритет заявки не должен превышать 100 символов.");
            }

            DateTime dateCreated = GetDateValue("date_created");
            DateTime? dateClosed = GetNullableDateValue("date_closed");
            if (dateClosed.HasValue && dateClosed.Value < dateCreated)
            {
                return Warn("Дата закрытия не может быть раньше даты создания.");
            }

            ExecuteSimpleSave(
                @"INSERT INTO dbo.Ticket (id_machine, id_server, id_employee, is_executor,
                                           date_created, date_closed, status, priority)
                  VALUES (@id_machine, @id_server, @id_employee, @is_executor,
                          @date_created, @date_closed, @status, @priority);
                  SELECT CAST(SCOPE_IDENTITY() AS int);",
                @"UPDATE dbo.Ticket
                  SET id_machine = @id_machine,
                      id_server = @id_server,
                      id_employee = @id_employee,
                      is_executor = @is_executor,
                      date_created = @date_created,
                      date_closed = @date_closed,
                      status = @status,
                      priority = @priority
                  WHERE id_ticket = @id;",
                "Заявка добавлена.",
                "Заявка изменена.",
                new[]
                {
                    new SqlParameter("@id_machine", SqlDbType.Int) { Value = idMachine.Value },
                    new SqlParameter("@id_server", SqlDbType.Int) { Value = ToDbValue(idServer) },
                    new SqlParameter("@id_employee", SqlDbType.Int) { Value = idEmployee.Value },
                    new SqlParameter("@is_executor", SqlDbType.Bit) { Value = GetBoolValue("is_executor") },
                    new SqlParameter("@date_created", SqlDbType.DateTime) { Value = dateCreated },
                    new SqlParameter("@date_closed", SqlDbType.DateTime) { Value = ToDbValue(dateClosed) },
                    new SqlParameter("@status", SqlDbType.NVarChar, 100) { Value = status },
                    new SqlParameter("@priority", SqlDbType.NVarChar, 100) { Value = priority }
                });
            return true;
        }

        private void ExecuteSimpleSave(string insertSql, string updateSql,
            string addMessage, string editMessage, SqlParameter[] parameters)
        {
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand())
            {
                command.Connection = connection;
                command.CommandText = IsEdit ? updateSql : insertSql;
                if (parameters != null)
                {
                    foreach (SqlParameter parameter in parameters)
                    {
                        command.Parameters.Add(parameter);
                    }
                }

                connection.Open();
                if (IsEdit)
                {
                    command.Parameters.Add("@id", SqlDbType.Int).Value = entityId.Value;
                    if (command.ExecuteNonQuery() == 0)
                    {
                        throw new InvalidOperationException("Запись не найдена.");
                    }
                    ResultId = entityId.Value;
                }
                else
                {
                    ResultId = Convert.ToInt32(command.ExecuteScalar());
                }
            }

            ResultMessage = IsEdit ? editMessage : addMessage;
        }

        private static object ToDbValue(object value)
        {
            return value ?? DBNull.Value;
        }

        private sealed class LookupItem
        {
            public readonly int Id;
            public readonly string Display;

            public LookupItem(int id, string display)
            {
                Id = id;
                Display = display;
            }

            public override string ToString()
            {
                return Display;
            }
        }
    }
}
