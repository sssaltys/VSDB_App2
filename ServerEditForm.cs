using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace VSDB_App
{
    public partial class ServerEditForm : Form
    {
        private readonly string connectionString;
        private readonly int idServer;
        private bool isDeleted;

        public string ResultMessage { get; private set; }

        public ServerEditForm(string connectionString, int idServer)
        {
            InitializeComponent();
            this.connectionString = connectionString;
            this.idServer = idServer;
        }

        private void ServerEditForm_Load(object sender, EventArgs e)
        {
            try
            {
                LoadServer();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "Не удалось загрузить данные сервера.\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Не удалось подготовить форму изменения сервера.\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void LoadServer()
        {
            const string serverQuery = @"
SELECT
    s.id_server,
    s.id_machine,
    s.id_tariff,
    s.dns,
    s.os,
    s.allocated_cores,
    s.allocated_ram,
    s.allocated_memory,
    s.status,
    s.date_deleted,
    m.model AS machine_model,
    t.name AS tariff_name,
    t.[plan] AS tariff_plan
FROM dbo.Server s
JOIN dbo.Machine m ON m.id_machine = s.id_machine
JOIN dbo.Tariff t ON t.id_tariff = s.id_tariff
WHERE s.id_server = @id_server;";

            const string tariffsQuery = @"
SELECT id_tariff, name, [plan], price
FROM dbo.Tariff
ORDER BY id_tariff;";

            const string machinesQuery = @"
SELECT
    m.id_machine,
    m.model,
    m.serial,
    m.status,
    cpu.cores - ISNULL((SELECT SUM(s2.allocated_cores) FROM dbo.Server s2
                        WHERE s2.id_machine = m.id_machine
                          AND s2.date_deleted IS NULL
                          AND s2.id_server <> @id_server), 0) AS free_cores,
    rk.amount * ram.capacity - ISNULL((SELECT SUM(s2.allocated_ram) FROM dbo.Server s2
                                       WHERE s2.id_machine = m.id_machine
                                         AND s2.date_deleted IS NULL
                                         AND s2.id_server <> @id_server), 0) AS free_ram,
    mem.capacity - ISNULL((SELECT SUM(s2.allocated_memory) FROM dbo.Server s2
                           WHERE s2.id_machine = m.id_machine
                             AND s2.date_deleted IS NULL
                             AND s2.id_server <> @id_server), 0) AS free_memory
FROM dbo.Machine m
JOIN dbo.MachineConfig mc ON mc.id_machine = m.id_machine
JOIN dbo.CPU cpu ON cpu.id_cpu = mc.id_cpu
JOIN dbo.RamKit rk ON rk.id_ramkit = mc.id_ramkit
JOIN dbo.Ram ram ON ram.id_ram = rk.id_ram
JOIN dbo.Memory mem ON mem.id_memory = mc.id_memory
ORDER BY m.id_machine;";

            int currentMachineId;
            int currentTariffId;
            string dns;
            string os;
            int cores;
            int ram;
            int memory;
            string status;
            DateTime? dateDeleted = null;
            string machineModel;
            string tariffName;
            string tariffPlan;

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (var command = new SqlCommand(serverQuery, connection))
                {
                    command.Parameters.Add("@id_server", SqlDbType.Int).Value = idServer;

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            throw new InvalidOperationException("Сервер не найден.");
                        }

                        currentMachineId = Convert.ToInt32(reader["id_machine"]);
                        currentTariffId = Convert.ToInt32(reader["id_tariff"]);
                        dns = Convert.ToString(reader["dns"]);
                        os = Convert.ToString(reader["os"]);
                        cores = Convert.ToInt32(reader["allocated_cores"]);
                        ram = Convert.ToInt32(reader["allocated_ram"]);
                        memory = Convert.ToInt32(reader["allocated_memory"]);
                        status = Convert.ToString(reader["status"]);
                        isDeleted = reader["date_deleted"] != DBNull.Value;
                        if (isDeleted)
                        {
                            dateDeleted = Convert.ToDateTime(reader["date_deleted"]);
                        }
                        machineModel = Convert.ToString(reader["machine_model"]);
                        tariffName = Convert.ToString(reader["tariff_name"]);
                        tariffPlan = Convert.ToString(reader["tariff_plan"]);
                    }
                }

                var tariffs = new List<TariffChoice>();
                using (var command = new SqlCommand(tariffsQuery, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        tariffs.Add(new TariffChoice(
                            Convert.ToInt32(reader["id_tariff"]),
                            Convert.ToString(reader["name"]),
                            Convert.ToString(reader["plan"]),
                            Convert.ToDecimal(reader["price"])));
                    }
                }

                tariffComboBox.BeginUpdate();
                try
                {
                    tariffComboBox.Items.Clear();
                    foreach (TariffChoice tariff in tariffs)
                    {
                        tariffComboBox.Items.Add(tariff);
                    }
                }
                finally
                {
                    tariffComboBox.EndUpdate();
                }

                int tariffIndex = 0;
                for (int i = 0; i < tariffComboBox.Items.Count; i++)
                {
                    var item = (TariffChoice)tariffComboBox.Items[i];
                    if (item.Id == currentTariffId)
                    {
                        tariffIndex = i;
                        break;
                    }
                }
                if (tariffComboBox.Items.Count > 0)
                {
                    tariffComboBox.SelectedIndex = tariffIndex;
                }

                var machines = new List<MachineChoice>();
                using (var command = new SqlCommand(machinesQuery, connection))
                {
                    command.Parameters.Add("@id_server", SqlDbType.Int).Value = idServer;

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var item = new MachineChoice(
                                Convert.ToInt32(reader["id_machine"]),
                                Convert.ToString(reader["model"]),
                                Convert.ToString(reader["serial"]),
                                Convert.ToString(reader["status"]),
                                Convert.ToInt32(reader["free_cores"]),
                                Convert.ToInt32(reader["free_ram"]),
                                Convert.ToInt32(reader["free_memory"]));

                            if (isDeleted
                                || item.Id == currentMachineId
                                || string.Equals(item.Status, "Активен", StringComparison.OrdinalIgnoreCase))
                            {
                                machines.Add(item);
                            }
                        }
                    }
                }

                machineComboBox.BeginUpdate();
                try
                {
                    machineComboBox.Items.Clear();
                    foreach (MachineChoice machine in machines)
                    {
                        machineComboBox.Items.Add(machine);
                    }
                }
                finally
                {
                    machineComboBox.EndUpdate();
                }

                int machineIndex = 0;
                for (int i = 0; i < machineComboBox.Items.Count; i++)
                {
                    var item = (MachineChoice)machineComboBox.Items[i];
                    if (item.Id == currentMachineId)
                    {
                        machineIndex = i;
                        break;
                    }
                }
                if (machineComboBox.Items.Count > 0)
                {
                    machineComboBox.SelectedIndex = machineIndex;
                }
            }

            serverTitleLabel.Text = "Сервер " + dns + (isDeleted ? " (удален)" : "");
            string subtitle = string.Format("Текущая машина: #{0} {1}, тариф: {2}, {3}",
                currentMachineId, machineModel, tariffName, tariffPlan);
            if (isDeleted && dateDeleted.HasValue)
            {
                subtitle += string.Format(", дата закрытия: {0}",
                    dateDeleted.Value.ToString("dd.MM.yyyy HH:mm"));
            }
            serverSubtitleLabel.Text = subtitle;

            dnsTextBox.Text = dns;
            osComboBox.BeginUpdate();
            try
            {
                osComboBox.Items.Clear();
                osComboBox.Items.AddRange(new object[]
                {
                    "Ubuntu 22.04",
                    "Ubuntu 24.04",
                    "Debian 12",
                    "Windows Server 2022"
                });
                if (!string.IsNullOrEmpty(os) && !osComboBox.Items.Contains(os))
                {
                    osComboBox.Items.Add(os);
                }
            }
            finally
            {
                osComboBox.EndUpdate();
            }
            int osIndex = osComboBox.Items.IndexOf(os);
            osComboBox.SelectedIndex = osIndex >= 0 ? osIndex : 0;

            coresInput.Maximum = Math.Max(coresInput.Maximum, cores);
            ramInput.Maximum = Math.Max(ramInput.Maximum, ram);
            memoryInput.Maximum = Math.Max(memoryInput.Maximum, memory);
            coresInput.Value = Math.Max(coresInput.Minimum, cores);
            ramInput.Value = Math.Max(ramInput.Minimum, ram);
            memoryInput.Value = Math.Max(memoryInput.Minimum, memory);

            statusComboBox.BeginUpdate();
            try
            {
                statusComboBox.Items.Clear();
                statusComboBox.Items.AddRange(new object[]
                {
                    "Запущен",
                    "Остановлен",
                    "На обслуживании"
                });
                if (!string.IsNullOrEmpty(status) && !statusComboBox.Items.Contains(status))
                {
                    statusComboBox.Items.Add(status);
                }
            }
            finally
            {
                statusComboBox.EndUpdate();
            }
            int statusIndex = statusComboBox.Items.IndexOf(status);
            statusComboBox.SelectedIndex = statusIndex >= 0 ? statusIndex : 0;

            UpdateMachineInfo();
        }

        private void machineComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateMachineInfo();
        }

        private void UpdateMachineInfo()
        {
            var machine = machineComboBox.SelectedItem as MachineChoice;
            if (machine == null)
            {
                machineInfoLabel.Text = "Выберите машину для размещения сервера.";
                return;
            }

            string statusSuffix = string.Equals(machine.Status, "Активен", StringComparison.OrdinalIgnoreCase)
                ? ""
                : ", статус: " + machine.Status;

            machineInfoLabel.Text = string.Format(
                "Свободно на машине #{0}: {1} ЦП, {2} ГБ ОЗУ, {3} ГБ памяти{4}",
                machine.Id, machine.FreeCores, machine.FreeRam, machine.FreeMemory, statusSuffix);
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            var tariff = tariffComboBox.SelectedItem as TariffChoice;
            var machine = machineComboBox.SelectedItem as MachineChoice;
            string dns = dnsTextBox.Text.Trim();
            string os = osComboBox.SelectedItem == null ? "" : osComboBox.SelectedItem.ToString();
            string status = statusComboBox.SelectedItem == null ? "" : statusComboBox.SelectedItem.ToString();

            if (tariff == null || machine == null)
            {
                MessageBox.Show(this, "Выберите тариф и машину.", "Изменение сервера",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dns.Length == 0 || os.Length == 0 || status.Length == 0)
            {
                MessageBox.Show(this, "Укажите DNS-имя, операционную систему и статус сервера.",
                    "Изменение сервера", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int cores = (int)coresInput.Value;
            int ram = (int)ramInput.Value;
            int memory = (int)memoryInput.Value;

            if (!isDeleted && (cores > machine.FreeCores || ram > machine.FreeRam || memory > machine.FreeMemory))
            {
                MessageBox.Show(this,
                    string.Format("На выбранной машине недостаточно свободных ресурсов (доступно: {0} ЦП, {1} ГБ ОЗУ, {2} ГБ памяти).",
                        machine.FreeCores, machine.FreeRam, machine.FreeMemory),
                    "Изменение сервера", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var connection = new SqlConnection(connectionString))
                using (var command = new SqlCommand("dbo.sp_update_server", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("@id_server", SqlDbType.Int).Value = idServer;
                    command.Parameters.Add("@id_machine", SqlDbType.Int).Value = machine.Id;
                    command.Parameters.Add("@id_tariff", SqlDbType.Int).Value = tariff.Id;
                    command.Parameters.Add("@dns", SqlDbType.NVarChar, 200).Value = dns;
                    command.Parameters.Add("@os", SqlDbType.NVarChar, 200).Value = os;
                    command.Parameters.Add("@cores", SqlDbType.Int).Value = cores;
                    command.Parameters.Add("@ram", SqlDbType.Int).Value = ram;
                    command.Parameters.Add("@memory", SqlDbType.Int).Value = memory;
                    command.Parameters.Add("@status", SqlDbType.NVarChar, 100).Value = status;

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            ResultMessage = string.Format(
                                "Сервер изменен.\nДоменное имя: {0}\nМашина: #{1} {2} ({3})\nТариф: {4}, {5}\nСтатус: {6}\nРесурсы: {7} ЦП, {8} ГБ ОЗУ, {9} ГБ памяти",
                                Convert.ToString(reader["dns"]),
                                Convert.ToInt32(reader["id_machine"]),
                                Convert.ToString(reader["machine_model"]),
                                Convert.ToString(reader["machine_serial"]),
                                Convert.ToString(reader["tariff_name"]),
                                Convert.ToString(reader["tariff_plan"]),
                                Convert.ToString(reader["status"]),
                                Convert.ToInt32(reader["allocated_cores"]),
                                Convert.ToInt32(reader["allocated_ram"]),
                                Convert.ToInt32(reader["allocated_memory"]));
                        }
                        else
                        {
                            ResultMessage = "Сервер изменен.";
                        }
                    }
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, ex.Message, "Не удалось изменить сервер",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Ошибка при изменении сервера.\n" + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private sealed class TariffChoice
        {
            public readonly int Id;
            public readonly string Name;
            public readonly string Plan;
            public readonly decimal Price;

            public TariffChoice(int id, string name, string plan, decimal price)
            {
                Id = id;
                Name = name;
                Plan = plan;
                Price = price;
            }

            public override string ToString()
            {
                return string.Format("{0}, {1} ({2:0.##} р.)", Name, Plan, Price);
            }
        }

        private sealed class MachineChoice
        {
            public readonly int Id;
            public readonly string Model;
            public readonly string Serial;
            public readonly string Status;
            public readonly int FreeCores;
            public readonly int FreeRam;
            public readonly int FreeMemory;

            public MachineChoice(int id, string model, string serial, string status,
                int freeCores, int freeRam, int freeMemory)
            {
                Id = id;
                Model = model;
                Serial = serial;
                Status = status;
                FreeCores = freeCores;
                FreeRam = freeRam;
                FreeMemory = freeMemory;
            }

            public override string ToString()
            {
                string statusSuffix = string.Equals(Status, "Активен", StringComparison.OrdinalIgnoreCase)
                    ? ""
                    : ", " + Status;
                return string.Format("#{0} {1} ({2}){3}", Id, Model, Serial, statusSuffix);
            }
        }
    }
}
